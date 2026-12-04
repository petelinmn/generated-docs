---
title: "Exercises: Pydantic"
lang: en
track: python
kind: library
doc: exercises
slug: pydantic
part: 2
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-04
---

# Exercises: Pydantic

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 An order model

**Task:** an `Order` model with `id: int`, `items: list[str]` (non-empty), `total: float` (> 0) and `status: Literal["new", "paid"] = "new"`; extra fields forbidden. Print the model for valid data and the error types for invalid data.

**Expected result:** `id=1 items=['pen'] total=1.5 status='new'` and `['too_short', 'greater_than', 'literal_error', 'extra_forbidden']`.

<details><summary>Hint</summary>

`Field(min_length=1)`, `Field(gt=0)`, `ConfigDict(extra="forbid")`.

</details>

<details><summary>Solution</summary>

```python
from typing import Literal

from pydantic import BaseModel, ConfigDict, Field, ValidationError


class Order(BaseModel):
    model_config = ConfigDict(extra="forbid")
    id: int
    items: list[str] = Field(min_length=1)
    total: float = Field(gt=0)
    status: Literal["new", "paid"] = "new"


print(Order(id=1, items=["pen"], total=1.5))
try:
    Order(id=2, items=[], total=0, status="lost", coupon="X")
except ValidationError as e:
    print([err["type"] for err in e.errors()])
```

```text
id=1 items=['pen'] total=1.5 status='new'
['too_short', 'greater_than', 'literal_error', 'extra_forbidden']
```

</details>

## 2. 🟡 A date range

**Task:** a `Booking(start: date, end: date, guests: int)` model: `end` after `start`, `guests` from 1 to 8; add a computed field `nights`. The input is a JSON string.

**Expected result:** `{'start': '2026-12-20', 'end': '2026-12-23', 'guests': 2, 'nights': 3}` and `end must be after start`.

<details><summary>Hint</summary>

`model_validator(mode="after")`, `computed_field`, `model_validate_json`, `model_dump(mode="json")`.

</details>

<details><summary>Solution</summary>

```python
from datetime import date

from pydantic import BaseModel, Field, ValidationError, computed_field, model_validator


class Booking(BaseModel):
    start: date
    end: date
    guests: int = Field(ge=1, le=8)

    @model_validator(mode="after")
    def check_dates(self) -> "Booking":
        if self.end <= self.start:
            raise ValueError("end must be after start")
        return self

    @computed_field
    @property
    def nights(self) -> int:
        return (self.end - self.start).days


b = Booking.model_validate_json('{"start": "2026-12-20", "end": "2026-12-23", "guests": 2}')
print(b.model_dump(mode="json"))
try:
    Booking.model_validate_json('{"start": "2026-12-20", "end": "2026-12-20", "guests": 2}')
except ValidationError as e:
    print(e.errors()[0]["msg"].removeprefix("Value error, "))
```

```text
{'start': '2026-12-20', 'end': '2026-12-23', 'guests': 2, 'nights': 3}
end must be after start
```

</details>

## 3. 🔴 Tagged events

**Task:** parse a stream of JSON events (`click` with `x`, `y`; `purchase` with `amount`; `logout` without fields) into a list of models via a discriminated union and `TypeAdapter`; compute the purchase total.

**Expected result:** `['Click', 'Purchase', 'Purchase', 'Logout']` and `total: 30.5`.

<details><summary>Hint</summary>

`Annotated[Click | Purchase | Logout, Field(discriminator="type")]`, `TypeAdapter(list[Event]).validate_json(...)`.

</details>

<details><summary>Solution</summary>

```python
from typing import Annotated, Literal

from pydantic import BaseModel, Field, TypeAdapter


class Click(BaseModel):
    type: Literal["click"]
    x: int
    y: int


class Purchase(BaseModel):
    type: Literal["purchase"]
    amount: float


class Logout(BaseModel):
    type: Literal["logout"]


Event = Annotated[Click | Purchase | Logout, Field(discriminator="type")]
events = TypeAdapter(list[Event]).validate_json("""[
  {"type": "click", "x": 1, "y": 2},
  {"type": "purchase", "amount": 10.5},
  {"type": "purchase", "amount": 20},
  {"type": "logout"}
]""")
print([type(e).__name__ for e in events])
print("total:", sum(e.amount for e in events if isinstance(e, Purchase)))
```

```text
['Click', 'Purchase', 'Purchase', 'Logout']
total: 30.5
```

</details>
