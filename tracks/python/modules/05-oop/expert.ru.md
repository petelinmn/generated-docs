---
title: "ООП: экспертная теория"
lang: ru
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

# ООП: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

| Категория | Методы |
|---|---|
| Создание и представление | `__new__`, `__init__`, `__del__`, `__repr__`, `__str__`, `__format__`, `__bytes__` |
| Сравнение и хэш | `__eq__`, `__ne__`, `__lt__`, `__le__`, `__gt__`, `__ge__`, `__hash__`, `__bool__` |
| Контейнеры | `__len__`, `__getitem__`, `__setitem__`, `__delitem__`, `__contains__`, `__iter__`, `__reversed__`, `__missing__` (у подклассов `dict`) |
| Арифметика | `__add__`, `__sub__`, `__mul__`, `__matmul__`, `__truediv__`, `__floordiv__`, `__mod__`, `__pow__`, `__neg__`, `__abs__`; отражённые `__r*__`, на месте `__i*__` |
| Атрибуты | `__getattr__`, `__getattribute__`, `__setattr__`, `__delattr__`, `__dir__` |
| Вызов и контекст | `__call__`, `__enter__`, `__exit__`, `__aenter__`, `__aexit__` |
| Классы | `__init_subclass__`, `__class_getitem__`, `__set_name__`, `__instancecheck__`, `__subclasscheck__` |

| Встроенная функция | Назначение |
|---|---|
| `isinstance(obj, cls)`, `issubclass(c, cls)` | проверка типа с учётом наследования и ABC |
| `type(obj)`, `type(name, bases, ns)` | тип объекта; создание класса |
| `vars(obj)`, `dir(obj)` | `__dict__`; все доступные имена |
| `getattr`, `setattr`, `hasattr`, `delattr` | доступ к атрибутам по имени |
| `super()` | прокси к следующему классу по MRO |

## Внутреннее устройство

- **Класс — объект** типа `type`. `class` выполняет тело как код, собирает пространство имён и вызывает `type(name, bases, namespace)`:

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

- **Поиск атрибута `obj.x`**: data-дескриптор в классе (например, `property`) → `__dict__` экземпляра → не-data дескриптор или атрибут класса (функции, атрибуты) по MRO → `__getattr__`, если определён:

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

- **Метод** — функция в классе; функции — не-data дескрипторы, их `__get__` при обращении через экземпляр создаёт связанный метод.
- **`super()` без аргументов** использует скрытую ячейку `__class__`, которую компилятор создаёт для методов, упоминающих `super`:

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

- Подробнее о дескрипторах, `__slots__` и метаклассах — в [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md).

## Подвохи

### Изменяемый атрибут класса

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

### __eq__ без __hash__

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

Определение `__eq__` без `__hash__` делает класс нехэшируемым. Либо добавьте `__hash__` по тем же неизменяемым полям, либо используйте `@dataclass(frozen=True)`.

### Изменяемое значение по умолчанию в dataclass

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

dataclass ловит `list`, `dict` и `set` по умолчанию сразу при создании класса. Другие изменяемые объекты он не распознает — используйте `default_factory`.

### Невозможный MRO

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

C3 требует, чтобы подкласс шёл раньше своих родителей и сохранялся порядок базовых классов. `class C(A, B)` при `B(A)` нарушает это — правильно `class C(B, A)`.

### NotImplemented и отражённые операции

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

Если `__add__` левого операнда возвращает `NotImplemented`, Python вызывает `__radd__` правого. `sum()` начинает с `0`, поэтому без `__radd__` сумма объектов падает. Возвращайте `NotImplemented`, а не поднимайте `TypeError` сами — иначе другой тип не получит шанса.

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

Регистрация и проверка подклассов без метакласса:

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

`typing.override` (Python 3.12+) помечает переопределение: проверяющий типы сообщит, если метода с таким именем у родителя нет (опечатка или переименование). Во время выполнения декоратор только ставит атрибут `__override__`:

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

## Компромиссы и альтернативы

- **Класс или функции**: класс оправдан, когда есть состояние и инварианты; иначе — модуль с функциями.
- **`@dataclass`, `NamedTuple`, `TypedDict`, `attrs`, Pydantic**: dataclass — стандарт для записей; `NamedTuple` — неизменяемый и распаковываемый; `TypedDict` — словари с типами; Pydantic — когда нужна валидация входных данных.
- **ABC или `Protocol`**: ABC требует наследования и проверяет реализацию при создании; `Protocol` — структурная типизация, проверяется инструментами.
- **Наследование или композиция**: наследование короче, композиция гибче и проще в тестах.

## Вопросы с собеседований

<details><summary>1. Чем атрибут класса отличается от атрибута экземпляра?</summary>

Атрибут класса хранится в `__dict__` класса и общий для всех экземпляров; атрибут экземпляра — в `__dict__` объекта. Присваивание `obj.x = …` создаёт атрибут экземпляра, который закрывает атрибут класса.

→ [basics](basics.ru.md#атрибуты-класса-и-экземпляра)

</details>

<details><summary>2. Зачем `super().__init__()`?</summary>

Чтобы родительский класс инициализировал свою часть объекта. При множественном наследовании `super()` вызывает следующий класс по MRO, а не обязательно прямого родителя.

→ [basics](basics.ru.md#наследование-и-super)

</details>

<details><summary>3. Чем `__repr__` отличается от `__str__`?</summary>

`__repr__` — однозначное представление для разработчика (используется в контейнерах и отладчике), `__str__` — читаемое для пользователя (`print`, `str`). Без `__str__` используется `__repr__`.

→ [basics](basics.ru.md#__repr__-и-__str__)

</details>

<details><summary>4. Когда использовать `@classmethod`, а когда `@staticmethod`?</summary>

`@classmethod` получает класс и подходит для альтернативных конструкторов, которые работают и в наследниках. `@staticmethod` — функция без доступа к классу и экземпляру, лежащая в пространстве имён класса.

→ [basics](basics.ru.md#classmethod-и-staticmethod)

</details>

<details><summary>5. Что такое MRO и как работает `super()`?</summary>

Method Resolution Order — линейный порядок поиска методов (алгоритм C3, `Class.__mro__`). `super()` ищет метод в классе, следующем за текущим в MRO объекта, — так работают кооперативные миксины.

→ [advanced](advanced.ru.md#mro-и-миксины)

</details>

<details><summary>6. Почему класс с `__eq__` без `__hash__` нельзя положить в set?</summary>

Определение `__eq__` устанавливает `__hash__ = None`: равные объекты обязаны иметь равные хэши, и Python не может это гарантировать за вас.

→ [expert](expert.ru.md#__eq__-без-__hash__)

</details>

<details><summary>7. Зачем возвращать `NotImplemented` из `__add__` или `__eq__`?</summary>

Это сигнал «не умею с этим типом»: Python попробует отражённый метод другого операнда (`__radd__`, `__eq__` другого), а если и он не справится — `TypeError` или сравнение по идентичности.

→ [expert](expert.ru.md#notimplemented-и-отражённые-операции)

</details>

<details><summary>8. Какую ошибку дают изменяемые атрибуты класса?</summary>

Список или словарь в атрибуте класса общий для всех экземпляров: добавление через один объект видно в другом. Изменяемое состояние создают в `__init__` или через `field(default_factory=…)`.

→ [expert](expert.ru.md#изменяемый-атрибут-класса)

</details>

<details><summary>9. Что дают `frozen=True`, `slots=True`, `order=True` у dataclass?</summary>

`frozen` запрещает присваивание полей и делает объект хэшируемым; `slots` создаёт `__slots__` (меньше памяти, нет `__dict__`); `order` генерирует `<`, `<=`, `>`, `>=` по полям.

→ [advanced](advanced.ru.md#dataclasses-в-деталях)

</details>

<details><summary>10. Что такое name mangling?</summary>

Атрибут `self.__x` внутри класса `A` хранится как `_A__x`. Это защита от случайных конфликтов имён в наследниках, а не приватность.

→ [expert](expert.ru.md#name-mangling)

</details>

<details><summary>11. Когда композиция лучше наследования?</summary>

Когда отношение «имеет», а не «является»: композицию проще менять и тестировать, она не тянет чужой интерфейс и хрупкую иерархию.

→ [advanced](advanced.ru.md#композиция-вместо-наследования)

</details>

<details><summary>12. Что делает `__init_subclass__`?</summary>

Вызывается при создании подкласса и позволяет зарегистрировать или проверить его без метакласса — например, реестр плагинов.

→ [expert](expert.ru.md#__init_subclass__)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md)
- [Паттерны и идиомы языков](../../../software-design/modules/13-patterns-and-language-idioms/overview.ru.md)

## Источники

- [Data model](https://docs.python.org/3/reference/datamodel.html)
- [Descriptor HowTo Guide](https://docs.python.org/3/howto/descriptor.html)
- [The Python 2.3 Method Resolution Order](https://docs.python.org/3/howto/mro.html)
- [typing.override](https://docs.python.org/3/library/typing.html#typing.override)
- [dataclasses: mutable default values](https://docs.python.org/3/library/dataclasses.html#mutable-default-values)
