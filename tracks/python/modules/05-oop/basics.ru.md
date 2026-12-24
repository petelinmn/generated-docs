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
updated: 2026-12-24
---

# ООП: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Управление потоком и функции](../03-control-flow-and-functions/overview.ru.md), [04 · Модули и пакеты](../04-modules-and-packages/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В магазине из прошлых модулей цена, количество и название товара лежат в разных переменных и словарях, а правила работы с ними — в отдельных функциях. Пока данных мало, это работает. Когда у заказа появляются позиции, скидка, итог и проверки («количество не отрицательное»), данные и правила нужно держать вместе: так проще не забыть проверку и не передать функции чужую структуру. Для этого служат **классы**: шаблоны объектов, которые связывают данные (атрибуты) с поведением (методами).

К концу модуля читатель умеет:

- объявлять класс, создавать объекты и пользоваться `self`, `__init__`, `__repr__`;
- различать атрибуты класса и экземпляра;
- применять наследование, `super()` и полиморфизм и понимать, когда лучше композиция;
- использовать `@property`, `@classmethod`, `@staticmethod` и `@dataclass`.

## Как устроены классы

Аналогия: класс — чертёж, объект — изделие по чертежу. По чертежу «Товар» делают много изделий; у каждого свои значения (название, цена), но одно устройство и набор операций. Наследование — чертёж «Электротовар», уточняющий «Товар».

```mermaid
classDiagram
    class Shape {
        +name
        +area()
        +describe()
    }
    class Rectangle {
        +w
        +h
        +area()
    }
    class Square
    Shape <|-- Rectangle
    Rectangle <|-- Square
```

Три понятия:

- **Атрибут** — значение, прикреплённое к объекту (`acc.balance`); **метод** — функция, определённая в классе и вызываемая через объект.
- **Экземпляр** — конкретный объект, созданный вызовом класса: `Account("Ann")`.
- **Инкапсуляция** — идея, что состояние объекта меняют через его методы, которые следят за правилами (баланс не уходит в минус). В Python она держится на соглашениях, а не на запретах: имя с подчёркиванием означает «внутреннее».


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

## Приватность по соглашению

В Python нет модификаторов `private` и `public`. Вместо них действуют договорённости об именах:

```python
class Account:
    def __init__(self, balance):
        self._balance = balance      # internal by convention
        self.__secret = "x"          # name-mangled


acc = Account(10)
print(acc._balance)
try:
    acc.__secret
except AttributeError as e:
    print("AttributeError:", e)
print(sorted(k for k in vars(acc)))
print(acc._Account__secret)
```

```text
10
AttributeError: 'Account' object has no attribute '__secret'
['_Account__secret', '_balance']
x
```

### Разбор

- Одно подчёркивание (`_balance`) — просьба к читателю кода: это внутренняя деталь, не опирайтесь на неё. Интерпретатор доступ не блокирует, поэтому `acc._balance` работает.
- Два подчёркивания в начале (`__secret`) включают **искажение имени** (name mangling): внутри класса `Account` имя превращается в `_Account__secret`. Это защита от случайного конфликта имён в подклассах, а не от доступа: `acc._Account__secret` по-прежнему читается.
- Правило для начинающих: пользуйтесь одним подчёркиванием для внутренних атрибутов, а проверки при присвоении добавляйте через `@property` (см. выше). Двойное подчёркивание нужно редко.

## Как находить классы

Новичок часто начинает с вопроса «какие классы нужны?», но надёжнее идти от задачи. Три шага:

1. Выписать существительные из описания задачи: заказ, позиция, товар, скидка, покупатель. Это кандидаты в классы или в поля.
2. Для каждого кандидата спросить, есть ли у него **собственное поведение или правила**. Если нет — это, скорее всего, поле (`customer_name` — строка, а не класс) или запись (`dataclass`).
3. Выписать глаголы: «добавить позицию», «применить скидку», «посчитать итог». Каждый глагол — метод того объекта, чьи данные ему нужны.

Признак удачного разбиения — методы класса в основном работают с его же атрибутами. Если метод почти всё время обращается к данным другого объекта, он, вероятно, стоит не в том классе. Признак неудачного — класс, в названии которого есть `Manager`, `Helper`, `Utils`: он обычно собирает несвязанные функции, и тогда проще оставить их функциями модуля.

Ещё один ориентир — размер. Класс, который пришлось бы описывать словом «и» («хранит заказ **и** шлёт письма **и** печатает отчёт»), стоит разделить: каждый класс отвечает за одну вещь.

## Сценарий: заказ магазина

Задача: описать позиции заказа и скидку и посчитать итог. Три варианта представления данных:

| Вариант | Пример | Плюсы | Минусы |
|---|---|---|---|
| словарь | `{"name": "mouse", "price": 12.5}` | быстро, без объявлений | опечатка в ключе обнаруживается только при выполнении, нет методов |
| `@dataclass` | `Item("mouse", 12.5)` | поля описаны, `__repr__` и `__eq__` готовы | нет скрытого состояния и сложных правил |
| обычный класс | `class Order: ...` | любые правила и инварианты | больше кода |

Решение для магазина: позиция — dataclass, заказ — dataclass с методами, скидка — отдельная иерархия.

```python
from dataclasses import dataclass, field


@dataclass
class Item:
    name: str
    price: float
    qty: int = 1

    def total(self) -> float:
        return self.price * self.qty


class Discount:
    def apply(self, amount: float) -> float:
        return amount


class Percent(Discount):
    def __init__(self, p: float) -> None:
        self.p = p

    def apply(self, amount: float) -> float:
        return amount * (1 - self.p / 100)


class Fixed(Discount):
    def __init__(self, v: float) -> None:
        self.v = v

    def apply(self, amount: float) -> float:
        return max(amount - self.v, 0)


@dataclass
class Order:
    items: list[Item] = field(default_factory=list)
    discount: Discount = field(default_factory=Discount)

    def add(self, item: Item) -> None:
        self.items.append(item)

    def total(self) -> float:
        return round(self.discount.apply(sum(i.total() for i in self.items)), 2)


o = Order()
o.add(Item("mouse", 12.5, 2))
o.add(Item("cable", 3.0))
print(o.total())
o.discount = Percent(10)
print(o.total())
o.discount = Fixed(5)
print(o.total())

rec = {"name": "mouse", "price": 12.5}
it = Item("mouse", 12.5)
try:
    rec["nmae"]
except KeyError as e:
    print("dict KeyError:", e)
try:
    it.nmae
except AttributeError as e:
    print("AttributeError:", e)
```

```text
28.0
25.2
23.0
dict KeyError: 'nmae'
AttributeError: 'Item' object has no attribute 'nmae'
```

### Разбор

- Итог без скидки: `12.5 × 2 + 3.0 = 28.0`. `Order.total` не знает, какая скидка действует: он вызывает `self.discount.apply(...)`, а нужная версия выбирается по типу объекта — **полиморфизм**.
- `Percent(10)` даёт `28.0 × 0.9 = 25.2`, `Fixed(5)` — `28.0 − 5 = 23.0`. Новый вид скидки добавляется новым классом, без изменения `Order`.
- Скидка здесь **композиция**: заказ _содержит_ объект скидки, а не _является_ им. Заказ можно переключить с одной скидки на другую во время работы — наследование так не умеет. Правило: наследование для отношения «является» (`Square` является `Rectangle`), композиция для «имеет» (`Order` имеет `Discount`).
- Опечатка `nmae` в словаре и в dataclass выдаёт ошибку обоим, но редакторы и анализаторы типов ловят её в атрибуте ещё до запуска, а в строковом ключе словаря — нет.

## Когда что использовать

| Ситуация | Выбор | Почему |
|---|---|---|
| запись с несколькими полями, без сложных правил | `@dataclass` | меньше кода, готовые `__repr__` и `__eq__` |
| нужны проверки и инварианты | класс с `@property` | валидация при присвоении |
| несколько реализаций одного действия | базовый класс и подклассы | полиморфизм |
| поведение меняется во время работы | композиция | объект подменяется |
| одна операция без состояния | функция | класс не нужен |
| данные из JSON, которые не знаешь заранее | словарь | гибкость |

Сравнение с другими языками: в [C#](../../../csharp/modules/04-oop-basics/basics.ru.md) члены класса объявляются с модификаторами доступа (`private`, `public`) и проверяются компилятором, а в Python закрытость — соглашение. Многократное наследование в Python разрешено, в C# классы наследуют только от одного родителя (интерфейсов — несколько).

## Попробуйте сами

1. Добавьте в `Item` проверку «количество не меньше 1» так, чтобы `Item("pen", 1.0, 0)` выбрасывал `ValueError`. Какой способ подходит для dataclass?
2. Что выведет `print(Order().total())` и почему список `items` у двух разных заказов не общий?
3. Создайте класс `Tiered(Discount)`: 5 % от суммы больше 20, иначе без скидки. Нужно ли менять `Order`?
4. Что произойдёт, если в подклассе с собственным `__init__` не вызвать `super().__init__()`?

<details>
<summary>Ответы</summary>

1. Метод `__post_init__(self)`: dataclass вызывает его после `__init__`, и там можно проверить поля и выбросить `ValueError`.
2. `0`: сумма пустой последовательности — `0`, скидка по умолчанию ничего не меняет. Список не общий, потому что `field(default_factory=list)` создаёт новый список для каждого объекта.
3. Нет: достаточно метода `apply`; `Order` работает с любым объектом, у которого он есть.
4. Атрибуты родителя не будут созданы, и методы, которые их используют, упадут с `AttributeError`.

</details>

## Частые ошибки

- Забыть `self` в параметрах метода или при обращении к атрибуту.
- Изменяемый объект (список, словарь) как атрибут класса или значение по умолчанию.
- Не вызвать `super().__init__()` в подклассе.
- Геттеры и сеттеры «как в Java» вместо атрибутов и `@property`.
- Класс там, где достаточно функции.

## Итоги

- Класс связывает данные и поведение; `self` — сам объект, `__init__` инициализирует, `__repr__` описывает для разработчика.
- Атрибут класса общий для всех экземпляров, присваивание через экземпляр создаёт собственный атрибут.
- Наследование выражает «является», композиция — «имеет»; полиморфизм позволяет не знать конкретный подкласс.
- `@property` заменяет геттеры и сеттеры, `@classmethod` создаёт альтернативные конструкторы, `@dataclass` убирает шаблонный код записей.

**Дальше:** методы проверяют правила и бросают `ValueError`, но что происходит с ошибкой дальше? [Следующий модуль](../06-exceptions-and-context-managers/basics.ru.md) объясняет исключения: как их перехватывать, создавать свои и гарантированно освобождать ресурсы.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): dunder-методы, MRO, ABC, dataclasses, Enum
- [C#: основы ООП](../../../csharp/modules/04-oop-basics/basics.ru.md) — сравните свойства и конструкторы

## Источники

- [Python Tutorial: Classes](https://docs.python.org/3/tutorial/classes.html)
- [Built-in functions: property, classmethod, staticmethod](https://docs.python.org/3/library/functions.html#property)
- [dataclasses](https://docs.python.org/3/library/dataclasses.html)
