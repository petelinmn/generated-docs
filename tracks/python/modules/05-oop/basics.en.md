---
title: "OOP: basics"
lang: en
track: python
kind: module
doc: basics
slug: 05-oop
part: 1
tags: [oop,classes,inheritance,mro,dunder-methods,dataclasses,abc,enum,composition]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# OOP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [03 · Control flow and functions](../03-control-flow-and-functions/basics.en.md). All examples were run on Python 3.15.2.

## Classes and objects

```python
class Account:
    """A bank account with an owner and a balance."""

    def __init__(self, owner: str, balance: float = 0.0) -> None:
        self.owner = owner      # instance attributes
        self.balance = balance

    def deposit(self, amount: float) -> None:
        if amount <= 0:
            raise ValueError("amount must be positive")
        self.balance += amount


acc = Account("Ann")
acc.deposit(100)
acc.deposit(50)
print(acc.owner, acc.balance)
print(type(acc).__name__, isinstance(acc, Account))
print(Account.deposit is acc.deposit, acc.deposit.__self__ is acc)
```

```text
Ann 150.0
Account True
False True
```

- `class Account:` creates a class object; calling `Account("Ann")` creates an instance and calls `__init__`.
- `self` is the instance itself; Python passes it automatically: `acc.deposit(100)` is `Account.deposit(acc, 100)`.
- `Account.deposit` is a plain function, while `acc.deposit` is a **bound method**: a function plus an object (`__self__`). So they are different objects, and `is` gives `False`.

## Class and instance attributes

```python
class Counter:
    created = 0                 # class attribute: one for all instances

    def __init__(self, name: str) -> None:
        self.name = name
        Counter.created += 1


a, b = Counter("a"), Counter("b")
print(Counter.created, a.created, b.created)
a.created = 100                 # creates an instance attribute that hides the class one
print(Counter.created, a.created, b.created)
print(a.__dict__, "created" in vars(Counter))
```

```text
2 2 2
2 100 2
{'name': 'a', 'created': 100} True
```

Reading `a.created` looks in the instance first, then in the class. The assignment `a.created = 100` always writes to the instance and hides the class attribute only for `a`.

## __repr__ and __str__

```python
class Point:
    def __init__(self, x: float, y: float) -> None:
        self.x, self.y = x, y

    def __repr__(self) -> str:          # for developers: unambiguous
        return f"Point(x={self.x}, y={self.y})"

    def __str__(self) -> str:           # for users: readable
        return f"({self.x}, {self.y})"


p = Point(1, 2)
print(p)
print(repr(p))
print([p])                              # containers use repr
print(f"{p!r} {p}")
```

```text
(1, 2)
Point(x=1, y=2)
[Point(x=1, y=2)]
Point(x=1, y=2) (1, 2)
```

Define at least `__repr__`: it is used in lists, logs and the debugger. A good `__repr__` looks like an expression that creates the same object.

## Inheritance and super

```python
class Shape:
    def __init__(self, name: str) -> None:
        self.name = name

    def area(self) -> float:
        raise NotImplementedError

    def describe(self) -> str:
        return f"{self.name}: area {self.area():.2f}"


class Rectangle(Shape):
    def __init__(self, w: float, h: float) -> None:
        super().__init__("rectangle")   # let the parent initialize its part
        self.w, self.h = w, h

    def area(self) -> float:
        return self.w * self.h


class Square(Rectangle):
    def __init__(self, side: float) -> None:
        super().__init__(side, side)
        self.name = "square"


for s in (Rectangle(2, 3), Square(4)):
    print(s.describe())
print(isinstance(Square(1), Shape), issubclass(Square, Rectangle))
print([c.__name__ for c in Square.__mro__])
```

```text
rectangle: area 6.00
square: area 16.00
True True
['Square', 'Rectangle', 'Shape', 'object']
```

- A subclass gets the parent's methods and can override them (`area`).
- `super().__init__(…)` calls the parent's initialization — without it the object will lack the parent's attributes.
- `describe` from `Shape` calls `self.area()` and gets the subclass version — this is **polymorphism**.
- `__mro__` is the method lookup order: from the class to `object`.

## Properties: @property

```python
class Temperature:
    def __init__(self, celsius: float) -> None:
        self.celsius = celsius          # goes through the setter below

    @property
    def celsius(self) -> float:
        return self._celsius

    @celsius.setter
    def celsius(self, value: float) -> None:
        if value < -273.15:
            raise ValueError("below absolute zero")
        self._celsius = value

    @property
    def fahrenheit(self) -> float:      # computed, read-only
        return self._celsius * 9 / 5 + 32


t = Temperature(25)
print(t.celsius, t.fahrenheit)
t.celsius = 30
print(t.fahrenheit)
try:
    t.fahrenheit = 0
except AttributeError as e:
    print("AttributeError:", e)
try:
    Temperature(-300)
except ValueError as e:
    print("ValueError:", e)
```

```text
25 77.0
86.0
AttributeError: property 'fahrenheit' of 'Temperature' object has no setter
ValueError: below absolute zero
```

Start with plain attributes. If validation or computation is needed later, replace the attribute with a `@property` — code that reads `t.celsius` does not have to change. A name with an underscore (`_celsius`) is the "internal" convention.

## classmethod and staticmethod

```python
from datetime import date


class Person:
    def __init__(self, name: str, born: int) -> None:
        self.name, self.born = name, born

    @classmethod
    def from_string(cls, text: str) -> "Person":     # an alternative constructor
        name, born = text.split(",")
        return cls(name.strip(), int(born))

    @staticmethod
    def is_adult_year(born: int, today: int) -> bool:  # no self/cls: just a function in the class namespace
        return today - born >= 18

    def age(self, today: date) -> int:
        return today.year - self.born


p = Person.from_string("Ann, 1990")
print(p.name, p.age(date(2026, 12, 4)))
print(Person.is_adult_year(2010, 2026))
```

```text
Ann 36
False
```

| Decorator | First parameter | Typical use |
|---|---|---|
| (none) | `self` — the instance | regular methods |
| `@classmethod` | `cls` — the class | alternative constructors, factories |
| `@staticmethod` | none | a helper function logically related to the class |

## Dataclasses

Record classes without boilerplate: `@dataclass` generates `__init__`, `__repr__` and `__eq__` from annotated fields:

```python
from dataclasses import dataclass, field


@dataclass
class Item:
    name: str
    price: float
    qty: int = 1
    tags: list[str] = field(default_factory=list)

    def total(self) -> float:
        return self.price * self.qty


a = Item("pen", 1.5, qty=4)
b = Item("pen", 1.5, qty=4)
print(a)
print(a == b, a.total())
a.tags.append("office")
print(a.tags, b.tags)
```

```text
Item(name='pen', price=1.5, qty=4, tags=[])
True 6.0
['office'] []
```

Mutable default values are set with `field(default_factory=list)`: each object gets its own list.

## Common mistakes

- Forgetting `self` in a method's parameters or when accessing an attribute.
- A mutable object (a list, a dict) as a class attribute or a default value.
- Not calling `super().__init__()` in a subclass.
- Java-style getters and setters instead of attributes and `@property`.
- A class where a function is enough.

## Related materials

- [Advanced theory](advanced.en.md): dunder methods, MRO, ABC, dataclasses, Enum
- [C#: OOP basics](../../../csharp/modules/04-oop-basics/basics.en.md) — compare properties and constructors

## Sources

- [Python Tutorial: Classes](https://docs.python.org/3/tutorial/classes.html)
- [Built-in functions: property, classmethod, staticmethod](https://docs.python.org/3/library/functions.html#property)
- [dataclasses](https://docs.python.org/3/library/dataclasses.html)
