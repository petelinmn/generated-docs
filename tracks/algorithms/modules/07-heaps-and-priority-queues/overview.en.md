---
title: "Heaps and priority queues"
lang: en
track: algorithms
kind: module
doc: overview
slug: 07-heaps-and-priority-queues
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Heaps and priority queues

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A heap always gives the minimum (or maximum) element in `O(1)` and lets you add or remove an element in `O(log n)`. It is the standard implementation of a priority queue: schedulers, shortest path search, "top-k" over a stream.

## Key ideas

- A binary heap is a complete binary tree laid out in an array.
- The invariant: a parent is not greater than its children. That is not sorting.
- A heap of `n` elements can be built in `O(n)`.
- For top-k a heap of size `k` is enough.
- Two heaps give the median of a stream.
- Changing a priority is easiest by adding a new entry and skipping stale ones.

## Minimal example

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

## When to use and when not

- ✅ You repeatedly take "the most urgent" from a changing set.
- ✅ Top-k from a large stream with little memory.
- ❌ You need to find arbitrary elements or traverse in order: use [search trees](../06-trees/overview.en.md) or sorting.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | how a heap works, `heapq`, a priority queue |
| [2. Advanced](advanced.en.md) | top-k, merging, stream median, lazy deletion |
| [3. Expert](expert.en.md) | sifting, the heapify bound, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 07-heaps-and-priority-queues level 5` |
| 6. Tests | not generated yet — `/learn algorithms 07-heaps-and-priority-queues level 6` |

## Related materials

- Prerequisites: [06 · Search trees](../06-trees/overview.en.md)
- Next: [08 · Graphs and traversals](../08-graphs/overview.en.md)
- Applications: [CPU scheduling](../../../operating-systems/overview.en.md)
- The 4-ary heap of `PriorityQueue` in .NET: [.NET collections catalog](../../../csharp/modules/06a-collections-catalog/expert.en.md)
