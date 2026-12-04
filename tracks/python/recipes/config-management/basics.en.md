---
title: "Configuration management: the minimal solution"
lang: en
track: python
kind: recipe
doc: basics
slug: config-management
part: 2
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-04
---

# Configuration management: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, pydantic 2.14.4, pydantic-settings 2.16.4. **Time:** ~25 min.

## The task

An application needs a database address, a number of workers and a debug flag. The values must change without editing code (different environments), be validated (a number is a number) and not get lost: a missing required setting must be noticed at once.

## The minimal solution

```console
uv add pydantic-settings
```

```python
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_")

    debug: bool = False
    workers: int = 2
    database_url: str


settings = Settings()
print(settings)
```

```text
debug=True workers=8 database_url='sqlite:///app.db'
```

- A `BaseSettings` subclass describes the settings with types.
- `env_prefix="APP_"`: the field `workers` is read from `APP_WORKERS` (case does not matter).
- Strings from the environment are converted to types: `yes` → `True`, `8` → `8`.
- A field without a default (`database_url`) is required.

## The .env file

```python
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", env_file=".env")

    workers: int = 2
    database_url: str


print(Settings())
```

```text
workers=1 database_url='sqlite:///dev.db'
```

`env_file=".env"` picks up the file in the current folder. For development it is convenient; in production the settings come from the environment. A `.env` file with secrets is not committed (add it to `.gitignore`).

## Configuration errors

```python
from pydantic import ValidationError
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_")

    workers: int = 2
    database_url: str


try:
    Settings()
except ValidationError as e:
    for error in e.errors():
        print(error["loc"], "->", error["type"])
```

```text
('workers',) -> int_parsing
('database_url',) -> missing
```

All errors are collected at once: a missing `database_url` and a wrong `workers`. The application fails at startup — and that is good: better to learn about the error at once than get `None` in the middle of work.

## Beginner mistakes

- Reading `os.environ["X"]` all over the code: no single place, no types, no validation.
- Keeping secrets in the repository (`.env` without `.gitignore`).
- Creating `Settings()` for every request: the settings are read again and slowly (see the cache at level 2).
- Forgetting that environment values are strings: `"False"` in `os.environ` is truthy until converted to `bool` (`BaseSettings` converts it itself).

## Related materials

- [Production](advanced.en.md)
- [Pydantic](../../libraries/pydantic/overview.en.md)

## Sources

- [pydantic-settings: Settings Management](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
- [The Twelve-Factor App: Config](https://12factor.net/config)
- [Python: os.environ](https://docs.python.org/3/library/os.html#os.environ)
