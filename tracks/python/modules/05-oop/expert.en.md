---
title: "OOP: expert"
lang: en
track: python
kind: module
doc: expert
slug: 05-oop
part: 1
tags: [oop,classes,inheritance,mro,dunder-methods,dataclasses,abc,enum,composition]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# OOP: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

| Category | Methods |
|---|---|
| Creation and representation | `__new__`, `__init__`, `__del__`, `__repr__`, `__str__`, `__format__`, `__bytes__` |
| Comparison and hash | `__eq__`, `__ne__`, `__lt__`, `__le__`, `__gt__`, `__ge__`, `__hash__`, `__bool__` |
| Containers | `__len__`, `__getitem__`, `__setitem__`, `__delitem__`, `__contains__`, `__iter__`, `__reversed__`, `__missing__` (in `dict` subclasses) |
| Arithmetic | `__add__`, `__sub__`, `__mul__`, `__matmul__`, `__truediv__`, `__floordiv__`, `__mod__`, `__pow__`, `__neg__`, `__abs__`; reflected `__r*__`, in-place `__i*__` |
| Attributes | `__getattr__`, `__getattribute__`, `__setattr__`, `__delattr__`, `__dir__` |
| Calls and context | `__call__`, `__enter__`, `__exit__`, `__aenter__`, `__aexit__` |
| Classes | `__init_subclass__`, `__class_getitem__`, `__set_name__`, `__instancecheck__`, `__subclasscheck__` |

| Built-in function | Purpose |
|---|---|
| `isinstance(obj, cls)`, `issubclass(c, cls)` | a type check that respects inheritance and ABCs |
| `type(obj)`, `type(name, bases, ns)` | an object's type; creating a class |
| `vars(obj)`, `dir(obj)` | `__dict__`; all available names |
| `getattr`, `setattr`, `hasattr`, `delattr` | attribute access by name |
| `super()` | a proxy to the next class in the MRO |

## Internals

- **A class is an object** of type `type`. `class` executes the body as code, collects the namespace and calls `type(name, bases, namespace)`:

```python
def hello(self) -> str:
    return f"hi from {type(self).__name__}"


Dynamic = type("Dynamic", (object,), {"greeting": "hi", "hello": hello})
d = Dynamic()
print(d.hello(), Dynamic.__mro__, type(Dynamic))
```

```text
hi from Dynamic (<class '__main__.Dynamic'>, <class 'object'>) <class 'type'>
```

- **Attribute lookup `obj.x`**: a data descriptor in the class (for example, a `property`) → the instance `__dict__` → a non-data descriptor or class attribute (functions, attributes) along the MRO → `__getattr__`, if defined:

```python
class Demo:
    attr = "class attribute"

    @property
    def prop(self) -> str:
        return "property (data descriptor)"


d = Demo()
d.__dict__["attr"] = "instance attribute"
d.__dict__["prop"] = "instance value is ignored"
print(d.attr)   # instance dict beats a plain class attribute
print(d.prop)   # a data descriptor in the class beats the instance dict
```

```text
instance attribute
property (data descriptor)
```

- **A method** is a function in a class; functions are non-data descriptors, and their `__get__` creates a bound method on access through an instance.
- **Zero-argument `super()`** uses a hidden `__class__` cell that the compiler creates for methods that mention `super`:

```python
class A:
    def who(self) -> str:
        return "A"


class B(A):
    def who(self) -> str:
        return "B>" + super().who()   # zero-argument super uses the __class__ cell


print(B().who(), "__class__" in B.who.__code__.co_freevars)
```

```text
B>A True
```

- More about descriptors, `__slots__` and metaclasses — in [17 · Data model and internals](../17-data-model-internals/overview.en.md).

## Gotchas

### A mutable class attribute

```python
class Cart:
    items = []                      # BUG: one list shared by every instance

    def add(self, item: str) -> None:
        self.items.append(item)


a, b = Cart(), Cart()
a.add("pen")
print(b.items, a.items is b.items)
```

```text
['pen'] True
```

### __eq__ without __hash__

```python
class User:
    def __init__(self, name: str) -> None:
        self.name = name

    def __eq__(self, other: object) -> bool:
        return isinstance(other, User) and self.name == other.name


print(User("ann") == User("ann"), User.__hash__)
try:
    {User("ann")}
except TypeError as e:
    print("TypeError:", e)
```

```text
True None
TypeError: cannot use 'User' as a set element (unhashable type: 'User')
```

Defining `__eq__` without `__hash__` makes the class unhashable. Either add `__hash__` over the same immutable fields or use `@dataclass(frozen=True)`.

### A mutable default in a dataclass

```python
from dataclasses import dataclass

try:
    @dataclass
    class Bag:
        items: list[str] = []
except ValueError as e:
    print("ValueError:", e)
```

```text
ValueError: mutable default <class 'list'> for field items is not allowed: use default_factory
```

dataclass catches a `list`, `dict` and `set` default right when the class is created. It does not recognize other mutable objects — use `default_factory`.

### An impossible MRO

```python
class A: ...
class B(A): ...

try:
    class C(A, B): ...
except TypeError as e:
    print("TypeError:", e)
```

```text
TypeError: Cannot create a consistent method resolution order (MRO) for bases A, B
```

C3 requires a subclass to come before its parents and the order of base classes to be preserved. `class C(A, B)` with `B(A)` violates this — the correct form is `class C(B, A)`.

### NotImplemented and reflected operations

```python
class Meters:
    def __init__(self, value: float) -> None:
        self.value = value

    def __add__(self, other):
        if isinstance(other, Meters):
            return Meters(self.value + other.value)
        if isinstance(other, (int, float)):
            return Meters(self.value + other)
        return NotImplemented          # let Python try the other operand

    __radd__ = __add__                 # 5 + Meters(...) and sum() start from int 0

    def __repr__(self) -> str:
        return f"Meters({self.value})"


print(Meters(2) + 3, 3 + Meters(2), sum([Meters(1), Meters(2)]))
try:
    Meters(1) + "x"
except TypeError as e:
    print("TypeError:", e)
```

```text
Meters(5) Meters(5) Meters(3)
TypeError: unsupported operand type(s) for +: 'Meters' and 'str'
```

If the left operand's `__add__` returns `NotImplemented`, Python calls the right operand's `__radd__`. `sum()` starts from `0`, so without `__radd__` a sum of objects fails. Return `NotImplemented` rather than raising `TypeError` yourself — otherwise the other type gets no chance.

### Name mangling

```python
class Base:
    def __init__(self) -> None:
        self.__secret = "base"      # stored as _Base__secret
        self._internal = "convention only"


class Child(Base):
    def __init__(self) -> None:
        super().__init__()
        self.__secret = "child"     # a different attribute: _Child__secret


c = Child()
print(sorted(vars(c)))
print(c._Base__secret, c._Child__secret)
```

```text
['_Base__secret', '_Child__secret', '_internal']
base child
```

### __init_subclass__

Registering and validating subclasses without a metaclass:

```python
class Plugin:
    registry: dict[str, type["Plugin"]] = {}

    def __init_subclass__(cls, /, name: str, **kwargs) -> None:
        super().__init_subclass__(**kwargs)
        Plugin.registry[name] = cls


class CsvExport(Plugin, name="csv"): ...
class JsonExport(Plugin, name="json"): ...


print({k: v.__name__ for k, v in Plugin.registry.items()})
```

```text
{'csv': 'CsvExport', 'json': 'JsonExport'}
```

### @override

`typing.override` (Python 3.12+) marks an override: a type checker reports it if the parent has no method with that name (a typo or a rename). At runtime the decorator only sets the `__override__` attribute:

```python
from typing import override


class Base:
    def area(self) -> float:
        return 0.0


class Square(Base):
    def __init__(self, side: float) -> None:
        self.side = side

    @override
    def area(self) -> float:
        return self.side**2


print(Square(3).area(), Square.area.__override__)
```

```text
9 True
```

## Trade-offs and alternatives

- **A class or functions**: a class is justified when there is state and invariants; otherwise — a module of functions.
- **`@dataclass`, `NamedTuple`, `TypedDict`, `attrs`, Pydantic**: dataclass is the standard for records; `NamedTuple` is immutable and unpackable; `TypedDict` — typed dictionaries; Pydantic — when input validation is needed.
- **ABC or `Protocol`**: an ABC requires inheritance and checks the implementation at creation; `Protocol` is structural typing, checked by tools.
- **Inheritance or composition**: inheritance is shorter, composition is more flexible and easier to test.

## Interview questions

<details><summary>1. How does a class attribute differ from an instance attribute?</summary>

A class attribute is stored in the class `__dict__` and shared by all instances; an instance attribute is in the object's `__dict__`. The assignment `obj.x = …` creates an instance attribute that hides the class attribute.

→ [basics](basics.en.md#class-and-instance-attributes)

</details>

<details><summary>2. Why `super().__init__()`?</summary>

So that the parent class initializes its part of the object. With multiple inheritance `super()` calls the next class in the MRO, not necessarily the direct parent.

→ [basics](basics.en.md#inheritance-and-super)

</details>

<details><summary>3. How does `__repr__` differ from `__str__`?</summary>

`__repr__` is an unambiguous representation for the developer (used in containers and the debugger), `__str__` is readable for the user (`print`, `str`). Without `__str__`, `__repr__` is used.

→ [basics](basics.en.md#__repr__-and-__str__)

</details>

<details><summary>4. When to use `@classmethod` and when `@staticmethod`?</summary>

`@classmethod` receives the class and suits alternative constructors that also work in subclasses. `@staticmethod` is a function without access to the class or instance, living in the class namespace.

→ [basics](basics.en.md#classmethod-and-staticmethod)

</details>

<details><summary>5. What is the MRO and how does `super()` work?</summary>

The Method Resolution Order is the linear method lookup order (the C3 algorithm, `Class.__mro__`). `super()` looks for the method in the class that follows the current one in the object's MRO — this is how cooperative mixins work.

→ [advanced](advanced.en.md#the-mro-and-mixins)

</details>

<details><summary>6. Why can't a class with `__eq__` but no `__hash__` go into a set?</summary>

Defining `__eq__` sets `__hash__ = None`: equal objects must have equal hashes, and Python cannot guarantee that for you.

→ [expert](expert.en.md#__eq__-without-__hash__)

</details>

<details><summary>7. Why return `NotImplemented` from `__add__` or `__eq__`?</summary>

It signals "I cannot handle this type": Python tries the reflected method of the other operand (`__radd__`, the other's `__eq__`), and if that fails too — a `TypeError` or an identity comparison.

→ [expert](expert.en.md#notimplemented-and-reflected-operations)

</details>

<details><summary>8. What bug do mutable class attributes cause?</summary>

A list or dict in a class attribute is shared by all instances: an append through one object is visible in another. Mutable state is created in `__init__` or with `field(default_factory=…)`.

→ [expert](expert.en.md#a-mutable-class-attribute)

</details>

<details><summary>9. What do `frozen=True`, `slots=True`, `order=True` give a dataclass?</summary>

`frozen` forbids assigning fields and makes the object hashable; `slots` creates `__slots__` (less memory, no `__dict__`); `order` generates `<`, `<=`, `>`, `>=` over the fields.

→ [advanced](advanced.en.md#dataclasses-in-depth)

</details>

<details><summary>10. What is name mangling?</summary>

An attribute `self.__x` inside class `A` is stored as `_A__x`. It protects against accidental name clashes in subclasses; it is not privacy.

→ [expert](expert.en.md#name-mangling)

</details>

<details><summary>11. When is composition better than inheritance?</summary>

When the relation is "has" rather than "is": composition is easier to change and test, it does not drag in someone else's interface and a fragile hierarchy.

→ [advanced](advanced.en.md#composition-over-inheritance)

</details>

<details><summary>12. What does `__init_subclass__` do?</summary>

It is called when a subclass is created and lets you register or validate it without a metaclass — for example, a plugin registry.

→ [expert](expert.en.md#__init_subclass__)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [17 · Data model and internals](../17-data-model-internals/overview.en.md)
- [Patterns and language idioms](../../../software-design/modules/13-patterns-and-language-idioms/overview.en.md)

## Sources

- [Data model](https://docs.python.org/3/reference/datamodel.html)
- [Descriptor HowTo Guide](https://docs.python.org/3/howto/descriptor.html)
- [The Python 2.3 Method Resolution Order](https://docs.python.org/3/howto/mro.html)
- [typing.override](https://docs.python.org/3/library/typing.html#typing.override)
- [dataclasses: mutable default values](https://docs.python.org/3/library/dataclasses.html#mutable-default-values)
