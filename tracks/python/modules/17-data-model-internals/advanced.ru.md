---
title: "Модель данных и внутренности: продвинутая теория"
lang: ru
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

# Модель данных и внутренности: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2.

## Дескрипторы

Дескриптор — объект с `__get__`, `__set__` или `__delete__`, который лежит **атрибутом класса**. Тогда доступ к атрибуту экземпляра вызывает эти методы:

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

- `__set_name__(owner, name)` вызывается при создании класса и сообщает дескриптору имя атрибута.
- `__get__(obj, objtype)`: `obj is None`, если атрибут читают у класса.
- Значение хранится в экземпляре под другим именем (`_quantity`), иначе дескриптор вызовет сам себя.

`property` — готовый дескриптор:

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

`__slots__` убирает `__dict__` у экземпляров: атрибуты хранятся в фиксированных ячейках, и каждая ячейка — дескриптор `member_descriptor` в классе. Это экономит память на каждом объекте и запрещает новые атрибуты. С dataclasses — одним флагом:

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

`__getattribute__` перехватывает **каждое** чтение атрибута, включая методы, поэтому он дорогой и опасный: обращение к `self.x` внутри вызывает его снова. Используйте `super().__getattribute__` и предпочитайте `__getattr__`, если нужен только запасной вариант.

## Слабые ссылки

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

Слабая ссылка не увеличивает счётчик ссылок. `WeakValueDictionary`, `WeakKeyDictionary`, `WeakSet` и `weakref.finalize` позволяют строить кэши и реестры, которые не мешают освобождать объекты. Не всё поддерживает слабые ссылки: например, `int`, `str`, `list` — нет; классы со `__slots__` — только если в слотах есть `__weakref__`.

## Циклы и gc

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

Подсчёт ссылок не освобождает циклы: у каждого объекта цикла остаётся ссылка от соседа. Их находит циклический сборщик мусора:

```python
import gc

print(gc.isenabled(), gc.get_threshold(), len(gc.get_stats()))
print(gc.is_tracked(42), gc.is_tracked("text"), gc.is_tracked([]), gc.is_tracked({"a": 1}))
```

```text
True (2000, 10, 10) 3
False False True True
```

- В Python 3.15 сборщик поколенческий: три поколения, новые объекты проверяются чаще. (В 3.14.0–3.14.4 был инкрементальный сборщик; в 3.14.5 и 3.15 его откатили к поколенческому.)
- Сборщик следит только за контейнерами: числа и строки не могут создать цикл.
- `gc.collect()` запускает полную сборку и возвращает число найденных недостижимых объектов.
- `gc.disable()` иногда используют в коротких процессах ради скорости, `gc.freeze()` — перед `fork`, чтобы не копировать страницы памяти.

## Best practices

- `property` для одного атрибута, дескриптор — для повторяющейся логики в разных классах.
- `__slots__` — только где действительно много объектов, после измерения.
- Обратные ссылки (потомок → родитель) и кэши — через `weakref`.
- Ресурсы — через `with`, а не `__del__`.
- `__getattr__` для делегирования и прокси, `__getattribute__` — почти никогда.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [05 · ООП: dataclasses в деталях](../05-oop/advanced.ru.md#dataclasses-в-деталях)
- [C#: память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md)

## Источники

- [Descriptor Guide](https://docs.python.org/3/howto/descriptor.html)
- [Data model: __slots__](https://docs.python.org/3/reference/datamodel.html#slots)
- [Data model: __getattribute__](https://docs.python.org/3/reference/datamodel.html#object.__getattribute__)
- [weakref](https://docs.python.org/3/library/weakref.html)
- [gc](https://docs.python.org/3/library/gc.html)
- [Discussion: reverting the incremental GC in Python 3.14 and 3.15](https://discuss.python.org/t/reverting-the-incremental-gc-in-python-3-14-and-3-15/107014)
