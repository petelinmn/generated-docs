---
title: "Exercises: heaps and priority queues"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: heaps and priority queues

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Join the ropes

**Task:** join ropes into one; joining costs the sum of lengths. Find the minimum total cost.

**Expected result:**

```text
29
```

<details><summary>Hint</summary>

Always join the two shortest.

</details>

<details><summary>Solution</summary>

```python
import heapq

def ropes(lengths):
    heap = list(lengths)
    heapq.heapify(heap)
    cost = 0
    while len(heap) > 1:
        joined = heapq.heappop(heap) + heapq.heappop(heap)
        cost += joined
        heapq.heappush(heap, joined)
    return cost

print(ropes([4, 3, 2, 6]))
```

```text
29
```

The same greedy choice underlies [Huffman codes](../10-greedy/overview.en.md).

</details>

## 2. 🟡 Closest points

**Task:** return the `k` points closest to the origin.

**Expected result:**

```text
[(1, 1), (3, 3)]
```

<details><summary>Hint</summary>

A max-heap of size `k`.

</details>

<details><summary>Solution</summary>

```python
import heapq

def closest(points, k):
    heap = []                                      # max-heap by distance, size k
    for x, y in points:
        item = (x * x + y * y, (x, y))
        if len(heap) < k:
            heapq.heappush_max(heap, item)
        elif item < heap[0]:
            heapq.heapreplace_max(heap, item)
    return [point for _, point in sorted(heap)]

print(closest([(3, 3), (5, -1), (-2, 4), (1, 1)], 2))
```

```text
[(1, 1), (3, 3)]
```

The squared distance is enough for comparison: no square root needed.

</details>

## 3. 🔴 How many meeting rooms

**Task:** find the minimum number of rooms for meetings `(start, end)`.

**Expected result:**

```text
2 1
```

<details><summary>Hint</summary>

Sort by start, keep end times in a heap.

</details>

<details><summary>Solution</summary>

```python
import heapq

def rooms(meetings):
    busy = []                                      # end times of occupied rooms
    for start, end in sorted(meetings):
        if busy and busy[0] <= start:
            heapq.heapreplace(busy, end)
        else:
            heapq.heappush(busy, end)
    return len(busy)

print(rooms([(0, 30), (5, 10), (15, 20)]), rooms([(7, 10), (2, 4)]))
```

```text
2 1
```

A room is reused if the earliest one is already free. Complexity `O(n log n)`.

</details>
