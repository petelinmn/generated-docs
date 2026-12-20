---
title: "Stacks, queues and hash tables"
lang: en
track: algorithms
kind: module
doc: overview
slug: 03-stacks-queues-hash-tables
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Stacks, queues and hash tables

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A stack gives back the last element added, a queue the first, and a hash table finds a value by key in `O(1)` on average. These are the three most common structures in application code: undo, processing jobs in order, indexes and caches.

## Key ideas

- A stack is LIFO: in Python it is a `list` with `append` and `pop`.
- A queue is FIFO: use `collections.deque`, not `list.pop(0)`.
- A hash table turns a key into a slot number with a hash function.
- Different keys may land in the same slot: collisions are resolved by chaining or open addressing.
- The table grows as it fills, so insertion is amortized `O(1)` on average.
- A key must be hashable, and equal keys must give equal hashes.

## Minimal example

```python
from collections import deque

stack = [1, 2, 3]
queue = deque([1, 2, 3])
ages = {"ann": 31}

print(stack.pop(), queue.popleft(), ages.get("bob", "unknown"))
```

```text
3 1 unknown
```

## When to use and when not

- ✅ Stack — nesting: brackets, depth-first traversal, undo.
- ✅ Queue — processing in order, breadth-first traversal.
- ✅ Hash table — lookup by key, counting, removing duplicates.
- ❌ A hash table when you need ranges or iteration by increasing key: you need a sorted structure.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | stack, queue, hash table and their Python types |
| [2. Advanced](advanced.en.md) | monotonic stack, sliding window, collisions, resizing, custom keys |
| [3. Expert](expert.en.md) | `dict` internals, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 03-stacks-queues-hash-tables level 5` |
| 6. Tests | not generated yet — `/learn algorithms 03-stacks-queues-hash-tables level 6` |

## Related materials

- Prerequisites: [02 · Arrays and linked lists](../02-arrays-and-linked-lists/overview.en.md)
- Next: [04 · Recursion and binary search](../04-recursion-and-binary-search/overview.en.md)
- The same idea in other tracks: [C# collections](../../../csharp/modules/06-collections-and-generics/overview.en.md), [Python data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- How `Dictionary`, `HashSet`, `Queue` and `Stack` work in .NET: [.NET collections catalog](../../../csharp/modules/06a-collections-catalog/expert.en.md)
- Applications: [caching in system design](../../../system-design/modules/03-caching/overview.en.md)
- Cryptographic hashes are a different task: [hash functions and MAC](../../../cryptography/modules/02-hashes-and-mac/overview.en.md)
- Queues and stacks in traversals: [Graphs and traversals](../08-graphs/overview.en.md)
- The hash join in ClickHouse: [Joins and dictionaries](../../../clickhouse/modules/07-joins-and-dictionaries/overview.en.md)
