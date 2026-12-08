---
title: "Exercises: sorting"
lang: en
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

# Exercises: sorting

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Merging intervals

**Task:** merge overlapping intervals.

**Expected result:**

```text
[(8, 10), (1, 3), (2, 6)] -> [(1, 6), (8, 10)]
```

<details><summary>Hint</summary>

After sorting by start, an interval can only overlap the last result.

</details>

<details><summary>Solution</summary>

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

An `O(n log n)` sort and one pass.

</details>

## 2. 🟡 K-th largest

**Task:** return the `k`-th largest element in `O(n log k)`.

**Expected result:**

```text
[3, 2, 1, 5, 6, 4], k=2 -> 5
```

<details><summary>Hint</summary>

Keep a heap of the `k` largest.

</details>

<details><summary>Solution</summary>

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

The top of the min-heap is the smallest of the `k` largest.

</details>

## 3. 🔴 Counting inversions

**Task:** count pairs `i < j` with `a[i] > a[j]` in `O(n log n)`.

**Expected result:**

```text
[2, 4, 1, 3, 5] -> 3
```

<details><summary>Hint</summary>

Build a counter into the merge.

</details>

<details><summary>Solution</summary>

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

When an element of the right half is smaller than the current left one, it forms an inversion with all remaining left elements.

</details>
