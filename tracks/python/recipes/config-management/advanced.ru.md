---
title: "Управление конфигурацией: production"
lang: ru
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

# Управление конфигурацией: production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md). Примеры запускались на Python 3.15.2, pydantic 2.14.4, pydantic-settings 2.16.4.

## Порядок источников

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

Приоритет от высшего к низшему: **аргументы конструктора → переменные окружения → `.env` → файлы секретов → значения по умолчанию**. Отсюда практика: `.env` задаёт значения для разработки, а окружение (CI, контейнер) переопределяет их без правки файла.

## Вложенные настройки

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

С `env_nested_delimiter="__"` переменная `APP_DB__PORT` попадает в `db.port`; списки и словари передают JSON-строкой (`["x", "y"]`). Обычная строка `a,b` для `list[str]` не разбирается и даёт `SettingsError` — нужен JSON или свой валидатор.

## Секреты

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

`SecretStr` скрывает значение в `repr` и логах; прочитать его можно только через `get_secret_value()`. `secrets_dir` читает значения из файлов (имя файла = префикс + имя поля); так работают смонтированные в контейнер секреты (Docker, Kubernetes). Окружение имеет приоритет над файлом секретов.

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

В сообщениях `ValidationError` по умолчанию печатается неверное входное значение; для секретов включайте `hide_input_in_errors=True`.

## Подвохи источников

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

`BaseSettings` по умолчанию запрещает лишние ключи (`extra="forbid"`): чужие переменные в `.env` — ошибка. Если файл общий с другими инструментами, укажите `extra="ignore"` (или заведите префикс и храните только свои ключи).

## Файл конфигурации (TOML)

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

Кроме окружения, значения можно брать из TOML (`TomlConfigSettingsSource`), а также YAML и JSON; порядок источников задаёт `settings_customise_sources`. Здесь окружение (`APP_WORKERS=9`) перекрыло файл.

## Кэш и тесты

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

`get_settings()` с `lru_cache` читает настройки один раз; в FastAPI её подключают как зависимость (`Depends(get_settings)`). В тестах кэш сбрасывают, а значения подменяют через окружение:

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

## Лучшие практики

- Класс `Settings` — в одном модуле, без побочных эффектов при импорте.
- Обязательные поля без значений по умолчанию: ошибка при старте предпочтительнее скрытой.
- Секреты — `SecretStr` или `secrets_dir`; никогда не печатайте `get_secret_value()`.
- Вынесите `.env` в `.gitignore`, а в репозитории храните `.env.example` без секретов.
- Валидируйте допустимые значения: `Field(ge=1, le=32)`, `Literal["dev", "prod"]`.

## Связанные материалы

- [Основы](basics.ru.md) · [Масштаб и грани](expert.ru.md)
- [Pydantic](../../libraries/pydantic/overview.ru.md) · [FastAPI](../../modules/19-web-fastapi/overview.ru.md)
- Рецепт: настройка логирования

## Источники

- [pydantic-settings: Settings Management](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
- [pydantic-settings: Dotenv files](https://docs.pydantic.dev/latest/concepts/pydantic_settings/#dotenv-env-support)
- [pydantic-settings: Secrets](https://docs.pydantic.dev/latest/concepts/pydantic_settings/#secrets)
- [pydantic-settings: Customise settings sources](https://docs.pydantic.dev/latest/concepts/pydantic_settings/#customise-settings-sources)
- [FastAPI: Settings and Environment Variables](https://fastapi.tiangolo.com/advanced/settings/)
