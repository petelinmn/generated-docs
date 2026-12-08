---
title: "Упражнения: сортировки"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 05-sorting
part: 1
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: сортировки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Объединение интервалов

**Задача:** объедини пересекающиеся интервалы.

**Ожидаемый результат:**

```text
[(8, 10), (1, 3), (2, 6)] -> [(1, 6), (8, 10)]
```

<details><summary>Подсказка</summary>

После сортировки по началу пересекаться можно только с последним результатом.

</details>

<details><summary>Решение</summary>

```python
def merge_intervals(intervals):
    result = []
    for start, end in sorted(intervals):
        if result and start <= result[-1][1]:
            result[-1] = (result[-1][0], max(result[-1][1], end))
        else:
            result.append((start, end))
    return result

print(merge_intervals([(8, 10), (1, 3), (2, 6)]))
```

```text
[(1, 6), (8, 10)]
```

Сортировка `O(n log n)` и один проход.

</details>

## 2. 🟡 K-й наибольший

**Задача:** верни `k`-й по величине элемент за `O(n log k)`.

**Ожидаемый результат:**

```text
[3, 2, 1, 5, 6, 4], k=2 -> 5
```

<details><summary>Подсказка</summary>

Держи кучу из `k` наибольших.

</details>

<details><summary>Решение</summary>

```python
import heapq

def kth_largest(a, k):
    heap = a[:k]
    heapq.heapify(heap)
    for x in a[k:]:
        if x > heap[0]:
            heapq.heapreplace(heap, x)
    return heap[0]

print(kth_largest([3, 2, 1, 5, 6, 4], 2))
```

```text
5
```

Вершина min-кучи — наименьший из `k` наибольших.

</details>

## 3. 🔴 Подсчёт инверсий

**Задача:** посчитай пары `i < j` с `a[i] > a[j]` за `O(n log n)`.

**Ожидаемый результат:**

```text
[2, 4, 1, 3, 5] -> 3
```

<details><summary>Подсказка</summary>

Встрой счётчик в слияние.

</details>

<details><summary>Решение</summary>

```python
def count_inversions(a):
    if len(a) <= 1:
        return a, 0
    mid = len(a) // 2
    left, x = count_inversions(a[:mid])
    right, y = count_inversions(a[mid:])
    result, i, j, count = [], 0, 0, x + y
    while i < len(left) and j < len(right):
        if right[j] < left[i]:
            count += len(left) - i
            result.append(right[j])
            j += 1
        else:
            result.append(left[i])
            i += 1
    return result + left[i:] + right[j:], count

print(count_inversions([2, 4, 1, 3, 5])[1])
```

```text
3
```

Когда элемент из правой половины меньше текущего левого, он образует инверсию со всеми оставшимися левыми.

</details>
