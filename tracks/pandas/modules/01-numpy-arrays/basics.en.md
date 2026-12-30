---
title: "01 · NumPy arrays: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · NumPy arrays: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** Python: [lists and types](../../../python/modules/02-types-and-data-structures/basics.en.md) · **Time:** ~1.5 h

## What this module is about

"Tea Stall" wants to compute revenue over thousands of sales rows. A Python list stores references to separate objects, and a loop over a million elements is slow. **NumPy** stores numbers next to each other in memory and applies an operation to all of them at once in C code. pandas is built on this idea. By the end of the module the reader can:

- create arrays and read their shape and type;
- compute without loops;
- select elements by a condition;
- aggregate over rows and columns.

## Model: a table column as one thing

An **array** (`ndarray`) is cells of one type laid out in a grid. **`dtype`** is the element type (`int64`, `float64`, `bool`). **`shape`** is the size along each dimension. A spreadsheet formula dragged down a whole column is the same idea: one expression acts on all rows.

```mermaid
flowchart LR
  A["prices: 500 400 900 350"] --> M["* qty: 2 5 1 0"] --> R["1000 2000 900 0"] --> S["sum() = 3900"]
```

## Preparation

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "numpy==2.6.*"
```

## Operations without loops

```python
import numpy as np

prices = np.array([500, 400, 900, 350])
qty = np.array([2, 5, 1, 0])

revenue = prices * qty              # element by element, no loop
print(revenue, revenue.sum())
print(prices * 1.1)
print(prices[qty > 0], prices[qty > 0].mean())
print(prices.dtype, revenue.shape, (prices * 1.1).dtype)
```

```text
[1000 2000  900    0] 3900
[550. 440. 990. 385.]
[500 400 900] 600.0
int64 (4,) float64
```

Walkthrough:

- `prices * qty` multiplied elements pairwise.
- `qty > 0` gave an array of `True` and `False`, a **mask**; `prices[mask]` kept the matching ones.
- Multiplying integers by `1.1` gave `float64`: the result type is chosen from both operands.

Why it is faster than a loop:

```python
import timeit

import numpy as np

data = list(range(1_000_000))
array = np.arange(1_000_000)

loop = timeit.timeit(lambda: [x * 2 for x in data], number=5)
vector = timeit.timeit(lambda: array * 2, number=5)
print("vectorized is at least 5 times faster:", loop / vector > 5)
print(array.itemsize, "bytes per element,", array.nbytes, "bytes in total")
```

```text
vectorized is at least 5 times faster: True
8 bytes per element, 8000000 bytes in total
```

## Two dimensions and axes

```python
import numpy as np

sales = np.arange(12).reshape(3, 4)   # 3 products x 4 weeks
print(sales)
print(sales.shape, sales.ndim, sales.size)
print(sales[1, 2], sales[1], sales[:, 0])
print(sales[0:2, 1:3])
print(sales.sum(), sales.sum(axis=0), sales.sum(axis=1))
print(np.zeros(3), np.ones((2, 2), dtype=int), np.linspace(0, 1, 5))
```

```text
[[ 0  1  2  3]
 [ 4  5  6  7]
 [ 8  9 10 11]]
(3, 4) 2 12
6 [4 5 6 7] [0 4 8]
[[1 2]
 [5 6]]
66 [12 15 18 21] [ 6 22 38]
[0. 0. 0.] [[1 1]
 [1 1]] [0.   0.25 0.5  0.75 1.  ]
```

- `sales[1, 2]` is row 1, column 2; `sales[:, 0]` is the whole first column.
- `axis=0` collapses rows and gives a total per column (week), `axis=1` per row (product).

## When to use

**Fits:** computations over homogeneous numbers, linear algebra, preparing data for models.

**Does not fit:** a table mixing strings, dates and numbers — use pandas.

| Structure | Types | Whole-collection operations |
|---|---|---|
| list | any | no |
| `array.array` | one numeric | no |
| NumPy `ndarray` | one | yes |
| pandas `DataFrame` | one per column | yes, with labels |

## Try it yourself

<details>
<summary>What does `prices + qty` print?</summary>


`[502 405 901 350]`: an elementwise sum.


</details>

<details>
<summary>What does `sales.mean(axis=1)` return for the 3×4 array of the example?</summary>


`[1.5 5.5 9.5]`: the mean of each row.


</details>

## Beginner mistakes

- ❌ `if array > 0:` → ✅ `.any()` or `.all()`: an array has no single truth value.
- ❌ `and`, `or` between masks → ✅ `&`, `|` and parentheses.
- ❌ `np.append` in a loop → ✅ collect a list and create the array once.
- ❌ Confusing `axis` → ✅ "which dimension disappears".

## Summary

- An array: one type, a shape, contiguous memory.
- Operations are elementwise and fast.
- Masks select and change elements.
- `axis` sets the direction of reduction.

**Next:** the numbers have no names. [Module 02](../02-series-and-dataframe/overview.en.md) adds row and column labels.

## Related materials

- [Data analysis in Python](../../../python/modules/21-data-analysis/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [Machine learning](../../../machine-learning/overview.en.md)

## Sources

- [NumPy: the absolute basics for beginners](https://numpy.org/doc/stable/user/absolute_beginners.html)
- [Indexing on ndarrays](https://numpy.org/doc/stable/user/basics.indexing.html)
- [Data types](https://numpy.org/doc/stable/user/basics.types.html)
