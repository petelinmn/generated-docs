---
title: "ООП: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 05-oop
part: 1
tags: [oop,classes,inheritance,mro,dunder-methods,dataclasses,abc,enum,composition]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# ООП: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [03 · Управление потоком и функции](../03-control-flow-and-functions/basics.ru.md). Все примеры запускались на Python 3.15.2.

## Классы и объекты

```python
class Account:
    """A bank account with an owner and a balance."""

    def __init__(self, owner: str, balance: float = 0.0) -> None:
        self.owner = owner      # instance attributes
        self.balance = balance

    def deposit(self, amount: float) -> None:
        if amount <= 0:
            raise ValueError("amount must be positive")
        self.balance += amount


acc = Account("Ann")
acc.deposit(100)
acc.deposit(50)
print(acc.owner, acc.balance)
print(type(acc).__name__, isinstance(acc, Account))
print(Account.deposit is acc.deposit, acc.deposit.__self__ is acc)
```

```text
Ann 150.0
Account True
False True
```

- `class Account:` создаёт объект-класс; вызов `Account("Ann")` создаёт экземпляр и вызывает `__init__`.
- `self` — сам экземпляр; Python передаёт его автоматически: `acc.deposit(100)` — это `Account.deposit(acc, 100)`.
- `Account.deposit` — обычная функция, а `acc.deposit` — **связанный метод**: функция плюс объект (`__self__`). Поэтому это разные объекты, и `is` даёт `False`.

## Атрибуты класса и экземпляра

```python
class Counter:
    created = 0                 # class attribute: one for all instances

    def __init__(self, name: str) -> None:
        self.name = name
        Counter.created += 1


a, b = Counter("a"), Counter("b")
print(Counter.created, a.created, b.created)
a.created = 100                 # creates an instance attribute that hides the class one
print(Counter.created, a.created, b.created)
print(a.__dict__, "created" in vars(Counter))
```

```text
2 2 2
2 100 2
{'name': 'a', 'created': 100} True
```

Чтение `a.created` ищет сначала в экземпляре, потом в классе. Присваивание `a.created = 100` всегда пишет в экземпляр и закрывает атрибут класса только для `a`.

## __repr__ и __str__

```python
class Point:
    def __init__(self, x: float, y: float) -> None:
        self.x, self.y = x, y

    def __repr__(self) -> str:          # for developers: unambiguous
        return f"Point(x={self.x}, y={self.y})"

    def __str__(self) -> str:           # for users: readable
        return f"({self.x}, {self.y})"


p = Point(1, 2)
print(p)
print(repr(p))
print([p])                              # containers use repr
print(f"{p!r} {p}")
```

```text
(1, 2)
Point(x=1, y=2)
[Point(x=1, y=2)]
Point(x=1, y=2) (1, 2)
```

Определяйте хотя бы `__repr__`: он используется в списках, логах и отладчике. Хороший `__repr__` похож на выражение, создающее такой же объект.

## Наследование и super

```python
class Shape:
    def __init__(self, name: str) -> None:
        self.name = name

    def area(self) -> float:
        raise NotImplementedError

    def describe(self) -> str:
        return f"{self.name}: area {self.area():.2f}"


class Rectangle(Shape):
    def __init__(self, w: float, h: float) -> None:
        super().__init__("rectangle")   # let the parent initialize its part
        self.w, self.h = w, h

    def area(self) -> float:
        return self.w * self.h


class Square(Rectangle):
    def __init__(self, side: float) -> None:
        super().__init__(side, side)
        self.name = "square"


for s in (Rectangle(2, 3), Square(4)):
    print(s.describe())
print(isinstance(Square(1), Shape), issubclass(Square, Rectangle))
print([c.__name__ for c in Square.__mro__])
```

```text
rectangle: area 6.00
square: area 16.00
True True
['Square', 'Rectangle', 'Shape', 'object']
```

- Подкласс получает методы родителя и может их переопределить (`area`).
- `super().__init__(…)` вызывает инициализацию родителя — без неё у объекта не будет атрибутов родителя.
- `describe` из `Shape` вызывает `self.area()` и получает версию подкласса — это **полиморфизм**.
- `__mro__` — порядок поиска методов: от класса к `object`.

## Свойства: @property

```python
class Temperature:
    def __init__(self, celsius: float) -> None:
        self.celsius = celsius          # goes through the setter below

    @property
    def celsius(self) -> float:
        return self._celsius

    @celsius.setter
    def celsius(self, value: float) -> None:
        if value < -273.15:
            raise ValueError("below absolute zero")
        self._celsius = value

    @property
    def fahrenheit(self) -> float:      # computed, read-only
        return self._celsius * 9 / 5 + 32


t = Temperature(25)
print(t.celsius, t.fahrenheit)
t.celsius = 30
print(t.fahrenheit)
try:
    t.fahrenheit = 0
except AttributeError as e:
    print("AttributeError:", e)
try:
    Temperature(-300)
except ValueError as e:
    print("ValueError:", e)
```

```text
25 77.0
86.0
AttributeError: property 'fahrenheit' of 'Temperature' object has no setter
ValueError: below absolute zero
```

Начинайте с обычных атрибутов. Если позже понадобится проверка или вычисление, замените атрибут на `@property` — код, который читает `t.celsius`, менять не придётся. Имя с подчёркиванием (`_celsius`) — соглашение «внутреннее».

## classmethod и staticmethod

```python
from datetime import date


class Person:
    def __init__(self, name: str, born: int) -> None:
        self.name, self.born = name, born

    @classmethod
    def from_string(cls, text: str) -> "Person":     # an alternative constructor
        name, born = text.split(",")
        return cls(name.strip(), int(born))

    @staticmethod
    def is_adult_year(born: int, today: int) -> bool:  # no self/cls: just a function in the class namespace
        return today - born >= 18

    def age(self, today: date) -> int:
        return today.year - self.born


p = Person.from_string("Ann, 1990")
print(p.name, p.age(date(2026, 12, 4)))
print(Person.is_adult_year(2010, 2026))
```

```text
Ann 36
False
```

| Декоратор | Первый параметр | Типичное применение |
|---|---|---|
| (нет) | `self` — экземпляр | обычные методы |
| `@classmethod` | `cls` — класс | альтернативные конструкторы, фабрики |
| `@staticmethod` | нет | вспомогательная функция, логически связанная с классом |

## Dataclasses

Классы-записи без шаблонного кода: `@dataclass` генерирует `__init__`, `__repr__` и `__eq__` по аннотированным полям:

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

Изменяемые значения по умолчанию задают через `field(default_factory=list)`: у каждого объекта свой список.

## Частые ошибки

- Забыть `self` в параметрах метода или при обращении к атрибуту.
- Изменяемый объект (список, словарь) как атрибут класса или значение по умолчанию.
- Не вызвать `super().__init__()` в подклассе.
- Геттеры и сеттеры «как в Java» вместо атрибутов и `@property`.
- Класс там, где достаточно функции.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): dunder-методы, MRO, ABC, dataclasses, Enum
- [C#: основы ООП](../../../csharp/modules/04-oop-basics/basics.ru.md) — сравните свойства и конструкторы

## Источники

- [Python Tutorial: Classes](https://docs.python.org/3/tutorial/classes.html)
- [Built-in functions: property, classmethod, staticmethod](https://docs.python.org/3/library/functions.html#property)
- [dataclasses](https://docs.python.org/3/library/dataclasses.html)
