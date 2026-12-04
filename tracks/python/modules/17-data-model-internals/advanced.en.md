---
title: "Data model and internals: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 17-data-model-internals
part: 3
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Data model and internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2.

## Descriptors

A descriptor is an object with `__get__`, `__set__` or `__delete__` that is stored as a **class attribute**. Then attribute access on an instance calls these methods:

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

- `__set_name__(owner, name)` is called when the class is created and tells the descriptor the attribute name.
- `__get__(obj, objtype)`: `obj is None` when the attribute is read on the class.
- The value is stored in the instance under another name (`_quantity`), otherwise the descriptor would call itself.

`property` is a ready-made descriptor:

```python
class Celsius:
    def __init__(self, degrees: float) -> None:
        self.degrees = degrees

    @property
    def fahrenheit(self) -> float:
        return self.degrees * 9 / 5 + 32


print(type(Celsius.__dict__["fahrenheit"]))
print(hasattr(property, "__get__"), hasattr(property, "__set__"))
print(Celsius(100).fahrenheit)
```

```text
<class 'property'>
True True
212.0
```

## __slots__

```python
import sys


class WithDict:
    def __init__(self, x, y):
        self.x, self.y = x, y


class WithSlots:
    __slots__ = ("x", "y")

    def __init__(self, x, y):
        self.x, self.y = x, y


a, b = WithDict(1, 2), WithSlots(1, 2)
print(hasattr(a, "__dict__"), hasattr(b, "__dict__"))
print(sys.getsizeof(a) + sys.getsizeof(a.__dict__) > sys.getsizeof(b))
try:
    b.z = 3
except AttributeError as e:
    print("AttributeError:", e)
print(type(WithSlots.__dict__["x"]).__name__)
```

```text
True False
True
AttributeError: 'WithSlots' object has no attribute 'z' and no __dict__ for setting new attributes
member_descriptor
```

`__slots__` removes `__dict__` from instances: attributes are stored in fixed cells, and each cell is a `member_descriptor` in the class. This saves memory on each object and forbids new attributes. With dataclasses it is one flag:

```python
from dataclasses import dataclass


@dataclass(slots=True, frozen=True)
class Pixel:
    x: int
    y: int


p = Pixel(1, 2)
print(p, hasattr(p, "__dict__"), Pixel.__slots__)
```

```text
Pixel(x=1, y=2) False ('x', 'y')
```

## __getattribute__

```python
class Audited:
    def __init__(self) -> None:
        self.value = 42

    def __getattribute__(self, name: str):        # called for EVERY attribute access
        if not name.startswith("__"):
            print("read", name)
        return super().__getattribute__(name)    # self.name here would recurse forever


a = Audited()
print(a.value)
```

```text
read value
42
```

`__getattribute__` intercepts **every** attribute read, including methods, so it is expensive and dangerous: accessing `self.x` inside calls it again. Use `super().__getattribute__` and prefer `__getattr__` if you only need a fallback.

## Weak references

```python
import weakref


class Image:
    def __init__(self, name: str) -> None:
        self.name = name


cache: weakref.WeakValueDictionary[str, Image] = weakref.WeakValueDictionary()
img = Image("logo.png")
cache["logo"] = img
print("logo" in cache)
ref = weakref.ref(img)
print(ref() is img)
del img                     # the only strong reference
print("logo" in cache, ref())
```

```text
True
True
False None
```

A weak reference does not increase the reference count. `WeakValueDictionary`, `WeakKeyDictionary`, `WeakSet` and `weakref.finalize` let you build caches and registries that do not prevent objects from being freed. Not everything supports weak references: for example, `int`, `str`, `list` do not; classes with `__slots__` do only if the slots include `__weakref__`.

## Cycles and gc

```python
import gc


class Node:
    def __init__(self, name: str) -> None:
        self.name = name
        self.other = None

    def __del__(self) -> None:
        print("collected", self.name)


gc.disable()                # to show that refcounting alone cannot free a cycle
a, b = Node("a"), Node("b")
a.other, b.other = b, a     # a cycle
del a, b
print("after del: nothing freed")
print("unreachable found:", gc.collect() >= 2)
gc.enable()
```

```text
after del: nothing freed
collected a
collected b
unreachable found: True
```

Reference counting does not free cycles: every object in a cycle keeps a reference from its neighbor. The cyclic garbage collector finds them:

```python
import gc

print(gc.isenabled(), gc.get_threshold(), len(gc.get_stats()))
print(gc.is_tracked(42), gc.is_tracked("text"), gc.is_tracked([]), gc.is_tracked({"a": 1}))
```

```text
True (2000, 10, 10) 3
False False True True
```

- In Python 3.15 the collector is generational: three generations, new objects are checked more often. (3.14.0–3.14.4 had an incremental collector; in 3.14.5 and 3.15 it was reverted to the generational one.)
- The collector only tracks containers: numbers and strings cannot create a cycle.
- `gc.collect()` runs a full collection and returns the number of unreachable objects found.
- `gc.disable()` is sometimes used in short-lived processes for speed, `gc.freeze()` before `fork` to avoid copying memory pages.

## Best practices

- `property` for a single attribute, a descriptor for repeated logic across classes.
- `__slots__` only where there really are many objects, after measuring.
- Back references (child → parent) and caches through `weakref`.
- Resources through `with`, not `__del__`.
- `__getattr__` for delegation and proxies, `__getattribute__` almost never.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [05 · OOP: dataclasses in depth](../05-oop/advanced.en.md#dataclasses-in-depth)
- [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md)

## Sources

- [Descriptor Guide](https://docs.python.org/3/howto/descriptor.html)
- [Data model: __slots__](https://docs.python.org/3/reference/datamodel.html#slots)
- [Data model: __getattribute__](https://docs.python.org/3/reference/datamodel.html#object.__getattribute__)
- [weakref](https://docs.python.org/3/library/weakref.html)
- [gc](https://docs.python.org/3/library/gc.html)
- [Discussion: reverting the incremental GC in Python 3.14 and 3.15](https://discuss.python.org/t/reverting-the-incremental-gc-in-python-3-14-and-3-15/107014)
