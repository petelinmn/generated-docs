---
title: "Recursion and binary search"
lang: en
track: algorithms
kind: module
doc: overview
slug: 04-recursion-and-binary-search
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Recursion and binary search

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A recursive function solves a problem through the same problem of a smaller size and stops at a base case. Binary search is the most useful example of "halve the problem": it finds a place in sorted data in `O(log n)`. The same technique finds the smallest suitable answer even when there is no array.

## Key ideas

- Recursion has a base case and a step that moves towards it.
- Every unfinished call occupies a stack frame; Python limits the depth.
- Divide and conquer splits a problem into independent parts and combines the results.
- Repeated subproblems should be remembered (memoization).
- Binary search needs monotonicity: "no" answers on the left, "yes" on the right.
- A reliable template is the half-open range `[lo, hi)` and the search for the first position where a condition is true.
- Python has the `bisect` module for this.

## Minimal example

```python
from bisect import bisect_left

def power(x, n):
    if n == 0:                      # base case
        return 1
    half = power(x, n // 2)
    return half * half * (x if n % 2 else 1)

a = [1, 3, 5, 7, 9]
print(power(2, 10), bisect_left(a, 7))
```

```text
1024 3
```

## When to use and when not

- ✅ Trees, nested structures, splitting into parts.
- ✅ Binary search — sorted data or a monotonic condition.
- ❌ Deep linear recursion in Python: rewrite it as a loop.
- ❌ Binary search over unsorted data: the result is meaningless.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | base case, call stack, binary search |
| [2. Advanced](advanced.en.md) | divide and conquer, memoization, `bisect`, binary search on the answer |
| [3. Expert](expert.en.md) | reference, recursion limit, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 04-recursion-and-binary-search level 5` |
| 6. Tests | not generated yet — `/learn algorithms 04-recursion-and-binary-search level 6` |

## Related materials

- Prerequisites: [01 · Complexity analysis](../01-complexity-analysis/overview.en.md), [03 · Stacks, queues and hash tables](../03-stacks-queues-hash-tables/overview.en.md)
- Next: [05 · Sorting](../05-sorting/overview.en.md)
- The same idea in other tracks: [JavaScript functions](../../../javascript/modules/04-functions/overview.en.md), [Python functions](../../../python/modules/03-control-flow-and-functions/overview.en.md)
- Binary search over marks in ClickHouse: [MergeTree and the primary key](../../../clickhouse/modules/03-mergetree-and-primary-key/overview.en.md)
