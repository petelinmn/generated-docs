---
title: "Pydantic: экспертная теория"
lang: ru
track: python
kind: library
doc: expert
slug: pydantic
part: 2
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-04
---

# Pydantic: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, Pydantic 2.14.

## Справочник

| Метод модели | Назначение |
|---|---|
| `model_validate(obj)`, `model_validate_json(s)`, `model_validate_strings(d)` | создать с проверкой |
| `model_construct(**v)` | создать **без** проверки |
| `model_dump(...)`, `model_dump_json(...)` | сериализовать |
| `model_copy(update=, deep=)` | копия |
| `model_json_schema()` | JSON Schema |
| `model_fields`, `model_fields_set` | поля и реально переданные поля |

| `ConfigDict` | По умолчанию |
|---|---|
| `extra` | `"ignore"` (`"forbid"`, `"allow"`) |
| `strict` | `False` |
| `frozen` | `False` |
| `validate_assignment` | `False` |
| `from_attributes` | `False` |
| `alias_generator`, `validate_by_name`, `serialize_by_alias` | — |
| `str_strip_whitespace`, `str_to_lower` | `False` |

## Внутреннее устройство

- При создании класса Pydantic строит **схему ядра** (core schema) по аннотациям и компилирует её в валидатор на Rust (pydantic-core). Проверка выполняется в Rust, без интерпретации аннотаций на каждый вызов — поэтому v2 в разы быстрее v1.
- `model_validate_json` разбирает JSON прямо в Rust, минуя `json.loads` — быстрее, чем `model_validate(json.loads(s))`.
- Сериализаторы тоже компилируются; `@field_serializer` и `@model_serializer` меняют вывод.

## Алиасы

```python
from pydantic import AliasChoices, BaseModel, ConfigDict, Field
from pydantic.alias_generators import to_camel


class ApiUser(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, validate_by_name=True)
    user_id: int
    full_name: str = Field(validation_alias=AliasChoices("fullName", "name"))


u = ApiUser.model_validate({"userId": 1, "name": "Ann"})
print(u.user_id, u.full_name, u.model_dump(by_alias=True))
```

```text
1 Ann {'userId': 1, 'fullName': 'Ann'}
```

## Подвохи

```python
from pydantic import BaseModel


class Cart(BaseModel):
    items: list[str] = []          # safe in Pydantic: the default is copied per instance


a, b = Cart(), Cart()
a.items.append("pen")
print(a.items, b.items)
```

```text
['pen'] []
```

Изменяемые значения по умолчанию безопасны: Pydantic копирует их для каждого экземпляра.

```python
from pydantic import BaseModel, ConfigDict, ValidationError


class Loose(BaseModel):
    age: int


class Checked(BaseModel):
    model_config = ConfigDict(validate_assignment=True)
    age: int


x = Loose(age=1)
x.age = "not a number"             # no validation on assignment by default
print(repr(x.age))
try:
    Checked(age=1).age = "nope"
except ValidationError as e:
    print(e.errors()[0]["type"])
```

```text
'not a number'
int_parsing
```

```python
from pydantic import BaseModel


class Point(BaseModel):
    x: int
    y: int


p = Point.model_construct(x="1", y=2)        # skips validation: trusted data only
print(repr(p.x), Point.model_validate({"x": "1", "y": 2}).x.__class__.__name__)
```

```text
'1' int
```

```python
from pydantic import BaseModel


class Config(BaseModel):
    name: str
    tags: list[str]


a = Config(name="a", tags=["x"])
b = a.model_copy(update={"name": "b"})
b.tags.append("y")                 # shallow copy: the list is shared
print(a.tags, b.name)
c = a.model_copy(deep=True)
c.tags.append("z")
print(a.tags)
```

```text
['x', 'y'] b
['x', 'y']
```

- `model_construct` не проверяет данные — только для заведомо корректных (например, из своей БД).
- `model_copy` по умолчанию поверхностная, и `update=` не валидируется.
- `Optional[X]` без значения по умолчанию — **обязательное** поле, допускающее `None`.

## Компромиссы и альтернативы

- **dataclasses / attrs**: без валидации, легче и быстрее для внутренних данных; `pydantic.dataclasses.dataclass` добавляет валидацию к dataclass.
- **msgspec**: очень быстрая сериализация и проверка, меньше возможностей.
- **marshmallow**: схемы отдельно от классов, старый подход.
- **TypedDict + TypeAdapter**: проверка словарей без классов моделей.

## Вопросы с собеседований

<details><summary>1. Что делает Pydantic?</summary>

Валидирует и преобразует данные по аннотациям типов: из dict/JSON в объекты модели с проверкой типов и ограничений, обратно — сериализует. Ядро написано на Rust (pydantic-core).

→ [basics](basics.ru.md#модели)

</details>

<details><summary>2. Что такое lax и strict режимы?</summary>

По умолчанию (lax) Pydantic приводит совместимые значения: `"42"` → `42`, `"yes"` → `True`. В strict-режиме типы должны совпадать точно.

→ [basics](basics.ru.md#строгость-и-настройки-модели)

</details>

<details><summary>3. Как получить подробности ошибок?</summary>

`ValidationError.errors()` — список словарей с `loc` (путь к полю), `type`, `msg`, `input`; ошибки собираются по всем полям сразу.

→ [basics](basics.ru.md#ошибки-валидации)

</details>

<details><summary>4. Чем `field_validator` отличается от `model_validator`?</summary>

`field_validator` проверяет одно поле; `model_validator(mode="after")` видит всю модель — для проверок между полями. Режимы `before`/`after`/`wrap` задают момент вызова относительно стандартной валидации.

→ [advanced](advanced.ru.md#валидаторы)

</details>

<details><summary>5. Что такое дискриминированное объединение?</summary>

Объединение моделей с полем-меткой (`Literal`), по которому Pydantic сразу выбирает нужную модель — быстрее и с понятными ошибками.

→ [advanced](advanced.ru.md#дискриминированные-объединения)

</details>

<details><summary>6. Зачем `TypeAdapter`?</summary>

Валидация и сериализация произвольного типа (`list[int]`, `dict[str, Model]`), не являющегося моделью.

→ [advanced](advanced.ru.md#typeadapter-и-json-schema)

</details>

<details><summary>7. Как читать настройки из окружения?</summary>

`pydantic_settings.BaseSettings`: поля заполняются из переменных окружения (с префиксом), `.env`, секретов; типы проверяются, `SecretStr` скрывает значения.

→ [advanced](advanced.ru.md#настройки-pydantic-settings)

</details>

<details><summary>8. Как создать модель из объекта ORM?</summary>

`ConfigDict(from_attributes=True)` и `Model.model_validate(obj)` — значения читаются из атрибутов.

→ [advanced](advanced.ru.md#модели-из-объектов)

</details>

<details><summary>9. Опасно ли `items: list = []` в модели Pydantic?</summary>

Нет: Pydantic копирует значение по умолчанию для каждого экземпляра (в отличие от аргументов функций и dataclass без `default_factory`).

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Проверяется ли присваивание полю после создания?</summary>

По умолчанию нет; нужен `validate_assignment=True` или `frozen=True` для неизменяемости.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>11. Чем Pydantic отличается от dataclasses?</summary>

dataclasses не валидируют и не преобразуют данные; Pydantic проверяет типы во время выполнения, умеет JSON и JSON Schema. Для внутренних структур без внешних данных dataclass легче.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>12. Как работать с JSON-API в camelCase?</summary>

`alias_generator=to_camel` и `validate_by_name=True`; при выводе — `model_dump(by_alias=True)`.

→ [expert](expert.ru.md#алиасы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · ООП: dataclasses](../../modules/05-oop/advanced.ru.md)

## Источники

- [Pydantic: Configuration](https://docs.pydantic.dev/latest/api/config/)
- [Pydantic: Alias](https://docs.pydantic.dev/latest/concepts/alias/)
- [Pydantic: Architecture](https://docs.pydantic.dev/latest/internals/architecture/)
- [Pydantic: Migration Guide (v1 → v2)](https://docs.pydantic.dev/latest/migration/)
- [Pydantic: Performance](https://docs.pydantic.dev/latest/concepts/performance/)
