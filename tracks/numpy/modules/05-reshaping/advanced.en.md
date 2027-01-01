---
title: "05 · Shapes and joining: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 05-reshaping
part: 2
tags: [numpy, reshape, transpose, concatenate, split]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 05 · Shapes and joining: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## The time axis as two axes

```python
import numpy as np

rng = np.random.default_rng(7)
sales = rng.integers(0, 10, size=(3, 28))      # 3 products x 28 days
cube = sales.reshape(3, 4, 7)                  # product x week x weekday
print(cube.sum(axis=2))                        # weeks of each product
print(cube.mean(axis=(0, 1)).round(1))         # average weekday

extra = rng.integers(0, 10, size=30)           # 30 days: 4 full weeks and a tail
full = extra[: extra.size // 7 * 7].reshape(-1, 7)
print(full.shape, "dropped days:", extra.size - full.size)
```

```text
[[49 24 33 30]
 [41 38 28 36]
 [32 27 30 39]]
[5.2 4.5 4.  5.  3.7 6.  5.5]
(4, 7) dropped days: 2
```

The axis of days is laid out as "week × weekday", the axis of products is untouched. Any axis can be divided into factors this way if the product is preserved. An incomplete tail is dropped explicitly, and this is reported.

## The order of axes

```python
import numpy as np

cube = np.zeros((3, 4, 7))           # product x week x weekday
print(cube.transpose(1, 0, 2).shape)
print(np.swapaxes(cube, 0, 2).shape)
print(np.moveaxis(cube, 2, 0).shape)
print(cube.T.shape, cube.mT.shape)
print(np.squeeze(np.zeros((1, 3, 1))).shape, np.expand_dims(np.zeros(3), (0, 2)).shape)
```

```text
(4, 3, 7)
(7, 4, 3)
(7, 3, 4)
(7, 4, 3) (3, 7, 4)
(3,) (1, 3, 1)
```

- `transpose(1, 0, 2)` lists which former axis to put in every place.
- `swapaxes` swaps two axes, `moveaxis` moves one and keeps the order of the others.
- `.T` reverses **all** the axes; `.mT` swaps only the two last ones, as a stack of matrices needs.

It is useful to name the axes in a comment: `# product x week x weekday`.

## `stack`, `concatenate` and their shortcuts

```python
import numpy as np

a, b = np.array([1, 2, 3]), np.array([4, 5, 6])
print(np.concatenate([a, b]), np.hstack([a, b]))
print(np.stack([a, b], axis=0).tolist(), np.stack([a, b], axis=1).tolist())
print(np.vstack([a, b]).shape, np.column_stack([a, b]).shape)
try:
    np.concatenate([np.zeros((2, 3)), np.zeros((2, 4))], axis=0)
except ValueError as error:
    print(error)
```

```text
[1 2 3 4 5 6] [1 2 3 4 5 6]
[[1, 2, 3], [4, 5, 6]] [[1, 4], [2, 5], [3, 6]]
(2, 3) (3, 2)
all the input array dimensions except for the concatenation axis must match exactly, but along dimension 1, the array at index 0 has size 3 and the array at index 1 has size 4
```

| Function | For rows of length n | For tables |
|---|---|---|
| `concatenate` | one row of 2n | extends `axis` |
| `stack` | a table `(2, n)` or `(n, 2)` | a new axis |
| `vstack` | `(2, n)` | extends `axis=0` |
| `hstack` | one row of 2n | extends `axis=1` |
| `column_stack` | `(n, 2)` | extends `axis=1` |

`hstack` behaves differently for rows and tables, so in library code `concatenate` and `stack` with an explicit axis are clearer.

## Sliding windows and padding

```python
import numpy as np
from numpy.lib.stride_tricks import sliding_window_view

sold = np.array([3, 5, 0, 2, 4, 9, 7])
windows = sliding_window_view(sold, 3)
print(windows)
print(windows.mean(axis=1).round(2), windows.max(axis=1))
print(np.pad(sold, (2, 0), constant_values=0)[:5], np.pad(sold, 1, mode="edge"))
```

```text
[[3 5 0]
 [5 0 2]
 [0 2 4]
 [2 4 9]
 [4 9 7]]
[2.67 2.33 2.   5.   6.67] [5 5 4 9 9]
[0 0 3 5 0] [3 3 5 0 2 4 9 7 7]
```

`sliding_window_view` shows all the windows without copying: seven numbers look like a 5×3 table. The result is shorter by `window − 1`; `np.pad` keeps the length.

## Repetitions and shifts

```python
import numpy as np

a = np.array([1, 2, 3])
print(np.repeat(a, 2), np.repeat(a, [3, 0, 1]), np.tile(a, 2))
print(np.roll(a, 1), np.flip(a), np.rot90(np.array([[1, 2], [3, 4]])).tolist())
```

```text
[1 1 2 2 3 3] [1 1 1 3] [1 2 3 1 2 3]
[3 1 2] [3 2 1] [[2, 4], [1, 3]]
```

`repeat` repeats the elements, `tile` the whole array, `roll` shifts in a circle.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| `reshape` to change the order of axes | the data is mixed without an error | `transpose`, `moveaxis` |
| `.T` for three axes | all are reversed | `.mT` or an explicit `transpose` |
| `np.squeeze` without an axis | an axis with a single product disappears too | `squeeze(axis=…)` |
| `roll` as "a shift by a day" | the last day becomes the first | slices or `pad` |

## Related materials

- [04 · Broadcasting](../04-broadcasting/overview.en.md)
- [Joins and reshaping in pandas](../../../pandas/modules/07-joins-and-reshaping/overview.en.md)
- [Time series in pandas](../../../pandas/modules/08-time-series/overview.en.md)

## Sources

- [numpy.moveaxis](https://numpy.org/doc/stable/reference/generated/numpy.moveaxis.html)
- [numpy.stack](https://numpy.org/doc/stable/reference/generated/numpy.stack.html)
- [sliding_window_view](https://numpy.org/doc/stable/reference/generated/numpy.lib.stride_tricks.sliding_window_view.html)
- [numpy.pad](https://numpy.org/doc/stable/reference/generated/numpy.pad.html)
