---
title: "10 · How an array is built: expert"
lang: en
track: numpy
kind: module
doc: expert
slug: 10-memory-model
part: 3
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 10 · How an array is built: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## What `ndarray` stores

| Field | Meaning |
|---|---|
| `data` | the address of the first element (not necessarily the start of the buffer) |
| `dtype` | the type and the byte order |
| `shape`, `strides`, `ndim` | the shape and the strides in bytes |
| `base` | the object that owns the memory, or `None` |
| `flags` | properties: contiguity, writing, ownership |

The address of an element: `data + Σ indexᵢ · strideᵢ`. In `a[::-1]` the address `data` points to the last row, and the stride is negative.

```python
import numpy as np

a = np.arange(6).reshape(2, 3)
print(a.flags)
print(a.T.flags.owndata, a.T.base is not None)
constant = np.arange(3)
constant.flags.writeable = False
try:
    constant[0] = 9
except ValueError as error:
    print(error)
```

```text
  C_CONTIGUOUS : True
  F_CONTIGUOUS : False
  OWNDATA : False
  WRITEABLE : True
  ALIGNED : True
  WRITEBACKIFCOPY : False

False True
assignment destination is read-only
```

| Flag | Meaning |
|---|---|
| `C_CONTIGUOUS`, `F_CONTIGUOUS` | the data is contiguous in C or F order |
| `OWNDATA` | the array owns the memory itself |
| `WRITEABLE` | writing is allowed; `False` protects constants |
| `ALIGNED` | the addresses are multiples of the size needed by the processor |
| `WRITEBACKIFCOPY` | internal: the changes will return to the original array |

Here `OWNDATA` is `False`: `a` is a view of the unnamed result of `arange`.

## `as_strided`: strides by hand

```python
import numpy as np
from numpy.lib.stride_tricks import as_strided

a = np.arange(5, dtype=np.int64)
windows = as_strided(a, shape=(3, 3), strides=(8, 8), writeable=False)
print(windows.tolist())

shared = as_strided(a, shape=(3, 3), strides=(8, 8))
shared[0, 2] = 100                                 # one number, three cells
print(shared.tolist(), a)
```

```text
[[0, 1, 2], [1, 2, 3], [2, 3, 4]]
[[0, 1, 100], [1, 100, 3], [100, 3, 4]] [  0   1 100   3   4]
```

One number is visible in three cells, so writing to one changes three. The bounds are not checked: a wrong shape reads someone else's memory or crashes the process. `sliding_window_view` and `broadcast_to` are almost always enough.

## Sharing memory without copies

```python
import numpy as np

raw = bytearray(8)
numbers = np.frombuffer(raw, dtype=np.int32)
numbers[0] = 258
print(raw.hex(" "), memoryview(numbers).format)

class Box:
    def __init__(self, array):
        self.array = array
        self.__array_interface__ = array.__array_interface__

source = np.arange(3)
view = np.asarray(Box(source))
view[0] = 7
print(source)
```

```text
02 01 00 00 00 00 00 00 l
[7 1 2]
```

The `bytearray` and the array share the same bytes: 258 = 0x0102, the low byte is written first. Any object with the buffer protocol, `__array_interface__` or `__array__` becomes an array through `np.asarray`, and this is how NumPy shares memory with other libraries. The newer exchange between libraries goes through DLPack (`np.from_dlpack`).

## Gotchas

```python
import numpy as np

a = np.arange(6).reshape(2, 3)
try:
    np.reshape(a.T, 6, copy=False)
except ValueError as error:
    print(error)
flat = a.T.ravel()
flat[0] = 99
print(a[0, 0], "ravel made a copy")
print(a.T.copy().flags.c_contiguous, a.T.copy(order="K").flags.c_contiguous)
print(np.copy(a.T).flags.c_contiguous)

row = np.ones((1, 5))
print(row.flags.c_contiguous, row.flags.f_contiguous)
```

```text
Unable to avoid creating a copy while reshaping.
0 ravel made a copy
True False
False
True True
```

- `reshape` copies silently when strides are not enough; `copy=False` turns this into an error.
- `ravel` sometimes returns a view and sometimes a copy, so writing to the result is unreliable.
- The method `a.copy()` makes C order by default, the function `np.copy(a)` keeps the original one.
- A table of one row is contiguous in both orders at once.

NumPy allocates memory for data through `malloc`/`calloc`. `np.zeros` for a large array is almost instant: the system gives pages as they are written. `tracemalloc` sees these allocations.

## Interview questions

<details>
<summary>Why is a transpose O(1)?</summary>


The shape and the strides are swapped in the description, the data does not move.


</details>

<details>
<summary>What are strides?</summary>


The number of bytes to the next element along every axis.


</details>

<details>
<summary>When does `reshape` copy?</summary>


When the new shape cannot be expressed by constant strides over the existing memory, for example after `T`.


</details>

<details>
<summary>How does `ravel` differ from `flatten`?</summary>


`flatten` always copies, `ravel` only when necessary.


</details>

<details>
<summary>Why does a list of indices give a copy and a slice does not?</summary>


An arbitrary set of indices cannot be described by one stride.


</details>

<details>
<summary>Why is walking by columns slow?</summary>


In C order the neighboring elements of a column are far from each other, and only one number of every cache line is used.


</details>

<details>
<summary>After `del big` the memory was not freed. Why?</summary>


A view remains, and its `base` refers to the buffer.


</details>

<details>
<summary>How to pass an array to a C function?</summary>


Make it contiguous and of the needed type: `np.ascontiguousarray(a, dtype=...)`, pass `a.ctypes.data` and the sizes. Make sure that the array lives until the end of the call.


</details>

<details>
<summary>Why is `as_strided` dangerous?</summary>


There is no bounds check, and several elements may point to one cell.


</details>

<details>
<summary>What does a zero stride mean?</summary>


The axis repeats the same data: the result of broadcasting.


</details>

## Code review checklist

- A function does not change the input array without a warning.
- Pieces of large arrays needed for long are copied.
- The traversal goes along the memory or through `axis`.
- Nobody writes to `ravel()` and `reshape()` counting on the original array.
- `as_strided` is replaced with a safe counterpart or closed for writing.
- Contiguity and the type are ensured before a call to C.

## Related materials

- [02 · Indexing](../02-indexing/overview.en.md)
- [05 · Shapes and joining](../05-reshaping/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)

## Sources

- [The N-dimensional array: internal memory layout](https://numpy.org/doc/stable/reference/arrays.ndarray.html)
- [ndarray.flags](https://numpy.org/doc/stable/reference/generated/numpy.ndarray.flags.html)
- [as_strided](https://numpy.org/doc/stable/reference/generated/numpy.lib.stride_tricks.as_strided.html)
- [The array interface protocol](https://numpy.org/doc/stable/reference/arrays.interface.html)
