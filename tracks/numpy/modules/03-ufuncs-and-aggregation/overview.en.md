---
title: "03 · Operations and aggregates"
lang: en
track: numpy
kind: module
doc: overview
slug: 03-ufuncs-and-aggregation
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 03 · Operations and aggregates

🌐 [Русский](overview.ru.md) · **English**

> A universal function computes every element, an aggregate folds the array into one number or a row of totals along the chosen axis.

## In brief

The module is about computations: element-wise arithmetic, sums, means and maximums over the whole table and along axes, work with `NaN` gaps and division by zero.

## Key ideas

- `+`, `*`, `>`, `np.sqrt` apply to every element and return an array of the same shape.
- `sum`, `mean`, `max` fold the array; `axis` names the axis that disappears.
- `argmax` returns a position, not a value.
- A single `NaN` makes the whole sum `NaN`; for gaps there are `nansum`, `nanmean`.
- Division by zero does not stop the program: the result is `inf` or `nan` and a warning.

## Minimal example

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])   # products x days
price = np.array([[250], [90], [400]])

revenue = sales * price
print("by product:", revenue.sum(axis=1))
print("by day:    ", revenue.sum(axis=0))
print("total:     ", revenue.sum())
```

```text
by product: [2500  990 4800]
by day:     [3640 2050 1160 1440]
total:      8290
```

## When to use it and when not

| Task | Tool |
|---|---|
| totals by the rows and columns of a table | `sum(axis=…)` |
| totals by categories | [groupby in pandas](../../../pandas/modules/06-groupby/overview.en.md) |
| exact money sums | integer cents or `Decimal` |
| ready statistics with hypothesis tests | SciPy |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | element-wise functions, sums and means along axes, gaps |
| [2. Advanced](advanced.en.md) | `where` and `out`, accumulation, weighted mean, moving window, warnings |
| [3. Expert](expert.en.md) | ufunc methods, `errstate`, accuracy of sums, `ddof`, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 03-ufuncs-and-aggregation level 5` |
| 6. Tests | not created yet — `/learn numpy 03-ufuncs-and-aggregation level 6` |

## Related materials

- [02 · Indexing and slicing](../02-indexing/overview.en.md)
- [Grouping in pandas](../../../pandas/modules/06-groupby/overview.en.md)
- [Data representation, IEEE 754](../../../computer-architecture/modules/01-data-representation/overview.en.md)
