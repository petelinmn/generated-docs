---
title: "05 · Shapes and joining: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 05 · Shapes and joining: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [indexing](../02-indexing/overview.en.md), [operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md) · **Time:** ~45 min

## What this module is about

The shop's cash register returns the sales as one long row: day after day. But the questions are about weeks, weekdays, months. The data need not change, another layout is needed. After the module the reader can:

- turn a row into a table and back;
- swap rows and columns;
- join several arrays and split one into parts.

## The model: a tape and rulers

The numbers of an array can be pictured as a tape. `reshape` does not touch the tape but draws ruler lines on it: "every seven numbers start a new row". The order of the numbers, read from left to right and from top to bottom, stays the same.

```mermaid
flowchart LR
  A["a tape of 14 numbers<br/>1 2 3 … 14"] -->|"reshape(2, 7)"| B["1 … 7<br/>8 … 14"]
  B -->|"ravel()"| A
  B -->|"T"| C["7 rows × 2 columns<br/>another order of the tape"]
```

## `reshape`: a new layout

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9])
print(sold.reshape(2, 3))
print(sold.reshape(3, 2))
print(sold.reshape(2, -1).shape, sold.reshape(-1, 1).shape)
try:
    sold.reshape(4, 2)
except ValueError as error:
    print(error)
print(sold.reshape(2, 3).ravel())
```

```text
[[3 5 0]
 [2 4 9]]
[[3 5]
 [0 2]
 [4 9]]
(2, 3) (6, 1)
cannot reshape array of size 6 into shape (4,2)
[3 5 0 2 4 9]
```

- The same six numbers became 2×3 and 3×2 tables.
- One size need not be computed: `-1` means "as many as it takes".
- The sizes must hold all the elements: 4 × 2 = 8, and there are six numbers.
- `ravel()` stretches the table back into a row.

The minimal example of the overview shows the benefit: after `reshape(2, 7)` the sum along `axis=1` is weeks, and along `axis=0` weekdays.

## Transposition: swapping the axes

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])   # products x days
print(sales.T)
print(sales.shape, sales.T.shape)
print(sales.reshape(4, 3))        # not the same thing
```

```text
[[3 1 7]
 [5 0 2]
 [0 4 2]
 [2 6 1]]
(3, 4) (4, 3)
[[3 5 0]
 [2 1 0]
 [4 6 7]
 [2 2 1]]
```

`.T` turns rows into columns: the first row of the result is the sales of all products on day 0. The last output is a warning. `reshape(4, 3)` gives the same shape, but the numbers are just laid out by three: the row `3 5 0` is three days of the first product, not three products. Rearranging the axes and a new layout are different actions.

## Joining

```python
import numpy as np

week1 = np.array([[3, 5], [1, 0]])
week2 = np.array([[2, 4], [6, 2]])
print(np.concatenate([week1, week2], axis=1))      # more days
print(np.concatenate([week1, week2], axis=0))      # more rows
print(np.stack([week1, week2]).shape)              # a new axis: weeks

total = week1.sum(axis=1)
print(np.column_stack([week1, total]))
```

```text
[[3 5 2 4]
 [1 0 6 2]]
[[3 5]
 [1 0]
 [2 4]
 [6 2]]
(2, 2, 2)
[[3 5 8]
 [1 0 1]]
```

- `concatenate(..., axis=1)` extended every row: there are more days.
- `axis=0` added rows.
- `stack` put the tables in a pile: a third axis appeared, the week.
- `column_stack` is handy when a column from a one-dimensional row has to be attached to a table.

The arrays are passed as one list. All the sizes except the joining axis must match.

## Splitting

```python
import numpy as np

year = np.arange(12)
print(np.split(year, 4))
first, rest = np.split(year, [3])
print(first, rest)
print([part.tolist() for part in np.array_split(year, 5)])
```

```text
[array([0, 1, 2]), array([3, 4, 5]), array([6, 7, 8]), array([ 9, 10, 11])]
[0 1 2] [ 3  4  5  6  7  8  9 10 11]
[[0, 1, 2], [3, 4, 5], [6, 7], [8, 9], [10, 11]]
```

`split` with a number divides into equal parts, with a list it cuts at the given positions. If it does not divide evenly, `split` raises an error, and `array_split` makes the parts almost equal.

## When to use it

**Suitable:** periods of fixed length, batches of data for a model, images, totals next to the data.

**Not suitable, take something else:**

- months of different length and missing dates → [time series in pandas](../../../pandas/modules/08-time-series/overview.en.md): `reshape` knows nothing about dates and silently shifts the days;
- joining by a product key → `merge`;
- adding one row at a time → a list and one joining at the end.

| Function | Changes the data | Changes the number of axes |
|---|---|---|
| `reshape` | no | may |
| `.T`, `transpose` | no, only the order of axes | no |
| `concatenate` | a new array | no |
| `stack` | a new array | +1 |
| `split` | no, slices of the original | no |

## Try it yourself

<details>
<summary>`a = np.arange(6).reshape(2, 3)`. How do `a.T.ravel()` and `a.ravel()` differ?</summary>


```python
import numpy as np

a = np.arange(6).reshape(2, 3)
print(a.T.ravel())
print(a.ravel())
```

```text
[0 3 1 4 2 5]
[0 1 2 3 4 5]
```

After transposition the reading goes along the columns of the original table.


</details>

<details>
<summary>A row of 30 days: what does `reshape(-1, 7)` give?</summary>


An error: 30 is not divisible by 7. The extra days are dropped explicitly: `a[:28].reshape(-1, 7)`.


</details>

<details>
<summary>What shape does `np.concatenate([a, b], axis=0)` give for `(2, 7)` and `(3, 7)`?</summary>


`(5, 7)`: the first axis was extended, the second one matches.


</details>

## Beginner mistakes

- ❌ `reshape` instead of `.T` → ✅ `.T` changes the axes, `reshape` the layout.
- ❌ `np.concatenate(a, b)` → ✅ `np.concatenate([a, b])`.
- ❌ Joining in a loop → ✅ collect a list, join once.
- ❌ Laying out by weeks a row that does not start on Monday → ✅ align the beginning first.

## Summary

- `reshape` changes the layout, the order and the count of numbers stay the same.
- `.T` and `transpose` rearrange the axes.
- `concatenate` extends an axis, `stack` creates a new one.
- `split` requires equal parts, `array_split` does not.

**Next:** so far the numbers simply fitted into the array. What happens if they do not, and which type to choose, is explained in [module 06](../06-dtypes/overview.en.md).

## Related materials

- [04 · Broadcasting](../04-broadcasting/overview.en.md)
- [Joins and reshaping in pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md)
- [Time series in pandas](../../../pandas/modules/08-time-series/overview.en.md)

## Sources

- [Array manipulation routines](https://numpy.org/doc/stable/reference/routines.array-manipulation.html)
- [numpy.reshape](https://numpy.org/doc/stable/reference/generated/numpy.reshape.html)
- [numpy.concatenate](https://numpy.org/doc/stable/reference/generated/numpy.concatenate.html)
