---
title: "Запросы на отрезках и префиксные деревья: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 14-range-queries
part: 3
tags: [computer-science, prefix-sums, segment-tree, fenwick-tree, sparse-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Запросы на отрезках и префиксные деревья: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [массивы](../02-arrays-and-linked-lists/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Тысяча запросов «сумма продаж за период» по миллиону дней при подсчёте в лоб — миллиард операций.

## Префиксные суммы

Один проход заранее — и сумма любого отрезка это разность двух чисел.

```python
from itertools import accumulate

a = [5, 2, 8, 1, 9, 3]
prefix = [0, *accumulate(a)]
print(prefix)
print(prefix[5] - prefix[1])       # sum of a[1:5]
```

```text
[0, 5, 7, 15, 16, 25, 28]
20
```

## Разностный массив

Когда много прибавлений к отрезкам, а значения нужны в конце.

```python
from itertools import accumulate

n = 6
diff = [0] * (n + 1)

def add(left, right, value):          # add to a[left:right] in O(1)
    diff[left] += value
    diff[right] -= value

add(1, 4, 5)
add(2, 6, 2)
print(list(accumulate(diff[:n])))
```

```text
[0, 5, 7, 7, 2, 2]
```

## Двумерные суммы

```python
grid = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]
P = [[0] * 4 for _ in range(4)]
for r in range(3):
    for c in range(3):
        P[r + 1][c + 1] = grid[r][c] + P[r][c + 1] + P[r + 1][c] - P[r][c]

def rect(r1, c1, r2, c2):           # half-open rectangle
    return P[r2][c2] - P[r1][c2] - P[r2][c1] + P[r1][c1]

print(rect(1, 1, 3, 3))
```

```text
28
```

## Ошибки новичка

- ❌ Путать полуинтервал и отрезок → ✅ везде использовать `[l, r)`.
- ❌ Префиксы без ведущего нуля → ✅ с нулём формула не имеет особых случаев.
- ❌ Префиксные суммы при частых изменениях → ✅ дерево Фенвика.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../01-complexity-analysis/overview.ru.md)

## Источники

- [Python: itertools.accumulate](https://docs.python.org/3/library/itertools.html#itertools.accumulate)
