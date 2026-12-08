---
title: "Сортировки: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 05-sorting
part: 1
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Сортировки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Быстрая сортировка

Выбираем опорный элемент, разбиваем на меньшие, равные и большие, сортируем крайние части.

```python
import random

def quick_sort(a):
    if len(a) <= 1:
        return a
    pivot = random.choice(a)
    less = [x for x in a if x < pivot]
    equal = [x for x in a if x == pivot]
    greater = [x for x in a if x > pivot]
    return quick_sort(less) + equal + quick_sort(greater)

print(quick_sort([5, 2, 4, 1, 3, 2]))
```

```text
[1, 2, 2, 3, 4, 5]
```

Эта версия проста, но тратит память. Классическая переставляет элементы на месте. Случайный опорный делает квадратичный случай маловероятным; выделение равных защищает от множества дубликатов.

## Пирамидальная сортировка

Строим кучу за `O(n)` и `n` раз забираем минимум:

```python
import heapq

def heap_sort(a):
    heap = list(a)
    heapq.heapify(heap)
    return [heapq.heappop(heap) for _ in range(len(heap))]

print(heap_sort([5, 2, 4, 1, 3]))
print(heapq.nsmallest(2, [5, 2, 4, 1, 3]))
```

```text
[1, 2, 3, 4, 5]
[1, 2]
```

## Подсчётом и поразрядная

```python
def counting_sort(a, max_value):
    counts = [0] * (max_value + 1)
    for x in a:
        counts[x] += 1
    return [value for value, c in enumerate(counts) for _ in range(c)]

def radix_sort(a):                       # non-negative integers
    shift = 0
    while a and max(a) >> shift:
        buckets = [[] for _ in range(256)]
        for x in a:
            buckets[(x >> shift) & 255].append(x)
        a = [x for bucket in buckets for x in bucket]
        shift += 8
    return a

print(counting_sort([3, 0, 3, 1], 3))
print(radix_sort([70000, 5, 300, 5]))
```

```text
[0, 1, 3, 3]
[5, 5, 300, 70000]
```

Подсчётом — `O(n + k)`, где `k` — диапазон значений. Поразрядная — `O(d·(n + b))` для `d` разрядов по основанию `b`; каждый проход обязан быть устойчивым.

## Устойчивость и несколько ключей

```python
rows = [("dev", "bob"), ("ops", "ann"), ("dev", "ann")]
rows.sort(key=lambda r: r[1])      # secondary key first
rows.sort(key=lambda r: r[0])      # primary key last
print(rows)
print(sorted(rows, key=lambda r: (r[0], r[1])) == rows)
```

```text
[('dev', 'ann'), ('dev', 'bob'), ('ops', 'ann')]
True
```

## Сравнение алгоритмов

| Алгоритм | Среднее | Худшее | Память | Устойчивый |
|---|---|---|---|---|
| вставками | `O(n²)` | `O(n²)` | `O(1)` | да |
| слиянием | `O(n log n)` | `O(n log n)` | `O(n)` | да |
| быстрая (на месте) | `O(n log n)` | `O(n²)` | `O(log n)` в среднем | нет |
| пирамидальная (на месте) | `O(n log n)` | `O(n log n)` | `O(1)` | нет |
| подсчётом | `O(n + k)` | `O(n + k)` | `O(n + k)` | да, в стабильной реализации |

## Лучшие практики

- Задавай `key`, а не функцию сравнения.
- Для убывания по числу и возрастания по строке: `key=lambda r: (-r.score, r.name)`.
- Для `k` лучших из `n` при малом `k` бери `heapq`.

## Частые ошибки

- ❌ Опорный всегда первый элемент → ✅ на отсортированных данных это `O(n²)`.
- ❌ Подсчётом при огромном диапазоне → ✅ память `O(k)`.
- ❌ Сравнивать несравнимые типы → ✅ привести ключом к одному типу.

## Сравнение с другими треками

В .NET `Array.Sort` и `List<T>.Sort` используют интроспективную сортировку и **неустойчивы**, а `OrderBy` из LINQ устойчив.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [LINQ в C#](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [Python: Sorting Techniques](https://docs.python.org/3/howto/sorting.html)
- [.NET: `List<T>.Sort`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.sort)
- [.NET: Enumerable.OrderBy](https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.orderby)
