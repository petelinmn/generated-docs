---
title: "Two pointers and sliding window: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Two pointers and sliding window: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [complexity analysis](../01-complexity-analysis/basics.en.md), [arrays](../02-arrays-and-linked-lists/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The store needs two products costing exactly a gift card's value and its best week by revenue. Naively that is a double loop. By the end you solve such problems in one pass.

## Preparation

Python 3.12+, no libraries.

## The model: two bookmarks

Instead of rereading the book for every pair of pages you keep two bookmarks and move only them. It matters that the bookmarks never go back.

```mermaid
flowchart LR
  L["left"] --> A["… array …"]
  A --> R["right"]
  L -.->|sum too small: move right| L
  R -.->|sum too large: move left| R
```

## Converging pointers

```python
def pair_with_sum(prices: list[int], target: int) -> tuple[int, int] | None:
    """prices must be sorted."""
    left, right = 0, len(prices) - 1
    while left < right:
        total = prices[left] + prices[right]
        if total == target:
            return left, right
        if total < target:
            left += 1
        else:
            right -= 1
    return None


print(pair_with_sum([200, 350, 500, 750, 900], 1100))
print(pair_with_sum([200, 350, 500], 1000))
```

```text
(0, 4)
None
```

Why nothing is missed: if the sum is too small, `prices[left]` fits with no remaining element (all of them are at most `prices[right]`), so it can be discarded. For a large sum the argument is symmetric.

## Read and write

```python
def dedupe_sorted(items: list[int]) -> int:
    write = 0
    for value in items:
        if write == 0 or items[write - 1] != value:
            items[write] = value
            write += 1
    return write


data = [1, 1, 2, 2, 2, 5]
n = dedupe_sorted(data)
print(n, data[:n], data)
```

```text
3 [1, 2, 5] [1, 2, 5, 2, 2, 5]
```

The useful part is the first `n` elements; the tail stays garbage. No extra memory is needed.

## A fixed-length window

```python
def best_window(sales: list[int], k: int) -> int:
    window = sum(sales[:k])
    best = window
    for i in range(k, len(sales)):
        window += sales[i] - sales[i - k]
        best = max(best, window)
    return best


print(best_window([4, 2, 9, 1, 7, 3], 3))
```

```text
17
```

Neighbouring windows differ by two elements, so the sum is not recomputed: O(n) instead of O(n·k).

## When to use

| Task | Technique | Otherwise |
|---|---|---|
| pair with a sum, array sorted | converging pointers | a hash table if unordered |
| remove elements in place | read and write | a new list if memory does not matter |
| best segment of length k | fixed window | — |

## Try it yourself

<details>
<summary>Call <code>pair_with_sum</code> on an unsorted list.</summary>

A false `None` is possible: the discarding argument relies on order.

</details>

<details>
<summary>What does <code>best_window</code> return if k exceeds the length?</summary>

The sum of the whole list: the slice is shorter and the loop does not run. If that is an error, check explicitly.

</details>

## Beginner mistakes

- ❌ `left <= right` for a pair → ✅ `left < right`, otherwise an element is taken twice.
- ❌ Recomputing the window `sum` in the loop.
- ❌ Forgetting the sorting precondition.

## Summary

- Pointers do not go back, which gives O(n).
- Correctness comes from the fact that what is discarded cannot be in the answer.
- A window keeps accumulated state.

**Next:** a variable-length window — in [advanced theory](advanced.en.md).

## Related materials

- [Arrays](../02-arrays-and-linked-lists/basics.en.md)

## Sources

- [Python: sequence types](https://docs.python.org/3/library/stdtypes.html#sequence-types-list-tuple-range)
