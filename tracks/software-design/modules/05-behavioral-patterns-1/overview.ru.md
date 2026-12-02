---
title: "Поведенческие паттерны GoF, часть 1"
lang: ru
track: software-design
kind: module
doc: overview
slug: 05-behavioral-patterns-1
part: 1
levels: [1, 2, 3, 4]
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Поведенческие паттерны GoF, часть 1

🌐 **Русский** · [English](overview.en.md)

> Пять самых частых поведенческих паттернов «банды четырёх»: Strategy, Observer, Command, State, Template Method — как распределять обязанности между объектами и подменять поведение.

## Коротко

Поведенческие паттерны описывают, **как объекты взаимодействуют и делят обязанности**. В этой части — пять самых практичных: **Strategy** (взаимозаменяемые алгоритмы), **Observer** (уведомление подписчиков), **Command** (запрос как объект: очередь, журнал, отмена), **State** (поведение зависит от состояния) и **Template Method** (скелет алгоритма в базе, шаги — в подклассах). Остальные шесть — в [следующем модуле](../06-behavioral-patterns-2/overview.ru.md). Для Strategy, Observer и Command современные языки дают встроенные средства (функции, события), и часто паттерн сводится к ним.

## Ключевые идеи

- **Strategy выбирает алгоритм снаружи**: объект получает его как зависимость и не знает, какой именно ([DIP](../01-solid/overview.ru.md)).
- **Observer развязывает источник и подписчиков**, но требует отписки: иначе источник держит подписчика живым.
- **Command превращает вызов в объект**: его можно поставить в очередь, записать в журнал и отменить.
- **State переносит `if` по состоянию в классы состояний**; переходы между ними — часть модели.
- **Template Method — наследование ради повторного использования скелета**; шаги подставляют подклассы.
- **Strategy и State похожи по структуре**, но стратегию выбирает клиент, а состояние меняется само.
- **Паттерн — не цель**: функция или событие нередко проще класса.

## Минимальный пример

Strategy: способ расчёта доставки передаётся в заказ как функция:

```python
from typing import Callable

# a strategy is just a function: no class hierarchy needed
def standard(weight_kg: float) -> float:
    return 5 + weight_kg


def express(weight_kg: float) -> float:
    return 15 + weight_kg * 2


class Order:
    def __init__(self, shipping: Callable[[float], float]) -> None:
        self._shipping = shipping                # injected, the order does not choose it

    def shipping_cost(self, weight_kg: float) -> float:
        return self._shipping(weight_kg)


print(f"standard: {Order(standard).shipping_cost(3)}")
print(f"express:  {Order(express).shipping_cost(3)}")
print(f"pickup:   {Order(lambda w: 0).shipping_cost(3)}")
```

```text
standard: 8
express:  21
pickup:   0
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Нужно | Паттерн |
|---|---|
| Подменять алгоритм (сортировка, скидки, доставка) | Strategy |
| Оповещать неизвестное число подписчиков об изменении | Observer |
| Ставить действия в очередь, логировать, отменять | Command |
| Поведение сильно зависит от состояния, переходы строгие | State |
| Алгоритм с фиксированным порядком шагов и вариативными деталями | Template Method |

- ❌ Не заводите иерархию стратегий для двух вариантов, которые не будут расти: хватит `if` или функции.
- ❌ Не подписывайтесь на события без плана отписки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пять паттернов с кодом на C# и Python |
| [2. Продвинутая теория](advanced.ru.md) | Strategy против State, события в C# и Python, Command с отменой, Template Method против Strategy, как выбрать |
| [3. Экспертная теория](expert.ru.md) | справочник паттернов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 05-behavioral-patterns-1 level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 05-behavioral-patterns-1 level 6` |

## Связанные материалы

- Пререквизиты: [01 · SOLID](../01-solid/overview.ru.md), [04 · Структурные паттерны GoF](../04-structural-patterns/overview.ru.md)
- Дальше: [06 · Поведенческие паттерны GoF, часть 2](../06-behavioral-patterns-2/overview.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/overview.ru.md)
- В Python: [трек Python](../../../python/overview.ru.md)
- Рецепт: [Undo/redo на Command и Memento](../../recipes/undo-redo/overview.ru.md)
