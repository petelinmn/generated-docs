---
title: "02 · Indexing and slicing: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 02-indexing
part: 1
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 02 · Indexing and slicing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A view and a copy

A slice does not copy the data. It creates a **view**: a new array object that looks at the same memory. A mask and a list of positions pick scattered elements, so the result is put into new memory: that is a **copy**.

```python
import numpy as np

sales = np.array([3, 5, 0, 2, 4])
part = sales[1:3]             # a view
part[0] = 100
print(sales)

chosen = sales[[1, 2]]        # a copy
chosen[0] = -1
print(sales)
print(np.shares_memory(sales, part), np.shares_memory(sales, chosen))

safe = sales[1:3].copy()
safe[:] = 0
print(sales)
```

```text
[  3 100   0   2   4]
[  3 100   0   2   4]
True False
[  3 100   0   2   4]
```

| How it was obtained | Reading | Assignment `a[...] = x` |
|---|---|---|
| a number, a slice, `...`, `newaxis` | a view | changes the original |
| a mask, a list of positions | a copy | changes the original |
| `copy()` | a copy | — |

Assignment to the left of `=` changes the original array in any case. The difference is visible only when the part was first saved in a variable. A view saves memory and time, but a function that edits the received slice silently spoils someone else's data. The check is `np.shares_memory`.

## A list of positions and pairs of coordinates

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])
print(sales[[2, 0]])                    # rows in the given order
print(sales[[0, 1, 2], [1, 3, 0]])      # pairs: (0,1) (1,3) (2,0)
print(sales[np.ix_([0, 2], [1, 3])])    # every row with every column
```

```text
[[7 2 2 1]
 [3 5 0 2]]
[5 6 7]
[[5 2]
 [2 1]]
```

- One list selects rows, in any order and with repetitions.
- Two lists are read in **pairs**: the first row with the first column, the second with the second.
- To get the intersection "these rows × these columns" use `np.ix_`.

## Positions by a condition and `where`

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 0])
print(np.flatnonzero(sold == 0))
print(np.where(sold == 0, 1, sold))

sales = np.array([[3, 0], [0, 6]])
rows, columns = np.nonzero(sales == 0)
print(rows, columns)
print(np.argwhere(sales == 0))
```

```text
[2 4]
[3 5 1 2 1]
[0 1] [1 0]
[[0 1]
 [1 0]]
```

`np.where` with three arguments is an element-wise "if, then, else" that does not change the original. With one argument it is the same as `nonzero`: arrays of positions along every axis. For the one-dimensional case `flatnonzero` is handier.

## The best day of every product

`argmax(axis=1)` gives the number of the best column in every row. The values themselves are taken by pairs "row number, column number":

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])
best = sales.argmax(axis=1)
print(best)
print(sales[np.arange(3), best])
print(np.take_along_axis(sales, best[:, None], axis=1).ravel())
```

```text
[1 3 0]
[5 6 7]
[5 6 7]
```

`take_along_axis` does the same for any number of axes: it needs an array of positions with the same number of dimensions.

## Adding an axis and skipping axes

```python
import numpy as np

sold = np.array([3, 5, 0])
print(sold[:, np.newaxis].shape, sold[None, :].shape)
cube = np.zeros((2, 3, 4))
print(cube[..., 0].shape, cube[0, ...].shape, cube[:, None, :, 0].shape)
```

```text
(3, 1) (1, 3)
(2, 3) (3, 4) (2, 1, 3)
```

`np.newaxis` (it is simply `None`) inserts an axis of length 1: this prepares an array for broadcasting. The ellipsis `...` replaces as many colons as are missing.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| changing a slice received as an argument | the caller's data is spoiled | `copy()` at the start of the function |
| `a[[0, 2], [1, 3]]` instead of a block | two numbers instead of a table | `a[np.ix_([0, 2], [1, 3])]` |
| `a[mask][0] = x` | the write to a copy is lost | `a[np.flatnonzero(mask)[0]] = x` |
| keeping a small slice of a large array | all the memory stays occupied | `copy()` |

## Related materials

- [01 · Arrays](../01-arrays/overview.en.md)
- [Selecting and filtering in pandas](../../../pandas/modules/04-selecting-and-filtering/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)

## Sources

- [Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
- [Advanced indexing](https://numpy.org/doc/stable/user/basics.indexing.html#advanced-indexing)
- [numpy.ix_](https://numpy.org/doc/stable/reference/generated/numpy.ix_.html)
- [numpy.where](https://numpy.org/doc/stable/reference/generated/numpy.where.html)
