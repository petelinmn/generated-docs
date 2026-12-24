---
title: "Greedy algorithms: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 10-greedy
part: 2
tags: [computer-science, greedy, huffman, scheduling]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Greedy algorithms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [sorting](../05-sorting/basics.en.md) · **Time:** ~1 h

## What this module is about

Sorting from [module 05](../05-sorting/basics.en.md) often turns a brute force into a single pass. Greedy algorithms work this way: at every step they take the locally best option and never go back. By the end of the module the reader can:

- solve non-overlapping interval selection in one pass over a sorted list;
- understand that correctness depends on the sort criterion;
- recognise tasks where greedy fails (making change) and check a greedy idea against brute force.

## The model: filling a schedule

You need to fit as many meetings into a day as possible. Take the one that ends earliest: it leaves the most free time. A **greedy algorithm** picks at every step the option best by a simple criterion and never reconsiders it. It is fast (usually `O(n log n)` because of sorting) but works only when the task has a special structure: a locally best choice is part of an optimal solution. If not, greedy gives an answer that looks reasonable but is not optimal.

```mermaid
flowchart LR
  A[Sort by the chosen criterion] --> B[Take the next candidate]
  B --> C{Fits?}
  C -- yes --> D[Add to the answer]
  C -- no --> E[Skip]
  D --> B
  E --> B
```

## Why it matters

Trying all options grows exponentially. Sometimes the structure of a problem lets you solve it in one pass.

## Interval selection

Choose as many non-overlapping meetings as possible. Take the one that finishes earliest: it leaves the most room for the rest.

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

## The criterion matters

```python
intervals = [(0, 10), (1, 2), (3, 4), (5, 6)]

def pick(key):
    chosen = []
    for s, e in sorted(intervals, key=key):
        if all(e <= a or s >= b for a, b in chosen):
            chosen.append((s, e))
    return len(chosen)

print("by start:", pick(lambda x: x[0]))
print("by end:  ", pick(lambda x: x[1]))
```

```text
by start: 1
by end:   3
```

## Coin change

Taking the largest coin works for familiar denominations but not for any.

```python
def greedy_change(amount, coins):
    used = []
    for coin in sorted(coins, reverse=True):
        while amount >= coin:
            amount -= coin
            used.append(coin)
    return used

print(greedy_change(63, [1, 5, 10, 25]))
print(greedy_change(6, [1, 3, 4]), "but [3, 3] is better")
```

```text
[25, 25, 10, 1, 1, 1]
[4, 1, 1] but [3, 3] is better
```

## A scenario: checking a greedy strategy against brute force

A greedy idea cannot be taken on faith: it is checked on random small inputs against brute force. Below are two tasks: choosing meetings (greedy is provably correct) and making change (not for arbitrary denominations).

```python
import random
from itertools import combinations

def greedy_meetings(intervals):
    chosen, last_end = [], float("-inf")
    for s, e in sorted(intervals, key=lambda x: x[1]):
        if s >= last_end:
            chosen.append((s, e))
            last_end = e
    return len(chosen)

def brute_meetings(intervals):
    """Try every subset and keep the largest one without overlaps."""
    best = 0
    for size in range(len(intervals), 0, -1):
        for subset in combinations(sorted(intervals), size):
            if all(a[1] <= b[0] for a, b in zip(subset, subset[1:])):
                return size
    return best

def greedy_change(amount, coins):
    count = 0
    for coin in sorted(coins, reverse=True):
        count += amount // coin
        amount %= coin
    return count

def best_change(amount, coins):
    """Dynamic programming: the minimum number of coins for every amount."""
    best = [0] + [10**9] * amount
    for a in range(1, amount + 1):
        best[a] = min(best[a - c] + 1 for c in coins if c <= a)
    return best[amount]

random.seed(7)
bad = 0
for _ in range(300):
    items = [(s, s + random.randint(1, 5)) for s in (random.randint(0, 12) for _ in range(8))]
    if greedy_meetings(items) != brute_meetings(items):
        bad += 1
print("meetings: greedy differs from brute force in", bad, "of 300 cases")

bad, example = 0, None
for _ in range(300):
    coins = sorted({1, *random.sample(range(2, 15), 3)})
    amount = random.randint(10, 40)
    if greedy_change(amount, coins) != best_change(amount, coins):
        bad += 1
        example = example or (amount, coins, greedy_change(amount, coins), best_change(amount, coins))
print("coins: greedy differs from the optimum in", bad, "of 300 cases")
print("first counterexample (amount, coins, greedy, optimal):", example)
```

```text
meetings: greedy differs from brute force in 0 of 300 cases
coins: greedy differs from the optimum in 76 of 300 cases
first counterexample (amount, coins, greedy, optimal): (14, [1, 4, 10, 12], 3, 2)
```

### Walkthrough

- The choice of meetings by earliest finish matched the brute force over all subsets in all 300 cases: the output "differs in 0". This is not a proof but a strong signal; the proof is the argument "the meeting with the earliest end leaves the most room for the rest".
- For coins greedy differs from the optimum in a noticeable part of random denomination systems. The test finds a counterexample automatically: greedy takes more coins than dynamic programming ([module 11](../11-dynamic-programming/basics.en.md)).
- The method of checking is universal: a fast solution is compared with a slow but obviously correct one on small random inputs. A fixed `seed` makes the run repeatable.
- Subset brute force grows as `2^n` so it suits checking only on small `n` (here 8).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| choosing non-overlapping intervals | greedy by earliest end | brute force |
| making change with a canonical system (1, 5, 10, 25) | greedy | — |
| making change with arbitrary denominations | dynamic programming ([module 11](../11-dynamic-programming/basics.en.md)) | greedy |
| shortest paths, spanning tree | greedy in Dijkstra and Kruskal ([module 09](../09-shortest-paths-and-mst/basics.en.md)) | — |
| a knapsack with indivisible items | dynamic programming | greedy by value density |

Comparison with analogues: Greedy is faster and simpler than dynamic programming but needs a proof (the exchange argument) or a check on small inputs; DP always finds the optimum in its class of tasks but uses more memory. Backtracking ([module 12](../12-backtracking/basics.en.md)) is universal but exponential. See the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `max_meetings` return if meetings are sorted by start instead of end? Check on `[(0, 10), (1, 2), (3, 4)]`.
2. For which minimal subset of denominations `[1, 3, 4]` does greedy fail on the amount 6?
3. How does the meeting selection change if meetings that only touch count as overlapping?

<details>
<summary>Answers</summary>

1. By start the first is `(0, 10)` and it takes the whole day: one meeting instead of two. The criterion decides correctness.
2. Greedy takes 4 + 1 + 1 (three coins) and the optimum is 3 + 3 (two coins).
3. The condition `start >= last_end` must become `start > last_end`: the answer may get shorter, so the border is fixed explicitly.

</details>

## Beginner mistakes

- ❌ Assuming the "obviously best" criterion is right → ✅ look for a counterexample.
- ❌ Testing one example → ✅ compare with brute force on random small inputs.
- ❌ Not deciding whether touching intervals overlap → ✅ fix it explicitly.

## Summary

- A greedy algorithm takes the locally best option at each step and never returns; usually sorting plus one pass.
- Correctness depends on the criterion: intervals need the earliest end, not start or length.
- For arbitrary coin denominations greedy is wrong and dynamic programming is needed.
- A greedy idea is checked with an exchange argument or against brute force on small random inputs.
- Dijkstra and Kruskal are greedy algorithms with proofs.

**Next:** how to solve tasks where greedy fails by splitting into subproblems with memoisation — in [module 11](../11-dynamic-programming/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)

## Sources

- [Python: sorted and key functions](https://docs.python.org/3/howto/sorting.html)
- [cp-algorithms: Scheduling jobs on one machine](https://cp-algorithms.com/schedules/schedule_one_machine.html)
