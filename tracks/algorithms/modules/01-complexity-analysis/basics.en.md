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
updated: 2026-12-08
---

# Complexity analysis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** loops and functions in any language · **Time:** ~1 h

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

## Beginner mistakes

- ❌ "One loop means `O(n)`" → ✅ check the cost of the body: `x in some_list` inside a loop gives `O(n²)`.
- ❌ "`O(1)` is always faster than `O(n)`" → ✅ the notation is about growth, not the time on a small input.
- ❌ "Half a pass is `O(n/2)`" → ✅ constants are not written: `O(n)`.

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: Time complexity](https://docs.python.org/3/builtins/time-complexity.html)
- [MIT 6.006: Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
