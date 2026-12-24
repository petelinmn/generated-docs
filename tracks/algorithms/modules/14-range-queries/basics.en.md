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
updated: 2026-12-24
---

# Range queries and tries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays](../02-arrays-and-linked-lists/basics.en.md) · **Time:** ~1 h

## What this module is about

Arrays from [module 02](../02-arrays-and-linked-lists/basics.en.md) are easy to traverse but "sum on a segment" queries repeated over thousands of ranges turn into billions of operations. By the end of the module the reader can:

- compute segment sums in `O(1)` after one pass (prefix sums);
- apply many additions to ranges with a difference array;
- compute rectangle sums in a table and use a Fenwick tree when values change.

## The model: an odometer

A speedometer with mileage: to learn the distance between two points there is no need to recount the road, subtracting the readings is enough. **Prefix sums** are an array where `prefix[i]` equals the sum of the first `i` elements; the sum of the segment `[l, r)` equals `prefix[r] - prefix[l]`. A **difference array** is the reverse idea: store changes at the borders of ranges and restore values by summing. Both techniques pay with one pass in advance so that queries or updates cost `O(1)`.

```mermaid
flowchart LR
  A["a = 5 2 8 1 9 3"] -->|accumulate| P["prefix = 0 5 7 15 16 25 28"]
  P --> Q["sum of a[1:5] = prefix[5] - prefix[1] = 20"]
```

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

## A scenario: sales reports for a period

A shop stores sales for 100,000 days and analysts ask "how much was sold from day `l` to day `r`". The solution is compared with naive summation and then a Fenwick tree is shown for the case when values change.

```python
import random
from itertools import accumulate

random.seed(3)
N, Q = 100_000, 2_000
sales = [random.randint(0, 100) for _ in range(N)]
queries = []
for _ in range(Q):
    left = random.randrange(N)
    queries.append((left, random.randint(left + 1, N)))           # half-open [left, right)

# naive: add up every day of every query
naive_ops = 0
naive = []
for left, right in queries:
    naive.append(sum(sales[left:right]))
    naive_ops += right - left

# prefix sums: one pass, then two reads per query
prefix = [0, *accumulate(sales)]
fast = [prefix[right] - prefix[left] for left, right in queries]

print("same answers:", naive == fast)
print("additions: naive", naive_ops, "| prefix", N + 2 * Q)

# Fenwick tree: prefix sums that also support point updates in O(log n)
class Fenwick:
    def __init__(self, n):
        self.tree = [0] * (n + 1)
    def add(self, i, delta):          # i is 0-based
        i += 1
        while i < len(self.tree):
            self.tree[i] += delta
            i += i & -i
    def prefix(self, i):              # sum of the first i elements
        total = 0
        while i > 0:
            total += self.tree[i]
            i -= i & -i
        return total

fw = Fenwick(8)
for day, amount in enumerate([5, 2, 8, 1, 9, 3, 4, 7]):
    fw.add(day, amount)
print("sum of days 2..5:", fw.prefix(6) - fw.prefix(2))
fw.add(3, 10)                         # a late order of 10 for day 3
print("after the update:", fw.prefix(6) - fw.prefix(2))
```

```text
same answers: True
additions: naive 49457137 | prefix 104000
sum of days 2..5: 21
after the update: 31
```

### Walkthrough

- The answers matched (`same answers: True`) and the number of additions differs by about two and a half orders of magnitude (49,457,137 against 104,000): the naive path adds all days of the range for each query and prefix sums spend one pass of `N` and two reads per query.
- The ranges are half-open `[left, right)` and the prefix array starts with zero: then a sum is `prefix[right] - prefix[left]` without special cases.
- Prefix sums are fast while data does not change. One change would force recomputing up to `N` values. A **Fenwick tree** stores partial sums so that both an update and a prefix query take `O(log n)` steps: the index jumps by `i & -i` (the lowest set bit).
- In the output the late order on day 3 increased the sum of days 2–5 by exactly 10.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| many sum queries, data does not change | prefix sums | brute force for every query |
| many additions to ranges, values needed at the end | a difference array | updating one by one |
| sum queries and point updates mixed | a Fenwick tree | prefix sums (recomputing) |
| min/max queries on a segment | a sparse table, a segment tree ([advanced theory](advanced.en.md)) | prefix sums |
| queries over values in a database | an index and aggregates ([PostgreSQL](../../../postgresql/modules/05-indexes/basics.en.md)) | loading all data into memory |

Comparison with analogues: Prefix sums are simple and give `O(1)` per query but do not tolerate updates; a Fenwick tree gives `O(log n)` for both query and update with little code; a segment tree is more flexible (min, max, lazy updates) but longer. The naive approach is the simplest and enough for a handful of queries.

## Try it yourself

1. What is the sum of `a[2:4]` for `a = [5, 2, 8, 1, 9, 3]` through `prefix`?
2. Why does the prefix array start with zero?
3. What does `prefix(0)` return in a Fenwick tree and how many steps does `add` take for `n = 8`?

<details>
<summary>Answers</summary>

1. `prefix[4] - prefix[2] = 16 - 7 = 9` which equals `8 + 1`.
2. Then the sum from the beginning is `prefix[r] - prefix[0] = prefix[r]` and the case `l = 0` needs no special handling.
3. `0`: the loop does not run. `add` takes at most `log2(8) + 1 = 4` steps.

</details>

## Beginner mistakes

- ❌ Mixing half-open and closed ranges → ✅ use `[l, r)` everywhere.
- ❌ Prefixes without a leading zero → ✅ with it there are no special cases.
- ❌ Prefix sums with frequent updates → ✅ a Fenwick tree.

## Summary

- After one pass prefix sums give the sum of any segment in `O(1)` as a difference of two numbers.
- Half-open ranges `[l, r)` and a leading zero remove special cases.
- A difference array applies many additions to ranges in `O(1)` each.
- For a 2D table an inclusion–exclusion formula with four terms works.
- If values change a Fenwick tree (or a segment tree) is needed.

**Next:** how to test membership of a set using thousands of times less memory at the cost of rare errors — in [module 15](../15-probabilistic-structures/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)

## Sources

- [Python: itertools.accumulate](https://docs.python.org/3/library/itertools.html#itertools.accumulate)
