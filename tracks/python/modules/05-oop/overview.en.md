---
title: "OOP"
lang: en
track: python
kind: module
doc: overview
slug: 05-oop
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [oop,classes,inheritance,mro,dunder-methods,dataclasses,abc,enum,composition]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# OOP

🌐 [Русский](overview.ru.md) · **English**

> Classes and objects in Python: how to describe data together with behavior, inheritance, "magic" methods, dataclasses and when composition is the better choice.

## In short

A **class** describes data and behavior, an **object** is an instance of it. Instance attributes are created in `__init__`, methods receive the object as the first parameter `self`. **Inheritance** reuses and extends behavior, `super()` calls the next class in the **MRO**. **Dunder methods** (`__repr__`, `__eq__`, `__len__`, `__add__` …) plug objects into the language syntax. **Dataclasses** remove boilerplate for record classes.

## Key ideas

- Everything in Python is an object, including classes and functions.
- Class attributes are shared, instance attributes belong to each object.
- `@property` turns a method into an attribute with validation — without changing the interface.
- `super()` follows the MRO, not simply the parent.
- Defined `__eq__` — think about `__hash__`.
- `@dataclass` generates `__init__`, `__repr__`, `__eq__`; `frozen`, `slots`, `order` on request.
- Composition ("has") is often better than inheritance ("is").

## Minimal example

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

## When to use and when not

| Situation | What to choose |
|---|---|
| A record with fields and a little logic | `@dataclass` |
| An immutable value (money, a coordinate) | `@dataclass(frozen=True)` |
| A common interface for different implementations | an ABC or `Protocol` |
| Reusing behavior | composition; mixins — carefully |
| A set of stateless functions | a module of functions, not a class |
| A fixed set of values | `Enum` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | classes and objects, `__init__`, class and instance attributes, inheritance, `super()`, `@property`, dataclasses |
| [2. Advanced theory](advanced.en.md) | dunder methods, comparison and hashing, MRO and mixins, abstract classes, dataclasses in depth, composition, Enum |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [04 · Modules and packages](../04-modules-and-packages/overview.en.md)
- Next: [06 · Exceptions and context managers](../06-exceptions-and-context-managers/overview.en.md)
- Deeper: [17 · Data model and internals](../17-data-model-internals/overview.en.md) — descriptors, `__slots__`, metaclasses
- Analogues: [C#: OOP basics](../../../csharp/modules/04-oop-basics/overview.en.md), [JavaScript: classes](../../../javascript/modules/06-classes/overview.en.md)
- Principles: [SOLID](../../../software-design/modules/01-solid/overview.en.md)
- Python analogue: [Data model and internals](../../../python/modules/17-data-model-internals/overview.en.md)
- [Go interfaces](../../../golang/modules/04-interfaces/overview.en.md)
