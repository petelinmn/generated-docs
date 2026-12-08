---
title: "Dynamic programming"
lang: en
track: algorithms
kind: module
doc: overview
slug: 11-dynamic-programming
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Dynamic programming

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Dynamic programming (DP) solves a problem through its subproblems and computes each once. It works when subproblems repeat and the best solution is composed of best solutions of the parts. This turns exponential search into a polynomial algorithm.

## Key ideas

- Two signs: overlapping subproblems and optimal substructure.
- The key is defining the state: what `dp[i]` means.
- Memoization goes top-down, tabulation bottom-up.
- Time = number of states × cost of a transition.
- Memory often shrinks to one or two rows.
- The answer is reconstructed from recorded choices.

## Minimal example

```python
from functools import cache

calls = 0

@cache
def fib(n):
    global calls
    calls += 1
    return n if n < 2 else fib(n - 1) + fib(n - 2)

print(fib(80), calls)
```

```text
23416728348467685 81
```

## When to use and when not

- ✅ Counting and optimization with repeating subproblems.
- ✅ String comparison, knapsack, scheduling.
- ❌ Subproblems do not repeat: that is plain [divide and conquer](../04-recursion-and-binary-search/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | memoization and tabulation, coin change |
| [2. Advanced](advanced.en.md) | knapsack, LCS, edit distance, increasing subsequence |
| [3. Expert](expert.en.md) | DP over subsets, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 11-dynamic-programming level 5` |
| 6. Tests | not generated yet — `/learn algorithms 11-dynamic-programming level 6` |

## Related materials

- Prerequisites: [04 · Recursion](../04-recursion-and-binary-search/overview.en.md)
- Next: [12 · Backtracking](../12-backtracking/overview.en.md)
- When greedy is enough: [greedy algorithms](../10-greedy/overview.en.md)
