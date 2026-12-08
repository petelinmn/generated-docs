---
title: "Recursion and binary search: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Recursion and binary search: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** functions and [complexity analysis](../01-complexity-analysis/basics.en.md) · **Time:** ~1.5 h

## Why it matters

Much data is nested inside itself: folders, comments with replies, bracketed expressions. It is convenient to process it with a function that calls itself.

## Base case and step

```python
def total(node):
    if isinstance(node, int):                    # base case
        return node
    return sum(total(child) for child in node)   # recursive step

print(total([1, [2, [3, 4]], 5]))
```

```text
15
```

Without a base case the calls never end.

## Call stack

Each call waits for the result of the nested one and keeps its variables in a stack frame.

```python
def factorial(n, depth=0):
    print("  " * depth + f"factorial({n})")
    if n <= 1:
        return 1
    return n * factorial(n - 1, depth + 1)

print(factorial(3))
```

```text
factorial(3)
  factorial(2)
    factorial(1)
6
```

## Binary search

Look at the middle and discard the half where the answer cannot be.

```python
def binary_search(a, target):
    lo, hi = 0, len(a)              # search in [lo, hi)
    while lo < hi:
        mid = (lo + hi) // 2
        if a[mid] < target:
            lo = mid + 1
        else:
            hi = mid
    return lo if lo < len(a) and a[lo] == target else -1

a = [2, 5, 8, 12, 16, 23]
print(binary_search(a, 12), binary_search(a, 7))
```

```text
3 -1
```

The range halves at every step: `O(log n)` steps.

## Beginner mistakes

- ❌ No base case, or the step does not shrink the problem → ✅ check both.
- ❌ A forgotten `return` before the recursive call → ✅ the function returns `None`.
- ❌ `lo = mid` instead of `mid + 1` → ✅ with `hi = lo + 1` the loop never ends.

## Related materials

- [Python functions](../../../python/modules/03-control-flow-and-functions/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: Defining Functions](https://docs.python.org/3/tutorial/controlflow.html#defining-functions)
- [Python: bisect](https://docs.python.org/3/library/bisect.html)
