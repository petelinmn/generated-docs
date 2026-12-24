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
updated: 2026-12-24
---

# OOP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Control flow and functions](../03-control-flow-and-functions/overview.en.md), [04 · Modules and packages](../04-modules-and-packages/overview.en.md) · **Time:** ~3 h

## What this module is about

In the shop of the previous modules the price, quantity and name of a product lie in separate variables and dictionaries, and the rules for working with them in separate functions. While data is scarce this works. When an order acquires lines, a discount, a total and checks ("quantity is not negative"), data and rules must be kept together: it is easier not to forget a check and not to pass a function someone else's structure. **Classes** serve this: templates of objects that bind data (attributes) to behaviour (methods).

By the end of the module the reader can:

- declare a class, create objects and use `self`, `__init__`, `__repr__`;
- tell class attributes from instance attributes;
- apply inheritance, `super()` and polymorphism and understand when composition is better;
- use `@property`, `@classmethod`, `@staticmethod` and `@dataclass`.

## How classes are organised

An analogy: a class is a blueprint, an object is a product made from it. Many products are made from a "Product" blueprint; each has its own values (name, price) but the same structure and set of operations. Inheritance is an "Electric product" blueprint refining "Product".

```mermaid
classDiagram
    class Shape {
        +name
        +area()
        +describe()
    }
    class Rectangle {
        +w
        +h
        +area()
    }
    class Square
    Shape <|-- Rectangle
    Rectangle <|-- Square
```

Three notions:

- **Attribute** — a value attached to an object (`acc.balance`); **method** — a function defined in a class and called through an object.
- **Instance** — a concrete object created by calling the class: `Account("Ann")`.
- **Encapsulation** — the idea that an object's state is changed through its methods, which watch the rules (a balance does not go negative). In Python it rests on conventions rather than prohibitions: a name with an underscore means "internal".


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

## Privacy by convention

Python has no `private` and `public` modifiers. Naming agreements work instead:

```python
class Account:
    def __init__(self, balance):
        self._balance = balance      # internal by convention
        self.__secret = "x"          # name-mangled


acc = Account(10)
print(acc._balance)
try:
    acc.__secret
except AttributeError as e:
    print("AttributeError:", e)
print(sorted(k for k in vars(acc)))
print(acc._Account__secret)
```

```text
10
AttributeError: 'Account' object has no attribute '__secret'
['_Account__secret', '_balance']
x
```

### Walkthrough

- One underscore (`_balance`) is a request to the code reader: this is an internal detail, do not rely on it. The interpreter does not block access, so `acc._balance` works.
- Two leading underscores (`__secret`) turn on **name mangling**: inside the `Account` class the name becomes `_Account__secret`. This protects against accidental name clashes in subclasses, not against access: `acc._Account__secret` can still be read.
- A rule for beginners: use one underscore for internal attributes and add checks on assignment through `@property` (see above). The double underscore is rarely needed.

## How to find classes

A beginner often starts with the question "which classes are needed?", but it is more reliable to start from the task. Three steps:

1. Write out the nouns from the task description: order, line, product, discount, customer. These are candidates for classes or fields.
2. For each candidate ask whether it has **its own behaviour or rules**. If not, it is most likely a field (`customer_name` is a string, not a class) or a record (`dataclass`).
3. Write out the verbs: "add a line", "apply a discount", "compute the total". Each verb is a method of the object whose data it needs.

A sign of a good split is that a class's methods mostly work with its own attributes. If a method keeps reaching for another object's data, it probably stands in the wrong class. A sign of a bad one is a class with `Manager`, `Helper` or `Utils` in its name: it usually collects unrelated functions, and then it is simpler to leave them as module functions.

One more landmark is size. A class that would have to be described with the word "and" ("stores an order **and** sends emails **and** prints a report") should be split: each class answers for one thing.

## A scenario: a shop order

The task: describe order lines and a discount and compute the total. Three ways to represent data:

| Option | Example | Pros | Cons |
|---|---|---|---|
| dictionary | `{"name": "mouse", "price": 12.5}` | quick, no declarations | a typo in a key is found only at run time, no methods |
| `@dataclass` | `Item("mouse", 12.5)` | fields are described, `__repr__` and `__eq__` are ready | no hidden state or complex rules |
| ordinary class | `class Order: ...` | any rules and invariants | more code |

The solution for the shop: a line is a dataclass, an order is a dataclass with methods, a discount is a separate hierarchy.

```python
from dataclasses import dataclass, field


@dataclass
class Item:
    name: str
    price: float
    qty: int = 1

    def total(self) -> float:
        return self.price * self.qty


class Discount:
    def apply(self, amount: float) -> float:
        return amount


class Percent(Discount):
    def __init__(self, p: float) -> None:
        self.p = p

    def apply(self, amount: float) -> float:
        return amount * (1 - self.p / 100)


class Fixed(Discount):
    def __init__(self, v: float) -> None:
        self.v = v

    def apply(self, amount: float) -> float:
        return max(amount - self.v, 0)


@dataclass
class Order:
    items: list[Item] = field(default_factory=list)
    discount: Discount = field(default_factory=Discount)

    def add(self, item: Item) -> None:
        self.items.append(item)

    def total(self) -> float:
        return round(self.discount.apply(sum(i.total() for i in self.items)), 2)


o = Order()
o.add(Item("mouse", 12.5, 2))
o.add(Item("cable", 3.0))
print(o.total())
o.discount = Percent(10)
print(o.total())
o.discount = Fixed(5)
print(o.total())

rec = {"name": "mouse", "price": 12.5}
it = Item("mouse", 12.5)
try:
    rec["nmae"]
except KeyError as e:
    print("dict KeyError:", e)
try:
    it.nmae
except AttributeError as e:
    print("AttributeError:", e)
```

```text
28.0
25.2
23.0
dict KeyError: 'nmae'
AttributeError: 'Item' object has no attribute 'nmae'
```

### Walkthrough

- The total without a discount: `12.5 × 2 + 3.0 = 28.0`. `Order.total` does not know which discount applies: it calls `self.discount.apply(...)`, and the needed version is chosen by the object's type — **polymorphism**.
- `Percent(10)` gives `28.0 × 0.9 = 25.2`, `Fixed(5)` gives `28.0 − 5 = 23.0`. A new kind of discount is added by a new class, without changing `Order`.
- The discount here is **composition**: an order _contains_ a discount object rather than _being_ one. An order can be switched from one discount to another at run time — inheritance cannot do this. The rule: inheritance for the "is a" relation (`Square` is a `Rectangle`), composition for "has" (`Order` has a `Discount`).
- A typo `nmae` raises an error both in a dictionary and in a dataclass, but editors and type checkers catch it in an attribute before running, and in a string dictionary key they do not.

## When to use what

| Situation | Choice | Why |
|---|---|---|
| a record with several fields, no complex rules | `@dataclass` | less code, ready `__repr__` and `__eq__` |
| checks and invariants are needed | a class with `@property` | validation on assignment |
| several implementations of one action | a base class and subclasses | polymorphism |
| behaviour changes at run time | composition | the object is swapped |
| one operation without state | a function | a class is not needed |
| JSON data not known in advance | a dictionary | flexibility |

Comparison with other languages: in [C#](../../../csharp/modules/04-oop-basics/basics.en.md) class members are declared with access modifiers (`private`, `public`) and checked by the compiler, while in Python privacy is a convention. Multiple inheritance is allowed in Python; in C# classes inherit from only one parent (interfaces — several).

## Try it yourself

1. Add a check "quantity is at least 1" to `Item` so that `Item("pen", 1.0, 0)` raises `ValueError`. Which way suits a dataclass?
2. What does `print(Order().total())` print, and why is the `items` list of two different orders not shared?
3. Create a class `Tiered(Discount)`: 5 % off an amount over 20, otherwise no discount. Does `Order` need to change?
4. What happens if a subclass with its own `__init__` does not call `super().__init__()`?

<details>
<summary>Answers</summary>

1. The method `__post_init__(self)`: a dataclass calls it after `__init__`, and there the fields can be checked and `ValueError` raised.
2. `0`: the sum of an empty sequence is `0`, the default discount changes nothing. The list is not shared because `field(default_factory=list)` creates a new list for each object.
3. No: the `apply` method is enough; `Order` works with any object that has it.
4. The parent's attributes will not be created, and methods that use them fail with `AttributeError`.

</details>

## Common mistakes

- Forgetting `self` in a method's parameters or when accessing an attribute.
- A mutable object (a list, a dict) as a class attribute or a default value.
- Not calling `super().__init__()` in a subclass.
- Java-style getters and setters instead of attributes and `@property`.
- A class where a function is enough.

## Summary

- A class binds data and behaviour; `self` is the object itself, `__init__` initialises, `__repr__` describes it for developers.
- A class attribute is shared by all instances; assigning through an instance creates its own attribute.
- Inheritance expresses "is a", composition "has a"; polymorphism lets code not know the concrete subclass.
- `@property` replaces getters and setters, `@classmethod` creates alternative constructors, `@dataclass` removes record boilerplate.

**Next:** methods check rules and raise `ValueError`, but what happens to an error next? The [next module](../06-exceptions-and-context-managers/basics.en.md) explains exceptions: how to catch them, create your own and reliably release resources.

## Related materials

- [Advanced theory](advanced.en.md): dunder methods, MRO, ABC, dataclasses, Enum
- [C#: OOP basics](../../../csharp/modules/04-oop-basics/basics.en.md) — compare properties and constructors

## Sources

- [Python Tutorial: Classes](https://docs.python.org/3/tutorial/classes.html)
- [Built-in functions: property, classmethod, staticmethod](https://docs.python.org/3/library/functions.html#property)
- [dataclasses](https://docs.python.org/3/library/dataclasses.html)
