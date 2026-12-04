---
title: "Pydantic: basics"
lang: en
track: python
kind: library
doc: basics
slug: pydantic
part: 2
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-04
---

# Pydantic: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [09 · Type hints](../../modules/09-type-hints/basics.en.md). The examples were run on Python 3.15.2, Pydantic 2.14.

## Models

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

A model is a `BaseModel` subclass with annotated fields. A field without a default is required. Input data is converted to the types: the string `"42"` became an `int`, a date string — a `date`.

## Validation errors

```python
from pydantic import BaseModel, ValidationError


class User(BaseModel):
    id: int
    email: str
    age: int


try:
    User(id="abc", age=-1.5)
except ValidationError as e:
    print(e.error_count(), "errors")
    for err in e.errors():
        print(err["loc"], err["type"], "-", err["msg"])
```

```text
3 errors
('id',) int_parsing - Input should be a valid integer, unable to parse string as an integer
('email',) missing - Field required
('age',) int_from_float - Input should be a valid integer, got a number with a fractional part
```

Pydantic checks all fields and reports all errors at once: `loc` is the path to the field, `type` a machine error code, `msg` the text.

## Field and constraints

```python
from typing import Annotated

from pydantic import BaseModel, EmailStr, Field, ValidationError


class Product(BaseModel):
    name: Annotated[str, Field(min_length=1, max_length=50)]
    price: float = Field(gt=0, description="Price in EUR")
    qty: int = Field(default=0, ge=0)
    sku: str = Field(pattern=r"^[A-Z]{3}-\d{3}$")
    owner: EmailStr


p = Product(name="Pen", price=1.5, sku="PEN-001", owner="ann@example.com")
print(p.qty, p.owner)
try:
    Product(name="", price=0, sku="pen", owner="not-an-email")
except ValidationError as e:
    print([err["type"] for err in e.errors()])
```

```text
0 ann@example.com
['string_too_short', 'greater_than', 'string_pattern_mismatch', 'value_error']
```

| Constraint | For |
|---|---|
| `gt`, `ge`, `lt`, `le`, `multiple_of` | numbers |
| `min_length`, `max_length`, `pattern` | strings and collections |
| `default`, `default_factory` | defaults |
| `alias`, `description`, `examples` | names and documentation |

Special types: `EmailStr` (the `pydantic[email]` extra), `HttpUrl`, `SecretStr`, `PositiveInt`, `UUID4`, `Literal[...]`.

## Serialization

```python
from datetime import datetime

from pydantic import BaseModel, Field


class Event(BaseModel):
    title: str
    at: datetime
    secret: str = Field(exclude=True)
    note: str | None = None


e = Event(title="Release", at="2026-12-04T10:00:00", secret="s3")
print(e.model_dump())
print(e.model_dump(mode="json", exclude_none=True))
print(e.model_dump_json())
print(Event.model_validate_json('{"title": "x", "at": "2026-01-01T00:00:00", "secret": "y"}').at.year)
```

```text
{'title': 'Release', 'at': datetime.datetime(2026, 12, 4, 10, 0), 'note': None}
{'title': 'Release', 'at': '2026-12-04T10:00:00'}
{"title":"Release","at":"2026-12-04T10:00:00","note":null}
2026
```

`model_dump()` returns Python objects, `mode="json"` — JSON-compatible ones (dates become strings); `exclude`, `include`, `exclude_none`, `exclude_unset` control the content. `model_validate` and `model_validate_json` create a model from a dict and JSON.

## Strictness and model config

```python
from pydantic import BaseModel, ConfigDict, ValidationError


class Lax(BaseModel):
    n: int
    flag: bool


class Strict(BaseModel):
    model_config = ConfigDict(strict=True, extra="forbid", frozen=True)
    n: int


print(Lax(n="5", flag="yes"))
for data in [{"n": "5"}, {"n": 5, "extra": 1}]:
    try:
        Strict(**data)
    except ValidationError as e:
        print(e.errors()[0]["type"])
s = Strict(n=1)
try:
    s.n = 2
except ValidationError as e:
    print(e.errors()[0]["type"])
```

```text
n=5 flag=True
int_type
extra_forbidden
frozen_instance
```

`model_config = ConfigDict(...)`: `strict=True` — no type coercion, `extra="forbid"` — extra fields are forbidden (they are ignored by default), `frozen=True` — an immutable, hashable model.

## Common mistakes

- Pydantic 1 style (`.dict()`, `.parse_obj()`, `class Config`) — v2 uses `model_dump`, `model_validate`, `model_config`.
- Expecting an error on extra fields without `extra="forbid"`.
- Relying on coercion where precision matters (`"1.9"` into `int` is an error, while `1.0` is not).
- Catching `ValueError` instead of `ValidationError` and losing the details.

## Related materials

- [Advanced theory](advanced.en.md): validators, unions, settings

## Sources

- [Pydantic: Models](https://docs.pydantic.dev/latest/concepts/models/)
- [Pydantic: Fields](https://docs.pydantic.dev/latest/concepts/fields/)
- [Pydantic: Serialization](https://docs.pydantic.dev/latest/concepts/serialization/)
- [Pydantic: Strict Mode](https://docs.pydantic.dev/latest/concepts/strict_mode/)
- [Pydantic: Validation Errors](https://docs.pydantic.dev/latest/errors/validation_errors/)
