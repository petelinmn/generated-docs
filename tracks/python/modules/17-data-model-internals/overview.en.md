---
title: "Data model and internals"
lang: en
track: python
kind: module
doc: overview
slug: 17-data-model-internals
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Data model and internals

🌐 [Русский](overview.ru.md) · **English**

> How Python objects work inside: references and memory, attribute lookup, descriptors, `__slots__`, metaclasses and the garbage collector.

## In short

In Python everything is an object: each has an identity, a type and a value. Variables are names that refer to objects. CPython frees memory with reference counting and additionally looks for cycles with the garbage collector. Attribute access `obj.x` is an algorithm: the instance dict, the class, **descriptors**. `property`, methods and `__slots__` are built on descriptors. Classes themselves are created by a **metaclass** — `type` by default.

## Key ideas

- Names refer to objects; `is` is identity, `==` is equality.
- Reference counting + the cyclic `gc`; `__del__` is unreliable.
- `__getattr__` is a fallback, `__getattribute__` is every access.
- A data descriptor beats the instance dict, a non-data descriptor does not.
- `__slots__` saves memory, `weakref` does not keep objects alive.
- A metaclass controls class creation; `__init_subclass__` is often enough.

## Minimal example

```python
class Positive:
    def __set_name__(self, owner, name: str) -> None:
        self.private = "_" + name

    def __get__(self, obj, objtype=None):
        if obj is None:
            return self                          # accessed on the class
        return getattr(obj, self.private)

    def __set__(self, obj, value) -> None:
        if value <= 0:
            raise ValueError(f"{self.private[1:]} must be positive, got {value}")
        setattr(obj, self.private, value)


class Order:
    quantity = Positive()
    price = Positive()

    def __init__(self, quantity: int, price: float) -> None:
        self.quantity = quantity                  # goes through Positive.__set__
        self.price = price


o = Order(3, 9.5)
print(o.quantity * o.price, o.__dict__)
try:
    o.quantity = 0
except ValueError as e:
    print(e)
print(type(Order.__dict__["quantity"]).__name__)
```

```text
28.5 {'_quantity': 3, '_price': 9.5}
quantity must be positive, got 0
Positive
```

## When to use and when not

| Task | Tool |
|---|---|
| A computed attribute | `property` |
| Reusable field validation across several classes | a descriptor |
| Millions of small objects | `__slots__` or `@dataclass(slots=True)` |
| Registering subclasses | `__init_subclass__`, not a metaclass |
| A cache that does not prevent freeing memory | `weakref.WeakValueDictionary` |
| Ordinary application code | none of this: plain classes and dataclasses |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | objects and references, `is` and `==`, reference counting, `__dict__`, `getattr` and `__getattr__`, `type` and `object` |
| [2. Advanced theory](advanced.en.md) | descriptors and `__set_name__`, `__slots__`, `__getattribute__`, weak references, cycles and `gc` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [05 · OOP](../05-oop/overview.en.md), [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md)
- Next: [18 · Performance](../18-performance/overview.en.md)
- Analogues: [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md), [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
- Theory: [runtime and garbage collection](../../../compilers/modules/09-runtime-and-gc/overview.en.md) — reference counting, the cycle collector and generations
