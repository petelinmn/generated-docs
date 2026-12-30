---
title: "Pydantic"
lang: en
track: python
kind: library
doc: overview
slug: pydantic
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-11
---

# Pydantic

🌐 [Русский](overview.ru.md) · **English**

> Pydantic is data validation and serialization by type annotations; pydantic-settings gives typed settings from the environment.

## In short

A Pydantic model is a class with annotations. When an object is created, the data is checked and converted to the types, and errors are collected into a `ValidationError` with paths to the fields. A model supports `model_dump()` / `model_dump_json()` and JSON Schema. FastAPI, pydantic-settings and many SDKs are built on Pydantic.

## Key ideas

- Type annotations = the schema and a run-time check.
- Lax mode converts `"42"` to `42`; strict does not.
- `Field(...)` — constraints, defaults, a description.
- `field_validator` / `model_validator` validators for your own rules.
- `BaseSettings` reads configuration from environment variables and `.env`.

## Minimal example

```python
from datetime import date

from pydantic import BaseModel


class User(BaseModel):
    id: int
    name: str
    birthday: date | None = None
    tags: list[str] = []


u = User(id="42", name="Ann", birthday="2000-05-17")    # strings are converted (lax mode)
print(u)
print(u.id + 1, u.birthday.year, u.tags)
```

```text
id=42 name='Ann' birthday=datetime.date(2000, 5, 17) tags=[]
43 2000 []
```

## When to use and when not

| Task | Choice |
|---|---|
| External data: JSON APIs, forms, files, environment variables | Pydantic |
| Internal structures without external data | `dataclass` |
| A very hot path with trusted data | `dataclass`, `msgspec` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `BaseModel` models, types and coercion, `Field`, validation errors, serialization to dict and JSON |
| [2. Advanced theory](advanced.en.md) | field and model validators, computed fields, nested models and discriminated unions, `TypeAdapter`, settings with pydantic-settings |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [09 · Type hints](../../modules/09-type-hints/overview.en.md)
- [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md)
- Recipe: application configuration
- Analogues: [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)
- [Recipe: configuration management](../../recipes/config-management/overview.en.md) — pydantic-settings in practice
Analogue in JavaScript: [Zod](../../../javascript/libraries/zod/overview.en.md)
- [03 · Models and responses (FastAPI)](../../../fastapi/modules/03-pydantic-models/overview.en.md)
