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
updated: 2026-12-08
---

# Greedy algorithms: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [sorting](../05-sorting/basics.en.md) · **Time:** ~1 h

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

## Beginner mistakes

- ❌ Assuming the "obviously best" criterion is right → ✅ look for a counterexample.
- ❌ Testing one example → ✅ compare with brute force on random small inputs.
- ❌ Not deciding whether touching intervals overlap → ✅ fix it explicitly.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)

## Sources

- [Python: sorted and key functions](https://docs.python.org/3/howto/sorting.html)
- [cp-algorithms: Scheduling jobs on one machine](https://cp-algorithms.com/schedules/schedule_one_machine.html)
