---
title: "02 · Indexing and slicing"
lang: en
track: numpy
kind: module
doc: overview
slug: 02-indexing
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 02 · Indexing and slicing

🌐 [Русский](overview.ru.md) · **English**

> Indexing takes a part of an array: a slice by ranges, a mask by a condition, an index array by a list of positions.

## In brief

The module teaches how to select and change rows, columns, blocks and separate elements, and how to tell a view from a copy.

## Key ideas

- Axes are listed through a comma: `sales[rows, columns]`.
- An integer removes an axis, a slice keeps it.
- The mask `sales >= 7` is an array of `True/False`; in brackets it selects elements.
- A slice is a view of the same data, a mask and a list of positions give a copy.
- Assignment by an index changes the original array.

## Minimal example

```python
import numpy as np

sales = np.array([
    [3, 5, 0, 2, 4, 9, 7],
    [1, 0, 4, 6, 2, 3, 8],
    [7, 2, 2, 1, 0, 5, 5],
])
print("product 1:", sales[1])
print("weekend:  ", sales[:, 5:].tolist())
print("big sales:", sales[sales >= 7])
```

```text
product 1: [1 0 4 6 2 3 8]
weekend:   [[9, 7], [3, 8], [5, 5]]
big sales: [9 7 8 7]
```

## When to use it and when not

| Task | Tool |
|---|---|
| consecutive rows and columns | a slice |
| elements by a condition | a mask |
| elements by known positions, reordering | an index array |
| selection by a column name or a date | [pandas](../../../pandas/modules/04-selecting-and-filtering/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | elements, slices along axes, masks, writing to a part of an array |
| [2. Advanced](advanced.en.md) | views and copies, index arrays, `ix_`, `newaxis`, `where` |
| [3. Expert](expert.en.md) | rules of mixed indexing, `take` and `put_along_axis`, `ufunc.at`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 02-indexing level 5` |
| 6. Tests | not created yet — `/learn numpy 02-indexing level 6` |

## Related materials

- [01 · Arrays](../01-arrays/overview.en.md)
- [Selecting and filtering in pandas](../../../pandas/modules/04-selecting-and-filtering/overview.en.md)
- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
