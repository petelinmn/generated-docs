---
title: "Complexity analysis: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 01-complexity-analysis
part: 1
tags: [computer-science, algorithms, complexity, big-o, amortized-analysis]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Complexity analysis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** loops and functions in any language · **Time:** ~1 h

## What this module is about

An algorithm is a sequence of steps for solving a problem. Two algorithms can give one answer but one handles a million records in a second and the other does not finish in a day. This module opens the track and gives a language for such a comparison: an estimate of how the number of steps grows. By the end of the module the reader can:

- count the steps of a simple algorithm depending on the input size `n`;
- write an estimate in big-O notation and name the main classes;
- estimate code by rules: consecutive blocks add, nested loops multiply, halving gives `log n`;
- see typical estimation mistakes (constants, different variables, the worst case).

## The model: how work grows with problem size

Running time depends on the machine, the language and the data so comparing algorithms with a stopwatch is unreliable. Instead the **number of basic steps as a function of the input size `n`** is counted. An analogy: a trip. It does not matter whether you go by bike or by car: what matters is whether the route grows linearly with the city (walking every street) or hardly grows (looking up an alphabetical index). **Big-O notation** keeps the main thing: how fast the number of steps grows, dropping constants and weak terms. Two inputs: the "best" and the "worst" cases; unless said otherwise the worst is estimated.

```mermaid
flowchart LR
  A["algorithm"] --> S["count basic steps T(n)"]
  S --> B["drop constants and small terms"]
  B --> O["O(f(n)): the growth class"]
  O --> C["compare: O(log n) < O(n) < O(n log n) < O(n²) < O(2ⁿ)"]
```

## Why it matters

Code that is instant on 100 records may hang on a million. You cannot always measure that in advance: the data does not exist yet. But you can work out how the number of steps depends on the input size `n`.

## Counting steps

Two ways to find a value in a sorted list: look at everything in turn, or discard half each time.

```python
def linear_steps(items, target):
    steps = 0
    for x in items:
        steps += 1
        if x == target:
            break
    return steps

def binary_steps(items, target):
    lo, hi, steps = 0, len(items), 0
    while lo < hi:
        steps += 1
        mid = (lo + hi) // 2
        if items[mid] == target:
            break
        if items[mid] < target:
            lo = mid + 1
        else:
            hi = mid
    return steps

for n in (1_000, 1_000_000):
    data = list(range(n))
    print(n, linear_steps(data, -1), binary_steps(data, -1))
```

```text
1000 1000 10
1000000 1000000 20
```

The data grew 1000 times: the first algorithm does 1000 times more steps, the second only 10 more. The first grows like `n`, the second like `log n`.

## Big O notation

`O(f(n))` means: from some size on, the number of steps does not exceed `f(n)` times a constant. Therefore:

- constants are dropped: `5n` and `n / 2` are `O(n)`;
- the leading term stays: `n² + 100n + 7` is `O(n²)`.

## Main classes

| Class | Name | Example | Steps at n = 1,000,000 (order) |
|---|---|---|---|
| `O(1)` | constant | array element by index | 1 |
| `O(log n)` | logarithmic | binary search | 20 |
| `O(n)` | linear | one pass | 10⁶ |
| `O(n log n)` | linearithmic | a good sort | 2·10⁷ |
| `O(n²)` | quadratic | all pairs | 10¹² |
| `O(2ⁿ)` | exponential | all subsets | impractical already at n ≈ 50 |

## Rules for code

- Consecutive work adds: `O(n) + O(n²) = O(n²)`.
- Nested loops multiply: `n` by `n` is `O(n²)`.
- If the problem halves at every step, there are `O(log n)` steps.
- Different inputs get different variables: two lists of length `n` and `m` give `O(n·m)`, not `O(n²)`.

All pairs means `n(n−1)/2` comparisons. Doubling the input roughly quadruples the work:

```python
def pairs(n):
    return n * (n - 1) // 2

print(pairs(1000), pairs(2000))
```

```text
499500 1999000
```

## A scenario: finding duplicate order numbers

An export of orders must be checked for equal numbers. Three solutions give one answer but grow differently. Steps are counted instead of using a stopwatch: the result does not depend on the machine.

```python
def has_duplicate_pairs(ids):
    steps = 0
    for i in range(len(ids)):
        for j in range(i + 1, len(ids)):
            steps += 1
            if ids[i] == ids[j]:
                return True, steps
    return False, steps

def has_duplicate_sorted(ids):
    steps = 0
    ordered = sorted(ids)            # about n * log2(n) comparisons, counted below
    steps += len(ids).bit_length() * len(ids)
    for a, b in zip(ordered, ordered[1:]):
        steps += 1
        if a == b:
            return True, steps
    return False, steps

def has_duplicate_set(ids):
    steps, seen = 0, set()
    for x in ids:
        steps += 1
        if x in seen:
            return True, steps
        seen.add(x)
    return False, steps

print(f"{'n':>8} {'all pairs':>14} {'sort + scan':>14} {'set':>10}")
for n in (1_000, 2_000, 4_000):
    ids = list(range(n))             # no duplicates: the worst case
    row = [f(ids)[1] for f in (has_duplicate_pairs, has_duplicate_sorted, has_duplicate_set)]
    print(f"{n:>8} {row[0]:>14,} {row[1]:>14,} {row[2]:>10,}")
```

```text
       n      all pairs    sort + scan        set
    1000        499,500         10,999      1,000
    2000      1,999,000         23,999      2,000
    4000      7,998,000         51,999      4,000
```

### Walkthrough

- "All pairs" makes n(n−1)/2 comparisons: doubling the input from 1000 to 2000 takes the steps 499,500 → 1,999,000, that is about 4 times; this is `O(n²)`.
- "Sort and scan" grows a little more than two times when doubled (10,999 → 23,999): `O(n log n)`.
- The set makes exactly n steps: `O(n)`. The price is memory: `seen` holds up to n numbers.
- The check uses an input without duplicates, the worst case: on an input with a duplicate at the start any solution finishes earlier. In an estimate the worst case matters unless said otherwise.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| choose among several solutions for large data | an `O(...)` estimate | a measurement on a small example |
| understand what happens when data grows 10 times | counting steps, a table of classes | "it is fast on my machine" |
| fine tuning between two `O(n)` solutions | a profiler and measurements | notation alone (constants matter) |
| small data (tens of records) | the simplest and most readable solution | a complex algorithm for the sake of `O` |
| the hidden cost of language operations | know the complexity of `in`, `append`, `sort` etc. | treat them as `O(1)` |

Comparison with analogues: `O` notation is not the only measure: in practice **memory** (space complexity), constants and the processor cache are also considered. `O` describes growth for large `n` and on small `n` a simple `O(n²)` can beat a complex `O(n log n)`; that is why Python's built-in sort switches to insertion for short pieces. The same approach is used in [databases](../../../databases-internals/overview.en.md) when choosing a query plan. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. By how many times do the steps of "all pairs" grow when the input grows from 4000 to 8000?
2. Why is `3n² + 100n + 7` `O(n²)`?
3. What complexity describes a binary search in a sorted list of a million elements and about how many steps is it?

<details>
<summary>Answers</summary>

1. About 4 times: `n(n−1)/2` is proportional to `n²` and `(2n)² = 4n²`.
2. For large `n` the term `3n²` outweighs the rest and the constant 3 is dropped in the notation: only the order of growth matters.
3. `O(log n)`: about 20 steps because 2²⁰ ≈ 10⁶ (in the example above 20 steps on a million).

</details>

## Beginner mistakes

- ❌ "One loop means `O(n)`" → ✅ check the cost of the body: `x in some_list` inside a loop gives `O(n²)`.
- ❌ "`O(1)` is always faster than `O(n)`" → ✅ the notation is about growth, not the time on a small input.
- ❌ "Half a pass is `O(n/2)`" → ✅ constants are not written: `O(n)`.

## Summary

- Algorithms are compared by the number of basic steps as a function of `n` and not by a stopwatch.
- The notation `O(f(n))` drops constants and weak terms and describes growth.
- The main classes in ascending order: `O(1)`, `O(log n)`, `O(n)`, `O(n log n)`, `O(n²)`, `O(2ⁿ)`.
- Consecutive blocks add, nested ones multiply, halving gives `log n`; different inputs get different variables.
- The worst case is estimated unless said otherwise; memory matters too.

**Next:** how the simplest data structures are built and what their operations cost — arrays and linked lists — in [module 02](../02-arrays-and-linked-lists/basics.en.md).

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: Time complexity](https://docs.python.org/3/builtins/time-complexity.html)
- [MIT 6.006: Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
