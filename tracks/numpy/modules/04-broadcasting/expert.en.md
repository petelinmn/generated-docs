---
title: "04 · Broadcasting: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 04-broadcasting
part: 1
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 04 · Broadcasting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## How to repeat data without a copy

The address of an element is computed by strides: how many bytes to move along every axis. A stretched axis has a stride of **zero**: the row number grows, and the address stays the same.

```python
import numpy as np

row = np.array([1, 2, 3], dtype=np.int64)
big = np.broadcast_to(row, (1_000_000, 3))
print(big.shape, big.strides, row.nbytes, big.nbytes)
print(np.shares_memory(big, row), big.flags.writeable)
try:
    big[0, 0] = 5
except ValueError as error:
    print(error)
```

```text
(1000000, 3) (0, 8) 24 24000000
True False
assignment destination is read-only
```

A million rows are stored in 24 bytes. `nbytes` computes the size as if the data were there. Such an array is read-only: writing to one "cell" would change a million.

## The algorithm

1. Pad the short shapes with ones on the left.
2. Take the size of every axis: if one of them is 1, the other; if they differ, an error. The size 0 is compatible with 0 and 1.
3. Set the stride of the stretched axes to 0.
4. Go through the common set of coordinates with the `nditer` iterator, reordering the axes so that the inner loop is the longest and contiguous.

## Reference

| Tool | Purpose |
|---|---|
| `np.broadcast_shapes(*shapes)` | the shape of the result without data |
| `np.broadcast_to(a, shape)` | a view of the needed shape, read-only |
| `np.broadcast_arrays(*arrays)` | bring several arrays to a common shape |
| `np.expand_dims(a, axis)`, `np.newaxis` | add axes of length 1 |
| `np.squeeze(a, axis)` | remove axes of length 1 |
| `np.ogrid`, `meshgrid(sparse=True)` | coordinates as a column and a row |
| `np.mgrid`, `meshgrid` | full coordinate grids |

```python
import numpy as np

x, y = np.meshgrid(np.arange(3), np.arange(2))
print(x.shape, y.shape)
x, y = np.ogrid[0:2, 0:3]
print(x.shape, y.shape, (x * 10 + y).tolist())
for name, arrays in {"b": np.broadcast_arrays(np.arange(3), np.zeros((2, 1)))}.items():
    print(name, [a.shape for a in arrays])
```

```text
(2, 3) (2, 3)
(2, 1) (1, 3) [[0, 1, 2], [10, 11, 12]]
b [(2, 3), (2, 3)]
```

## Assignment and in-place operations

```python
import numpy as np

row = np.zeros(3)
table = np.ones((2, 3))
try:
    row += table
except ValueError as error:
    print(error)
table += row                     # the target is not stretched, the operand is
print(table.shape)

a = np.arange(3)
b = np.zeros((2, 3), dtype=np.int64)
b[:] = a                         # assignment broadcasts too
print(b)
```

```text
non-broadcastable output operand with shape (3,) doesn't match the broadcast shape (2,3)
(2, 3)
[[0 1 2]
 [0 1 2]]
```

The target is never stretched: `(3,) += (2, 3)` is an error. The source is stretched as usual.

## Generalized functions

Matrix multiplication, `inv`, `solve` work with the last axes and combine the others by the broadcasting rules. This is described by the **signature**:

```python
import numpy as np

print(np.matmul.signature, np.linalg.inv(np.stack([np.eye(2), 2 * np.eye(2)])).shape)
a = np.ones((5, 2, 3))
b = np.ones((3, 4))
print((a @ b).shape)                                 # the stack axis is broadcast
mean_by_row = np.vectorize(lambda row: row.max() - row.min(), signature="(n)->()")
print(mean_by_row(np.array([[1, 5, 2], [7, 7, 9]])))
```

```text
(n?,k),(k,m?)->(n?,m?) (2, 2, 2)
(5, 2, 4)
[4 2]
```

`(n?,k),(k,m?)->(n?,m?)` means: the two last axes are matrices, a question mark means that the axis may be absent. A stack of five matrices was multiplied by one common matrix.

## Gotcha: an error without a message

```python
import numpy as np

fact = np.array([3, 5, 2])             # (3,)
plan = np.array([[4], [5], [1]])       # (3, 1), for example from a table column
error = fact - plan
print(error.shape, (error ** 2).mean().round(2))
print(((fact - plan.ravel()) ** 2).mean().round(2))

square = np.arange(9).reshape(3, 3)
print(square - square.mean(axis=1))                  # the axis is wrong, no error
print(square - square.mean(axis=1, keepdims=True))
```

```text
(3, 3) 4.44
0.67
[[-1. -3. -5.]
 [ 2.  0. -2.]
 [ 5.  3.  1.]]
[[-1.  0.  1.]
 [-1.  0.  1.]
 [-1.  0.  1.]]
```

- The row `(3,)` minus the column `(3, 1)` gave a 3×3 table, and the mean of squares was computed over nine numbers. This happens when one array came from a table column and the other from a model.
- In a square table the mean by rows without `keepdims` was subtracted by columns.

The protection is a check of shapes at the entrance of the function: `assert fact.shape == plan.shape`.

## Interview questions

<details>
<summary>State the broadcasting rule.</summary>


Shapes are aligned on the right, missing axes equal 1. Along every axis the sizes are equal or one of them is 1. The size of the result is the largest one.


</details>

<details>
<summary>Is the data copied?</summary>


The operands are not: the stretched axes have a stride of 0. The result of the operation is a new array of full size.


</details>

<details>
<summary>What is the shape of the result of `(8, 1, 6, 1)` and `(7, 1, 5)`?</summary>


`(8, 7, 6, 5)`.


</details>

<details>
<summary>Why are `(3, 4)` and `(3,)` incompatible although there are three rows?</summary>


The last axes are compared: 4 and 3.


</details>

<details>
<summary>How to subtract the mean of every row?</summary>


`a - a.mean(axis=1, keepdims=True)`.


</details>

<details>
<summary>Why are the shapes `(n,)` and `(n, 1)` dangerous together?</summary>


The result is an n×n table without an error: a wrong answer and n² memory.


</details>

<details>
<summary>Why does `broadcast_to` return a read-only array?</summary>


Many cells point to one address, so writing would be ambiguous.


</details>

<details>
<summary>How to compute pairwise distances and what limits this?</summary>


`a[:, None] - b[None]`, the sum of squares along the last axis. The memory grows as n·m·d; beyond that use blocks, the formula with `a @ b.T` or `cdist`.


</details>

<details>
<summary>Does broadcasting differ in PyTorch?</summary>


The rule is the same. Some details differ, such as warnings and in-place operations.


</details>

<details>
<summary>Why is `ogrid` more economical than `mgrid`?</summary>


`ogrid` stores a row and a column; the full grid appears only in the result of the operation.


</details>

## Code review checklist

- The orientation is explicit: `[:, None]` or `keepdims=True`.
- Functions check the shapes of the input, not only the sizes.
- The size of the intermediate result is estimated for pairwise operations.
- There is no `tile` or `repeat` where broadcasting is enough.
- The tables in tests are not square: a mixed-up axis is visible at once.

## Related materials

- [03 · Operations and aggregates](../03-ufuncs-and-aggregation/overview.en.md)
- [Data preparation](../../../machine-learning/modules/03-data-preparation/overview.en.md)
- [Joins and reshaping in pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md)

## Sources

- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [numpy.broadcast_to](https://numpy.org/doc/stable/reference/generated/numpy.broadcast_to.html)
- [Generalized universal function API](https://numpy.org/doc/stable/reference/c-api/generalized-ufuncs.html)
- [Iterating over arrays](https://numpy.org/doc/stable/reference/arrays.nditer.html)
