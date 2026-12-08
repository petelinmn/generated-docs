---
title: "Жадные алгоритмы: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Жадные алгоритмы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Дробный рюкзак

Если предметы можно делить, берём по убыванию цены за единицу веса — это оптимально.

```python
def fractional_knapsack(capacity, items):
    total = 0.0
    for value, weight in sorted(items, key=lambda i: i[0] / i[1], reverse=True):
        take = min(weight, capacity)
        total += value * take / weight
        capacity -= take
        if capacity == 0:
            break
    return total

print(fractional_knapsack(50, [(60, 10), (100, 20), (120, 30)]))
```

```text
240.0
```

## Коды Хаффмана

Частым символам — короткие коды, и ни один код не начинается с другого. Алгоритм многократно объединяет два самых редких узла.

```python
import heapq
from collections import Counter

def huffman(text):
    heap = [(freq, i, ch) for i, (ch, freq) in enumerate(sorted(Counter(text).items()))]
    heapq.heapify(heap)
    order = len(heap)
    while len(heap) > 1:
        a, b = heapq.heappop(heap), heapq.heappop(heap)
        heapq.heappush(heap, (a[0] + b[0], order, (a[2], b[2])))
        order += 1
    codes = {}
    def walk(node, prefix):
        if isinstance(node, str):
            codes[node] = prefix or "0"
        else:
            walk(node[0], prefix + "0")
            walk(node[1], prefix + "1")
    walk(heap[0][2], "")
    return codes

text = "abracadabra"
codes = huffman(text)
print(codes)
print(sum(len(codes[c]) for c in text), "bits instead of", 8 * len(text))
```

```text
{'a': '0', 'c': '100', 'd': '101', 'b': '110', 'r': '111'}
23 bits instead of 88
```

## Минимальное опоздание

Чтобы самое большое опоздание было минимальным, задачи выполняют по возрастанию дедлайна.

```python
def max_lateness(jobs):
    time, worst = 0, 0
    for duration, deadline in sorted(jobs, key=lambda j: j[1]):     # earliest deadline first
        time += duration
        worst = max(worst, time - deadline)
    return worst

print(max_lateness([(3, 6), (2, 8), (1, 9), (4, 9), (3, 14), (2, 15)]))
```

```text
1
```

## Покрытие точками

Минимум точек, задевающих все отрезки: ставим точку в конец первого по окончанию незадетого отрезка.

```python
def min_points(intervals):
    points, last = [], None
    for start, end in sorted(intervals, key=lambda x: x[1]):
        if last is None or start > last:
            last = end
            points.append(last)
    return points

print(min_points([(1, 3), (2, 5), (4, 8), (7, 9)]))
```

```text
[3, 8]
```

## Проверка перебором

```python
from itertools import combinations
import random

def greedy(intervals):
    count, end = 0, -1
    for s, e in sorted(intervals, key=lambda x: x[1]):
        if s >= end:
            count, end = count + 1, e
    return count

def brute(intervals):
    for k in range(len(intervals), 0, -1):
        for group in combinations(sorted(intervals), k):
            if all(a[1] <= b[0] for a, b in zip(group, group[1:])):
                return k
    return 0

rng = random.Random(0)
for _ in range(300):
    data = [(s, s + rng.randint(1, 5)) for s in (rng.randint(0, 10) for _ in range(6))]
    assert greedy(data) == brute(data), data
print("greedy matches brute force")
```

```text
greedy matches brute force
```

## Лучшие практики

- Сформулировать критерий одним предложением и попытаться его сломать.
- Держать полный перебор как эталон в тестах.
- Явно разбирать равные значения.

## Частые ошибки

- ❌ Дробное решение для неделимых предметов → ✅ динамика.
- ❌ Жадное покрытие множеств выдавать за оптимальное → ✅ это приближение.

## Сравнение с другими треками

Алгоритм Хаффмана — часть формата DEFLATE, который используют gzip и zlib.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Очереди с приоритетом](../07-heaps-and-priority-queues/overview.ru.md)

## Источники

- [RFC 1951: DEFLATE](https://www.rfc-editor.org/rfc/rfc1951)
- [Python: collections.Counter](https://docs.python.org/3/library/collections.html#collections.Counter)
