---
title: "Greedy algorithms"
lang: en
track: algorithms
kind: module
doc: overview
slug: 10-greedy
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Greedy algorithms

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A greedy algorithm takes the best option "here and now" at every step and never reconsiders. When that is valid, the solution is short and fast. When it is not, it silently returns a non-optimal answer, so correctness must be proven or at least tested.

## Key ideas

- The greedy choice property: the locally best step belongs to some optimal solution.
- The selection criterion decides everything.
- It is proven by exchange: an optimal solution is turned into the greedy one without loss.
- It is usually sorting or a heap.
- One counterexample refutes a greedy rule.
- For NP-hard problems greedy gives an approximation.

## Minimal example

```python
def max_meetings(intervals):
    chosen, last_end = [], float("-inf")
    for start, end in sorted(intervals, key=lambda x: x[1]):   # earliest finish first
        if start >= last_end:
            chosen.append((start, end))
            last_end = end
    return chosen

print(max_meetings([(1, 4), (3, 5), (0, 6), (5, 7), (8, 9), (5, 9)]))
```

```text
[(1, 4), (5, 7), (8, 9)]
```

## When to use and when not

- ✅ Deadline scheduling, interval selection, prefix codes, spanning trees.
- ✅ A fast approximate solution is needed.
- ❌ A choice now restricts the future: look at [dynamic programming](../11-dynamic-programming/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the idea, interval selection, coin change and where it breaks |
| [2. Advanced](advanced.en.md) | Huffman codes, fractional knapsack, scheduling |
| [3. Expert](expert.en.md) | proofs, approximations, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 10-greedy level 5` |
| 6. Tests | not generated yet — `/learn algorithms 10-greedy level 6` |

## Related materials

- Prerequisites: [05 · Sorting](../05-sorting/overview.en.md), [07 · Heaps](../07-heaps-and-priority-queues/overview.en.md)
- Next: [11 · Dynamic programming](../11-dynamic-programming/overview.en.md)
- Greedy algorithms on graphs: [spanning trees](../09-shortest-paths-and-mst/overview.en.md)
- Greedy as an approximation for hard problems: [theory of computation · 10](../../../theory-of-computation/modules/10-coping-with-hardness/overview.en.md)
