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
updated: 2026-12-24
---

# Heaps and priority queues: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays](../02-arrays-and-linked-lists/basics.en.md), [trees](../06-trees/basics.en.md) · **Time:** ~1 h

## What this module is about

A sorted list gives the minimum at once but insertion costs `O(n)`. For the tasks "take the most urgent" and "keep the top N" a full order is not needed. A heap (a [tree](../06-trees/basics.en.md) stored in an [array](../02-arrays-and-linked-lists/basics.en.md)) keeps only a partial order and is therefore faster. By the end of the module the reader can:

- explain the heap property and storage in an array by indexes;
- use `heapq` as a priority queue;
- solve the "top-k" task and handle equal priorities;
- get a max-heap.

## The model: a tournament bracket where only the winner matters

A **min-heap** is a binary tree in which a parent is not larger than its children. The smallest element is always at the root and the others are ordered only partially: siblings are not ordered among themselves. That is enough to get the minimum quickly and to keep order cheaply on insertion and removal. The tree is stored in an array without pointers: the children of element `i` are `2i + 1` and `2i + 2` and the parent is `(i − 1) // 2`. Insertion and extracting the minimum are `O(log n)` (an element "floats up" or "sinks" by the height of the tree), reading the minimum is `O(1)` and building a heap from a list is `O(n)`.

```mermaid
flowchart TD
  A["1"] --> B["4"]
  A --> C["2"]
  B --> D["9"]
  B --> E["8"]
  C --> F["7"]
```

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

## A scenario: the top 3 of a stream and a job scheduler

Two typical tasks for a heap. The first: take the three largest of a stream of 100,000 numbers without sorting the whole stream. The second: a queue of jobs with priorities where the objects themselves cannot be compared for jobs of equal priority.

```python
import heapq
import itertools
import random

# 1. Top-3 of a stream with a heap of size 3: memory O(k), time O(n log k).
def top_k(stream, k):
    heap = []                                   # min-heap of the k largest seen so far
    for x in stream:
        if len(heap) < k:
            heapq.heappush(heap, x)
        elif x > heap[0]:
            heapq.heapreplace(heap, x)          # drop the smallest of the k, add x
    return sorted(heap, reverse=True)

random.seed(3)
stream = [random.randrange(1_000_000) for _ in range(100_000)]
print(top_k(stream, 3) == sorted(stream, reverse=True)[:3], top_k(stream, 3))

# 2. A task scheduler: equal priorities must not compare the payloads.
class Job:
    def __init__(self, name):
        self.name = name

queue, counter = [], itertools.count()
try:
    heapq.heappush(queue, (1, Job("a")))
    heapq.heappush(queue, (1, Job("b")))
except TypeError as error:
    print("TypeError:", error)

queue.clear()
for priority, name in [(2, "report"), (1, "backup"), (1, "deploy"), (2, "cleanup")]:
    heapq.heappush(queue, (priority, next(counter), Job(name)))   # the counter breaks ties: FIFO
print([heapq.heappop(queue)[2].name for _ in range(len(queue))])
```

```text
True [999987, 999954, 999954]
TypeError: '<' not supported between instances of 'Job' and 'Job'
['backup', 'deploy', 'report', 'cleanup']
```

### Walkthrough

- A heap of `k = 3` elements keeps the three largest seen so far; its root is the smallest of them. A new number larger than the root replaces it (`heapreplace`) and otherwise is ignored. The time is `O(n log k)` and the memory `O(k)` against `O(n log n)` and `O(n)` for a full sort; the result equals `sorted(...)[:3]` (`True`).
- The tuple `(1, Job("a"))` with equal priorities compares the second elements and `Job` objects are not ordered hence `TypeError: '<' not supported`. A counter `next(counter)` as the second element removes the problem and gives FIFO order for equal priorities: `backup` before `deploy`, `report` before `cleanup`.
- In `heapq` the heap is a min-heap; for a max-heap negative priorities are put.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| always take the most urgent or smallest element | a heap (`heapq`) | sorting at every insertion |
| top-k of a large or endless stream | a heap of size k | sorting all the data |
| a job scheduler, events by time | a priority queue | an ordinary queue |
| a full order or random access is needed | sorting, a tree ([module 06](../06-trees/basics.en.md)) | a heap |
| search by value inside | `dict`, `set` or a tree | a heap (search is `O(n)`) |

Comparison with analogues: A heap is worse than a search tree in that it gives no ordered traversal and no key search but better in speed and memory: an array without pointers and building in `O(n)`. For "top-N" tasks from a ready list `heapq.nlargest` and `nsmallest` are simpler and a full sort ([module 05](../05-sorting/basics.en.md)) is justified when the whole order is needed. A priority queue underlies Dijkstra's algorithm ([module 09](../09-shortest-paths-and-mst/basics.en.md)). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Which element sits at the root of a min-heap and how much does it cost to read and to remove it?
2. Why is a heap of three elements better than a full sort for the top 3 of a million numbers?
3. Why is a counter needed in the second element of the tuple `(priority, counter, job)`?

<details>
<summary>Answers</summary>

1. The smallest; reading is `O(1)` and removal is `O(log n)`.
2. The time is `O(n log 3)` instead of `O(n log n)` and the memory `O(3)` instead of `O(n)`; the whole million need not be kept and ordered.
3. With equal priorities `heapq` compares the next elements of the tuple; without a counter the jobs themselves would be compared (`TypeError`) and with it the order among equals is FIFO.

</details>

## Beginner mistakes

- ❌ Expecting a heap list to be sorted → ✅ only the minimum at `heap[0]` is guaranteed.
- ❌ `heap.append(x)` directly → ✅ `heappush`.
- ❌ Mixing min- and max-heap functions on one list → ✅ one kind per list.

## Summary

- A heap keeps a partial order: a parent is not larger than its children (a min-heap); the minimum is at the root.
- Storage in an array: children `2i + 1`, `2i + 2`, parent `(i − 1) // 2`.
- Insertion and extraction are `O(log n)`, reading the minimum is `O(1)` and `heapify` is `O(n)`.
- `heapq` is a min-heap; for a maximum negative priorities are put.
- Top-k of a stream is a heap of size k; equal priorities are handled with a counter.

**Next:** how to model "many to many" relations — graphs — in [module 08](../08-graphs/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Stacks and queues](../03-stacks-queues-hash-tables/overview.en.md)

## Sources

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
