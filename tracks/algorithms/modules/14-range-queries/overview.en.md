---
title: "Range queries and tries"
lang: en
track: algorithms
kind: module
doc: overview
slug: 14-range-queries
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, prefix-sums, segment-tree, fenwick-tree, sparse-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Range queries and tries

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Range queries ask for things like "the sum or minimum of elements from `l` to `r`", often mixed with updates. Prefix sums, Fenwick trees, segment trees and sparse tables offer different trade-offs between query speed, update speed and memory.

## Key ideas

- Prefix sums: query `O(1)`, update `O(n)`.
- A difference array is the reverse: range update `O(1)`.
- Fenwick tree: both in `O(log n)`, very little code.
- A segment tree works for any associative operation.
- Lazy propagation updates whole ranges.
- A sparse table: minimum in `O(1)` on static data.

## Minimal example

```python
from itertools import accumulate

a = [5, 2, 8, 1, 9, 3]
prefix = [0, *accumulate(a)]
print(prefix)
print(prefix[5] - prefix[1])       # sum of a[1:5]
```

```text
[0, 5, 7, 15, 16, 25, 28]
20
```

## When to use and when not

- ✅ Many range queries, especially with updates.
- ✅ Running statistics: ranks, inversions, load over time.
- ❌ A couple of queries on a short array: slicing and `sum` are enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | prefix sums, difference arrays, the 2D case |
| [2. Advanced](advanced.en.md) | Fenwick tree, segment tree |
| [3. Expert](expert.en.md) | lazy propagation, sparse table, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 14-range-queries level 5` |
| 6. Tests | not generated yet — `/learn algorithms 14-range-queries level 6` |

## Related materials

- Prerequisites: [02 · Arrays](../02-arrays-and-linked-lists/overview.en.md), [06 · Trees](../06-trees/overview.en.md)
- Next: [15 · Probabilistic structures and randomization](../15-probabilistic-structures/overview.en.md)
- A similar array-based structure: [heaps](../07-heaps-and-priority-queues/overview.en.md)
