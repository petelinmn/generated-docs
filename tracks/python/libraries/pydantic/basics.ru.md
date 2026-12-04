---
title: "Pydantic: базовая теория"
lang: ru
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

# Pydantic: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [09 · Аннотации типов](../../modules/09-type-hints/basics.ru.md). Примеры запускались на Python 3.15.2, Pydantic 2.14.

## Модели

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

Модель — подкласс `BaseModel` с аннотированными полями. Поле без значения по умолчанию обязательно. Входные данные приводятся к типам: строка `"42"` стала `int`, строка даты — `date`.

## Ошибки валидации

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

Pydantic проверяет все поля и сообщает обо всех ошибках сразу: `loc` — путь к полю, `type` — машинный код ошибки, `msg` — текст.

## Field и ограничения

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

| Ограничение | Для |
|---|---|
| `gt`, `ge`, `lt`, `le`, `multiple_of` | чисел |
| `min_length`, `max_length`, `pattern` | строк и коллекций |
| `default`, `default_factory` | значения по умолчанию |
| `alias`, `description`, `examples` | имена и документация |

Специальные типы: `EmailStr` (extra `pydantic[email]`), `HttpUrl`, `SecretStr`, `PositiveInt`, `UUID4`, `Literal[...]`.

## Сериализация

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

`model_dump()` возвращает Python-объекты, `mode="json"` — JSON-совместимые (даты — строки); `exclude`, `include`, `exclude_none`, `exclude_unset` управляют составом. `model_validate` и `model_validate_json` — создание из dict и JSON.

## Строгость и настройки модели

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

`model_config = ConfigDict(...)`: `strict=True` — без приведения типов, `extra="forbid"` — запрет лишних полей (по умолчанию они игнорируются), `frozen=True` — неизменяемая и хешируемая модель.

## Частые ошибки

- Стиль Pydantic 1 (`.dict()`, `.parse_obj()`, `class Config`) — в v2 `model_dump`, `model_validate`, `model_config`.
- Ожидать ошибку на лишние поля без `extra="forbid"`.
- Полагаться на приведение типов там, где важна точность (`"1.9"` в `int` — ошибка, а `1.0` — нет).
- Ловить `ValueError` вместо `ValidationError` и терять подробности.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): валидаторы, объединения, настройки

## Источники

- [Pydantic: Models](https://docs.pydantic.dev/latest/concepts/models/)
- [Pydantic: Fields](https://docs.pydantic.dev/latest/concepts/fields/)
- [Pydantic: Serialization](https://docs.pydantic.dev/latest/concepts/serialization/)
- [Pydantic: Strict Mode](https://docs.pydantic.dev/latest/concepts/strict_mode/)
- [Pydantic: Validation Errors](https://docs.pydantic.dev/latest/errors/validation_errors/)
