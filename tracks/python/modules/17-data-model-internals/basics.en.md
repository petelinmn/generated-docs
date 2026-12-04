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
updated: 2026-12-04
---

# Data model and internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [05 · OOP](../05-oop/basics.en.md). The examples were run on Python 3.15.2 (CPython).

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

## Common mistakes

- Expecting a copy after `b = a` for mutable objects.
- `is` instead of `==` for numbers and strings.
- Releasing resources in `__del__`.
- A `__getattr__` that returns `None` instead of raising `AttributeError`.
- Accessing `self.attr` inside `__getattr__` when `attr` may be missing — infinite recursion.

## Related materials

- [Advanced theory](advanced.en.md): descriptors, `__slots__`, weak references
- [05 · OOP](../05-oop/advanced.en.md#dunder-methods)

## Sources

- [Data model: Objects, values and types](https://docs.python.org/3/reference/datamodel.html#objects-values-and-types)
- [Data model: Customizing attribute access](https://docs.python.org/3/reference/datamodel.html#customizing-attribute-access)
- [sys.getrefcount](https://docs.python.org/3/library/sys.html#sys.getrefcount)
- [Built-in functions: getattr](https://docs.python.org/3/library/functions.html#getattr)
- [Built-in functions: type](https://docs.python.org/3/library/functions.html#type)
