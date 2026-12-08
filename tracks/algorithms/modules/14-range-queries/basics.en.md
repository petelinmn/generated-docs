---
title: "Range queries and tries: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 14-range-queries
part: 3
tags: [computer-science, prefix-sums, segment-tree, fenwick-tree, sparse-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Range queries and tries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays](../02-arrays-and-linked-lists/basics.en.md) · **Time:** ~1 h

## Why it matters

A thousand "sales for a period" queries over a million days computed naively means a billion operations.

## Prefix sums

One pass up front — and the sum of any range is the difference of two numbers.

```python
from itertools import accumulate

a = [5, 2, 8, 1, 9, 3]
prefix = [0, *accumulate(a)]
print(prefix)
print(prefix[5] - prefix[1])       # sum of a[1:5]
```

```text
[0, 5, 7, 15, 16, 25, 28]
20
```

## Difference array

For many range additions when values are needed at the end.

```python
from itertools import accumulate

n = 6
diff = [0] * (n + 1)

def add(left, right, value):          # add to a[left:right] in O(1)
    diff[left] += value
    diff[right] -= value

add(1, 4, 5)
add(2, 6, 2)
print(list(accumulate(diff[:n])))
```

```text
[0, 5, 7, 7, 2, 2]
```

## 2D sums

```python
grid = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]
P = [[0] * 4 for _ in range(4)]
for r in range(3):
    for c in range(3):
        P[r + 1][c + 1] = grid[r][c] + P[r][c + 1] + P[r + 1][c] - P[r][c]

def rect(r1, c1, r2, c2):           # half-open rectangle
    return P[r2][c2] - P[r1][c2] - P[r2][c1] + P[r1][c1]

print(rect(1, 1, 3, 3))
```

```text
28
```

## Beginner mistakes

- ❌ Mixing half-open and closed ranges → ✅ use `[l, r)` everywhere.
- ❌ Prefixes without a leading zero → ✅ with it there are no special cases.
- ❌ Prefix sums with frequent updates → ✅ a Fenwick tree.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)

## Sources

- [Python: itertools.accumulate](https://docs.python.org/3/library/itertools.html#itertools.accumulate)
