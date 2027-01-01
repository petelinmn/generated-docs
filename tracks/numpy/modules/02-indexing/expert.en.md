---
title: "02 · Indexing and slicing: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 02-indexing
part: 1
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 02 · Indexing and slicing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Reference: what can be written in the brackets

| Index element | Kind of indexing | Effect on the axis |
|---|---|---|
| an integer `i` | basic | removes it |
| a slice `i:j:k` | basic | keeps it, changes the length |
| `...` | basic | replaces the missing `:` |
| `None` / `np.newaxis` | basic | adds an axis of length 1 |
| an array or a list of integers | advanced | replaces it with the shape of this array |
| a boolean array | advanced | replaces `k` of its axes with one |

An index of basic elements only gives a view. With at least one array or list the result is copied.

| Function | Purpose |
|---|---|
| `take(a, idx, axis, mode)` | selection along an axis; `mode="wrap"` and `"clip"` instead of an out-of-bounds error |
| `compress(mask, a, axis)` | selection by a mask along an axis |
| `take_along_axis`, `put_along_axis` | reading and writing by the result of `argsort`, `argmax` |
| `put`, `putmask`, `place`, `copyto(where=)` | writing by positions and by a mask |
| `select`, `choose`, `piecewise` | a choice from several variants |
| `nonzero`, `flatnonzero`, `argwhere` | positions of non-zero elements |
| `unravel_index`, `ravel_multi_index` | a flat position ↔ coordinates |
| `diag_indices`, `triu_indices`, `tril_indices` | positions of the diagonal and of triangles |

## The shape rule in mixed indexing

```python
import numpy as np

a = np.zeros((2, 3, 4, 5))
print(a[:, [0, 1], :, 0].shape)        # 0 is an index too: separated by a slice
print(a[:, [0, 1], [0, 1], :].shape)   # adjacent index arrays stay in place
print(a[[0, 1], :, [0, 1]].shape)      # separated: the result axis goes first
```

```text
(2, 2, 4)
(2, 2, 5)
(2, 3, 5)
```

Index arrays are first combined with each other by the broadcasting rules. Then their location matters. If they stand side by side, their common shape takes their place. If there is a slice between them, it moves to the **beginning** of the result. An integer next to an index array counts as such an array too, so the first line of the output starts with 2. To avoid guessing, split the indexing into two steps.

## Gotcha: repeated positions

```python
import numpy as np

counts = np.zeros(3, dtype=np.int64)
products = np.array([0, 2, 2, 2])
counts[products] += 1
print(counts)

counts[:] = 0
np.add.at(counts, products, 1)
print(counts, np.bincount(products, minlength=3))
```

```text
[1 0 1]
[1 0 3] [1 0 3]
```

`counts[products] += 1` is "read, add, write". The reading gives three equal zeros, the writing puts 1 there three times. Accumulation is done by `np.add.at`, and for counting `bincount` is faster.

## Gotcha: two pairs of brackets and a list of `True`

```python
import numpy as np

sold = np.array([3, 5, 0, 2])
sold[sold > 2][0] = 99           # writes to a temporary copy
print(sold)
sold[np.flatnonzero(sold > 2)[0]] = 99
print(sold)

grid = np.zeros((2, 2), dtype=np.int64)
grid[[True, False]] = 7          # a mask over the first axis
grid[1, [False, True]] = 9
print(grid)
```

```text
[3 5 0 2]
[99  5  0  2]
[[7 7]
 [0 9]]
```

- In `sold[sold > 2][0] = 99` the first pair of brackets created a copy and the second wrote to it.
- The list `[True, False]` is a mask, not the positions 1 and 0.

## Gotcha: the shape of a mask

```python
import numpy as np

sales = np.arange(6).reshape(2, 3)
print(sales[np.array([True, False])])
print(sales[:, np.array([True, False, True])])
try:
    sales[np.array([True, False, True])]
except IndexError as error:
    print(error)
print(sales[True].shape, sales[False].shape)
```

```text
[[0 1 2]]
[[0 2]
 [3 5]]
boolean index did not match indexed array along axis 0; size of axis is 2 but size of corresponding boolean axis is 3
(1, 2, 3) (0, 2, 3)
```

- A mask with fewer dimensions applies to the first axes, and its length must match the axis.
- `a[True]` and `a[False]` are allowed: it is a mask without axes. It adds an axis of length 1 or 0. Usually it is a trace of an error such as `a[a is None]`.

## Gotcha: a slice holds all the memory

```python
import numpy as np

log = np.zeros(10_000_000)
tail = log[-3:]
print(tail.nbytes, tail.base.nbytes)
tail = log[-3:].copy()
print(tail.nbytes, tail.base)
```

```text
24 80000000
24 None
```

Three numbers hold an array of 80 MB: a view refers to the owner of the data through `base`. If the large array is no longer needed, take a copy.

## Interview questions

<details>
<summary>How does basic indexing differ from advanced indexing?</summary>


Basic is numbers, slices, `...`, `newaxis`: the result is a view. Advanced is arrays and masks: the result is a copy.


</details>

<details>
<summary>`a[1:3] = 0` and `a[[1, 2]] = 0`: do they change `a`?</summary>


Both do: to the left of `=` a write to the original array is called. The difference is only in what reading returns.


</details>

<details>
<summary>Why does `a[mask] += 1` work although `a[mask]` is a copy?</summary>


Python reads `a[mask]`, adds and calls the write `a[mask] = result`. The last step changes `a`.


</details>

<details>
<summary>What does `a[[0, 1], [1, 0]]` return?</summary>


Two elements: `a[0, 1]` and `a[1, 0]`. A block of rows and columns is given by `np.ix_`.


</details>

<details>
<summary>Why is the result of a mask always one-dimensional?</summary>


The number of `True` in the rows differs, a rectangle is not guaranteed. A mask over one axis keeps the shape of the other axes.


</details>

<details>
<summary>How to replace all negative numbers with zero?</summary>


In place: `a[a < 0] = 0` or `np.maximum(a, 0, out=a)`; into a new array: `np.where(a < 0, 0, a)` or `a.clip(min=0)`.


</details>

<details>
<summary>`counts[idx] += 1` counts wrongly. Why?</summary>


Repetitions in `idx` do not accumulate. `np.add.at` or `np.bincount` is needed.


</details>

<details>
<summary>How to order every row by the result of `argsort`?</summary>


`np.take_along_axis(a, order, axis=1)`. `a[order]` would rearrange whole rows.


</details>

<details>
<summary>What does `...` do?</summary>


It replaces all the omitted axes with colons; it may occur once.


</details>

<details>
<summary>How to find out whether it is a view?</summary>


`np.shares_memory(a, b)` answers exactly. `b.base is not None` says that `b` does not own its memory but does not name the owner.


</details>

## Code review checklist

- A function does not change a passed slice without an explicit contract.
- There is no writing through two pairs of brackets after a mask or a list.
- Conditions are in parentheses and joined by `&` and `|`, not by `and` and `or`.
- Accumulation by repeated positions goes through `add.at` or `bincount`.
- Long-lived small slices are copied.
- The shape of the result is checked in mixed indexing.

## Related materials

- [01 · Arrays](../01-arrays/overview.en.md)
- [Selecting and filtering in pandas](../../../pandas/modules/04-selecting-and-filtering/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)

## Sources

- [Arrays: indexing routines](https://numpy.org/doc/stable/reference/routines.indexing.html)
- [Combining advanced and basic indexing](https://numpy.org/doc/stable/user/basics.indexing.html#combining-advanced-and-basic-indexing)
- [numpy.ufunc.at](https://numpy.org/doc/stable/reference/generated/numpy.ufunc.at.html)
- [numpy.shares_memory](https://numpy.org/doc/stable/reference/generated/numpy.shares_memory.html)
