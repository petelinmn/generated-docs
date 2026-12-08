---
title: "Dynamic programming: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 11-dynamic-programming
part: 2
tags: [computer-science, dynamic-programming, memoization, knapsack, edit-distance]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Dynamic programming: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## 0/1 knapsack

`dp[c]` is the best value with capacity `c`. One row suffices if capacity is traversed downwards.

```python
def knapsack(capacity, items):
    dp = [0] * (capacity + 1)
    for value, weight in items:
        for c in range(capacity, weight - 1, -1):    # downwards: each item at most once
            dp[c] = max(dp[c], dp[c - weight] + value)
    return dp[capacity]

print(knapsack(50, [(60, 10), (100, 20), (120, 30)]))
```

```text
220
```

## Longest common subsequence

`dp[i][j]` is the answer length for prefixes of lengths `i` and `j`.

```python
def lcs(a, b):
    dp = [[0] * (len(b) + 1) for _ in range(len(a) + 1)]
    for i, x in enumerate(a, 1):
        for j, y in enumerate(b, 1):
            dp[i][j] = dp[i - 1][j - 1] + 1 if x == y else max(dp[i - 1][j], dp[i][j - 1])
    out, i, j = [], len(a), len(b)
    while i and j:
        if a[i - 1] == b[j - 1]:
            out.append(a[i - 1])
            i, j = i - 1, j - 1
        elif dp[i - 1][j] >= dp[i][j - 1]:
            i -= 1
        else:
            j -= 1
    return "".join(reversed(out))

print(lcs("programming", "gaming"))
```

```text
gaming
```

## Edit distance

The fewest insertions, deletions and replacements (Levenshtein distance). Two table rows are enough.

```python
def distance(a, b):
    previous = list(range(len(b) + 1))
    for i, x in enumerate(a, 1):
        current = [i]
        for j, y in enumerate(b, 1):
            current.append(min(previous[j] + 1,              # delete x
                               current[j - 1] + 1,           # insert y
                               previous[j - 1] + (x != y)))  # replace or keep
        previous = current
    return previous[-1]

print(distance("kitten", "sitting"), distance("flaw", "lawn"))
```

```text
3 2
```

## Increasing subsequence in O(n log n)

```python
from bisect import bisect_left

def lis_length(a):
    tails = []                          # tails[k]: smallest tail of an increasing run of length k+1
    for x in a:
        i = bisect_left(tails, x)
        tails[i:i + 1] = [x]
    return len(tails)

print(lis_length([10, 9, 2, 5, 3, 7, 101, 18]))
```

```text
4
```

## Best practices

- Write memoization first — it is closer to the definition — then tabulation if needed.
- Estimate the number of states before coding.
- Test small inputs against brute force.

## Common mistakes

- ❌ Mutable arguments to a cached function → ✅ tuples and numbers.
- ❌ Compressing the table to one row and then reconstructing → ✅ reconstruction needs the choices.

## Comparison with other tracks

The same technique — caching a pure function's results — is what [Python decorators](../../../python/modules/10-decorators-and-closures/overview.en.md) are used for.

## Related materials

- Next: [expert theory](expert.en.md)
- [Binary search](../04-recursion-and-binary-search/overview.en.md)

## Sources

- [cp-algorithms: Knapsack](https://cp-algorithms.com/dynamic_programming/knapsack.html)
- [Python: bisect](https://docs.python.org/3/library/bisect.html)
- [cp-algorithms: Longest increasing subsequence](https://cp-algorithms.com/dynamic_programming/longest_increasing_subsequence.html)
