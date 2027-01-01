---
title: "10 · How an array is built"
lang: en
track: numpy
kind: module
doc: overview
slug: 10-memory-model
part: 3
levels: [1, 2, 3, 4]
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 10 · How an array is built

🌐 [Русский](overview.ru.md) · **English**

> An array is a continuous piece of memory and a description of how to walk over it. This is why a slice and a transpose are instant, and walking "across the memory" is slow.

## In brief

The module explains what an array consists of, when NumPy copies data and why the order of traversal affects the speed.

## Key ideas

- The data lies in one tape; the shape, the type and the strides are a separate description.
- A view changes the description but not the data.
- By default the rows lie one after another: C order.
- The processor reads neighboring numbers faster.
- A small view keeps the whole original array in memory.

## Minimal example

```python
import numpy as np

sales = np.arange(12, dtype=np.int64).reshape(3, 4)
print(sales.shape, sales.strides, sales.itemsize)
print(sales.T.shape, sales.T.strides, np.shares_memory(sales, sales.T))
```

```text
(3, 4) (32, 8) 8
(4, 3) (8, 32) True
```

## When to use it and when not

| Situation | Is this knowledge needed |
|---|---|
| ordinary calculations on small data | no, the rule "a slice is a view" is enough |
| another array changes unexpectedly | yes |
| memory runs out, the code is slow | yes |
| passing data to C, Cython, a GPU | yes |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the buffer and the description, strides, a view and a copy |
| [2. Advanced](advanced.en.md) | C and F order, the processor cache, `sliding_window_view`, overlaps |
| [3. Expert](expert.en.md) | flags, `as_strided`, alignment, who owns the memory, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 10-memory-model level 5` |
| 6. Tests | not created yet — `/learn numpy 10-memory-model level 6` |

## Related materials

- [02 · Indexing](../02-indexing/overview.en.md)
- [05 · Shapes and joining](../05-reshaping/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)
