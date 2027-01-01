---
title: "10 · How an array is built: advanced"
lang: en
track: numpy
kind: module
doc: advanced
slug: 10-memory-model
part: 3
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 10 · How an array is built: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## C order and F order

C order: rows lie one after another, the last index changes fastest. F order (Fortran): columns lie one after another.

```python
import numpy as np

c = np.array([[1, 2, 3], [4, 5, 6]])
f = np.asfortranarray(c)
print(c.strides, f.strides, np.array_equal(c, f))
print(c.ravel(order="K"), f.ravel(order="K"))      # the order in memory
print(c.flags.c_contiguous, c.T.flags.c_contiguous, c.T.flags.f_contiguous)
```

```text
(24, 8) (8, 16) True
[1 2 3 4 5 6] [1 4 2 5 3 6]
True False True
```

The values are equal, only the layout differs. A transpose turns one order into the other without copying. F order is needed by libraries with roots in Fortran (LAPACK) and by analysis by columns.

## The processor cache

The processor reads memory in cache lines, usually of 64 bytes: eight `float64` numbers at once. When walking in order, seven numbers of eight are already in place. When walking across, every number is a new load.

```python
from timeit import repeat

import numpy as np

table = np.ones((5000, 5000))

def by_rows():
    return sum(table[i].sum() for i in range(5000))

def by_columns():
    return sum(table[:, i].sum() for i in range(5000))

rows, columns = (min(repeat(f, number=1, repeat=3)) for f in (by_rows, by_columns))
print("columns are slower at least 2 times:", columns > 2 * rows)
```

```text
columns are slower at least 2 times: True
```

The sum and the number of operations are the same, the only difference is the order of access. More about the structure of the cache is in the [computer architecture](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md) track. Functions with `axis` choose a convenient order themselves, so `table.sum(axis=0)` is better than a loop over columns.

## Sliding windows

```python
import numpy as np

sold = np.array([3, 5, 4, 8, 6, 7, 9])
windows = np.lib.stride_tricks.sliding_window_view(sold, 3)
print(windows.shape, windows.strides, np.shares_memory(sold, windows))
print(windows.mean(axis=1).round(2))
print(windows.max(axis=1))
```

```text
(5, 3) (8, 8) True
[4.   5.67 6.   7.   7.33]
[5 8 8 8 9]
```

Seven numbers "turned" into a 5×3 table without copying: both strides are 8 bytes. This is how the mean and the maximum over three days are computed. The cost is the window size × the length; for large windows the mean is cheaper to compute with `cumsum`.

## Overlap of the source and the result

```python
import numpy as np

a = np.arange(6)
a[1:] = a[:-1]                                     # NumPy notices the overlap
print(a)
b = np.arange(6)
b[1:] += b[:-1]                                    # also through a temporary copy
print(b)
print(np.may_share_memory(a[::2], a[1::2]), np.shares_memory(a[::2], a[1::2]))
```

```text
[0 0 1 2 3 4]
[0 1 3 5 7 9]
True False
```

Copying an array "into itself with a shift" gives the right result: NumPy makes a temporary copy when there is an overlap. `may_share_memory` compares only the bounds and may err towards "yes"; `shares_memory` checks exactly but in rare cases takes long.

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| a loop over columns in C order | several times slower | `axis` or F order |
| writing to windows of `sliding_window_view` | forbidden by default | write to the original array |
| a function changes its argument | a side effect for the caller | `copy()` or documentation |
| `np.append` in a loop | a copy at every step | a list or a ready array |

## Related materials

- [02 · Indexing](../02-indexing/overview.en.md)
- [05 · Shapes and joining](../05-reshaping/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)

## Sources

- [Glossary: C and Fortran order](https://numpy.org/doc/stable/glossary.html)
- [sliding_window_view](https://numpy.org/doc/stable/reference/generated/numpy.lib.stride_tricks.sliding_window_view.html)
- [numpy.shares_memory](https://numpy.org/doc/stable/reference/generated/numpy.shares_memory.html)
