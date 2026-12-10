---
title: "Модель данных и внутренности"
lang: ru
track: python
kind: module
doc: overview
slug: 17-data-model-internals
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Модель данных и внутренности

🌐 **Русский** · [English](overview.en.md)

> Как устроены объекты Python изнутри: ссылки и память, поиск атрибутов, дескрипторы, `__slots__`, метаклассы и сборщик мусора.

## Коротко

В Python всё — объект: у каждого есть идентичность, тип и значение. Переменные — это имена, ссылающиеся на объекты. CPython освобождает память подсчётом ссылок и дополнительно ищет циклы сборщиком мусора. Доступ к атрибуту `obj.x` — это алгоритм: словарь экземпляра, класс, **дескрипторы**. На дескрипторах построены `property`, методы и `__slots__`. Сами классы создаются **метаклассом** — по умолчанию `type`.

## Ключевые идеи

- Имена ссылаются на объекты; `is` — идентичность, `==` — равенство.
- Подсчёт ссылок + циклический `gc`; `__del__` ненадёжен.
- `__getattr__` — запасной вариант, `__getattribute__` — каждый доступ.
- Дескриптор данных важнее словаря экземпляра, дескриптор не-данных — нет.
- `__slots__` экономит память, `weakref` не удерживает объекты.
- Метакласс управляет созданием классов; часто достаточно `__init_subclass__`.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Средство |
|---|---|
| Вычисляемый атрибут | `property` |
| Переиспользуемая проверка полей в нескольких классах | дескриптор |
| Миллионы мелких объектов | `__slots__` или `@dataclass(slots=True)` |
| Регистрация подклассов | `__init_subclass__`, а не метакласс |
| Кэш, не мешающий освобождению памяти | `weakref.WeakValueDictionary` |
| Обычный прикладной код | ничего из этого: простые классы и dataclasses |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | объекты и ссылки, `is` и `==`, подсчёт ссылок, `__dict__`, `getattr` и `__getattr__`, `type` и `object` |
| [2. Продвинутая теория](advanced.ru.md) | дескрипторы и `__set_name__`, `__slots__`, `__getattribute__`, слабые ссылки, циклы и `gc` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [05 · ООП](../05-oop/overview.ru.md), [10 · Декораторы и замыкания](../10-decorators-and-closures/overview.ru.md)
- Дальше: [18 · Производительность](../18-performance/overview.ru.md)
- Аналоги: [C#: память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md), [C#: рефлексия и генераторы кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- Теория: [среда выполнения и сборка мусора](../../../compilers/modules/09-runtime-and-gc/overview.ru.md) — подсчёт ссылок, сборщик циклов и поколения
