---
title: "Configuration management: production"
lang: en
track: python
kind: recipe
doc: advanced
slug: config-management
part: 2
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-04
---

# Configuration management: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md). The examples were run on Python 3.15.2, pydantic 2.14.4, pydantic-settings 2.16.4.

## Source order

```python
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", env_file=".env")

    workers: int = 2


print("default (no .env)  :", Settings(_env_file=None).workers)
print("with .env          :", Settings().workers)
print("init argument wins :", Settings(workers=4).workers)
```

```text
default (no .env)  : 2
with .env          : 1
init argument wins : 4
```

```python
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", env_file=".env")

    workers: int = 2


print("env beats .env     :", Settings().workers)
print("init beats env     :", Settings(workers=4).workers)
```

```text
env beats .env     : 3
init beats env     : 4
```

Priority from highest to lowest: **constructor arguments → environment variables → `.env` → secret files → defaults**. Hence the practice: `.env` sets values for development, and the environment (CI, a container) overrides them without editing the file.

## Nested settings

```python
from pydantic import BaseModel
from pydantic_settings import BaseSettings, SettingsConfigDict


class Database(BaseModel):
    host: str = "localhost"
    port: int = 5432


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", env_nested_delimiter="__")

    db: Database = Database()
    hosts: list[str] = ["a"]


print(Settings())
```

```text
db=Database(host='localhost', port=6543) hosts=['x', 'y']
```

With `env_nested_delimiter="__"` the variable `APP_DB__PORT` goes into `db.port`; lists and dicts are passed as a JSON string (`["x", "y"]`). A plain string `a,b` for `list[str]` is not parsed and gives a `SettingsError` — you need JSON or your own validator.

## Secrets

```python
from pydantic import SecretStr
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", secrets_dir="secrets")

    api_key: SecretStr
    db_password: SecretStr


settings = Settings()
print(settings)
print(settings.api_key.get_secret_value(), "|", settings.db_password.get_secret_value())
```

```text
api_key=SecretStr('**********') db_password=SecretStr('**********')
from-env | from-a-file
```

`SecretStr` hides the value in `repr` and logs; it can be read only through `get_secret_value()`. `secrets_dir` reads values from files (file name = prefix + field name); this is how secrets mounted into a container (Docker, Kubernetes) work. The environment takes priority over the secret file.

```python
from pydantic import ValidationError
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", hide_input_in_errors=True)

    workers: int


try:
    Settings()
except ValidationError as e:
    print(e)
```

```text
1 validation error for Settings
workers
  Input should be a valid integer, unable to parse string as an integer [type=int_parsing]
    For further information visit https://errors.pydantic.dev/2.14/v/int_parsing
```

By default `ValidationError` messages print the wrong input value; for secrets turn on `hide_input_in_errors=True`.

## Source gotchas

```python
from pydantic import ValidationError
from pydantic_settings import BaseSettings, SettingsConfigDict


class Strict(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", env_file=".env")
    name: str = "x"


class Lenient(Strict):
    model_config = SettingsConfigDict(env_prefix="APP_", env_file=".env", extra="ignore")


try:
    Strict()
except ValidationError as e:
    print("strict :", e.errors()[0]["type"], e.errors()[0]["loc"])
print("lenient:", Lenient())
```

```text
strict : extra_forbidden ('other_tool_setting',)
lenient: name='n'
```

`BaseSettings` forbids extra keys by default (`extra="forbid"`): foreign variables in `.env` are an error. If the file is shared with other tools, set `extra="ignore"` (or introduce a prefix and keep only your own keys).

## A configuration file (TOML)

```python
from pydantic_settings import (BaseSettings, PydanticBaseSettingsSource, SettingsConfigDict,
                               TomlConfigSettingsSource)


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", toml_file="config.toml")

    workers: int = 2
    log_level: str = "INFO"

    @classmethod
    def settings_customise_sources(cls, settings_cls, init_settings, env_settings, dotenv_settings, file_secret_settings):
        # priority: init > environment > TOML file > defaults
        return (init_settings, env_settings, TomlConfigSettingsSource(settings_cls))


print(Settings())
```

```text
workers=9 log_level='DEBUG'
```

Besides the environment, values can come from TOML (`TomlConfigSettingsSource`), as well as YAML and JSON; the source order is set by `settings_customise_sources`. Here the environment (`APP_WORKERS=9`) overrode the file.

## Cache and tests

```python
from functools import lru_cache

from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_")
    workers: int = 2


@lru_cache
def get_settings() -> Settings:
    return Settings()


print(get_settings() is get_settings(), get_settings().workers)
```

```text
True 2
```

`get_settings()` with `lru_cache` reads the settings once; in FastAPI it is plugged in as a dependency (`Depends(get_settings)`). In tests the cache is reset and values are replaced through the environment:

`settings.py`:

```python
from functools import lru_cache

from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", env_file=None)

    workers: int = 2
    database_url: str = "sqlite:///app.db"


@lru_cache
def get_settings() -> Settings:
    return Settings()
```

`test_settings.py`:

```python
import pytest

from settings import Settings, get_settings


@pytest.fixture(autouse=True)
def fresh_settings():
    get_settings.cache_clear()
    yield
    get_settings.cache_clear()


def test_defaults():
    assert get_settings().workers == 2


def test_environment_overrides(monkeypatch):
    monkeypatch.setenv("APP_WORKERS", "7")
    assert get_settings().workers == 7


def test_explicit_values_win(monkeypatch):
    monkeypatch.setenv("APP_WORKERS", "7")
    assert Settings(workers=1).workers == 1
```

```console
$ pytest -q
...                                                                      [100%]
3 passed
```

## Best practices

- The `Settings` class in one module, with no side effects on import.
- Required fields without defaults: an error at startup is preferable to a hidden one.
- Secrets — `SecretStr` or `secrets_dir`; never print `get_secret_value()`.
- Put `.env` in `.gitignore` and keep a `.env.example` without secrets in the repository.
- Validate the allowed values: `Field(ge=1, le=32)`, `Literal["dev", "prod"]`.

## Related materials

- [Basics](basics.en.md) · [Scale and edges](expert.en.md)
- [Pydantic](../../libraries/pydantic/overview.en.md) · [FastAPI](../../modules/19-web-fastapi/overview.en.md)
- Recipe: logging setup

## Sources

- [pydantic-settings: Settings Management](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
- [pydantic-settings: Dotenv files](https://docs.pydantic.dev/latest/concepts/pydantic_settings/#dotenv-env-support)
- [pydantic-settings: Secrets](https://docs.pydantic.dev/latest/concepts/pydantic_settings/#secrets)
- [pydantic-settings: Customise settings sources](https://docs.pydantic.dev/latest/concepts/pydantic_settings/#customise-settings-sources)
- [FastAPI: Settings and Environment Variables](https://fastapi.tiangolo.com/advanced/settings/)
