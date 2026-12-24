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
updated: 2026-12-24
---

# Pydantic: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Type hints](../../modules/09-type-hints/basics.en.md), [06 · Exceptions](../../modules/06-exceptions-and-context-managers/basics.en.md) · **Time:** ~1.5 h

## What this library is about

Data comes from outside: JSON from a payment service, the body of an API request, configuration, CSV rows. From outside it is always "raw": a number may arrive as a string, a field may be missing, a date may be meaningless. If everything is checked by hand, the code grows `if`s, and some errors are found deep in the program, far from where the data got in. Pydantic solves the task differently: the data structure is described by a class with type hints, and the library itself validates and converts the input, collecting all errors in one clear report. [FastAPI](../../modules/19-web-fastapi/basics.en.md) is built on it.

By the end the reader can:

- describe models, nested structures and field constraints;
- read the `ValidationError` report and understand the `loc`, `type`, `msg` fields;
- add custom checks through `field_validator`;
- serialise models to dictionaries and JSON and configure strictness.

## How data validation works

An analogy: inbound inspection at a warehouse. Each batch is checked against the delivery note: the needed fields are filled in, quantities are positive, articles are in the right format. What fits in meaning is brought to the standard (the string `"17"` becomes the number 17), what does not fit is rejected with a list of all remarks at once, not one by one.

```mermaid
flowchart LR
    A["Raw data: JSON, dict"] --> B["Model: types and constraints"]
    B -->|all fields valid| C["Model object: typed attributes"]
    B -->|violations| D["ValidationError: list of all errors"]
    C --> E["model_dump / model_dump_json"]
```

New terms:

- **Validation** — checking data against rules.
- **Coercion** — automatic conversion of a value to the needed type, for example a string to a number. It is on in the normal (lax) mode and off in the strict mode.
- **Model** — a `BaseModel` subclass with annotated fields.
- **Serialisation** — turning an object into a dictionary or JSON; the reverse action is parsing.
- **Validator** — a function that adds a custom rule to a field or a model.

Installation: `pip install pydantic`. The examples were run on Python 3.15.2, Pydantic 2.14.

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

## A scenario: an order event from an external service

A service receives an event in JSON: an order number, a status, a time and order lines. Only correct events must be accepted, the sum computed without rounding errors and, on rejection, all problems shown at once. Money is stored in `Decimal`, not `float`, the status is limited to three values (`Literal`), and lines must not repeat an article.

```python
from datetime import datetime
from decimal import Decimal
from typing import Literal

from pydantic import BaseModel, Field, ValidationError, field_validator


class Line(BaseModel):
    sku: str = Field(pattern=r"^[a-z]+-\d+$")
    qty: int = Field(gt=0)
    price: Decimal = Field(gt=0, decimal_places=2)


class OrderEvent(BaseModel):
    order_id: int
    status: Literal["new", "paid", "shipped"]
    created_at: datetime
    lines: list[Line] = Field(min_length=1)

    @field_validator("lines")
    @classmethod
    def unique_skus(cls, lines: list[Line]) -> list[Line]:
        skus = [line.sku for line in lines]
        if len(skus) != len(set(skus)):
            raise ValueError("duplicate sku in lines")
        return lines

    @property
    def total(self) -> Decimal:
        return sum((line.qty * line.price for line in self.lines), Decimal("0"))


good = '{"order_id": "17", "status": "paid", "created_at": "2026-12-01T10:30:00", "lines": [{"sku": "pen-1", "qty": 3, "price": "1.50"}, {"sku": "ink-2", "qty": 1, "price": "3.00"}]}'
event = OrderEvent.model_validate_json(good)
print(event.order_id, event.status, event.created_at.date(), event.total)

bad = '{"order_id": 18, "status": "lost", "created_at": "yesterday", "lines": [{"sku": "PEN", "qty": 0, "price": "1.505"}]}'
try:
    OrderEvent.model_validate_json(bad)
except ValidationError as e:
    for err in e.errors():
        print(".".join(str(p) for p in err["loc"]), "->", err["type"])

dup = {"order_id": 19, "status": "new", "created_at": "2026-12-02T09:00:00",
       "lines": [{"sku": "pen-1", "qty": 1, "price": "1.5"}, {"sku": "pen-1", "qty": 2, "price": "1.5"}]}
try:
    OrderEvent.model_validate(dup)
except ValidationError as e:
    print(e.errors()[0]["type"], "|", e.errors()[0]["msg"])
print(event.model_dump(mode="json")["lines"][0])
```

```text
17 paid 2026-12-01 7.50
status -> literal_error
created_at -> datetime_from_date_parsing
lines.0.sku -> string_pattern_mismatch
lines.0.qty -> greater_than
lines.0.price -> decimal_max_places
value_error | Value error, duplicate sku in lines
{'sku': 'pen-1', 'qty': 3, 'price': '1.50'}
```

### Walkthrough

- The correct event: `"17"` became the number `17`, the time string became a `datetime`, prices `"1.50"` became `Decimal`. The sum `3 × 1.50 + 1 × 3.00 = 7.50` is computed exactly.
- The bad event gave **five** remarks at once, and each output line indicates the path to a field: `status` is not among the allowed ones (`literal_error`), `created_at` did not parse as a date, and nested errors got the path `lines.0.sku`, `lines.0.qty`, `lines.0.price`: the digit is the list element index.
- The price `1.505` is rejected because of `decimal_places=2` (`decimal_max_places`): money with fractions of a cent at input is a reason for checking, not for silent rounding.
- The duplicate article is caught by a custom `field_validator`: a `ValueError` inside turns into an entry of type `value_error`, and the message text is kept.
- `model_dump(mode="json")` returns JSON-compatible data: `Decimal` becomes the string `'1.50'` with two digits preserved.
- The computed property `total` is an ordinary `@property` of the model: logic that depends only on the fields lives next to the data.

## Where the trust boundary lies

A model is needed at the system boundary — where data enters: a request handler, reading a file, an external API response, environment variables. Inside the program, after validation, model objects can be passed on without rechecking: the type and constraints are already guaranteed. This reduces the number of defensive checks in business logic and moves errors to the place where data entered, where they are easier to explain to the user.

The default mode is lax: it converts whatever allows conversion. For external APIs this is convenient (some systems do not tell numbers from strings in JSON), but for internal data strictness is sometimes needed: `strict=True` in `model_config` or in the `model_validate` call. A check showed: with `strict=True` an input with the string `"17"` instead of a number gives `int_type`, and a string instead of a `datetime` gives `datetime_type`. Extra fields are **ignored** by default; to get an error, set `extra="forbid"`.

Assignment to the fields of an already created model is **not validated** by default: `event.status = "lost"` passes silently. Validation on assignment can be enabled through `validate_assignment=True`; for immutable data `frozen=True` is more convenient.

## How to show errors to a user

The `ValidationError` report is meant for a programmer: it contains type codes (`greater_than`) and English messages. For an API user the response is assembled from `e.errors()`: the `loc` path says which field to highlight in a form, `type` serves as a stable code for the client (a translation can be chosen by it), and `msg` suits the log. In FastAPI this is done automatically: the `422` response contains the same list of errors. Do not show the user the whole raw exception text if the model has secret fields: the value that caused the error lands in the `input` of each entry, so passwords and tokens must be stripped from such a report.

## When to use what

| Task | Tool | Why |
|---|---|---|
| validating JSON/a request at the system boundary | Pydantic `BaseModel` | types, constraints, an error report |
| a simple data container without checks | `dataclass` ([module 05](../../modules/05-oop/basics.en.md)) | lighter, faster, no dependency |
| an immutable record of a few fields | `NamedTuple` | minimum code |
| settings from environment variables | `pydantic-settings` | a model + sources |
| validation in the API layer | FastAPI + models ([module 19](../../modules/19-web-fastapi/basics.en.md)) | validation and documentation automatically |
| a schema for exchange between languages | JSON Schema / Protobuf ([track](../../../grpc-and-protobuf/overview.en.md)) | the format does not depend on Python |

Comparison: in C# the analogue is validation attributes (`[Required]`, `[Range]`) on classes and the FluentValidation library; the idea is similar, but Pydantic takes the rules from type hints and performs conversion at once.

## Try it yourself

1. Validate the same event with `strict=True`. Which error types appear?
2. Add an extra field `coupon` to the JSON. What happens by default and with `extra="forbid"`?
3. Assign `status = "lost"` to a ready model. Will validation fire? And with `validate_assignment=True`?
4. If a field `tags: list[str] = []` is set, will two instances share one list?

<details>
<summary>Answers</summary>

1. `['int_type', 'datetime_type', 'is_instance_of']`: the string `"17"` is not accepted as `int`, the time string as `datetime`, and the order-line dictionary as an instance of `Line` (in strict mode a dictionary does not turn into a model when validating from a Python object).
2. By default the field is ignored (the model has no `coupon` attribute); with `extra="forbid"` the error `extra_forbidden` arrives.
3. By default no: the value `"lost"` is assigned silently. With `validate_assignment=True` a `literal_error` arrives.
4. No: Pydantic copies a mutable default for each instance, so `b.tags` stays `[]`. (In an ordinary class or function such a list would be shared — [a mistake from module 03](../../modules/03-control-flow-and-functions/basics.en.md).)

</details>

## Common mistakes

- Pydantic 1 style (`.dict()`, `.parse_obj()`, `class Config`) — v2 uses `model_dump`, `model_validate`, `model_config`.
- Expecting an error on extra fields without `extra="forbid"`.
- Relying on coercion where precision matters (`"1.9"` into `int` is an error, while `1.0` is not).
- Catching `ValueError` instead of `ValidationError` and losing the details.

## Summary

- A model is a class with annotations; Pydantic validates input, converts types and collects all errors into one `ValidationError`.
- Constraints are set through `Field(...)`, `Literal`, `Annotated`; custom rules through `field_validator`.
- Models are needed at the system boundary: after validation, data inside the program can be trusted.
- The default mode is lax; `strict`, `extra="forbid"`, `frozen`, `validate_assignment` tune strictness.
- Serialisation is `model_dump` (Python objects, `mode="json"` for JSON-compatible ones) and `model_dump_json`.

**Next:** the [advanced level](advanced.en.md) — custom model validators, type unions and application settings; the APIs of [FastAPI](../../modules/19-web-fastapi/basics.en.md) are built on models.

## Related materials

- [Advanced theory](advanced.en.md): validators, unions, settings

## Sources

- [Pydantic: Models](https://docs.pydantic.dev/latest/concepts/models/)
- [Pydantic: Fields](https://docs.pydantic.dev/latest/concepts/fields/)
- [Pydantic: Serialization](https://docs.pydantic.dev/latest/concepts/serialization/)
- [Pydantic: Strict Mode](https://docs.pydantic.dev/latest/concepts/strict_mode/)
- [Pydantic: Validation Errors](https://docs.pydantic.dev/latest/errors/validation_errors/)
