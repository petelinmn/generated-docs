---
title: "Range queries and tries: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 14-range-queries
part: 3
tags: [computer-science, prefix-sums, segment-tree, fenwick-tree, sparse-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Range queries and tries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Lazy propagation.** If a node's range lies entirely inside the updated one, its value is updated at once and a debt is recorded for the children; it is pushed down only when someone has to descend.

```python
class RangeAddSum:
    def __init__(self, n):
        self.n = n
        self.sum = [0] * (4 * n)
        self.lazy = [0] * (4 * n)

    def _apply(self, node, lo, hi, value):
        self.sum[node] += value * (hi - lo)
        self.lazy[node] += value

    def _push(self, node, lo, mid, hi):
        if self.lazy[node]:
            self._apply(2 * node, lo, mid, self.lazy[node])
            self._apply(2 * node + 1, mid, hi, self.lazy[node])
            self.lazy[node] = 0

    def add(self, l, r, value, node=1, lo=0, hi=None):
        hi = self.n if hi is None else hi
        if r <= lo or hi <= l:
            return
        if l <= lo and hi <= r:
            self._apply(node, lo, hi, value)          # postpone work for children
            return
        mid = (lo + hi) // 2
        self._push(node, lo, mid, hi)
        self.add(l, r, value, 2 * node, lo, mid)
        self.add(l, r, value, 2 * node + 1, mid, hi)
        self.sum[node] = self.sum[2 * node] + self.sum[2 * node + 1]

    def query(self, l, r, node=1, lo=0, hi=None):
        hi = self.n if hi is None else hi
        if r <= lo or hi <= l:
            return 0
        if l <= lo and hi <= r:
            return self.sum[node]
        mid = (lo + hi) // 2
        self._push(node, lo, mid, hi)
        return self.query(l, r, 2 * node, lo, mid) + self.query(l, r, 2 * node + 1, mid, hi)

t = RangeAddSum(8)
t.add(1, 5, 3)
t.add(0, 8, 1)
print(t.query(0, 8), t.query(4, 6))
```

```text
20 5
```

A **sparse table** stores the minimum of every block of length `2ᵏ`. Any range is covered by two overlapping blocks.

```python
a = [5, 2, 8, 1, 9, 3]
table = [a]
for k in range(1, len(a).bit_length()):
    prev, half = table[-1], 1 << (k - 1)
    table.append([min(prev[i], prev[i + half]) for i in range(len(prev) - half)])

def range_min(l, r):                  # [l, r), static data only
    k = (r - l).bit_length() - 1
    return min(table[k][l], table[k][r - (1 << k)])   # overlap is harmless for min

print(range_min(0, 3), range_min(4, 6))
```

```text
2 3
```

## Reference

| Structure | Build | Query | Update | Memory |
|---|---|---|---|---|
| prefix sums | `O(n)` | `O(1)` | `O(n)` | `O(n)` |
| difference array | `O(n)` | `O(n)` | range `O(1)` | `O(n)` |
| Fenwick | `O(n)` or `O(n log n)` | `O(log n)` | `O(log n)` | `O(n)` |
| segment tree | `O(n)` | `O(log n)` | `O(log n)` | `2n`–`4n` |
| sparse table | `O(n log n)` | `O(1)` | none | `O(n log n)` |
| sqrt decomposition | `O(n)` | `O(√n)` | `O(1)` or `O(√n)` | `O(n)` |

Requirements on the operation: a segment tree needs associativity; prefix sums and Fenwick need invertibility for range queries; an `O(1)` sparse table needs idempotence (min, max, gcd).

## Gotchas

### Order with a non-commutative operation

```python
def combine(a, b):                     # string concatenation is not commutative
    return a + b

data = list("abcdefgh")
n = len(data)
t = [""] * n + data
for i in range(n - 1, 0, -1):
    t[i] = combine(t[2 * i], t[2 * i + 1])

def query(l, r, keep_order):
    left_part, right_part = "", ""
    l += n; r += n
    while l < r:
        if l & 1:
            left_part += t[l]; l += 1
        if r & 1:
            r -= 1
            right_part = t[r] + right_part if keep_order else right_part + t[r]
        l //= 2; r //= 2
    return left_part + right_part

print(query(0, 7, True), query(0, 7, False))
```

```text
abcdefg gefabcd
```

### Overlap does not suit every operation

```python
a = [1, 2, 3, 4, 5, 6]
blocks = (sum(a[0:4]), sum(a[2:6]))
print(sum(blocks), "but the real sum is", sum(a))
```

```text
28 but the real sum is 21
```

### Fenwick indices start at 1

```python
i = 0
print(i & -i, "-> a Fenwick update starting at index 0 would never move")
```

```text
0 -> a Fenwick update starting at index 0 would never move
```

### A forgotten push

Without pushing the deferred value to children, a query inside the updated range returns stale data — the bug does not show on every test, so randomized checks are needed.

## Trade-offs and alternatives

- **Fenwick or segment tree:** the first is shorter and faster, the second more flexible.
- **Memory or speed:** a sparse table spends `log n` times more for `O(1)`.
- **Pure Python or NumPy:** for bulk operations vectorization beats any list-based structure.

## Interview questions

**1. When are prefix sums enough?**

<details><summary>Answer</summary>

When the data does not change.

</details>

**2. What does `i & -i` do?**

<details><summary>Answer</summary>

Isolates the lowest set bit.

</details>

**3. Which operations does a segment tree support?**

<details><summary>Answer</summary>

Any associative one with an identity.

</details>

**4. Why does lazy give `O(log n)` per range?**

<details><summary>Answer</summary>

A range splits into `O(log n)` nodes, no need to go deeper.

</details>

**5. Why is a sparse table not for O(1) sums?**

<details><summary>Answer</summary>

Overlapping blocks would be counted twice.

</details>

**6. How do you count subarrays with sum k?**

<details><summary>Answer</summary>

Prefix sums with a counter of seen values.

</details>

**7. How do you count inversions?**

<details><summary>Answer</summary>

With a Fenwick tree over ranks or merge sort.

</details>

**8. What is coordinate compression?**

<details><summary>Answer</summary>

Replacing large values with their ranks.

</details>

**9. How much memory does a recursive segment tree need?**

<details><summary>Answer</summary>

An array of `4n` is a safe size.

</details>

**10. What to use for static minimum?**

<details><summary>Answer</summary>

A sparse table.

</details>

## Cheat sheet

| Need | Structure |
|---|---|
| static sums | prefixes |
| add to ranges, read at the end | differences |
| sums with updates | Fenwick |
| minimum with updates | segment tree |
| update and query ranges | lazy |
| static minimum | sparse table |

## Related materials

- [Sliding windows and arrays](../02-arrays-and-linked-lists/overview.en.md)
- [Probabilistic structures](../15-probabilistic-structures/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [cp-algorithms: Sparse Table](https://cp-algorithms.com/data_structures/sparse-table.html)
- [cp-algorithms: Sqrt Decomposition](https://cp-algorithms.com/data_structures/sqrt_decomposition.html)
