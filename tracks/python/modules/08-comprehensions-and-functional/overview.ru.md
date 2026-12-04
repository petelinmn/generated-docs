---
title: "Comprehensions и функциональный стиль"
lang: ru
track: python
kind: module
doc: overview
slug: 08-comprehensions-and-functional
part: 1
levels: [1, 2, 3, 4]
tags: [comprehensions,functional-programming,lambda,functools,higher-order-functions,memoization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Comprehensions и функциональный стиль

🌐 **Русский** · [English](overview.en.md)

> Компактное построение коллекций включениями (comprehensions) и функциональные приёмы Python: функции как значения, `lambda`, `map`/`filter`, `sorted` с ключом, `functools` и `operator`.

## Коротко

**Включение** — выражение, которое строит список, словарь или множество из итерируемого объекта: `[f(x) for x in xs if cond(x)]`. Оно заменяет цикл с `append` и обычно быстрее. Функции в Python — обычные значения: их передают в `sorted(key=...)`, `map`, `max` и в свои функции высшего порядка. `functools` добавляет `partial`, `reduce`, кэширование.

## Ключевые идеи

- `[выражение for x in it if условие]` — список; `{k: v for …}` — словарь; `{x for …}` — множество.
- Фильтр `if` стоит после `for`, тернарное выражение — до.
- Несколько `for` в включении идут слева направо, как вложенные циклы.
- `lambda` — короткая анонимная функция для `key=` и подобного.
- `functools.partial`, `cache`, `reduce`; `operator.itemgetter`/`attrgetter`.
- Читаемость важнее краткости: сложное включение лучше превратить в цикл или функцию.

## Минимальный пример

```python
nums = [3, -1, 4, -1, 5, 9]

squares = [n * n for n in nums]
positive = [n for n in nums if n > 0]               # filter
signs = ["+" if n > 0 else "-" for n in nums]       # transform with a condition

print(squares)
print(positive)
print(signs)
```

```text
[9, 1, 16, 1, 25, 81]
[3, 4, 5, 9]
['+', '-', '+', '-', '+', '+']
```

## Когда применять и когда нет

| Ситуация | Подход |
|---|---|
| Преобразовать и/или отфильтровать коллекцию | включение |
| Только агрегировать (`sum`, `max`) | генераторное выражение без списка |
| Сортировка или максимум по полю | `key=lambda …` или `itemgetter` |
| Побочные эффекты (печать, запись) | обычный цикл, не включение |
| Больше двух `for` или сложные условия | цикл или отдельная функция |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | списковые, словарные и множественные включения, условия, lambda, map/filter/sorted с key |
| [2. Продвинутая теория](advanced.ru.md) | вложенные включения, моржовый оператор, functools (reduce, partial, cache), operator, функции высшего порядка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn python 08-comprehensions-and-functional level 5` |
| 6. Тесты | пока не создан — `/learn python 08-comprehensions-and-functional level 6` |

## Связанные материалы

- Раньше: [07 · Итераторы и генераторы](../07-iterators-and-generators/overview.ru.md)
- Дальше: [09 · Аннотации типов](../09-type-hints/overview.ru.md), [10 · Декораторы и замыкания](../10-decorators-and-closures/overview.ru.md)
- Аналоги: [C#: LINQ](../../../csharp/modules/07-linq/overview.ru.md), [C#: делегаты и лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md), [JavaScript: замыкания и функциональный стиль](../../../javascript/modules/10-closures-and-functional/overview.ru.md)
