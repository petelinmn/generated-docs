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
updated: 2026-12-24
---

# Configuration management: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the pydantic library](../../libraries/pydantic/overview.en.md), [module 01 · Environment](../../modules/01-environment/basics.en.md) · **Time:** ~25 min.

## What this recipe is about

The same code runs on a developer's laptop, on a test stand and in production. The database address, the payment service's secret token, the number of workers differ in each place. If they are written in code, every move requires editing and rebuilding the program, and a secret lands in the repository. The recipe shows how to move settings into the environment and describe them with one typed model.

By the end of the recipe the reader can:

- describe settings with a `BaseSettings` class with types and constraints;
- read values from environment variables and a `.env` file;
- store secrets so that they do not get into a log;
- get all configuration errors at startup, not in the middle of work.

## How configuration works

An analogy: a control panel in a car. The construction (the code) is one, but the position of the knobs (the settings) depends on conditions: different units in different countries, heating in winter. The knobs are brought out, and the driver changes them without opening the bonnet.

```mermaid
flowchart LR
    A["Environment variables"] --> D["Settings (BaseSettings)"]
    B[".env file"] --> D
    C["Defaults in the class"] --> D
    D -->|type and constraint checks| E["Settings object"]
    D -->|errors| F["ValidationError at startup"]
```

New terms:

- **Configuration** — values that change between environments and must not live in code.
- **Environment variable** — a "name=value" pair that the operating system passes to a process; values are always strings.
- **`.env` file** — a text file with such pairs for local development; it does not get into the repository.
- **Source priority** — the order in which a value is chosen: an environment variable beats the `.env` file, and the file beats the default.
- **Secret** — a value whose disclosure is dangerous: a password, a token, a key.

The examples were run on Python 3.15.2, pydantic 2.14.4, pydantic-settings 2.16.4.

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

## A scenario: settings of an online shop

The shop needs: an environment (`dev`/`prod`), a database address, a number of workers from 1 to 32, a payment service token and a debug flag. The token is a secret: it must not appear in a log when the object is printed. Settings are read once and cached (`lru_cache`) so that the environment is not parsed on every request. The `load` function in the example only substitutes the environment, imitating two launches.

```python
import os
from functools import lru_cache
from typing import Literal

from pydantic import Field, SecretStr, ValidationError
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="SHOP_", env_file=".env", extra="ignore")

    env: Literal["dev", "prod"] = "dev"
    database_url: str
    workers: int = Field(default=2, ge=1, le=32)
    payment_token: SecretStr
    debug: bool = False


@lru_cache
def get_settings() -> Settings:
    return Settings()


def load(env: dict[str, str]) -> None:
    for k in [k for k in os.environ if k.startswith("SHOP_")]:
        del os.environ[k]
    os.environ.update(env)
    get_settings.cache_clear()


load({"SHOP_DATABASE_URL": "sqlite:///shop.db", "SHOP_PAYMENT_TOKEN": "tok_live_123", "SHOP_WORKERS": "8", "SHOP_DEBUG": "yes"})
s = get_settings()
print(s)
print(s.payment_token.get_secret_value()[:4], "| same object:", get_settings() is s)

load({"SHOP_WORKERS": "0", "SHOP_ENV": "staging"})
try:
    get_settings()
except ValidationError as e:
    for err in e.errors():
        print(err["loc"][0], "->", err["type"])
```

```text
env='dev' database_url='sqlite:///shop.db' workers=8 payment_token=SecretStr('**********') debug=True
tok_ | same object: True
env -> literal_error
database_url -> missing
workers -> greater_than_equal
payment_token -> missing
```

### Walkthrough

- The first launch: the environment strings turned into types — `"8"` into `8`, `"yes"` into `True`. Values absent from the environment (`env`) are taken by default (`'dev'`).
- Printing the object shows `payment_token=SecretStr('**********')`: the `SecretStr` type hides the value in `repr`. The real string is obtained only by an explicit `get_secret_value()` (the first four characters are taken here so as not to print the secret).
- `get_settings() is s` is `True`: thanks to `lru_cache` a repeated call returns the same object, and the environment is not parsed again.
- The second launch with a bad environment gave **four** errors at once: `env` is not among the allowed (`literal_error`), `workers=0` is below the minimum (`greater_than_equal`), `database_url` and `payment_token` are missing (`missing`). The administrator fixes everything in one go.
- `extra="ignore"` in `model_config` is needed so that stray variables with the same prefix do not cause an error; without it they lead to `extra_forbidden` when read from `.env`.

## Priorities and subtleties

Settings sources have an order: an environment variable beats the `.env` file. A check: `.env` contains `SHOP_WORKERS=3` and the environment has `SHOP_WORKERS=5` — a new `Settings()` object gets `5`. This is convenient: the file sets values for development, while in production the environment (set by the orchestrator or the deployment system) overrides them, and the file is not needed at all.

The `lru_cache` is a double-edged tool. A check showed that after the environment changes (`SHOP_WORKERS=5`) the cached `get_settings()` still returns the old value `3` until the cache is cleared (`cache_clear()`). In a program the environment does not change after startup, and that is fine; in tests the cache is cleared, as done in the `load` function.

Boolean values are parsed by Pydantic's rules: `yes`, `true`, `1`, `on` give `True`; `False` gives `False`; `maybe` is the error `bool_parsing`. The string `"False"` in a raw `os.environ` would be truthy until converted to `bool`, and it is exactly such mistakes that a typed model closes.

Secrets must not get into the repository or a log. `.env` is added to `.gitignore`; in production secrets are passed by the deployment system ([Kubernetes Secrets](../../../kubernetes/overview.en.md), a cloud secret store). The `SecretStr` type protects against accidental printing but not against direct access through `get_secret_value()`: it is protection from a mistake, not from an attacker.

## What counts as a setting

Not every value in code should become a setting. The criterion is simple: the value changes between environments or has to be changed without rebuilding the program (a database address, keys, limits, feature flags). Domain constants (a VAT rate, a list of order statuses) stay in code: they change together with the logic, and changing them should go through review and tests, not through editing a variable on a server. An excess of settings is a problem too: each adds a way of launching that must be documented and tested.

A good settings model works as a document. Field names describe meaning, types and constraints (`ge=1, le=32`) fix the allowed values, and defaults suit development. Then a new developer starts the application without reading instructions, and an operator sees from the launch error which exact field is wrong. For required values with no safe default (a database address, a token) no default is set: let the program refuse to start.

One more rule is to read configuration in one place. If accesses to `os.environ` are scattered across the code, it is impossible to know which variables the program needs, and they cannot all be checked at startup. The settings object is created at the entry (when the application starts) and passed deeper explicitly or through a dependency, as in [FastAPI](../../modules/19-web-fastapi/basics.en.md). Then a test only needs to substitute its own settings object.

## When to use what

| Situation | Solution | Why |
|---|---|---|
| values depend on the launch environment | environment variables + `BaseSettings` | one code, different settings |
| local development | a `.env` file | no need to export a dozen variables |
| secrets in production | the orchestrator's secret store | they do not lie in files and images |
| complex nested settings | a YAML/TOML file + a model | readable for people |
| a value changes without restart | a database or a configuration service | the environment is read once |
| a simple script with one setting | `os.environ.get` | a model is excessive |

Comparison: in .NET the analogue is `IConfiguration` and `IOptions<T>` ([ASP.NET Core](../../../aspnet-core/overview.en.md)): layers of sources, typed settings classes, validation at startup. The principle "configuration in the environment" is a point of the [Twelve-Factor App](https://12factor.net/config) methodology.

## Try it yourself

1. Put `SHOP_WORKERS=3` in `.env` and set `SHOP_WORKERS=5` in the environment. What value does `Settings()` get?
2. Change the environment after the first `get_settings()` call. Will the cached object see it?
3. What happens with `SHOP_DEBUG=maybe`?
4. Print `settings.payment_token`. What does the program show?

<details>
<summary>Answers</summary>

1. `5`: the environment variable beats `.env` (`3` is taken from the file only if the environment has no value).
2. No: the cached `get_settings()` returns the old value (`3` in the check), while a new `Settings()` returns the fresh one (`5`). To see changes `get_settings.cache_clear()` is needed.
3. `ValidationError` with the error type `bool_parsing`: `maybe` is not recognised as a boolean value.
4. `SecretStr('**********')`: the value is hidden; the real string is available only through `get_secret_value()`.

</details>

## Summary

- Settings are described by a `BaseSettings` class: types, constraints, defaults, a variable prefix.
- Priority: the environment, then `.env`, then the default; in production the environment is enough.
- Configuration errors are all collected at once and stop startup rather than showing up in the middle of work.
- Secrets are kept in `SecretStr` and not committed; `.env` is added to `.gitignore`.
- The settings object is created once (`lru_cache`), and in tests the cache is cleared.

**Next:** the [production level](advanced.en.md) shows nested settings, several files and checking configuration at service startup.

## Related materials

- [Production](advanced.en.md)
- [Pydantic](../../libraries/pydantic/overview.en.md)

## Sources

- [pydantic-settings: Settings Management](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
- [The Twelve-Factor App: Config](https://12factor.net/config)
- [Python: os.environ](https://docs.python.org/3/library/os.html#os.environ)
