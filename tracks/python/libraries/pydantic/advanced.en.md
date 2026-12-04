---
title: "Pydantic: advanced"
lang: en
track: python
kind: library
doc: advanced
slug: pydantic
part: 2
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-04
---

# Pydantic: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2, Pydantic 2.14, pydantic-settings 2.16.

## Validators

```python
from pydantic import BaseModel, ValidationError, field_validator, model_validator


class Signup(BaseModel):
    username: str
    password: str
    password_repeat: str

    @field_validator("username")
    @classmethod
    def normalize(cls, v: str) -> str:
        v = v.strip().lower()
        if not v.isalnum():
            raise ValueError("only letters and digits")
        return v

    @model_validator(mode="after")
    def passwords_match(self) -> "Signup":
        if self.password != self.password_repeat:
            raise ValueError("passwords do not match")
        return self


print(Signup(username="  Ann42 ", password="x", password_repeat="x").username)
for data in [{"username": "a b", "password": "x", "password_repeat": "x"},
             {"username": "ann", "password": "x", "password_repeat": "y"}]:
    try:
        Signup(**data)
    except ValidationError as e:
        print(e.errors()[0]["loc"], e.errors()[0]["msg"])
```

```text
ann42
('username',) Value error, only letters and digits
() Value error, passwords do not match
```

A `field_validator` (with `@classmethod`) receives the field value and returns a fixed value or raises `ValueError`. A `model_validator(mode="after")` receives the finished model — for rules between fields. Validators can be attached to a type through `Annotated`:

```python
from typing import Annotated

from pydantic import AfterValidator, BaseModel, BeforeValidator


def split_csv(v):
    return v.split(",") if isinstance(v, str) else v


Tags = Annotated[list[str], BeforeValidator(split_csv), AfterValidator(lambda v: sorted(set(v)))]


class Post(BaseModel):
    tags: Tags


print(Post(tags="python,web,python").tags, Post(tags=["b", "a"]).tags)
```

```text
['python', 'web'] ['a', 'b']
```

`BeforeValidator` runs before the standard type check (raw input), `AfterValidator` after it (already `list[str]`). `WrapValidator` wraps the standard check.

## Computed fields

```python
from pydantic import BaseModel, computed_field


class Rect(BaseModel):
    w: float
    h: float

    @computed_field
    @property
    def area(self) -> float:
        return self.w * self.h


print(Rect(w=2, h=3).model_dump())
```

```text
{'w': 2.0, 'h': 3.0, 'area': 6.0}
```

## Discriminated unions

```python
from typing import Annotated, Literal

from pydantic import BaseModel, Field, TypeAdapter


class Card(BaseModel):
    kind: Literal["card"]
    number: str


class Paypal(BaseModel):
    kind: Literal["paypal"]
    email: str


Payment = Annotated[Card | Paypal, Field(discriminator="kind")]


class Order(BaseModel):
    id: int
    payment: Payment


o = Order.model_validate({"id": 1, "payment": {"kind": "paypal", "email": "a@b.c"}})
print(type(o.payment).__name__, o.payment.email)
print(TypeAdapter(list[Payment]).validate_python([{"kind": "card", "number": "4111"}]))
```

```text
Paypal a@b.c
[Card(kind='card', number='4111')]
```

A tag field `kind: Literal[...]` lets the model be picked immediately instead of trying the union members one by one.

## TypeAdapter and JSON Schema

```python
from pydantic import TypeAdapter

ints = TypeAdapter(list[int])
print(ints.validate_python(["1", 2, "3"]))
print(ints.validate_json("[4, 5]"), ints.dump_json([1, 2]))
print(TypeAdapter(dict[str, float]).json_schema())
```

```text
[1, 2, 3]
[4, 5] b'[1,2]'
{'additionalProperties': {'type': 'number'}, 'type': 'object'}
```

```python
import json

from pydantic import BaseModel, Field


class Item(BaseModel):
    name: str = Field(description="Display name")
    price: float = Field(gt=0)


print(json.dumps(Item.model_json_schema(), indent=1))
```

```text
{
 "properties": {
  "name": {
   "description": "Display name",
   "title": "Name",
   "type": "string"
  },
  "price": {
   "exclusiveMinimum": 0,
   "title": "Price",
   "type": "number"
  }
 },
 "required": [
  "name",
  "price"
 ],
 "title": "Item",
 "type": "object"
}
```

JSON Schema is generated from models — FastAPI's OpenAPI documentation and LLM tool descriptions are based on it.

## Models from objects

```python
from dataclasses import dataclass

from pydantic import BaseModel, ConfigDict


@dataclass
class UserRow:                       # e.g. an ORM object
    id: int
    email: str
    password_hash: str


class UserOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)
    id: int
    email: str


print(UserOut.model_validate(UserRow(1, "ann@x.io", "h4sh")))
```

```text
id=1 email='ann@x.io'
```

## Settings: pydantic-settings

```python
import os

from pydantic import Field, SecretStr
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", env_file=".env", env_nested_delimiter="__")

    debug: bool = False
    port: int = 8000
    database_url: str
    api_key: SecretStr
    allowed_hosts: list[str] = Field(default_factory=lambda: ["localhost"])


with open(".env", "w") as f:
    f.write("APP_DATABASE_URL=sqlite:///dev.db\nAPP_API_KEY=from-dotenv\n")
os.environ["APP_PORT"] = "9000"                       # environment variables win over .env
os.environ["APP_ALLOWED_HOSTS"] = '["a.example", "b.example"]'

s = Settings()
print(s.port, s.debug, s.database_url, s.allowed_hosts)
print(s.api_key, s.api_key.get_secret_value())
```

```text
9000 False sqlite:///dev.db ['a.example', 'b.example']
********** from-dotenv
```

- Sources by priority: constructor arguments → environment variables → `.env` → defaults.
- `env_prefix`, `env_nested_delimiter` (`APP_DB__HOST`), complex types as JSON in a variable.
- `SecretStr` prints as `**********`; the value is `get_secret_value()`.

## Best practices

- Separate models for input, output and storage.
- `extra="forbid"` for API input to catch typos.
- Rules live in types (`Annotated[...]`) for reuse.
- Settings are one `Settings` object, created once and passed as a dependency.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [19 · Web with FastAPI](../../modules/19-web-fastapi/advanced.en.md)

## Sources

- [Pydantic: Validators](https://docs.pydantic.dev/latest/concepts/validators/)
- [Pydantic: Computed fields](https://docs.pydantic.dev/latest/concepts/fields/#the-computed_field-decorator)
- [Pydantic: Unions (discriminated)](https://docs.pydantic.dev/latest/concepts/unions/#discriminated-unions)
- [Pydantic: Type Adapter](https://docs.pydantic.dev/latest/concepts/type_adapter/)
- [Pydantic: JSON Schema](https://docs.pydantic.dev/latest/concepts/json_schema/)
- [Pydantic Settings](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
