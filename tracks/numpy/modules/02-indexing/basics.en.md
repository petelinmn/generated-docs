---
title: "02 · Indexing and slicing: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 02-indexing
part: 1
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 02 · Indexing and slicing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays](../01-arrays/overview.en.md), [list slices](../../../python/modules/02-types-and-data-structures/overview.en.md) · **Time:** ~1 h

## What this module is about

In the [previous module](../01-arrays/basics.en.md) the shop's sales became a table: rows are products, columns are days. Questions to it almost always concern a part: what was sold on the weekend, which days had no sales, set wrong stock values to zero. After the module the reader can:

- take a row, a column and a rectangular block;
- select elements by a condition;
- write values to a part of an array at once.

## The model: coordinates and a stencil

There are two ways to point at the cells of a table.

- **Coordinates.** "Row 1, columns 5 to 6" is like an address on a map. These are integers and **slices** of the form `start:stop`.
- **A stencil.** A sheet with holes is laid on the table: only what is under them is visible. This is a **boolean mask**, an array of the same shape made of `True` and `False`.

```mermaid
flowchart LR
  T[a 3×7 table] --> C["coordinates<br/>sales[1, 5:7]"] --> R1[a block]
  T --> M["a stencil<br/>sales >= 7"] --> R2[matching elements]
```

## One axis

For a one-dimensional array everything is as with a list:

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
print(sold[0], sold[-1])
print(sold[2:5], sold[:3], sold[3:])
print(sold[::2], sold[::-1])
try:
    sold[7]
except IndexError as error:
    print(error)
print(sold[5:100])
```

```text
3 7
[0 2 4] [3 5 0] [2 4 9 7]
[3 0 4 7] [7 9 4 2 0 5 3]
index 7 is out of bounds for axis 0 with size 7
[9 7]
```

- A negative number counts from the end.
- `2:5` includes the positions 2, 3, 4: the right boundary is excluded.
- The third number is the step: `::2` takes every other element, `::-1` reverses.
- A wrong position is an error, while a slice beyond the boundary is just shorter: `5:100` returned the last two elements.

## Two axes

The instructions for every axis are separated by a comma: rows first, then columns. A colon without numbers means "the whole axis".

```python
import numpy as np

sales = np.array([
    [3, 5, 0, 2, 4, 9, 7],
    [1, 0, 4, 6, 2, 3, 8],
    [7, 2, 2, 1, 0, 5, 5],
])
print(sales[1, 3])        # one cell
print(sales[1])           # a row
print(sales[:, 3])        # a column
print(sales[:2, 5:])      # a block
print(sales[:, 3].shape, sales[:, 3:4].shape)
```

```text
6
[1 0 4 6 2 3 8]
[2 6 1]
[[9 7]
 [3 8]]
(3,) (3, 1)
```

The last line of the output shows an important difference. An integer **removes** the axis: the column `sales[:, 3]` became one-dimensional. A slice **keeps** the axis: `sales[:, 3:4]` is still a table, only with one column.

| Expression | What it is | Shape of the result |
|---|---|---|
| `sales[1, 3]` | a cell | a number |
| `sales[1]` | a row | `(7,)` |
| `sales[:, 3]` | a column | `(3,)` |
| `sales[:2, 5:]` | a block | `(2, 2)` |

## Selecting by a condition

Comparing an array with a number is element-wise too and gives a mask:

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
mask = sold >= 5
print(mask)
print(sold[mask], mask.sum())

names = np.array(["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"])
print(names[mask])
print(names[(sold > 0) & (sold < 4)])
print(names[~mask])
```

```text
[False  True False False False  True  True]
[5 9 7] 3
['Tue' 'Sat' 'Sun']
['Mon' 'Thu']
['Mon' 'Wed' 'Thu' 'Fri']
```

- `mask.sum()` counts `True`: truth equals one. This answers the question "how many".
- A mask built from one array can be applied to another of the same length: the names of days are selected by sales.
- Conditions are combined with `&` (and), `|` (or), `~` (not). The parentheses are required: `&` is evaluated before the comparison.

If a mask selects from a table, the result is one-dimensional: the matching cells need not form a rectangle. In the overview example `sales[sales >= 7]` returned just a list of numbers.

## Writing to a part of an array

Any expression that can be read also works to the left of `=`:

```python
import numpy as np

stock = np.array([[10, 4, 0], [7, -1, 3]])
stock[stock < 0] = 0          # by a mask
stock[:, 2] = 50              # a whole column
stock[0, :2] += 5             # a part of a row
print(stock)
```

```text
[[15  9 50]
 [ 7  0 50]]
```

- A negative stock is an accounting error, and the mask replaced it with zero.
- The whole last column got 50.
- `+=` increased only two cells of the first row.

The `stock` array itself changed, no new one was created.

## When to use it

**Suitable:** selecting a period, a group of products, outliers; correcting values by a condition; reordering rows.

**Not suitable, take something else:**

- access by labels ("column `price`, May 5") → [pandas](../../../pandas/modules/04-selecting-and-filtering/overview.en.md);
- a condition over several tables → SQL or pandas;
- going over the elements one by one for a computation → an operation on the whole array, [module 03](../03-ufuncs-and-aggregation/overview.en.md).

| Way | Question | Example |
|---|---|---|
| a slice | "from which to which" | `sales[:, 5:7]` |
| a mask | "which ones match" | `sales[sales == 0]` |
| a list of positions | "these ones, in this order" | `sales[[2, 0]]` |
| a `for` loop | — | slow, rarely needed |

## Try it yourself

<details>
<summary>What does `sales[::2, 1:3]` print for a 3×4 table of the numbers 0…11?</summary>


```python
import numpy as np

sales = np.arange(12).reshape(3, 4)
print(sales)
print(sales[::2, 1:3])
```

```text
[[ 0  1  2  3]
 [ 4  5  6  7]
 [ 8  9 10 11]]
[[ 1  2]
 [ 9 10]]
```

Rows 0 and 2 (every other one) and columns 1 and 2 are taken.


</details>

<details>
<summary>In the mask example replace `&` with `and`. What happens?</summary>


The error `ValueError: The truth value of an array with more than one element is ambiguous`. `and` needs one yes or no answer, and an array has several.


</details>

<details>
<summary>How to find out whether there was at least one day without sales?</summary>


`(sold == 0).any()` returns `True`. For "all days had sales" use `(sold > 0).all()`.


</details>

## Beginner mistakes

- ❌ `sales[1][3]` → ✅ `sales[1, 3]`: the first variant works, but it creates a row first, and with slices it gives something unexpected.
- ❌ `sales[3]` hoping for a column → ✅ `sales[:, 3]`.
- ❌ `sold > 0 & sold < 4` → ✅ `(sold > 0) & (sold < 4)`.
- ❌ `1:5` as "from the first to the fifth" → ✅ the positions 1–4, counted from zero.
- ❌ `if mask:` → ✅ `mask.any()` or `mask.all()`.

## Summary

- Axes are separated by a comma, `:` is the whole axis.
- A number removes an axis, a slice keeps it.
- A mask selects by a condition, `&`, `|`, `~` with parentheses combine conditions.
- The same expressions change an array in place.

**Next:** the selected values have to be added up, averaged, compared. That is [module 03](../03-ufuncs-and-aggregation/overview.en.md). And why changing a slice changes the original array is explained in the [advanced part](advanced.en.md).

## Related materials

- [01 · Arrays](../01-arrays/overview.en.md)
- [Selecting and filtering in pandas](../../../pandas/modules/04-selecting-and-filtering/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)

## Sources

- [Indexing on ndarrays](https://numpy.org/doc/stable/user/basics.indexing.html)
- [NumPy: the absolute basics for beginners](https://numpy.org/doc/stable/user/absolute_beginners.html)
