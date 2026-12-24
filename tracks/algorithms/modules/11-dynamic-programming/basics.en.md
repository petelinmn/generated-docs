---
title: "Dynamic programming: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Dynamic programming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [recursion](../04-recursion-and-binary-search/basics.en.md) · **Time:** ~1 h

## What this module is about

[Recursion](../04-recursion-and-binary-search/basics.en.md) easily describes a task through subproblems but may solve the same subproblems millions of times, and [greedy](../10-greedy/basics.en.md) is not always correct. Dynamic programming (DP) combines both approaches. By the end of the module the reader can:

- turn recursion into a solution with memoisation (`functools.cache`);
- fill a table bottom-up and restore the answer itself and not only the number;
- state the DP state in one sentence before writing code.

## The model: a notebook

A calculator writes each result into a notebook and checks it before working: there are no repeats. **Dynamic programming** applies if a task splits into **subproblems** that repeat (overlap) and the answer is built from answers to subproblems (optimal substructure). A **state** is a set of parameters that defines a subproblem uniquely (`dp[i]`, `best[i][w]`). Two ways: **memoisation** (top-down: recursion with a cache, only needed states are computed) and **tabulation** (bottom-up: a table in an order where needed values are ready).

```mermaid
flowchart TD
  A["fib(5)"] --> B["fib(4)"]
  A --> C["fib(3)"]
  B --> D["fib(3)"]
  B --> E["fib(2)"]
  D -.-> F["computed once, then cached"]
```

## Why it matters

Naive recursion for Fibonacci computes the same values millions of times. Remembering them is enough.

## Memoization

Ordinary recursion plus a cache. There are as many computations as distinct arguments.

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

## Tabulation

Fill a table in an order where the needed values are ready. In how many ways can a staircase be climbed with steps of 1, 2, 3:

```python
def ways(n, steps=(1, 2, 3)):
    dp = [1] + [0] * n                 # dp[i]: number of ways to reach step i
    for i in range(1, n + 1):
        dp[i] = sum(dp[i - s] for s in steps if s <= i)
    return dp[n]

print(ways(4), ways(30))
```

```text
7 53798080
```

## Coin change with reconstruction

`best[a]` is the fewest coins for amount `a`; to get the coins themselves, remember the last one.

```python
def min_coins(amount, coins):
    INF = amount + 1
    best, last = [0] + [INF] * amount, [0] * (amount + 1)
    for a in range(1, amount + 1):
        for c in coins:
            if c <= a and best[a - c] + 1 < best[a]:
                best[a], last[a] = best[a - c] + 1, c
    if best[amount] == INF:
        return None
    used = []
    while amount:
        used.append(last[amount])
        amount -= last[amount]
    return used

print(min_coins(6, [1, 3, 4]), min_coins(7, [2, 4]))
```

```text
[3, 3] None
```

## A scenario: a backpack and a call counter

First the gain from remembering is measured and then the knapsack task is solved: choose items with the maximum total value under a weight limit. The table is filled by subproblems "the best value for the first `i` items and capacity `w`".

```python
from functools import cache

naive_calls = 0
def fib_naive(n):
    global naive_calls
    naive_calls += 1
    return n if n < 2 else fib_naive(n - 1) + fib_naive(n - 2)

cached_calls = 0
@cache
def fib_cached(n):
    global cached_calls
    cached_calls += 1
    return n if n < 2 else fib_cached(n - 1) + fib_cached(n - 2)

fib_naive(27); fib_cached(27)
print("fib(27) calls: naive", naive_calls, "cached", cached_calls)

# 0/1 knapsack: pick items for a backpack of limited weight
items = [("server", 6, 30), ("laptop", 5, 24), ("camera", 5, 24)]   # name, weight, value
CAPACITY = 10

def knapsack(items, capacity):
    # best[i][w]: the best value using the first i items with capacity w
    best = [[0] * (capacity + 1) for _ in range(len(items) + 1)]
    for i, (_, weight, value) in enumerate(items, 1):
        for w in range(capacity + 1):
            best[i][w] = best[i - 1][w]                       # skip the item
            if weight <= w:
                best[i][w] = max(best[i][w], best[i - 1][w - weight] + value)   # take it
    chosen, w = [], capacity
    for i in range(len(items), 0, -1):                        # walk back to find the items
        if best[i][w] != best[i - 1][w]:
            chosen.append(items[i - 1][0])
            w -= items[i - 1][1]
    return best[-1][-1], chosen[::-1]

print("dynamic programming:", knapsack(items, CAPACITY))

# Greedy by value per weight for comparison
left, total, picked = CAPACITY, 0, []
for name, weight, value in sorted(items, key=lambda x: x[2] / x[1], reverse=True):
    if weight <= left:
        left -= weight; total += value; picked.append(name)
print("greedy by density:  ", (total, picked))
```

```text
fib(27) calls: naive 635621 cached 28
dynamic programming: (48, ['laptop', 'camera'])
greedy by density:   (30, ['server'])
```

### Walkthrough

- Naive recursion for `fib(27)` makes 635,621 calls and the cached one makes 28 (one per argument from 0 to 27). The subproblems overlap, so remembering removes repetitions.
- In the knapsack the state is a pair "how many items are considered, which capacity". For each item there are two options: skip (`best[i-1][w]`) or take (`best[i-1][w - weight] + value`). The answer is in the bottom-right corner of the table; time and memory are `O(n · W)`.
- Reconstruction: if `best[i][w]` differs from `best[i-1][w]`, item `i` was taken and the capacity decreases by its weight.
- Greedy by value per weight took `server` (30 against 48): no room was left and two items of weight 5 would give more. Here there is no divisibility and the best "density" does not guarantee the optimum. This is the same reason why greedy change fails ([module 10](../10-greedy/basics.en.md)).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the number of ways, a minimum or maximum over choices (stairs, change, knapsack) | DP | brute force |
| subproblems overlap | DP | plain recursion |
| subproblems do not overlap (merge sort) | divide and conquer | DP |
| a locally best choice is correct | greedy ([module 10](../10-greedy/basics.en.md)) | DP (excessive) |
| all solutions are needed, not one number | backtracking ([module 12](../12-backtracking/basics.en.md)) | DP by count |

Comparison with analogues: Memoisation is simpler to write and computes only what is needed but recursion hits the depth limit ([module 04](../04-recursion-and-binary-search/basics.en.md)); tabulation is faster and allows keeping only the last row of the table. DP gives the exact optimum unlike greedy but costs `O(number of states)` memory and time. See the [advanced theory](advanced.en.md).

## Try it yourself

1. How many calls does `fib_cached(27)` make if `fib_cached(30)` is called first?
2. What are the time and memory of the knapsack for 100 items and capacity 10,000?
3. How to keep only two rows of the knapsack table and what is lost?

<details>
<summary>Answers</summary>

1. No new ones: the values for 0–27 are already in the cache when computing the 30th.
2. The table has 101 × 10,001 ≈ 1 million cells: time and memory `O(n · W)`. The dependency on `W` is "pseudo-polynomial": capacity grows exponentially in the number of bits.
3. Row `i` depends only on row `i-1` so two are enough (or one if `w` goes backwards); the ability to restore the set of items from the table is lost.

</details>

## Beginner mistakes

- ❌ Writing code before defining the state → ✅ first the sentence "`dp[i]` is …".
- ❌ Forgetting base cases → ✅ test the empty input.
- ❌ Not distinguishing "no solution" from "zero" → ✅ a separate value.

## Summary

- DP applies with overlapping subproblems and optimal substructure.
- Memoisation is recursion with a cache (`@cache`); tabulation is a bottom-up table.
- First the state is formulated ("`dp[i]` is …"), then the transition and base cases.
- The answer itself is restored by walking back through the table or by remembering the last choice.
- The DP time equals the number of states times the cost of a transition.

**Next:** how to enumerate all solutions and not only count the best one — with backtracking, in [module 12](../12-backtracking/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)

## Sources

- [Python: functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [cp-algorithms: Introduction to Dynamic Programming](https://cp-algorithms.com/dynamic_programming/intro-to-dp.html)
