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
updated: 2026-12-08
---

# Dynamic programming: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [recursion](../04-recursion-and-binary-search/basics.en.md) · **Time:** ~1 h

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

## Beginner mistakes

- ❌ Writing code before defining the state → ✅ first the sentence "`dp[i]` is …".
- ❌ Forgetting base cases → ✅ test the empty input.
- ❌ Not distinguishing "no solution" from "zero" → ✅ a separate value.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)

## Sources

- [Python: functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [cp-algorithms: Introduction to Dynamic Programming](https://cp-algorithms.com/dynamic_programming/intro-to-dp.html)
