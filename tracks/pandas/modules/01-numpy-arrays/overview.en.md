---
title: "01 · NumPy arrays"
lang: en
track: pandas
kind: module
doc: overview
slug: 01-numpy-arrays
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · NumPy arrays

🌐 [Русский](overview.ru.md) · **English**

> A NumPy array is a dense block of numbers of one type with a shape. Operations apply to the whole array at once, without Python loops.

## In short

The module is about the foundation of pandas: creating arrays, dtypes, indexing, vector operations, aggregates along axes and broadcasting.

## Key ideas

- An array has one `dtype` and a fixed `shape`.
- Arithmetic and comparisons are elementwise.
- A boolean mask selects elements.
- `axis` says which dimension to collapse.
- A slice is a view of the same data, not a copy.

## Minimal example

```python
import numpy as np

prices = np.array([500, 400, 900, 350])
qty = np.array([2, 5, 1, 0])

revenue = prices * qty              # element by element, no loop
print(revenue, revenue.sum())
print(prices * 1.1)
print(prices[qty > 0], prices[qty > 0].mean())
print(prices.dtype, revenue.shape, (prices * 1.1).dtype)
```

```text
[1000 2000  900    0] 3900
[550. 440. 990. 385.]
[500 400 900] 600.0
int64 (4,) float64
```

## When to use it and when not

| Task | Tool |
|---|---|
| numeric arrays and matrices | NumPy |
| tables with columns of different types | [pandas](../02-series-and-dataframe/overview.en.md) |
| a dozen values | Python lists |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | arrays, dtypes, shapes, vector operations, masks |
| [2. Advanced](advanced.en.md) | broadcasting, axes, views and copies, `where`, random numbers |
| [3. Expert](expert.en.md) | strides, type rules, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 01-numpy-arrays level 5` |
| 6. Tests | not created yet — `/learn pandas 01-numpy-arrays level 6` |

## Related materials

- [Data analysis in Python](../../../python/modules/21-data-analysis/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [Machine learning](../../../machine-learning/overview.en.md)
- [01 · Arrays (NumPy)](../../../numpy/modules/01-arrays/overview.en.md)
