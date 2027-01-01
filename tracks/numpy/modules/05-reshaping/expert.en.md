---
title: "05 · Shapes and joining: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 05 · Shapes and joining: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## When `reshape` copies

```python
import numpy as np

a = np.arange(6)
b = a.reshape(2, 3)
print(np.shares_memory(a, b), np.shares_memory(a, b.T), np.shares_memory(a, b.T.ravel()))
print(np.shares_memory(b, b.ravel()), np.shares_memory(b, b.flatten()))
try:
    b.T.reshape(6, copy=False)
except ValueError as error:
    print(error)
b[0, 0] = 99
print(a)
```

```text
True True False
True False
Unable to avoid creating a copy while reshaping.
[99  1  2  3  4  5]
```

- `reshape` and `.T` return a view if the new shape can be described by strides over the same memory.
- After transposition the elements that are neighbors by meaning do not lie in a row, so `b.T.ravel()` has to copy.
- `ravel` copies only if needed, `flatten` always.
- `reshape(..., copy=False)` (NumPy 2.1+) requires a view and fails if it is impossible.

One cannot rely on the result of `reshape` being a view or a copy: it depends on the history of the array. If the write must reach the original, use `copy=False`.

## C and F order

```python
import numpy as np

a = np.arange(6).reshape(2, 3)
print(a.ravel(order="C"), a.ravel(order="F"))
print(np.arange(6).reshape(2, 3, order="F"))
```

```text
[0 1 2 3 4 5] [0 3 1 4 2 5]
[[0 2 4]
 [1 3 5]]
```

`order="C"` reads and fills by rows, `"F"` by columns (like Fortran, MATLAB, R), `"A"` as it lies in memory if that is F. The parameter sets the order of **reading the indices**, not only the placement.

## Reference

| Group | Functions |
|---|---|
| shape | `reshape`, `ravel`, `flatten`, `resize`, `squeeze`, `expand_dims`, `atleast_1d/2d/3d` |
| axes | `transpose`, `permute_dims`, `swapaxes`, `moveaxis`, `rollaxis`, `.T`, `.mT`, `matrix_transpose` |
| joining | `concatenate` (`concat`), `stack`, `vstack`, `hstack`, `dstack`, `column_stack`, `block` |
| splitting | `split`, `array_split`, `hsplit`, `vsplit`, `dsplit`, `unstack` |
| repetition and padding | `repeat`, `tile`, `pad` |
| order of elements | `flip`, `fliplr`, `flipud`, `roll`, `rot90` |
| changing the composition | `delete`, `insert`, `append`, `trim_zeros`, `unique` |

`concatenate` accepts `axis=None` (stretch everything into a row), `out`, `dtype`, `casting`. `delete`, `insert` and `append` create a new array every time.

```python
import numpy as np

a, b = np.ones((2, 2), dtype=np.int64), np.zeros((2, 1), dtype=np.int64)
print(np.block([[a, b], [b.T, 7]]))
merged = np.concatenate([np.array([1, 2]), np.array([0.5])])
print(merged, merged.dtype)
out = np.empty(3, dtype=np.int64)
np.concatenate([[1, 2], [3]], out=out)
print(out)
```

```text
[[1 1 0]
 [1 1 0]
 [0 0 7]]
[1.  2.  0.5] float64
[1 2 3]
```

The type of the joined result is common to all the parts: one fractional array makes the result fractional.

## Gotcha: the channels of an image

```python
import numpy as np

image = np.arange(12).reshape(2, 2, 3)               # height x width x channels
wrong = image.reshape(3, 2, 2)                       # mixes the channels
right = image.transpose(2, 0, 1)                     # channels x height x width
print(wrong[0].tolist(), right[0].tolist())
print(image[..., 0].tolist())
```

```text
[[0, 1], [2, 3]] [[0, 3], [6, 9]]
[[0, 3], [6, 9]]
```

"Height × width × channels" has to become "channels × height × width". `reshape` gave the right shape and the wrong data: the first "channel" is made of neighboring numbers of different channels. The right answer is given by `transpose(2, 0, 1)`, and it matches `image[..., 0]`.

## Gotcha: two `resize` functions

```python
import numpy as np

print(np.resize(np.array([1, 2, 3]), 5))             # repeats the data
a = np.array([1, 2, 3])
a.resize(5, refcheck=False)                          # fills with zeros, in place
print(a)
```

```text
[1 2 3 1 2]
[1 2 3 0 0]
```

The function repeats the data to the needed length, the method changes the array in place and pads it with zeros. Usually `pad` or a new array is needed instead of both.

## Interview questions

<details>
<summary>How does `reshape` differ from `transpose`?</summary>


`reshape` keeps the order of elements in reading and changes the sizes, `transpose` changes the order of axes, that is, the order of reading.


</details>

<details>
<summary>Does `reshape` copy the data?</summary>


Usually not. It copies if the new shape cannot be expressed by strides, for example after transposition.


</details>

<details>
<summary>`ravel` and `flatten`?</summary>


The first is a view when possible; the second is always a copy.


</details>

<details>
<summary>What does `-1` mean in `reshape`?</summary>


The size is computed from the total number of elements; only one is allowed.


</details>

<details>
<summary>How does `stack` differ from `concatenate`?</summary>


`stack` adds a new axis, and the shapes must match completely; `concatenate` extends an existing one.


</details>

<details>
<summary>How to join a thousand files?</summary>


Read each into a list of arrays and call `concatenate` once. If the sizes are known, create the result in advance and fill slices.


</details>

<details>
<summary>What does `a.T` do with a one-dimensional array?</summary>


Nothing: there is one axis. For a column use `a[:, None]`.


</details>

<details>
<summary>How to average an image by 2×2 blocks?</summary>


`image.reshape(h//2, 2, w//2, 2).mean(axis=(1, 3))`.


</details>

<details>
<summary>How do the C and F orders differ?</summary>


In C the elements of a row lie together, in F those of a column. This affects the speed of traversal and the result of `ravel` and `reshape` with this parameter.


</details>

<details>
<summary>Is it safe to write to the result of `reshape`?</summary>


Only if it is known to be a view: `copy=False` or `shares_memory`. Otherwise the write may go to a copy.


</details>

## Code review checklist

- The order of axes is described in a comment or in a name.
- `reshape` is not used to rearrange axes.
- Joining is moved out of the loop.
- The tail dropped when laying out by periods is counted and noticed.
- `squeeze` is called with an axis.
- Writing to the result of `reshape` does not rely on luck.

## Related materials

- [04 · Broadcasting](../04-broadcasting/overview.en.md)
- [Joins and reshaping in pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md)
- [Time series in pandas](../../../pandas/modules/08-time-series/overview.en.md)

## Sources

- [Array manipulation routines](https://numpy.org/doc/stable/reference/routines.array-manipulation.html)
- [numpy.ravel](https://numpy.org/doc/stable/reference/generated/numpy.ravel.html)
- [numpy.resize](https://numpy.org/doc/stable/reference/generated/numpy.resize.html)
- [Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
