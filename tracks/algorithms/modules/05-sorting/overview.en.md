---
title: "Sorting"
lang: en
track: algorithms
kind: module
doc: overview
slug: 05-sorting
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, algorithms, sorting, merge-sort, quicksort, stability]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Sorting

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Sorting puts elements in order and opens the way to binary search, grouping and merging. In practice you call `sorted` with a `key`, and study the classic algorithms for their ideas: insertion, merging, partitioning, a heap, counting.

## Key ideas

- A comparison sort cannot be faster than `O(n log n)` in the worst case.
- Insertion sort is `O(n²)` but almost `O(n)` on nearly sorted data.
- Merge sort is always `O(n log n)` at the price of `O(n)` memory.
- Quicksort is `O(n log n)` on average in place, `O(n²)` in the worst case.
- A stable sort keeps the order of equal elements.
- Counting and radix sort get around the lower bound because they do not compare.
- Python uses a stable adaptive sort (Timsort with the Powersort merge policy).

## Minimal example

```python
users = [("bob", 31), ("ann", 25), ("eve", 31)]
print(sorted(users, key=lambda u: u[1]))
```

```text
[('ann', 25), ('bob', 31), ('eve', 31)]
```

`bob` stayed before `eve`: the sort is stable.

## When to use and when not

- ✅ `sorted` / `list.sort` — almost always.
- ✅ `heapq.nsmallest` — when you need a few minimums.
- ✅ Counting sort — a small range of integer keys.
- ❌ Your own sort in production instead of the built-in one.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `sorted`, keys, insertion and merge sort |
| [2. Advanced](advanced.en.md) | quicksort, heapsort, counting, radix, stability |
| [3. Expert](expert.en.md) | internals of Python's sort, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 05-sorting level 5` |
| 6. Tests | not generated yet — `/learn algorithms 05-sorting level 6` |

## Related materials

- Prerequisites: [04 · Recursion and binary search](../04-recursion-and-binary-search/overview.en.md)
- Next: [06 · Search trees](../06-trees/overview.en.md)
- The same idea in other tracks: [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md), [joins in SQL Server](../../../mssql/modules/04-joins-and-subqueries/overview.en.md)
- Heapsort is built on a heap: [Heaps and priority queues](../07-heaps-and-priority-queues/overview.en.md)
