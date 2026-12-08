---
title: "Exercises: recursion and binary search"
lang: en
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

# Exercises: recursion and binary search

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 All subsets

**Task:** return all subsets of a list.

**Expected result:**

```text
[1, 2] -> [[], [2], [1], [1, 2]]
```

<details><summary>Hint</summary>

Every subset of the rest is taken without the first element and with it.

</details>

<details><summary>Solution</summary>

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

There are `2ⁿ` subsets, so nothing faster than exponential is possible.

</details>

## 2. 🟡 Integer square root

**Task:** return the largest `r` with `r * r <= n`, without `math`.

**Expected result:**

```text
0 -> 0, 15 -> 3, 16 -> 4
```

<details><summary>Hint</summary>

Find the first `r` whose square exceeds `n` and subtract one.

</details>

<details><summary>Solution</summary>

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

The condition "square exceeds `n`" is monotonic, so search on the answer works: `O(log n)` steps.

</details>

## 3. 🔴 Search in a rotated array

**Task:** a sorted array without duplicates was rotated. Return the index of `target` or `-1` in `O(log n)`.

**Expected result:**

```text
[4, 5, 6, 7, 0, 1, 2]: 0 -> 4, 3 -> -1
```

<details><summary>Hint</summary>

First find the index of the minimum.

</details>

<details><summary>Solution</summary>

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

Two binary searches: the rotation point, then an ordinary search in the sorted half.

</details>
