---
title: "ООП: продвинутая теория"
lang: ru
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

# ООП: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2.

## Dunder-методы

Специальные методы с двойным подчёркиванием подключают объект к синтаксису: `len(x)`, `x[i]`, `in`, `for`, `+`, `bool(x)`:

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

| Синтаксис | Метод |
|---|---|
| `len(x)` | `__len__` |
| `x[i]`, `x[a:b]` | `__getitem__` (срез передаётся как `slice`) |
| `x[i] = v`, `del x[i]` | `__setitem__`, `__delitem__` |
| `v in x` | `__contains__` (иначе — перебор через `__iter__` или `__getitem__`) |
| `for v in x` | `__iter__` (иначе — `__getitem__` с 0 до `IndexError`) |
| `x + y`, `x * y` | `__add__`, `__mul__` … и отражённые `__radd__` … |
| `x += y` | `__iadd__` (иначе — `__add__` и новое присваивание) |
| `bool(x)`, `if x` | `__bool__`, иначе `__len__` |
| `x == y`, `x < y` | `__eq__`, `__lt__` … |
| `hash(x)` | `__hash__` |
| `x()` | `__call__` |
| `with x` | `__enter__`, `__exit__` |

`Playlist` поддерживает итерацию без `__iter__`: Python перебирает `__getitem__(0)`, `__getitem__(1)`… до `IndexError`.

## Сравнение и хэширование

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

- `__eq__` возвращает `NotImplemented` для чужих типов — тогда `Version("1.0") == "1.0"` даёт `False`, а не исключение.
- `@total_ordering` достраивает `<=`, `>`, `>=` по `__eq__` и `__lt__`.
- Равные объекты обязаны иметь равные хэши: `__hash__` считают по тем же полям, что и `__eq__`. Хэшируемый объект не должен менять эти поля.

## MRO и миксины

При множественном наследовании Python выстраивает **MRO** — линейный порядок классов (алгоритм C3). `super()` вызывает следующий класс в MRO объекта:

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

`super()` в `LoggingMixin` вызвал не `Base`, а `ValidationMixin` — следующий класс в MRO `Model`. Поэтому каждый метод в цепочке вызывает `super()` и принимает совместимые аргументы: это **кооперативное** наследование. Миксин — небольшой класс с одной возможностью, который подмешивают к основному.

## Абстрактные классы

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

ABC задаёт интерфейс: экземпляр нельзя создать, пока не реализованы все `@abstractmethod`. Ошибка появляется при создании объекта, а не при вызове метода. Для структурной типизации без наследования есть `typing.Protocol` ([09 · Аннотации типов](../09-type-hints/overview.ru.md)).

## Dataclasses в деталях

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

| Параметр `@dataclass` | Что делает |
|---|---|
| `frozen=True` | запрет присваивания полей, `__hash__` по полям |
| `slots=True` | `__slots__`: нет `__dict__`, меньше памяти, быстрее доступ |
| `order=True` | `<`, `<=`, `>`, `>=` по кортежу полей |
| `kw_only=True` | все поля только именованные |
| `eq=False` | не генерировать `__eq__` |

| `field(...)` | Что делает |
|---|---|
| `default_factory=list` | новое значение по умолчанию для каждого объекта |
| `repr=False` | поле не попадает в `__repr__` |
| `compare=False` | поле не участвует в `==` и сортировке |
| `init=False` | поле не принимается в `__init__` |

`__post_init__` проверяет инварианты после сгенерированного `__init__`; `replace()` создаёт изменённую копию, `asdict()` — словарь (рекурсивно).

## Композиция вместо наследования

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

Наследование связывает классы жёстко: подкласс зависит от деталей родителя и наследует весь его интерфейс. Композиция собирает объект из частей, которые можно подменить (например, в тестах). Правило: наследуйте для отношения «является» и общего контракта, в остальных случаях — делегируйте.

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

- `Enum` — фиксированный набор значений; сравнивают по `is`, доступ по имени `Status["NEW"]` и значению `Status(3)`.
- `StrEnum` — члены являются строками (удобно для JSON и БД), `IntFlag` — битовые флаги с `|` и `in`.
- `auto()` подбирает значения: числа с 1 для `Enum`, имя в нижнем регистре для `StrEnum`.

## Best practices

- `@dataclass` для данных; обычный класс — когда важно поведение и инварианты.
- `__repr__` у каждого класса предметной области.
- Наследование — неглубокое; для общего поведения — композиция и функции.
- Миксины кооперативные: `super()` в каждом методе цепочки.
- Неизменяемые значения — `frozen=True`; изменяемые объекты — без `__hash__`.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [C#: интерфейсы, структуры, записи](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md) — record и dataclass
- [Порождающие паттерны](../../../software-design/modules/03-creational-patterns/overview.ru.md)

## Источники

- [Data model: special method names](https://docs.python.org/3/reference/datamodel.html#special-method-names)
- [functools.total_ordering](https://docs.python.org/3/library/functools.html#functools.total_ordering)
- [The Python 2.3 Method Resolution Order](https://docs.python.org/3/howto/mro.html)
- [abc](https://docs.python.org/3/library/abc.html)
- [dataclasses](https://docs.python.org/3/library/dataclasses.html)
- [enum](https://docs.python.org/3/library/enum.html)
