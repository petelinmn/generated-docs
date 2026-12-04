---
title: "Exercises: OOP"
lang: en
track: python
kind: module
doc: exercises
slug: 05-oop
part: 1
tags: [oop,classes,inheritance,mro,dunder-methods,dataclasses,abc,enum,composition]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Exercises: OOP

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A bank account

**Task:** an `Account` class with an owner, a balance and the methods `deposit`, `withdraw`; withdrawing more than the balance raises `ValueError`; the balance is read-only through `@property`; a clear `__repr__`.

**Expected result:** `Account(owner='Ann', balance=70)`, then `ValueError: insufficient funds`.

<details><summary>Hint</summary>

Store `_balance`, a property without a setter.

</details>

<details><summary>Solution</summary>

```python
class Account:
    def __init__(self, owner: str) -> None:
        self.owner = owner
        self._balance = 0

    @property
    def balance(self) -> int:
        return self._balance

    def deposit(self, amount: int) -> None:
        if amount <= 0:
            raise ValueError("amount must be positive")
        self._balance += amount

    def withdraw(self, amount: int) -> None:
        if amount > self._balance:
            raise ValueError("insufficient funds")
        self._balance -= amount

    def __repr__(self) -> str:
        return f"Account(owner={self.owner!r}, balance={self._balance})"


acc = Account("Ann")
acc.deposit(100)
acc.withdraw(30)
print(acc)
try:
    acc.withdraw(500)
except ValueError as e:
    print("ValueError:", e)
```

```text
Account(owner='Ann', balance=70)
ValueError: insufficient funds
```

</details>

## 2. 🟡 A vector

**Task:** an immutable `Vector(x, y)` on a dataclass: `+`, multiplication by a number on both sides, `abs()` — the length, hashability, `sum()` of a list of vectors.

**Expected result:** `Vector(x=4, y=6)`, `Vector(x=2, y=4)`, `5.0`, `Vector(x=3, y=3)`, `1`.

<details><summary>Hint</summary>

`frozen=True`; `__rmul__ = __mul__`; for `sum` — `__radd__` with zero.

</details>

<details><summary>Solution</summary>

```python
import math
from dataclasses import dataclass


@dataclass(frozen=True)
class Vector:
    x: float
    y: float

    def __add__(self, other):
        if not isinstance(other, Vector):
            return NotImplemented
        return Vector(self.x + other.x, self.y + other.y)

    def __radd__(self, other):
        if other == 0:                  # sum() starts from 0
            return self
        return self.__add__(other)

    def __mul__(self, k):
        if not isinstance(k, (int, float)):
            return NotImplemented
        return Vector(self.x * k, self.y * k)

    __rmul__ = __mul__

    def __abs__(self) -> float:
        return math.hypot(self.x, self.y)


print(Vector(1, 2) + Vector(3, 4))
print(2 * Vector(1, 2))
print(abs(Vector(3, 4)))
print(sum([Vector(1, 1), Vector(2, 2)]))
print(len({Vector(1, 1), Vector(1, 1)}))
```

```text
Vector(x=4, y=6)
Vector(x=2, y=4)
5.0
Vector(x=3, y=3)
1
```

</details>

## 3. 🟡 Cooperative mixins

**Task:** mixins `TimestampMixin` (adds `created` to the dict) and `JsonMixin` (a `to_json` method) for a `User` class; each class's `to_dict` extends the result via `super()`.

**Expected result:** `{"name": "ann", "created": "2026-12-04"}` and the MRO `User → TimestampMixin → JsonMixin → Base → object`.

<details><summary>Hint</summary>

A common base class with `to_dict`; in each mixin — `super().to_dict()`.

</details>

<details><summary>Solution</summary>

```python
import json


class Base:
    def to_dict(self) -> dict:
        return {}


class TimestampMixin(Base):
    created = "2026-12-04"

    def to_dict(self) -> dict:
        return super().to_dict() | {"created": self.created}


class JsonMixin(Base):
    def to_json(self) -> str:
        return json.dumps(self.to_dict())


class User(TimestampMixin, JsonMixin):
    def __init__(self, name: str) -> None:
        self.name = name

    def to_dict(self) -> dict:
        return {"name": self.name} | super().to_dict()


print(User("ann").to_json())
print(" → ".join(c.__name__ for c in User.__mro__))
```

```text
{"name": "ann", "created": "2026-12-04"}
User → TimestampMixin → JsonMixin → Base → object
```

</details>

## 4. 🔴 A registry via __init_subclass__

**Task:** a base class `Shape` registers subclasses by the keyword argument `kind`; the factory `Shape.create("circle", r=1)` creates an object; a subclass without `area` cannot be instantiated (ABC).

**Expected result:** `circle 3.14`, `square 4`, then a `TypeError` for a subclass without `area`.

<details><summary>Hint</summary>

`__init_subclass__(cls, /, kind, **kw)` + `ABC` + `@abstractmethod`.

</details>

<details><summary>Solution</summary>

```python
import math
from abc import ABC, abstractmethod


class Shape(ABC):
    _registry: dict[str, type["Shape"]] = {}

    def __init_subclass__(cls, /, kind: str, **kwargs) -> None:
        super().__init_subclass__(**kwargs)
        Shape._registry[kind] = cls

    @classmethod
    def create(cls, kind: str, **params) -> "Shape":
        return cls._registry[kind](**params)

    @abstractmethod
    def area(self) -> float: ...


class Circle(Shape, kind="circle"):
    def __init__(self, r: float) -> None:
        self.r = r

    def area(self) -> float:
        return round(math.pi * self.r**2, 2)


class Square(Shape, kind="square"):
    def __init__(self, side: float) -> None:
        self.side = side

    def area(self) -> float:
        return self.side**2


class Broken(Shape, kind="broken"):
    pass


for kind, params in (("circle", {"r": 1}), ("square", {"side": 2})):
    print(kind, Shape.create(kind, **params).area())
try:
    Shape.create("broken")
except TypeError as e:
    print("TypeError:", e)
```

```text
circle 3.14
square 4
TypeError: Can't instantiate abstract class Broken without an implementation for abstract method 'area'
```

</details>
