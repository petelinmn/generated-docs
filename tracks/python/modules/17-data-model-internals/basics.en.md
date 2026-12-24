---
title: "Data model and internals: basics"
lang: en
track: python
kind: module
doc: basics
slug: 17-data-model-internals
part: 3
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Data model and internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · OOP](../05-oop/basics.en.md), [03 · Control flow and functions](../03-control-flow-and-functions/basics.en.md) · **Time:** ~2.5 h

## What this module is about

In [module 05](../05-oop/basics.en.md) classes described data and methods. But Python also has a "hidden" layer: it determines why `a + b` calls a method, why objects can be put into a set and compared, where attributes come from and when memory is freed. This layer is called the data model: a set of conventions by which the language addresses objects through special methods with double underscores (`__add__`, `__eq__`, `__repr__`). Understanding the data model turns your own classes into full "citizens" of the language.

By the end of the module the reader can:

- explain what an object, a reference and a reference count are and when an object is freed;
- implement `__repr__`, `__eq__`, `__hash__`, `__lt__`, `__add__`, `__bool__` for their own class;
- explain where attributes are stored (`__dict__`) and what `__slots__` changes;
- use `__getattr__` and weak references (`weakref`) consciously.

## How the data model works

An analogy: the language is a polite doorman. When a guest asks to "add a and b", the doorman does not know what a and b are but knows the rule: "ask a whether it can be added". Every operation turns into a call to a special method: `a + b` is `a.__add__(b)`, `len(x)` is `x.__len__()`, `if x:` is `x.__bool__()`. By adding the needed method a class gains support for that operation.

```mermaid
flowchart LR
    E["a + b"] --> M["a.__add__(b)"]
    M -->|returned a value| R["result"]
    M -->|NotImplemented| M2["b.__radd__(a)"]
    M2 --> R2["result or TypeError"]
```

Definitions:

- **Special (dunder) method** — a method named `__name__` that the interpreter itself calls.
- **Reference count** — the number of names and containers pointing to an object; at zero CPython frees the memory.
- **Hashable object** — an object with an unchangeable value and a `__hash__` method; only such objects can be put in a set and used as a dictionary key.


## Objects and references

```python
x = [1, 2]
y = x                       # a second name for the same object
z = [1, 2]
print(x == z, x is z, x is y)
y.append(3)
print(x)
print(type(x), type(type(x)), isinstance(type, object), isinstance(len, object))
```

```text
True False True
[1, 2, 3]
<class 'list'> <class 'type'> True True
```

- Assignment does not copy an object; it binds one more name to the same object.
- `is` checks that it is the same object (`id(a) == id(b)`); `==` compares values through `__eq__`.
- Everything is an object, including functions, classes and modules. The type of any class is `type`.

## Reference counting

```python
import sys

data = [0] * 10
print(sys.getrefcount(data))         # +1 for the argument of getrefcount itself
alias = data
print(sys.getrefcount(data))
del alias
print(sys.getrefcount(data))
```

```text
2
3
2
```

Every CPython object has a reference count. When it drops to zero, the object is freed immediately:

```python
class Resource:
    def __init__(self, name: str) -> None:
        self.name = name

    def __del__(self) -> None:
        print("freed", self.name)


r = Resource("a")
r = None                    # the last reference is gone: freed immediately
print("after rebinding")
```

```text
freed a
after rebinding
```

Immediate freeing is a CPython trait, not a language guarantee. `__del__` cannot be relied on to close files and connections — that is what `with` is for ([06](../06-exceptions-and-context-managers/basics.en.md)).

## __dict__

```python
class Point:
    kind = "2d"

    def __init__(self, x: int, y: int) -> None:
        self.x, self.y = x, y


p = Point(1, 2)
print(p.__dict__)
print("kind" in p.__dict__, "kind" in Point.__dict__, p.kind)
p.__dict__["z"] = 3
print(p.z, vars(p))
```

```text
{'x': 1, 'y': 2}
False True 2d
3 {'x': 1, 'y': 2, 'z': 3}
```

Instance attributes are stored in the `obj.__dict__` dict, class attributes in `Class.__dict__`. The lookup of `p.kind` does not find it in the instance and goes to the class.

## getattr and __getattr__

```python
class Config:
    def __init__(self, **values) -> None:
        self._values = values

    def __getattr__(self, name: str):          # called only when normal lookup fails
        try:
            return self._values[name]
        except KeyError:
            raise AttributeError(name) from None


c = Config(host="localhost", port=8000)
print(c.host, getattr(c, "port"), getattr(c, "debug", False), hasattr(c, "user"))
setattr(c, "timeout", 5)
print(c.timeout, c.__dict__.keys())
```

```text
localhost 8000 False False
5 dict_keys(['_values', 'timeout'])
```

| Function | What it does |
|---|---|
| `getattr(obj, name[, default])` | an attribute by its name string |
| `setattr(obj, name, value)` | assign |
| `hasattr(obj, name)` | whether it exists (catches `AttributeError`) |
| `delattr(obj, name)` | delete |
| `vars(obj)` | `obj.__dict__` |
| `dir(obj)` | the list of available names |

`__getattr__` is called only when normal attribute lookup found nothing. It must raise `AttributeError` for unknown names — otherwise `hasattr` and `getattr` with a default break.

## type and object

```python
Dog = type("Dog", (), {"sound": "woof", "speak": lambda self: self.sound})
print(Dog().speak(), Dog.__name__, type(Dog))
print(type(object), type(type), object.__bases__, type.__bases__)
```

```text
woof Dog <class 'type'>
<class 'type'> <class 'type'> () (<class 'object'>,)
```

`type(name, bases, namespace)` creates a class — the `class` statement does the same. `object` is the base class of all classes, `type` is the type of all classes, including itself.

## A scenario: a `Money` class as a full type

Money cannot be stored as a `float` (rounding errors, [module 02](../02-types-and-data-structures/basics.en.md)), and an amount and a currency are convenient to carry together. The `Money` class stores cents as an integer and supports addition, comparison, use in a set and nice output:

```python
from functools import total_ordering


@total_ordering
class Money:
    __slots__ = ("cents", "currency")

    def __init__(self, cents: int, currency: str = "EUR") -> None:
        self.cents = cents
        self.currency = currency

    def __repr__(self) -> str:
        return f"Money({self.cents}, {self.currency!r})"

    def __str__(self) -> str:
        return f"{self.cents / 100:.2f} {self.currency}"

    def __eq__(self, other: object) -> bool:
        if not isinstance(other, Money):
            return NotImplemented
        return (self.cents, self.currency) == (other.cents, other.currency)

    def __lt__(self, other: "Money") -> bool:
        if self.currency != other.currency:
            raise ValueError("different currencies")
        return self.cents < other.cents

    def __hash__(self) -> int:
        return hash((self.cents, self.currency))

    def __add__(self, other: "Money") -> "Money":
        if self.currency != other.currency:
            raise ValueError("different currencies")
        return Money(self.cents + other.cents, self.currency)

    def __bool__(self) -> bool:
        return self.cents != 0


a, b = Money(1250), Money(300)
print(a + b, repr(a + b), a > b, a == Money(1250), a != b)
print(sorted([a, b, Money(5)]), len({a, Money(1250)}))
print(bool(Money(0)), bool(a), max(a, b))
print(a == 1250, a.__eq__(1250))
try:
    a + Money(1, "USD")
except ValueError as e:
    print("ValueError:", e)
try:
    a.extra = 1
except AttributeError as e:
    print("AttributeError:", e)
print(hasattr(a, "__dict__"))
```

```text
15.50 EUR Money(1550, 'EUR') True True True
[Money(5, 'EUR'), Money(300, 'EUR'), Money(1250, 'EUR')] 1
False True 12.50 EUR
False NotImplemented
ValueError: different currencies
AttributeError: 'Money' object has no attribute 'extra' and no __dict__ for setting new attributes
False
```

### Walkthrough

- `__repr__` is for developers (`Money(1550, 'EUR')` is an expression recreating the object), `__str__` for users (`15.50 EUR`). `print` uses `__str__`, while a list and a debugger use `__repr__`.
- The addition `a + b` calls `__add__` and returns a new object: `Money` is immutable, like a number. Adding money in different currencies is meaningless, so `ValueError` is raised.
- `__eq__` returns `NotImplemented` for a foreign type: this way Python gives the second operand a chance to compare itself. The result of `a == 1250` is `False`, not an error.
- The consistency rule: if objects are equal, their hashes are equal. So `__hash__` is built from the same fields as `__eq__`; thanks to it `{a, Money(1250)}` is a set of one element. If `__eq__` is defined without `__hash__`, Python marks the class unhashable.
- `@total_ordering` completes `>`, `<=`, `>=` from `__eq__` and `__lt__`: so `a > b`, `sorted` and `max` work with one written comparison operator.
- `__bool__` defines truthiness: a zero amount is false, like `0` ([module 03](../03-control-flow-and-functions/basics.en.md)).
- `__slots__` forbids arbitrary attributes and removes the `__dict__` dictionary from an instance: `a.extra = 1` is an error, and `hasattr(a, "__dict__")` is `False`.

## What `__slots__` gives

An ordinary object stores attributes in a `__dict__` dictionary; for millions of small objects it is wasteful. `__slots__` replaces the dictionary with a compact set of fields:

```python
import tracemalloc


class Plain:
    def __init__(self, c, cur):
        self.cents = c
        self.currency = cur


class Slot:
    __slots__ = ("cents", "currency")

    def __init__(self, c, cur):
        self.cents = c
        self.currency = cur


for cls in (Plain, Slot):
    tracemalloc.start()
    xs = [cls(i, "EUR") for i in range(100_000)]
    m = tracemalloc.get_traced_memory()[0]
    tracemalloc.stop()
    print(cls.__name__, round(m / 100_000), "bytes per object")
```

```text
Plain 128 bytes per object
Slot 88 bytes per object
```

The difference is about 40 bytes per object (figures depend on version and platform); for a hundred thousand objects a few megabytes are saved. The price: attributes cannot be added on the fly, and subclasses must declare their own `__slots__`. Use it where objects are really many; in other cases an ordinary class is more convenient.

## Weak references and freeing objects

CPython frees an object when no references to it remain. Sometimes an object must be "observed" without keeping it in memory (a cache, a registry). Weak references serve this:

```python
import gc
import sys
import weakref


class A:
    pass


a = A()
r = weakref.ref(a)
print(r() is a)
del a
gc.collect()
print(r())
x = []
print(sys.getrefcount(x) >= 2)
```

```text
True
None
True
```

The weak reference `r` does not prevent freeing: after `del a` the object is deleted, and `r()` returns `None`. `sys.getrefcount` is always one more than expected, because the call itself temporarily holds a reference to the argument.

## Good manners for special methods

Special methods are called by the interpreter, so they have unwritten rules. Do not invent your own names of the form `__something__`: such names are reserved for the language and in future versions may acquire a special meaning. Call `len(x)`, `str(x)`, `hash(x)` rather than `x.__len__()` directly: the functions do extra checks (for example `len` requires a non-negative integer) and work when the method is defined at the type level. Do not change an object's state in `__repr__` and `__eq__`: they are called unexpectedly — by a debugger, logs, a set. Finally, operations must not surprise: if `+` of your class sends something over the network, users of the class will have to read its sources. Special methods make code simpler only when they behave like those of built-in types.

## When to use what

| Task | Solution | Why |
|---|---|---|
| an object is shown in logs and a debugger | `__repr__` | an unambiguous description |
| an object is shown to a user | `__str__` | a readable form |
| objects are compared by value | `__eq__` + `__hash__` | equal values, equal hashes |
| sorting is needed | `__lt__` + `@total_ordering` | other comparisons are completed |
| operations on your own type | `__add__` and others | natural syntax |
| millions of small objects | `__slots__` | memory savings |
| a record without logic | `@dataclass` (and `frozen=True`) | `__eq__`, `__hash__`, `__repr__` are generated |
| a cache that does not hold objects | `weakref` | the object is freed by itself |

Comparison with other languages: `__eq__` and `__hash__` correspond to `Equals` and `GetHashCode` in C#, `__add__` to operator overloading; the rule "equal objects — equal hashes" is the same. In Python methods are called by a naming convention, without an `override` keyword ([C#](../../../csharp/overview.en.md)).

## Try it yourself

1. What happens if `__hash__` is removed from `Money` while `__eq__` is kept?
2. How to make `Money(100) * 3` equal to `Money(300)`?
3. What does `a == 1250` return if `__eq__` has `return False` instead of `return NotImplemented`? Does anything change noticeably?
4. Why does `@dataclass(frozen=True)` suit `Money` better than a manual implementation when `__slots__` is not needed?

<details>
<summary>Answers</summary>

1. The class becomes unhashable: `{a}` gives `TypeError: unhashable type: 'Money'`, and the object cannot be used as a dictionary key.
2. Add `__mul__(self, k)` returning `Money(self.cents * k, self.currency)`; for `3 * Money(100)` also `__rmul__ = __mul__`.
3. For `a == 1250` the result is the same (`False`), but `NotImplemented` matters more when comparing with a foreign type that has its own `__eq__`: Python gives it a chance to answer; `return False` takes this possibility away.
4. `@dataclass(frozen=True)` generates `__eq__`, `__hash__`, `__repr__` and forbids changing fields; `slots=True` in the decorator gives `__slots__` too, so a manual implementation is needed only for non-standard logic.

</details>

## Common mistakes

- Expecting a copy after `b = a` for mutable objects.
- `is` instead of `==` for numbers and strings.
- Releasing resources in `__del__`.
- A `__getattr__` that returns `None` instead of raising `AttributeError`.
- Accessing `self.attr` inside `__getattr__` when `attr` may be missing — infinite recursion.

## Summary

- Language operations call special methods: `a + b` is `__add__`, `len(x)` is `__len__`, `if x:` is `__bool__`.
- `__repr__` describes an object for developers, `__str__` for users; `__eq__` and `__hash__` are defined consistently.
- `__eq__` returns `NotImplemented` for a foreign type, and `@total_ordering` completes comparisons.
- Attributes are stored in `__dict__`; `__slots__` saves memory but forbids adding new attributes.
- An object is freed when its reference count drops to zero; `weakref` observes it without holding it.

**Next:** understanding how objects are organised makes it possible to find bottlenecks. The [next module](../18-performance/basics.en.md) explains how to measure a program's speed and memory and what to optimise.

## Related materials

- [Advanced theory](advanced.en.md): descriptors, `__slots__`, weak references
- [05 · OOP](../05-oop/advanced.en.md#dunder-methods)

## Sources

- [Data model: Objects, values and types](https://docs.python.org/3/reference/datamodel.html#objects-values-and-types)
- [Data model: Customizing attribute access](https://docs.python.org/3/reference/datamodel.html#customizing-attribute-access)
- [sys.getrefcount](https://docs.python.org/3/library/sys.html#sys.getrefcount)
- [Built-in functions: getattr](https://docs.python.org/3/library/functions.html#getattr)
- [Built-in functions: type](https://docs.python.org/3/library/functions.html#type)
