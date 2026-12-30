---
title: "Two pointers and sliding window"
lang: en
track: algorithms
kind: module
doc: overview
slug: 04a-two-pointers
part: 1
levels: [1, 2, 3, 4]
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Two pointers and sliding window

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Many problems about an array or a string are solved by trying all pairs or segments in O(n²). If the bounds of a segment can only move forward, O(n) is enough: two indices pass over the data and the state of the segment is updated along the way.

## Key ideas

- Converging pointers work on sorted data.
- A "read and write" pair compacts an array in place.
- A fixed-length window is updated by adding and subtracting.
- A variable window needs monotonicity: expanding and shrinking change the condition one way.
- With negative numbers, prefix sums help.
- Every element enters and leaves at most once, hence O(n).

## Minimal example

```python
def best_window(sales: list[int], k: int) -> int:
    window = best = sum(sales[:k])
    for i in range(k, len(sales)):
        window += sales[i] - sales[i - k]
        best = max(best, window)
    return best
```

## When to use and when not

- ✅ Contiguous segments, pairs in a sorted array.
- ❌ Subsequences with gaps — that is [dynamic programming](../11-dynamic-programming/overview.en.md).
- ❌ Many queries with updates — [segment trees](../14-range-queries/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | converging and chasing pointers, a window |
| [2. Advanced](advanced.en.md) | variable window, prefix sums, monotonic deque |
| [3. Expert](expert.en.md) | invariants, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 04a-two-pointers level 5` |
| 6. Tests | not generated yet — `/learn algorithms 04a-two-pointers level 6` |

## Related materials

- Prerequisites: [01 · Complexity](../01-complexity-analysis/overview.en.md), [03 · Hash tables](../03-stacks-queues-hash-tables/overview.en.md)
- Next: [05 · Sorting](../05-sorting/overview.en.md)
