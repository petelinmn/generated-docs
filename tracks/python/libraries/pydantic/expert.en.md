---
title: "Pydantic: expert"
lang: en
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

# Pydantic: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, Pydantic 2.14.

## Reference

| Model method | Purpose |
|---|---|
| `model_validate(obj)`, `model_validate_json(s)`, `model_validate_strings(d)` | create with validation |
| `model_construct(**v)` | create **without** validation |
| `model_dump(...)`, `model_dump_json(...)` | serialize |
| `model_copy(update=, deep=)` | a copy |
| `model_json_schema()` | JSON Schema |
| `model_fields`, `model_fields_set` | fields and the fields actually passed |

| `ConfigDict` | Default |
|---|---|
| `extra` | `"ignore"` (`"forbid"`, `"allow"`) |
| `strict` | `False` |
| `frozen` | `False` |
| `validate_assignment` | `False` |
| `from_attributes` | `False` |
| `alias_generator`, `validate_by_name`, `serialize_by_alias` | — |
| `str_strip_whitespace`, `str_to_lower` | `False` |

## Internals

- When a class is created, Pydantic builds a **core schema** from the annotations and compiles it into a validator in Rust (pydantic-core). Validation runs in Rust, without interpreting annotations on every call — that is why v2 is several times faster than v1.
- `model_validate_json` parses JSON right in Rust, bypassing `json.loads` — faster than `model_validate(json.loads(s))`.
- Serializers are compiled too; `@field_serializer` and `@model_serializer` change the output.

## Aliases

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

## Gotchas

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

Mutable defaults are safe: Pydantic copies them for each instance.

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

- `model_construct` does not check data — only for data known to be valid (for example, from your own DB).
- `model_copy` is shallow by default, and `update=` is not validated.
- `Optional[X]` without a default is a **required** field that allows `None`.

## Trade-offs and alternatives

- **dataclasses / attrs**: no validation, lighter and faster for internal data; `pydantic.dataclasses.dataclass` adds validation to a dataclass.
- **msgspec**: very fast serialization and validation, fewer features.
- **marshmallow**: schemas separate from classes, an older approach.
- **TypedDict + TypeAdapter**: validating dicts without model classes.

## Interview questions

<details><summary>1. What does Pydantic do?</summary>

It validates and converts data by type annotations: from a dict/JSON into model objects with type and constraint checks, and serializes back. The core is written in Rust (pydantic-core).

→ [basics](basics.en.md#models)

</details>

<details><summary>2. What are lax and strict modes?</summary>

By default (lax) Pydantic converts compatible values: `"42"` → `42`, `"yes"` → `True`. In strict mode types must match exactly.

→ [basics](basics.en.md#strictness-and-model-config)

</details>

<details><summary>3. How do you get error details?</summary>

`ValidationError.errors()` is a list of dicts with `loc` (the path to the field), `type`, `msg`, `input`; errors are collected for all fields at once.

→ [basics](basics.en.md#validation-errors)

</details>

<details><summary>4. How does `field_validator` differ from `model_validator`?</summary>

`field_validator` checks one field; `model_validator(mode="after")` sees the whole model — for cross-field checks. The `before`/`after`/`wrap` modes set when it runs relative to the standard validation.

→ [advanced](advanced.en.md#validators)

</details>

<details><summary>5. What is a discriminated union?</summary>

A union of models with a tag field (`Literal`) that Pydantic uses to pick the right model immediately — faster and with clear errors.

→ [advanced](advanced.en.md#discriminated-unions)

</details>

<details><summary>6. Why `TypeAdapter`?</summary>

Validation and serialization of an arbitrary type (`list[int]`, `dict[str, Model]`) that is not a model.

→ [advanced](advanced.en.md#typeadapter-and-json-schema)

</details>

<details><summary>7. How do you read settings from the environment?</summary>

`pydantic_settings.BaseSettings`: fields are filled from environment variables (with a prefix), `.env`, secrets; types are checked, `SecretStr` hides values.

→ [advanced](advanced.en.md#settings-pydantic-settings)

</details>

<details><summary>8. How do you create a model from an ORM object?</summary>

`ConfigDict(from_attributes=True)` and `Model.model_validate(obj)` — values are read from attributes.

→ [advanced](advanced.en.md#models-from-objects)

</details>

<details><summary>9. Is `items: list = []` dangerous in a Pydantic model?</summary>

No: Pydantic copies the default for each instance (unlike function arguments and dataclasses without `default_factory`).

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Is assignment to a field checked after creation?</summary>

Not by default; `validate_assignment=True` is needed, or `frozen=True` for immutability.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. How does Pydantic differ from dataclasses?</summary>

dataclasses do not validate or convert data; Pydantic checks types at run time and handles JSON and JSON Schema. For internal structures without external data a dataclass is lighter.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>12. How do you work with a camelCase JSON API?</summary>

`alias_generator=to_camel` and `validate_by_name=True`; on output — `model_dump(by_alias=True)`.

→ [expert](expert.en.md#aliases)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [05 · OOP: dataclasses](../../modules/05-oop/advanced.en.md)

## Sources

- [Pydantic: Configuration](https://docs.pydantic.dev/latest/api/config/)
- [Pydantic: Alias](https://docs.pydantic.dev/latest/concepts/alias/)
- [Pydantic: Architecture](https://docs.pydantic.dev/latest/internals/architecture/)
- [Pydantic: Migration Guide (v1 → v2)](https://docs.pydantic.dev/latest/migration/)
- [Pydantic: Performance](https://docs.pydantic.dev/latest/concepts/performance/)
