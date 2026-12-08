---
title: "Heaps and priority queues: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Heaps and priority queues: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays](../02-arrays-and-linked-lists/basics.en.md), [trees](../06-trees/basics.en.md) · **Time:** ~1 h

## Why it matters

A sorted list gives the minimum at once, but insertion costs `O(n)`. A heap keeps only a partial order and is therefore faster.

## A heap in an array

The children of element `i` are at positions `2i + 1` and `2i + 2`, the parent at `(i - 1) // 2`. No pointers are needed.

```python
import heapq

data = [9, 4, 7, 1, 8, 2]
heapq.heapify(data)
print(data)
print(all(data[(i - 1) // 2] <= data[i] for i in range(1, len(data))))
```

```text
[1, 4, 2, 9, 8, 7]
True
```

## Priority queue

`heapq` works on a plain list and is a min-heap by default. A `(priority, value)` tuple sets the order.

```python
import heapq

tasks = []
for priority, name in [(3, "docs"), (1, "outage"), (2, "review")]:
    heapq.heappush(tasks, (priority, name))

print(tasks[0])
print([heapq.heappop(tasks)[1] for _ in range(len(tasks))])
```

```text
(1, 'outage')
['outage', 'review', 'docs']
```

## Max-heap

Since Python 3.14 `heapq` has functions with the `_max` suffix. In older versions negated numbers are pushed.

```python
import heapq

data = [5, 1, 9, 3]
heapq.heapify_max(data)                 # Python 3.14+
heapq.heappush_max(data, 7)
print([heapq.heappop_max(data) for _ in range(len(data))])
```

```text
[9, 7, 5, 3, 1]
```

## Beginner mistakes

- ❌ Expecting a heap list to be sorted → ✅ only the minimum at `heap[0]` is guaranteed.
- ❌ `heap.append(x)` directly → ✅ `heappush`.
- ❌ Mixing min- and max-heap functions on one list → ✅ one kind per list.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Stacks and queues](../03-stacks-queues-hash-tables/overview.en.md)

## Sources

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
