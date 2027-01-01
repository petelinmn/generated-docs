---
title: "10 · How an array is built: basics"
lang: en
track: numpy
kind: module
doc: basics
slug: 10-memory-model
part: 3
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 10 · How an array is built: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [indexing](../02-indexing/overview.en.md), [shapes](../05-reshaping/overview.en.md), [types](../06-dtypes/overview.en.md) · **Time:** ~1 h

## What this module is about

Transposing a table of a gigabyte takes a microsecond, and choosing rows by a list takes noticeable time. Changing a slice changes the original array, and changing the result of a mask does not. One structure stands behind these rules. After the module the reader can:

- explain what an array stores;
- tell a view from a copy and check it;
- avoid keeping unneeded data in memory.

## The model: a tape and an instruction

Computer memory is a long tape of cells. A 3×4 table is written on it in one line: the first shop, then the second, then the third. Next to it lies a small **instruction**: "three rows of four numbers; 32 bytes to the next row, 8 to the neighboring column".

```mermaid
flowchart TB
  subgraph H["the description"]
    direction LR
    S["shape (3, 4)"] --- T["dtype int64"] --- R["strides (32, 8)"]
  end
  H --> M["the tape: 0 1 2 3 | 4 5 6 7 | 8 9 10 11"]
```

These distances are called **strides**: how many bytes to pass to move by one along every axis.

## Strides

```python
import numpy as np

sales = np.arange(12, dtype=np.int64).reshape(3, 4)   # 3 shops x 4 days
print("table      ", sales.strides)
print("every 2nd  ", sales[:, ::2].strides)
print("one column ", sales[:, 1].strides)
print("reversed   ", sales[::-1].strides)
row, column = 2, 1
offset = row * sales.strides[0] + column * sales.strides[1]
print(offset, sales.ravel()[offset // 8], sales[row, column])
```

```text
table       (32, 8)
every 2nd   (32, 16)
one column  (32,)
reversed    (-32, 8)
72 9 9
```

- The neighboring number in a row is 8 bytes away, the neighboring row is 4 · 8 = 32 bytes away.
- "Every second day" is the same tape with a stride of 16. Nothing has to be copied.
- One column is a stride of 32: every fourth number is taken.
- The reverse order is a negative stride.
- The last line of the output shows how NumPy finds an element: the index × the stride for every axis, the sum is an offset of 72 bytes, that is, the tape element with index 9.

The transpose from the overview just swaps the strides: `(32, 8)` → `(8, 32)`.

## A view and a copy

A **view** is a new description of the same tape. A **copy** is a new tape.

```python
import numpy as np

sales = np.arange(12).reshape(3, 4)
checks = {
    "slice": sales[1:],
    "transpose": sales.T,
    "reshape": sales.reshape(4, 3),
    "list of rows": sales[[0, 2]],
    "mask": sales[sales > 3],
    "flatten": sales.flatten(),
}
for name, result in checks.items():
    print(f"{name:13}", "view" if np.shares_memory(sales, result) else "copy")
```

```text
slice         view
transpose     view
reshape       view
list of rows  copy
mask          copy
flatten       copy
```

The rule: if the result can be described by a shape and constant strides, it is a view. Rows 0 and 2 could be described by a stride, but in general a list is arbitrary, and `[0, 2, 1]` cannot be described by a stride, so a list and a mask always copy.

## A small slice keeps a large array

```python
import numpy as np

year = np.zeros((365, 100_000))
monday = year[0]
print(monday.nbytes, monday.base.nbytes)           # the whole year is alive
monday = year[0].copy()
print(monday.nbytes, monday.base)
```

```text
800000 292000000
800000 None
```

`monday` takes 800 KB, but through `base` it does not let the whole year, 292 MB, be freed. If a small piece of a large array is needed, it is copied.

## When to use it

**Suitable:** views are for reading and editing a part of the data without spending memory; a copy is for data that lives separately afterwards.

**Not suitable, take something else:**

- the data does not fit in memory → [file mapping](../09-files/overview.en.md);
- columns of different types → [pandas](../../../pandas/overview.en.md): every column is a separate tape.

| Structure | How it lies | Consequence |
|---|---|---|
| a NumPy array | numbers in a row | fast calculation, a fixed size |
| a Python list | references to scattered objects | flexible, but slow and uses much memory |
| a list of lists | references to lists of references | rows of different lengths |
| a pandas table, Arrow | columns in a row | fast operations by columns |

## Try it yourself

<details>
<summary>What are the strides of `a[::3]`, `a[::-1]` and of the 2×3 and 3×2 tables for `int32`?</summary>


```python
import numpy as np

a = np.arange(6, dtype=np.int32)
print(a.strides, a[::3].strides, a[::-1].strides)
print(a.reshape(2, 3).strides, a.reshape(3, 2).strides)
print(np.broadcast_to(a, (4, 6)).strides)
```

```text
(4,) (12,) (-4,)
(12, 4) (8, 4)
(0, 4)
```

In `broadcast_to` the first stride is zero: one row is "repeated" four times without copying. This is how [broadcasting](../04-broadcasting/overview.en.md) is built.


</details>

<details>
<summary>`b = a[1:]; b[0] = 100`. Will `a` change? And if `b = a[1:] + 0`?</summary>


In the first case yes: it is a view. Addition creates a new array, so in the second case no.


</details>

<details>
<summary>Why does `sales.reshape(4, 3)` not copy while `sales.T.reshape(12)` does?</summary>


For 4×3 other strides over the same tape are enough. The numbers of the transposed table in the needed order go in jumps that cannot be described by one stride.


</details>

## Beginner mistakes

- ❌ Changing a slice thinking it is a copy → ✅ `.copy()` if separate data is needed.
- ❌ Checking with `a is b` → ✅ `np.shares_memory(a, b)`.
- ❌ Keeping tiny slices of huge arrays → ✅ copy them.
- ❌ Copying everything "just in case" → ✅ it is time and memory.

## Summary

- An array is a tape of numbers and a description: the shape, the type, the strides.
- A slice, `T` and usually `reshape` change the description; a list and a mask copy.
- A view keeps the original data.

**Next:** how to use this to speed a calculation up, in [module 11](../11-performance/overview.en.md).

## Related materials

- [02 · Indexing](../02-indexing/overview.en.md)
- [05 · Shapes and joining](../05-reshaping/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)

## Sources

- [Internal organization of NumPy arrays](https://numpy.org/doc/stable/dev/internals.html)
- [Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
- [ndarray.strides](https://numpy.org/doc/stable/reference/generated/numpy.ndarray.strides.html)
