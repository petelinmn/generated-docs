---
title: "OOP: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 05-oop
part: 1
tags: [oop,classes,inheritance,mro,dunder-methods,dataclasses,abc,enum,composition]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# OOP: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2.

## Dunder methods

Special methods with double underscores plug an object into the syntax: `len(x)`, `x[i]`, `in`, `for`, `+`, `bool(x)`:

```python
class Playlist:
    def __init__(self, *songs: str) -> None:
        self._songs = list(songs)

    def __len__(self) -> int:
        return len(self._songs)

    def __getitem__(self, index):           # indexing, slicing and iteration
        return self._songs[index]

    def __contains__(self, song: str) -> bool:
        return song in self._songs

    def __bool__(self) -> bool:
        return bool(self._songs)

    def __add__(self, other: "Playlist") -> "Playlist":
        if not isinstance(other, Playlist):
            return NotImplemented
        return Playlist(*self._songs, *other._songs)

    def __repr__(self) -> str:
        return f"Playlist{tuple(self._songs)}"


p = Playlist("intro", "solo") + Playlist("outro")
print(len(p), p[0], p[-1], p[:2])
print("solo" in p, list(p), bool(Playlist()))
print(p)
```

```text
3 intro outro ['intro', 'solo']
True ['intro', 'solo', 'outro'] False
Playlist('intro', 'solo', 'outro')
```

| Syntax | Method |
|---|---|
| `len(x)` | `__len__` |
| `x[i]`, `x[a:b]` | `__getitem__` (a slice is passed as a `slice`) |
| `x[i] = v`, `del x[i]` | `__setitem__`, `__delitem__` |
| `v in x` | `__contains__` (otherwise iteration via `__iter__` or `__getitem__`) |
| `for v in x` | `__iter__` (otherwise `__getitem__` from 0 until `IndexError`) |
| `x + y`, `x * y` | `__add__`, `__mul__` … and the reflected `__radd__` … |
| `x += y` | `__iadd__` (otherwise `__add__` and a new assignment) |
| `bool(x)`, `if x` | `__bool__`, otherwise `__len__` |
| `x == y`, `x < y` | `__eq__`, `__lt__` … |
| `hash(x)` | `__hash__` |
| `x()` | `__call__` |
| `with x` | `__enter__`, `__exit__` |

`Playlist` supports iteration without `__iter__`: Python walks `__getitem__(0)`, `__getitem__(1)`… until `IndexError`.

## Comparison and hashing

```python
from functools import total_ordering


@total_ordering
class Version:
    def __init__(self, text: str) -> None:
        self.parts = tuple(int(x) for x in text.split("."))

    def __eq__(self, other: object) -> bool:
        if not isinstance(other, Version):
            return NotImplemented
        return self.parts == other.parts

    def __lt__(self, other: "Version") -> bool:
        return self.parts < other.parts

    def __hash__(self) -> int:              # equal objects must have equal hashes
        return hash(self.parts)

    def __repr__(self) -> str:
        return "Version(" + ".".join(map(str, self.parts)) + ")"


vs = [Version("1.10.0"), Version("1.2.3"), Version("1.2.10")]
print(sorted(vs))
print(Version("2.0") >= Version("1.9"), Version("1.0") == Version("1.0"))
print(len({Version("1.0"), Version("1.0")}))
print(Version("1.0") == "1.0")
```

```text
[Version(1.2.3), Version(1.2.10), Version(1.10.0)]
True True
1
False
```

- `__eq__` returns `NotImplemented` for foreign types — then `Version("1.0") == "1.0"` gives `False` rather than an exception.
- `@total_ordering` fills in `<=`, `>`, `>=` from `__eq__` and `__lt__`.
- Equal objects must have equal hashes: `__hash__` is computed from the same fields as `__eq__`. A hashable object must not change those fields.

## The MRO and mixins

With multiple inheritance Python builds the **MRO** — a linear order of classes (the C3 algorithm). `super()` calls the next class in the object's MRO:

```python
class Base:
    def save(self) -> list[str]:
        return ["Base.save"]


class LoggingMixin(Base):
    def save(self) -> list[str]:
        return ["LoggingMixin.save"] + super().save()


class ValidationMixin(Base):
    def save(self) -> list[str]:
        return ["ValidationMixin.save"] + super().save()


class Model(LoggingMixin, ValidationMixin):
    def save(self) -> list[str]:
        return ["Model.save"] + super().save()


print([c.__name__ for c in Model.__mro__])
print(Model().save())
```

```text
['Model', 'LoggingMixin', 'ValidationMixin', 'Base', 'object']
['Model.save', 'LoggingMixin.save', 'ValidationMixin.save', 'Base.save']
```

`super()` in `LoggingMixin` called not `Base` but `ValidationMixin` — the next class in `Model`'s MRO. That is why every method in the chain calls `super()` and accepts compatible arguments: this is **cooperative** inheritance. A mixin is a small class with one capability that is mixed into the main one.

## Abstract classes

```python
from abc import ABC, abstractmethod


class Storage(ABC):
    @abstractmethod
    def read(self, key: str) -> str: ...

    @abstractmethod
    def write(self, key: str, value: str) -> None: ...

    def copy(self, src: str, dst: str) -> None:    # a template method using the abstract ones
        self.write(dst, self.read(src))


class MemoryStorage(Storage):
    def __init__(self) -> None:
        self.data: dict[str, str] = {}

    def read(self, key: str) -> str:
        return self.data[key]

    def write(self, key: str, value: str) -> None:
        self.data[key] = value


class Broken(Storage):
    def read(self, key: str) -> str:
        return ""


m = MemoryStorage()
m.write("a", "1")
m.copy("a", "b")
print(m.data)
try:
    Broken()
except TypeError as e:
    print("TypeError:", e)
```

```text
{'a': '1', 'b': '1'}
TypeError: Can't instantiate abstract class Broken without an implementation for abstract method 'write'
```

An ABC defines an interface: an instance cannot be created until all `@abstractmethod`s are implemented. The error appears when the object is created, not when the method is called. For structural typing without inheritance there is `typing.Protocol` ([09 · Type hints](../09-type-hints/overview.en.md)).

## Dataclasses in depth

```python
from dataclasses import FrozenInstanceError, asdict, dataclass, field, replace


@dataclass(frozen=True, slots=True, order=True)
class Money:
    amount: int                         # in cents
    currency: str = "USD"

    def __post_init__(self) -> None:
        if self.amount < 0:
            raise ValueError("negative amount")


@dataclass(kw_only=True)
class Order:
    id: int
    items: list[str] = field(default_factory=list)
    total: Money = field(default_factory=lambda: Money(0))
    note: str = field(default="", repr=False, compare=False)


m = Money(500)
print(m, replace(m, amount=700), Money(100) < Money(200))
try:
    m.amount = 1
except FrozenInstanceError as e:
    print("FrozenInstanceError:", e)
print(hash(m) == hash(Money(500)), hasattr(m, "__dict__"))

o = Order(id=7, items=["pen"], note="gift")
print(o)
print(asdict(o))
print(o == Order(id=7, items=["pen"]))
```

```text
Money(amount=500, currency='USD') Money(amount=700, currency='USD') True
FrozenInstanceError: cannot assign to field 'amount'
True False
Order(id=7, items=['pen'], total=Money(amount=0, currency='USD'))
{'id': 7, 'items': ['pen'], 'total': {'amount': 0, 'currency': 'USD'}, 'note': 'gift'}
True
```

| `@dataclass` parameter | What it does |
|---|---|
| `frozen=True` | forbids assigning fields, `__hash__` over the fields |
| `slots=True` | `__slots__`: no `__dict__`, less memory, faster access |
| `order=True` | `<`, `<=`, `>`, `>=` over the tuple of fields |
| `kw_only=True` | all fields are keyword-only |
| `eq=False` | do not generate `__eq__` |

| `field(...)` | What it does |
|---|---|
| `default_factory=list` | a new default value for each object |
| `repr=False` | the field is left out of `__repr__` |
| `compare=False` | the field does not take part in `==` and sorting |
| `init=False` | the field is not accepted in `__init__` |

`__post_init__` checks invariants after the generated `__init__`; `replace()` creates a modified copy, `asdict()` a dictionary (recursively).

## Composition over inheritance

```python
class Engine:
    def __init__(self, hp: int) -> None:
        self.hp = hp

    def start(self) -> str:
        return f"engine {self.hp} hp started"


class Radio:
    def play(self) -> str:
        return "radio on"


class Car:
    """A car HAS an engine and a radio; it is not an engine."""

    def __init__(self, engine: Engine, radio: Radio | None = None) -> None:
        self.engine = engine
        self.radio = radio

    def start(self) -> list[str]:
        events = [self.engine.start()]
        if self.radio:
            events.append(self.radio.play())
        return events


print(Car(Engine(150), Radio()).start())
print(Car(Engine(90)).start())
```

```text
['engine 150 hp started', 'radio on']
['engine 90 hp started']
```

Inheritance couples classes tightly: a subclass depends on the parent's details and inherits its whole interface. Composition assembles an object from parts that can be swapped (for example, in tests). The rule: inherit for an "is a" relation and a shared contract, otherwise delegate.

## Enum

```python
from enum import Enum, IntFlag, StrEnum, auto


class Status(Enum):
    NEW = auto()
    PAID = auto()
    SHIPPED = auto()

    def can_cancel(self) -> bool:
        return self is not Status.SHIPPED


class Color(StrEnum):
    RED = auto()
    GREEN = auto()


class Perm(IntFlag):
    READ = 4
    WRITE = 2
    EXEC = 1


s = Status.PAID
print(s, s.name, s.value, s.can_cancel())
print(Status["NEW"], Status(3), list(Status)[:2])
print(Color.RED == "red", Color.GREEN.upper())
rw = Perm.READ | Perm.WRITE
print(rw, Perm.WRITE in rw, int(rw))
```

```text
Status.PAID PAID 2 True
Status.NEW Status.SHIPPED [<Status.NEW: 1>, <Status.PAID: 2>]
True GREEN
6 True 6
```

- `Enum` is a fixed set of values; compare with `is`, access by name `Status["NEW"]` and by value `Status(3)`.
- `StrEnum` members are strings (handy for JSON and databases), `IntFlag` — bit flags with `|` and `in`.
- `auto()` picks values: numbers from 1 for `Enum`, the lower-case name for `StrEnum`.

## Best practices

- `@dataclass` for data; a regular class when behavior and invariants matter.
- A `__repr__` on every domain class.
- Shallow inheritance; for shared behavior — composition and functions.
- Cooperative mixins: `super()` in every method of the chain.
- Immutable values — `frozen=True`; mutable objects — without `__hash__`.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [C#: interfaces, structs, records](../../../csharp/modules/05-interfaces-structs-records/overview.en.md) — record and dataclass
- [Creational patterns](../../../software-design/modules/03-creational-patterns/overview.en.md)

## Sources

- [Data model: special method names](https://docs.python.org/3/reference/datamodel.html#special-method-names)
- [functools.total_ordering](https://docs.python.org/3/library/functools.html#functools.total_ordering)
- [The Python 2.3 Method Resolution Order](https://docs.python.org/3/howto/mro.html)
- [abc](https://docs.python.org/3/library/abc.html)
- [dataclasses](https://docs.python.org/3/library/dataclasses.html)
- [enum](https://docs.python.org/3/library/enum.html)
