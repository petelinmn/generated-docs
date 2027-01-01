---
title: "12 · Working with other tools"
lang: en
track: numpy
kind: module
doc: overview
slug: 12-interop
part: 3
levels: [1, 2, 3, 4]
tags: [numpy, interoperability, pandas, apache-arrow, array-api]
versions: "NumPy 2.6; pandas 3.1; PyArrow 27; SciPy 1.18; Python 3.13"
status: draft
updated: 2027-01-01
---

# 12 · Working with other tools

🌐 [Русский](overview.ru.md) · **English**

> A NumPy array is the common language of data libraries. The main question at the border: is memory copied.

## In brief

The module is about how arrays pass to pandas, Arrow, SciPy, JSON and C code, what is lost and how to write functions that accept different input.

## Key ideas

- `to_numpy()` gives a pandas column; in pandas 3 it is read-only.
- A table with mixed types turns into a slow array of objects.
- Arrow gives numbers without a copy if there are no gaps.
- `np.asarray` at the start of a function accepts lists, columns and arrays.
- Common code for NumPy and GPU libraries is written by the Array API standard.

## Minimal example

```python
import numpy as np
import pandas as pd

sales = pd.DataFrame({"product": ["tea", "cup"], "count": [3, 5], "price": [250.0, 90.0]})
total = sales["count"].to_numpy() * sales["price"].to_numpy()
print(type(total).__name__, total)
```

```text
ndarray [750. 450.]
```

## When to use it and when not

| Task | Tool |
|---|---|
| a table with labels and different types | pandas, Polars |
| a numeric calculation over columns | NumPy |
| exchange between languages and processes | Arrow, Parquet |
| a GPU and training models | PyTorch, JAX, CuPy |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | pandas, lists, plots: when memory is copied |
| [2. Advanced](advanced.en.md) | Arrow, SciPy, the buffer protocol, functions for any input |
| [3. Expert](expert.en.md) | the Array API standard, DLPack, `__array_ufunc__`, C, moving to NumPy 2, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn numpy 12-interop level 5` |
| 6. Tests | not created yet — `/learn numpy 12-interop level 6` |

## Related materials

- [10 · How an array is built](../10-memory-model/overview.en.md)
- [Series and DataFrame](../../../pandas/modules/02-series-and-dataframe/overview.en.md)
- [Polars](../../../pandas/modules/11-polars/overview.en.md)
- [Data preparation](../../../machine-learning/modules/03-data-preparation/overview.en.md)
