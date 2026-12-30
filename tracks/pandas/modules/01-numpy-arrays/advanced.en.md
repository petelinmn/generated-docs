---
title: "01 · NumPy arrays: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · NumPy arrays: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Broadcasting

Arrays of different shapes combine by a rule: shapes are compared from the end, dimensions must be equal or one of them must be 1. A dimension of length 1 is "stretched" without copying.

```python
import numpy as np

sales = np.array([[1, 2, 3], [4, 5, 6]])       # shape (2, 3)
price = np.array([100, 200, 300])              # shape (3,)
discount = np.array([[0.9], [0.5]])            # shape (2, 1)

print(sales * price)
print(sales * price * discount)
print((np.arange(3)[:, None] + np.arange(4)).shape)
try:
    sales + np.array([1, 2])
except ValueError as error:
    print(error)
```

```text
[[ 100  400  900]
 [ 400 1000 1800]]
[[ 90. 360. 810.]
 [200. 500. 900.]]
(3, 4)
operands could not be broadcast together with shapes (2,3) (2,)
```

| Shapes | Result |
|---|---|
| `(2, 3)` and `(3,)` | `(2, 3)` |
| `(2, 3)` and `(2, 1)` | `(2, 3)` |
| `(3, 1)` and `(4,)` | `(3, 4)` |
| `(2, 3)` and `(2,)` | error |

## Views and copies

A slice does not copy data but looks at the same memory. Indexing with a list or a mask gives a copy when reading.

```python
import numpy as np

a = np.arange(6)
view = a[1:4]          # a slice is a view
view[0] = 100
print(a, view.base is a)

picked = a[[1, 2]]     # fancy indexing copies
picked[0] = -1
print(a[1], picked.base is a)

safe = a[1:4].copy()
safe[0] = 0
print(a[1])
a[a > 3] = 0           # assignment through a mask changes the original
print(a)
```

```text
[  0 100   2   3   4   5] True
100 False
100
[0 0 2 3 0 0]
```

If a function must not change its input, call `copy()` explicitly.

## Branching, sorting, randomness

```python
import numpy as np

stock = np.array([0, 3, 12, 7])
print(np.where(stock == 0, "out", "ok"))
print(np.select([stock == 0, stock < 5], ["out", "low"], default="ok"))
print(np.clip(stock, 1, 10))
order = np.argsort(stock)[::-1]
print(order, stock[order])
values, counts = np.unique(np.array(["a", "b", "a", "a"]), return_counts=True)
print(values, counts)
rng = np.random.default_rng(seed=1)
print(rng.integers(0, 10, size=5), rng.choice(["x", "y"], size=3))
```

```text
['out' 'ok' 'ok' 'ok']
['out' 'low' 'ok' 'ok']
[ 1  3 10  7]
[2 3 1 0] [12  7  3  0]
['a' 'b'] [3 1]
[4 5 7 9 0] ['x' 'y' 'y']
```

- `where` is an elementwise `if`, `select` a chain of conditions.
- `argsort` returns positions, used to order related arrays.
- `default_rng(seed=…)` gives a reproducible sequence.

## Typical mistakes

- Changing a slice and being surprised the original changed.
- Using the legacy global `np.random.seed` instead of a generator.
- Relying on broadcasting where shapes matched by chance.

## Related materials

- [Data analysis in Python](../../../python/modules/21-data-analysis/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [Machine learning](../../../machine-learning/overview.en.md)

## Sources

- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
- [Random Generator](https://numpy.org/doc/stable/reference/random/generator.html)
