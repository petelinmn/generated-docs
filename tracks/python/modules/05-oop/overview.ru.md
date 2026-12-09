---
title: "ООП"
lang: ru
track: python
kind: module
doc: overview
slug: 05-oop
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [oop,classes,inheritance,mro,dunder-methods,dataclasses,abc,enum,composition]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# ООП

🌐 **Русский** · [English](overview.en.md)

> Классы и объекты в Python: как описать данные вместе с поведением, наследование, «магические» методы, dataclasses и когда лучше обойтись композицией.

## Коротко

**Класс** описывает данные и поведение, **объект** — его экземпляр. Атрибуты экземпляра создают в `__init__`, методы получают объект первым параметром `self`. **Наследование** переиспользует и расширяет поведение, `super()` вызывает следующий класс по **MRO**. **Dunder-методы** (`__repr__`, `__eq__`, `__len__`, `__add__` …) встраивают объекты в синтаксис языка. **Dataclasses** убирают шаблонный код для классов-записей.

## Ключевые идеи

- Всё в Python — объекты, включая классы и функции.
- Атрибуты класса общие, атрибуты экземпляра — свои у каждого объекта.
- `@property` превращает метод в атрибут с проверкой — без смены интерфейса.
- `super()` идёт по MRO, а не просто к родителю.
- Определили `__eq__` — подумайте о `__hash__`.
- `@dataclass` генерирует `__init__`, `__repr__`, `__eq__`; `frozen`, `slots`, `order` — по запросу.
- Композиция («имеет») часто лучше наследования («является»).

## Минимальный пример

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

## Когда применять и когда нет

| Ситуация | Что выбрать |
|---|---|
| Запись с полями и небольшой логикой | `@dataclass` |
| Неизменяемое значение (деньги, координата) | `@dataclass(frozen=True)` |
| Общий интерфейс для разных реализаций | ABC или `Protocol` |
| Повторное использование поведения | композиция, миксины — осторожно |
| Набор функций без состояния | модуль с функциями, а не класс |
| Фиксированный набор значений | `Enum` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | классы и объекты, `__init__`, атрибуты класса и экземпляра, наследование, `super()`, `@property`, dataclasses |
| [2. Продвинутая теория](advanced.ru.md) | dunder-методы, сравнение и хэширование, MRO и миксины, абстрактные классы, dataclasses в деталях, композиция, Enum |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [04 · Модули и пакеты](../04-modules-and-packages/overview.ru.md)
- Дальше: [06 · Исключения и контекстные менеджеры](../06-exceptions-and-context-managers/overview.ru.md)
- Глубже: [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md) — дескрипторы, `__slots__`, метаклассы
- Аналоги: [C#: основы ООП](../../../csharp/modules/04-oop-basics/overview.ru.md), [JavaScript: классы](../../../javascript/modules/06-classes/overview.ru.md)
- Принципы: [SOLID](../../../software-design/modules/01-solid/overview.ru.md)
- Аналог в Python: [Модель данных и внутренности](../../../python/modules/17-data-model-internals/overview.ru.md)
- [Интерфейсы в Go](../../../golang/modules/04-interfaces/overview.ru.md)
