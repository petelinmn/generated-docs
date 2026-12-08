---
title: "Упражнения: рекурсия и бинарный поиск"
lang: ru
track: algorithms
kind: module
doc: exercises
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Упражнения: рекурсия и бинарный поиск

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Все подмножества

**Задача:** верни все подмножества списка.

**Ожидаемый результат:**

```text
[1, 2] -> [[], [2], [1], [1, 2]]
```

<details><summary>Подсказка</summary>

Каждое подмножество остатка берётся без первого элемента и с ним.

</details>

<details><summary>Решение</summary>

```python
def subsets(items):
    if not items:
        return [[]]
    rest = subsets(items[1:])
    return rest + [[items[0]] + s for s in rest]

print(subsets([1, 2]))
```

```text
[[], [2], [1], [1, 2]]
```

Подмножеств `2ⁿ`, поэтому быстрее экспоненты решить нельзя.

</details>

## 2. 🟡 Целочисленный корень

**Задача:** верни наибольшее `r`, для которого `r * r <= n`, без `math`.

**Ожидаемый результат:**

```text
0 -> 0, 15 -> 3, 16 -> 4
```

<details><summary>Подсказка</summary>

Найди первое `r`, у которого квадрат больше `n`, и вычти один.

</details>

<details><summary>Решение</summary>

```python
def isqrt(n):
    lo, hi = 0, n + 1            # first r in [lo, hi) with r*r > n
    while lo < hi:
        mid = (lo + hi) // 2
        if mid * mid > n:
            hi = mid
        else:
            lo = mid + 1
    return lo - 1

print(isqrt(0), isqrt(15), isqrt(16))
```

```text
0 3 4
```

Условие «квадрат больше `n`» монотонно, поэтому работает поиск по ответу: `O(log n)` шагов.

</details>

## 3. 🔴 Поиск в повёрнутом массиве

**Задача:** отсортированный массив без повторов циклически сдвинут. Верни индекс `target` или `-1` за `O(log n)`.

**Ожидаемый результат:**

```text
[4, 5, 6, 7, 0, 1, 2]: 0 -> 4, 3 -> -1
```

<details><summary>Подсказка</summary>

Сначала найди индекс минимума.

</details>

<details><summary>Решение</summary>

```python
from bisect import bisect_left

def search_rotated(a, target):
    lo, hi = 0, len(a) - 1
    while lo < hi:                      # find the minimum
        mid = (lo + hi) // 2
        if a[mid] > a[hi]:
            lo = mid + 1
        else:
            hi = mid
    start, end = (lo, len(a)) if target <= a[-1] else (0, lo)
    i = bisect_left(a, target, start, end)
    return i if i < end and a[i] == target else -1

a = [4, 5, 6, 7, 0, 1, 2]
print(search_rotated(a, 0), search_rotated(a, 3))
```

```text
4 -1
```

Два бинарных поиска: точка поворота, затем обычный поиск в отсортированной половине.

</details>
