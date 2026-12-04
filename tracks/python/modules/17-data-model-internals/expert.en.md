---
title: "Data model and internals: expert"
lang: en
track: python
kind: module
doc: expert
slug: 17-data-model-internals
part: 3
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Data model and internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2 (CPython, the regular build).

## Reference

| Protocol | Methods |
|---|---|
| Attribute access | `__getattribute__`, `__getattr__`, `__setattr__`, `__delattr__`, `__dir__` |
| Descriptor | `__get__`, `__set__`, `__delete__`, `__set_name__` |
| Object creation | `__new__`, `__init__`, `__del__` |
| Class creation | `__prepare__`, the metaclass `__new__`/`__init__`, `__init_subclass__`, `__set_name__`, `__class_getitem__` |
| Type checks | `__instancecheck__`, `__subclasscheck__` (on the metaclass), `__subclasshook__` (ABC) |
| Module | module-level `__getattr__` and `__dir__` (PEP 562) |

| Built-in descriptor | Kind |
|---|---|
| function | non-data (`__get__` → a bound method) |
| `property` | data (`__set__` always exists; without a setter — `AttributeError`) |
| `classmethod`, `staticmethod` | non-data |
| a `__slots__` slot (`member_descriptor`) | data |
| `functools.cached_property` | non-data: puts the value into the instance `__dict__` |

## Internals

### Attribute lookup order

`object.__getattribute__(obj, name)`:

1. Find `name` in the type's MRO. If it is a **data descriptor** — return `desc.__get__(obj, type)`.
2. Otherwise, if `name` is in `obj.__dict__` — return the value.
3. Otherwise, if the type had a **non-data descriptor** — call its `__get__`; a plain class attribute — return it.
4. Otherwise — `AttributeError`, and then `__getattr__` is called if it is defined.

```python
class DataDesc:
    def __get__(self, obj, objtype=None):
        return "data descriptor"

    def __set__(self, obj, value):
        raise AttributeError("read-only")


class NonDataDesc:
    def __get__(self, obj, objtype=None):
        return "non-data descriptor"


class C:
    a = DataDesc()
    b = NonDataDesc()
    c = "class attribute"


obj = C()
obj.__dict__.update(a="instance", b="instance", c="instance")
print(obj.a)    # a data descriptor beats the instance dict
print(obj.b)    # the instance dict beats a non-data descriptor
print(obj.c)    # the instance dict beats a plain class attribute
```

```text
data descriptor
instance
instance
```

### Functions and methods

```python
class Greeter:
    def hello(self) -> str:
        return "hi"


g = Greeter()
func = Greeter.__dict__["hello"]
bound = func.__get__(g, Greeter)            # what g.hello does under the hood
print(type(func).__name__, type(bound).__name__, bound.__self__ is g, bound())
print(g.hello == bound, g.hello is g.hello)  # a new bound method on every access
```

```text
function method True hi
True False
```

Methods are functions in the class dict, and `obj.method` creates a bound method through `__get__` on every access. That is why `g.hello is g.hello` is `False`, and saving `m = obj.method` before a loop slightly speeds up calls.

### Metaclasses

```python
class Registry(type):
    plugins: dict[str, type] = {}

    def __new__(mcls, name, bases, namespace, **kwargs):
        cls = super().__new__(mcls, name, bases, namespace)
        if bases:                                  # skip the base class itself
            mcls.plugins[namespace.get("key", name.lower())] = cls
        return cls

    def __call__(cls, *args, **kwargs):            # runs on Plugin(...) instantiation
        print("creating", cls.__name__)
        return super().__call__(*args, **kwargs)


class Plugin(metaclass=Registry):
    pass


class CsvExport(Plugin):
    key = "csv"


class JsonExport(Plugin):
    pass


print(Registry.plugins)
print(type(CsvExport).__name__, isinstance(Registry.plugins["csv"](), Plugin))
```

```text
{'csv': <class '__main__.CsvExport'>, 'jsonexport': <class '__main__.JsonExport'>}
creating CsvExport
Registry True
```

A metaclass is the type of a class. The metaclass `__new__`/`__init__` run when the class is created, `__call__` when an instance is created. The order of class creation:

```python
class Meta(type):
    @classmethod
    def __prepare__(mcls, name, bases, **kwargs):
        print("1. __prepare__ -> namespace")
        return {}

    def __new__(mcls, name, bases, ns, **kwargs):
        print("3. Meta.__new__, body keys:", [k for k in ns if not k.startswith("__")])
        return super().__new__(mcls, name, bases, ns)

    def __init__(cls, name, bases, ns, **kwargs):
        print("4. Meta.__init__")
        super().__init__(name, bases, ns)


class Base:
    def __init_subclass__(cls, **kwargs):
        print("   __init_subclass__ (inside type.__new__)")


class Model(Base, metaclass=Meta):
    print("2. class body runs")
    field = 1
```

```text
1. __prepare__ -> namespace
2. class body runs
3. Meta.__new__, body keys: ['field']
   __init_subclass__ (inside type.__new__)
4. Meta.__init__
```

Almost everything metaclasses used to be written for is now done more simply:

```python
class Plugin:
    plugins: dict[str, type] = {}

    def __init_subclass__(cls, /, key: str | None = None, **kwargs) -> None:
        super().__init_subclass__(**kwargs)
        Plugin.plugins[key or cls.__name__.lower()] = cls


class CsvExport(Plugin, key="csv"):
    pass


class JsonExport(Plugin):
    pass


print(Plugin.plugins)
```

```text
{'csv': <class '__main__.CsvExport'>, 'jsonexport': <class '__main__.JsonExport'>}
```

| Task | Simple tool |
|---|---|
| Registering subclasses, checking the definition | `__init_subclass__` |
| The attribute name for a descriptor | `__set_name__` |
| Changing a class after creation | a class decorator (`@dataclass`) |
| Generic classes | `__class_getitem__`, the `class C[T]` syntax |

Metaclasses remain for ORM-like DSLs, `abc.ABCMeta`, `enum.EnumType` and changing the behavior of `isinstance`. Classes with different metaclasses cannot be mixed in inheritance without a common metaclass subclass.

### Immortal objects and interning

```python
import sys

print(sys.getrefcount(None) > 1_000_000, sys._is_immortal(None), sys._is_immortal(object()))
```

```text
True True False
```

Since Python 3.12 (PEP 683) `None`, `True`, `False`, small integers, the empty tuple and other objects are **immortal**: their reference count never changes. `sys._is_immortal` is an internal function for diagnostics.

```python
import sys

a = "hello_world"
b = "".join(["hello", "_", "world"])          # built at run time
print(a == b, a is b, a is sys.intern(b))
```

```text
True False True
```

Identifier strings and literals in code are interned by the compiler; strings built at run time are not. `sys.intern` does it explicitly (saving memory and making dict key comparisons fast). That is why `is` for strings and numbers is a mistake: the result depends on the implementation.

### Bytecode

```python
import dis


def increment(counter: dict, key: str) -> None:
    counter[key] += 1


dis.dis(increment)
```

```text
  4           RESUME                   0

  5           LOAD_FAST_BORROW_LOAD_FAST_BORROW 1 (counter, key)
              COPY                     2
              COPY                     2
              BINARY_OP               26 ([])
              LOAD_SMALL_INT           1
              BINARY_OP               13 (+=)
              SWAP                     3
              SWAP                     2
              STORE_SUBSCR
              LOAD_COMMON_CONSTANT     7 (None)
              RETURN_VALUE
```

`d[k] += 1` is several instructions: a load, a `BINARY_OP` subscript, the addition, `STORE_SUBSCR`. A thread can switch between them — that is why the operation is not atomic ([15 · Threads and processes](../15-concurrency/expert.en.md#atomicity-of-operations)). The instruction set changes from version to version.

## Gotchas

### getsizeof is shallow

```python
import sys

print(sys.getsizeof(0), sys.getsizeof(2**100), sys.getsizeof([]), sys.getsizeof([1, 2, 3]))
nested = [[0] * 1000]
print(sys.getsizeof(nested) < sys.getsizeof(nested[0]))   # getsizeof is shallow
```

```text
28 40 56 88
True
```

`sys.getsizeof` counts only the object itself. The size of a whole structure needs a traversal of references or `tracemalloc` ([18 · Performance](../18-performance/overview.en.md)).

### __slots__ and inheritance

```python
class Base:
    pass


class Child(Base):
    __slots__ = ("x",)


c = Child()
c.y = 1                      # works: Base has no __slots__, so Child still has __dict__
print(hasattr(c, "__dict__"), c.__dict__)
```

```text
True {'y': 1}
```

`__slots__` saves memory only if `__slots__` are declared in **all** classes of the hierarchy.

### Recursion in __getattr__

```python
class Cache:
    def __getattr__(self, name):
        return self.data[name]       # self.data is missing -> __getattr__("data") -> ...


try:
    Cache().anything
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

If the `data` attribute is missing (for example, after `pickle` or in `__new__` without `__init__`), `self.data` inside `__getattr__` calls `__getattr__` again.

### More

- A `property` without a setter is a data descriptor: you cannot assign an attribute with the same name on the instance, even via `obj.x = …`.
- `cached_property` does not work with `__slots__` without `__dict__`.
- `__del__` in cycles is called by the collector in an undefined order; at interpreter shutdown the module's global names may already be `None`.
- `id()` is unique only among objects alive at the same time: after freeing, the address is reused.

## Trade-offs and alternatives

- **A descriptor, `property` or validation in a library**: for data models Pydantic or attrs are more convenient than your own descriptors.
- **A metaclass or `__init_subclass__`/a decorator**: a metaclass is the most powerful and the most "contagious" (inherited by all subclasses, conflicts with other metaclasses).
- **`__slots__` or a dataclass/NamedTuple**: `@dataclass(slots=True)` gives the savings without manual code; tuples and NumPy arrays — for very large volumes.
- **Reference counting or a tracing GC**: CPython frees memory deterministically (handy for resources) but pays for updating the counters; PyPy uses a tracing collector, and `__del__` is called later there.

## Interview questions

<details><summary>1. How does `is` differ from `==`?</summary>

`is` compares object identity (the same object in memory), `==` calls `__eq__` and compares values. `is` is used for singletons: `None`, `True`, `False`, sentinel objects.

→ [basics](basics.en.md#objects-and-references)

</details>

<details><summary>2. How does CPython free memory?</summary>

Reference counting frees an object immediately when no references remain; the cyclic garbage collector (`gc`) finds unreachable cycles. The collector is generational: young objects are checked more often.

→ [advanced](advanced.en.md#cycles-and-gc)

</details>

<details><summary>3. When is `__getattr__` called?</summary>

Only when normal attribute lookup fails to find it. `__getattribute__` is called on every access.

→ [basics](basics.en.md#getattr-and-__getattr__)

</details>

<details><summary>4. What is a descriptor?</summary>

An object with `__get__`, `__set__` or `__delete__` methods stored as a class attribute. `property`, methods, `classmethod`, `staticmethod` and `__slots__` all work through descriptors.

→ [advanced](advanced.en.md#descriptors)

</details>

<details><summary>5. How does a data descriptor differ from a non-data descriptor?</summary>

A data descriptor has `__set__` or `__delete__`: it takes priority over the instance dict. A non-data descriptor has only `__get__`: the instance dict overrides it.

→ [expert](expert.en.md#attribute-lookup-order)

</details>

<details><summary>6. Why `__slots__`?</summary>

Attributes are stored in fixed slots instead of `__dict__`: less memory, slightly faster access, no new attributes can be added. Useful for millions of small objects.

→ [advanced](advanced.en.md#__slots__)

</details>

<details><summary>7. What is a metaclass?</summary>

The class of a class: `type` by default. A metaclass controls class creation (`__new__`, `__prepare__`) and instance creation (`__call__`). Usually `__init_subclass__` or a class decorator is enough.

→ [expert](expert.en.md#metaclasses)

</details>

<details><summary>8. How does a method get `self`?</summary>

A function is a non-data descriptor: `obj.method` calls `function.__get__(obj, type)` and gets a bound method with `__self__ = obj`.

→ [expert](expert.en.md#functions-and-methods)

</details>

<details><summary>9. Why weak references?</summary>

They do not keep the object alive: caches (`WeakValueDictionary`), observers, parent ← child back references — without memory leaks and without cycles.

→ [advanced](advanced.en.md#weak-references)

</details>

<details><summary>10. Can you rely on `__del__`?</summary>

No: when it is called is not guaranteed (cycles, other Python implementations, interpreter shutdown). Resources are released with context managers.

→ [basics](basics.en.md#reference-counting)

</details>

<details><summary>11. What are immortal objects?</summary>

Objects (`None`, `True`, small integers and others) whose reference count never changes (PEP 683, Python 3.12+). This removes writes to shared memory and is needed for free threading and subinterpreters.

→ [expert](expert.en.md#immortal-objects-and-interning)

</details>

<details><summary>12. Why is `sys.getsizeof` of a list small for a big nested structure?</summary>

`getsizeof` counts only the object itself (an array of pointers), not the objects it refers to.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [05 · OOP: expert theory](../05-oop/expert.en.md)
- [C#: reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)

## Sources

- [Data model: Invoking descriptors](https://docs.python.org/3/reference/datamodel.html#invoking-descriptors)
- [Data model: Metaclasses](https://docs.python.org/3/reference/datamodel.html#metaclasses)
- [Data model: Customizing class creation](https://docs.python.org/3/reference/datamodel.html#customizing-class-creation)
- [Descriptor Guide: Functions and methods](https://docs.python.org/3/howto/descriptor.html#functions-and-methods)
- [PEP 683: Immortal Objects](https://peps.python.org/pep-0683/)
- [sys.intern](https://docs.python.org/3/library/sys.html#sys.intern)
- [dis](https://docs.python.org/3/library/dis.html)
- [PEP 562: Module __getattr__ and __dir__](https://peps.python.org/pep-0562/)
