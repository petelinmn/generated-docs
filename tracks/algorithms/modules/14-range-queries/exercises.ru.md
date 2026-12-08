---
title: "Упражнения: запросы на отрезках и префиксные деревья"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 14-range-queries
part: 3
tags: [computer-science, prefix-sums, segment-tree, fenwick-tree, sparse-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: запросы на отрезках и префиксные деревья

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Подмассивы с суммой k

**Задача:** посчитай непрерывные подмассивы с заданной суммой (числа могут быть отрицательными).

**Ожидаемый результат:**

```text
5
```

<details><summary>Подсказка</summary>

Сумма отрезка — разность префиксов.

</details>

<details><summary>Решение</summary>

```python
from collections import Counter

def subarrays_with_sum(a, k):
    seen, total, count = Counter({0: 1}), 0, 0
    for x in a:
        total += x
        count += seen[total - k]
        seen[total] += 1
    return count

print(subarrays_with_sum([1, 2, 3, -3, 3], 3))
```

```text
5
```

Один проход; скользящее окно здесь не работает из-за отрицательных чисел.

</details>

## 2. 🟡 Инверсии

**Задача:** посчитай пары `i < j` с `a[i] > a[j]`.

**Ожидаемый результат:**

```text
3 10
```

<details><summary>Подсказка</summary>

Фенвик по рангам значений.

</details>

<details><summary>Решение</summary>

```python
def count_inversions(a):
    rank = {v: i + 1 for i, v in enumerate(sorted(set(a)))}
    tree = [0] * (len(rank) + 1)
    total = 0
    for seen, x in enumerate(a):
        r, smaller_or_equal = rank[x], 0
        while r:
            smaller_or_equal += tree[r]
            r &= r - 1
        total += seen - smaller_or_equal       # earlier elements that are greater
        r = rank[x]
        while r < len(tree):
            tree[r] += 1
            r += r & -r
    return total

print(count_inversions([2, 4, 1, 3, 5]), count_inversions([5, 4, 3, 2, 1]))
```

```text
3 10
```

`O(n log n)` вместо перебора всех пар.

</details>

## 3. 🔴 Пиковая нагрузка

**Задача:** найди максимальное число одновременно активных интервалов `[start, end)`.

**Ожидаемый результат:**

```text
2
```

<details><summary>Подсказка</summary>

События «начало» и «конец» в отсортированном порядке.

</details>

<details><summary>Решение</summary>

```python
def max_overlap(intervals):
    events = sorted([(s, 1) for s, e in intervals] + [(e, -1) for s, e in intervals])
    best = current = 0
    for _, delta in events:            # at equal time -1 sorts before +1
        current += delta
        best = max(best, current)
    return best

print(max_overlap([(1, 4), (2, 5), (4, 7), (6, 8)]))
```

```text
2
```

Это разностный массив на сжатых координатах.

</details>
