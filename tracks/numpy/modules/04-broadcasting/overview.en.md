---
title: "04 · Broadcasting"
lang: en
track: numpy
kind: module
doc: overview
slug: 04-broadcasting
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 04 · Broadcasting

🌐 [Русский](overview.ru.md) · **English**

> Broadcasting is the rule by which NumPy combines arrays of different sizes: a row or a column is "repeated" along the table without copying.

## In brief

The module explains why a table can be multiplied by a column of prices, how to read the error `could not be broadcast together` and how to avoid the cases where there is no error but the answer is wrong.

## Key ideas

- Shapes are compared from the end: the sizes must match, or one of them equals 1.
- Missing axes on the left count as 1.
- An axis of length 1 is as if repeated the needed number of times.
- A column is made of a one-dimensional array with `a[:, np.newaxis]`.
- A square table is dangerous: a row and a column fit it equally.

## Minimal example

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])   # 3 products x 4 days
price = np.array([250, 90, 400])                               # 3 products

print(sales * price[:, np.newaxis])
```

```text
[[ 750 1250    0  500]
 [  90    0  360  540]
 [2800  800  800  400]]
```

## When to use it and when not

| Task | Tool |
|---|---|
| multiply the rows or columns of a table by different numbers | broadcasting |
| an each-with-each table | broadcasting or `outer` |
| matching by a name, not by a place | [pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md) |
| matrix multiplication | `@` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the rule of combining shapes, a column and a row, common errors |
| [2. Advanced](advanced.en.md) | an each-with-each table, normalization, distances, blocks instead of large memory |
| [3. Expert](expert.en.md) | the zero stride, `broadcast_to`, gufunc signatures, hidden shape errors, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 04-broadcasting level 5` |
| 6. Tests | not created yet — `/learn numpy 04-broadcasting level 6` |

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [Data preparation](../../../machine-learning/modules/03-data-preparation/overview.en.md)
- [Joins and reshaping in pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md)
