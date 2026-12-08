---
title: "Recursion and binary search: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 04-recursion-and-binary-search
part: 1
tags: [computer-science, algorithms, recursion, binary-search, memoization]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Recursion and binary search: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Divide and conquer

Divide, solve the parts, combine. You can find an array maximum this way, but the benefit appears when combining is cheaper than the straightforward solution. An example is fast exponentiation: one subproblem of half the size.

```python
calls = 0

def power(x, n):
    global calls
    calls += 1
    if n == 0:
        return 1
    half = power(x, n // 2)
    return half * half * (x if n % 2 else 1)

print(power(3, 13), calls)
```

```text
1594323 5
```

If you write `power(x, n // 2) * power(x, n // 2)`, there are `O(n)` calls.

## Memoization

When subproblems repeat, remember the result.

```python
from functools import cache

@cache
def ways(n):                 # climb n stairs by 1 or 2 steps
    if n <= 1:
        return 1
    return ways(n - 1) + ways(n - 2)

print(ways(40), ways.cache_info().currsize)
```

```text
165580141 41
```

`O(n)` computations instead of an exponential number.

## The bisect module

```python
from bisect import bisect_left, bisect_right, insort

a = [1, 3, 3, 3, 7]
print(bisect_left(a, 3), bisect_right(a, 3))
print(bisect_right(a, 3) - bisect_left(a, 3))   # count of 3
insort(a, 5)
print(a)
```

```text
1 4
3
[1, 3, 3, 3, 5, 7]
```

`bisect_left` is the first position with an element `>= x`, `bisect_right` with an element `> x`. `insort` searches in `O(log n)` but inserts in `O(n)`.

## Binary search on the answer

If the question "is `k` enough?" is monotonic (`k` is enough, so `k + 1` is too), the smallest `k` is found by binary search. Example: the smallest truck capacity that ships the loads in order within `days` days.

```python
def min_capacity(weights, days):
    def fits(capacity):
        used, load = 1, 0
        for w in weights:
            if load + w > capacity:
                used, load = used + 1, 0
            load += w
        return used <= days

    lo, hi = max(weights), sum(weights)
    while lo < hi:
        mid = (lo + hi) // 2
        if fits(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo

print(min_capacity([1, 2, 3, 4, 5, 6, 7, 8, 9, 10], 5))
```

```text
15
```

Complexity `O(n log S)`, where `S` is the total weight.

## Best practices

- State the invariant: what is guaranteed left of `lo` and right of `hi`.
- Use a loop for linear recursion and your own stack for traversing deep structures.
- Use `bisect` instead of writing the search again.

## Common mistakes

- ❌ Memoizing a function with mutable arguments → ✅ cache keys must be hashable.
- ❌ Wrong bounds in a search on the answer → ✅ `lo` must not exceed the answer, `hi` must surely work.
- ❌ Slices in recursion → ✅ pass indexes.

## Comparison with other tracks

In C# these are `Array.BinarySearch` and `List<T>.BinarySearch`: for a missing element they return a negative number — the bitwise complement of the insertion position.

## Related materials

- Next: [expert theory](expert.en.md)
- [Python decorators](../../../python/modules/10-decorators-and-closures/overview.en.md)

## Sources

- [Python: bisect](https://docs.python.org/3/library/bisect.html)
- [Python: functools.cache](https://docs.python.org/3/library/functools.html#functools.cache)
- [.NET: Array.BinarySearch](https://learn.microsoft.com/en-us/dotnet/api/system.array.binarysearch)
