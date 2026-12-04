---
title: "Pydantic: продвинутая теория"
lang: ru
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

# Pydantic: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2, Pydantic 2.14, pydantic-settings 2.16.

## Валидаторы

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

`field_validator` (с `@classmethod`) получает значение поля и возвращает исправленное или поднимает `ValueError`. `model_validator(mode="after")` получает готовую модель — для правил между полями. Валидаторы можно прикреплять к типу через `Annotated`:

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

`BeforeValidator` работает до стандартной проверки типа (сырой ввод), `AfterValidator` — после (уже `list[str]`). `WrapValidator` оборачивает стандартную проверку.

## Вычисляемые поля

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

## Дискриминированные объединения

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

Поле-метка `kind: Literal[...]` позволяет сразу выбрать модель, а не перебирать варианты объединения.

## TypeAdapter и JSON Schema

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

JSON Schema генерируется из моделей — на ней основана документация OpenAPI в FastAPI и описание инструментов для LLM.

## Модели из объектов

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

## Настройки: pydantic-settings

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

- Источники по приоритету: аргументы конструктора → переменные окружения → `.env` → значения по умолчанию.
- `env_prefix`, `env_nested_delimiter` (`APP_DB__HOST`), сложные типы — JSON в переменной.
- `SecretStr` печатается как `**********`; значение — `get_secret_value()`.

## Best practices

- Отдельные модели для входа, выхода и хранения.
- `extra="forbid"` для входных данных API, чтобы ловить опечатки.
- Правила — в типах (`Annotated[...]`) для переиспользования.
- Настройки — один объект `Settings`, создаётся один раз и передаётся зависимостью.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [19 · Веб на FastAPI](../../modules/19-web-fastapi/advanced.ru.md)

## Источники

- [Pydantic: Validators](https://docs.pydantic.dev/latest/concepts/validators/)
- [Pydantic: Computed fields](https://docs.pydantic.dev/latest/concepts/fields/#the-computed_field-decorator)
- [Pydantic: Unions (discriminated)](https://docs.pydantic.dev/latest/concepts/unions/#discriminated-unions)
- [Pydantic: Type Adapter](https://docs.pydantic.dev/latest/concepts/type_adapter/)
- [Pydantic: JSON Schema](https://docs.pydantic.dev/latest/concepts/json_schema/)
- [Pydantic Settings](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
