---
title: "04 · Broadcasting: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 04-broadcasting
part: 1
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 04 · Broadcasting: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [indexing](../02-indexing/overview.en.md), [operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md) · **Time:** ~45 min

## What this module is about

The prices of three products are three numbers, and the sales table has twelve. To get the revenue, every row has to be multiplied by its own price. An element-wise operation needs arrays of one size, but there is no need to repeat the price in every cell by hand: NumPy does it itself by a simple rule. After the module the reader can:

- predict the shape of the result for two different arrays;
- turn a row of numbers into a column;
- understand and fix the error of incompatible shapes.

## The model: a stamp

**Broadcasting** works like a stamp. A row of four numbers is applied to every row of the table, a column of three numbers to every column. There is one stamp, and no copies are made.

```mermaid
flowchart TB
  subgraph R["a row (4,): for all products"]
    direction LR
    r["1 1 2 2"] --> t1["3 5 0 2"]
    r --> t2["1 0 4 6"]
    r --> t3["7 2 2 1"]
  end
  subgraph C["a column (3, 1): for all days"]
    direction LR
    c1["250"] --> u1["3 5 0 2"]
    c2["90"] --> u2["1 0 4 6"]
    c3["400"] --> u3["7 2 2 1"]
  end
```

## A number, a row, a column

```python
import numpy as np

sales = np.array([
    [3, 5, 0, 2],
    [1, 0, 4, 6],
    [7, 2, 2, 1],
])
print(sales * 10)                                  # (3, 4) and a number

day_factor = np.array([1, 1, 2, 2])                # (4,): one number per day
print(sales * day_factor)

price = np.array([250, 90, 400])                   # (3,): one number per product
try:
    print(sales * price)
except ValueError as error:
    print("error:", error)
print(sales * price[:, np.newaxis])                # (3, 1)
```

```text
[[30 50  0 20]
 [10  0 40 60]
 [70 20 20 10]]
[[ 3  5  0  4]
 [ 1  0  8 12]
 [ 7  2  4  2]]
error: operands could not be broadcast together with shapes (3,4) (3,) 
[[ 750 1250    0  500]
 [  90    0  360  540]
 [2800  800  800  400]]
```

- A number fits anything: it is repeated in all the cells.
- `day_factor` of four numbers matched the number of columns and was applied to every row: the third and fourth days doubled.
- `price` of three numbers did not combine with the 3×4 table: the message shows both shapes.
- `price[:, np.newaxis]` made a column of the row, and every row was multiplied by its own price.

## The rule

The shapes are written one under the other, **aligned to the right**. Missing places on the left are filled with ones. A pair of sizes fits if they are equal or one of them is 1.

```text
table      3 × 4        table      3 × 4        table      3 × 4
a row          4        a row          3        a column   3 × 1
           -----                   -----                   -----
result     3 × 4        4 and 3: an error       result     3 × 4
```

Shapes can be checked without data:

```python
import numpy as np

pairs = [((3, 4), (4,)), ((3, 4), (3, 1)), ((3, 1), (1, 4)), ((3, 1), (4,)), ((3, 4), (3,)), ((2, 3, 4), (3, 4))]
for left, right in pairs:
    try:
        print(left, right, "->", np.broadcast_shapes(left, right))
    except ValueError:
        print(left, right, "-> error")
```

```text
(3, 4) (4,) -> (3, 4)
(3, 4) (3, 1) -> (3, 4)
(3, 1) (1, 4) -> (3, 4)
(3, 1) (4,) -> (3, 4)
(3, 4) (3,) -> error
(2, 3, 4) (3, 4) -> (2, 3, 4)
```

The column `(3, 1)` and the row `(1, 4)` together give a 3×4 table: both were stretched.

## How to get a column

A one-dimensional array is a row without orientation, and the rule always treats it as a row. To make it a column, add an axis of length 1:

```python
import numpy as np

price = np.array([250, 90, 400])
print(price.shape, price[:, np.newaxis].shape, price.reshape(-1, 1).shape)
print(price[:, np.newaxis])
```

```text
(3,) (3, 1) (3, 1)
[[250]
 [ 90]
 [400]]
```

`price[:, np.newaxis]` reads as "all the elements, then a new axis". The expression `reshape(-1, 1)` does the same.

After an aggregate it is handier not to lose the axis: `sales.sum(axis=1, keepdims=True)` returns the column `(3, 1)` at once.

## When to use it

**Suitable:**

- a separate factor for every row or column: prices, discounts, exchange rates;
- subtracting the mean and dividing by the spread of every column;
- a table of all combinations: prices × discounts.

**Not suitable, take something else:**

- the arrays have a different order of products → matching by a key in [pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md): NumPy combines by place and does not notice a mixed-up order;
- matrix multiplication → `@`, [module 08](../08-linear-algebra/overview.en.md).

| Way | Memory | Readability |
|---|---|---|
| broadcasting | the result only | short, but the shapes must be known |
| `np.tile`, `np.repeat` and a plain operation | a full copy as well | longer |
| a loop over rows | the result only | clear but slow |

## Try it yourself

<details>
<summary>Three prices and three discounts (0, 10 and 50%). How to get a 3×3 table of all the discounted prices?</summary>


```python
import numpy as np

price = np.array([250, 90, 400])
discount = np.array([0, 10, 50])      # percent
print(price[:, np.newaxis] * (100 - discount) // 100)
```

```text
[[250 225 125]
 [ 90  81  45]
 [400 360 200]]
```

The column of prices `(3, 1)` combined with the row of discounts `(3,)`. Without `np.newaxis` there would be three numbers: price i with discount i.


</details>

<details>
<summary>Are the shapes `(5, 1, 3)` and `(4, 3)` compatible? What is the result?</summary>


Yes, `(5, 4, 3)`. From the end: 3 and 3 are equal, 1 and 4: the one is stretched, and 1 is added to the second array on the left.


</details>

<details>
<summary>What if the table is square, 3×3, and `price` was not turned into a column?</summary>


There is no error: a row of three numbers fits as a row, and the prices are applied to the **days**, not to the products. That is why the orientation is always given explicitly, not only after an error message.


</details>

## Beginner mistakes

- ❌ `sales * price` for prices by rows → ✅ `sales * price[:, np.newaxis]`.
- ❌ Reading shapes from left to right → ✅ align them on the right.
- ❌ `a.T` for a one-dimensional array → ✅ `a[:, np.newaxis]`: a row has nothing to transpose.
- ❌ Fixing the error with a random `reshape` → ✅ write out both shapes and decide which axis corresponds to what.

## Summary

- Shapes are compared from the right: the sizes are equal or one of them is 1.
- A row of length n is a row; a column is made with `np.newaxis`.
- `keepdims=True` keeps the axis for the next operation.
- The rule checks sizes, not the meaning: the author of the code is responsible for the match of axes.

**Next:** the fundamentals are finished. Part 2 starts with rebuilding the shapes themselves: `reshape`, transposition and joining, in [module 05](../05-reshaping/overview.en.md).

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [Data preparation](../../../machine-learning/modules/03-data-preparation/overview.en.md)
- [Joins and reshaping in pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md)

## Sources

- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [numpy.broadcast_shapes](https://numpy.org/doc/stable/reference/generated/numpy.broadcast_shapes.html)
