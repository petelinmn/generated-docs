---
title: "Configuration management"
lang: en
track: python
kind: recipe
doc: overview
slug: config-management
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-11
---

# Configuration management

🌐 [Русский](overview.ru.md) · **English**

> Recipe: how to read application settings from environment variables and `.env` with type checking — through `pydantic-settings`.

## In short

Database addresses, keys and flags differ between environments, so they are not kept in code. `BaseSettings` from [pydantic-settings](../../libraries/pydantic/overview.en.md) reads values from the environment, `.env`, secret files and TOML, converts them to types and fails at startup if something is missing or a value is wrong.

## Key ideas

- One `Settings` class is the only place where all settings are described.
- Sources by priority: arguments, environment, `.env`, secrets, defaults.
- Types and constraints (`int`, `bool`, `Field(ge=1)`) are checked on creation.
- Secrets — `SecretStr` and secret files; they are not in `repr` and logs.
- `get_settings()` with a cache; in tests — replacement through the environment.
- A quick failure at startup is better than an error in the middle of work.

## Minimal example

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

## When to use and when not

| Situation | Choice |
|---|---|
| A service or utility with several environments | pydantic-settings |
| Two or three settings in a small script | `os.environ.get` |
| Hierarchical configs with composition and experiments | Hydra, Dynaconf |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | settings from environment variables and `.env` through `pydantic-settings`, types, defaults, an error on a missing value |
| [2. Advanced theory](advanced.en.md) | source order, nested settings, secrets, validation, TOML, the `get_settings` cache, replacement in tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [Pydantic](../../libraries/pydantic/overview.en.md) — models and validation
- [Recipe: a CLI application](../cli-app/overview.en.md)
- [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md) — settings as a dependency
- Analogues: [C#: the Options pattern in DI and configuration](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Recipe: authentication in FastAPI](../fastapi-auth/overview.en.md) — keys and secrets
Analogue in JavaScript: [Configuration from the environment](../../../javascript/recipes/config-from-env/overview.en.md)
- Application security: [Secrets and configuration](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
