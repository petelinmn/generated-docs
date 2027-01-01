---
title: "10 · Performance and memory"
lang: en
track: pandas
kind: module
doc: overview
slug: 10-performance-and-memory
part: 3
levels: [1, 2, 3, 4]
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Performance and memory

🌐 [Русский](overview.ru.md) · **English**

> Slow pandas is usually Python walking over rows. The second reason is extra memory: text and numbers wider than needed.

## In short

The module speeds up processing a million sales: vectors instead of loops, narrow types, Parquet and reading in portions.

## Key ideas

- First measure, then change.
- Operations on columns are hundreds of times faster than loops.
- Repeating text is a `category`.
- Parquet keeps types and reads only the needed columns.
- A file larger than memory is processed in portions or with another tool.

## Minimal example

The files are described in [the basics](basics.en.md):

```python
import time

import numpy as np
import pandas as pd

sales = pd.read_parquet("sales.parquet")


def measure(title, function, rows):
    started = time.perf_counter()
    function(sales.head(rows))
    spent = (time.perf_counter() - started) * 1e9 / rows
    print(f"{title:10} {spent:8.1f} ns per row")


def total(row):
    return row["packs"] * row["price"] * (0.9 if row["packs"] >= 10 else 1)


measure("iterrows", lambda t: [total(row) for _, row in t.iterrows()], 20_000)
measure("apply", lambda t: t.apply(total, axis=1), 20_000)
measure("itertuples", lambda t: [r.packs * r.price * (0.9 if r.packs >= 10 else 1) for r in t.itertuples()], 200_000)
measure("vectors", lambda t: t["packs"] * t["price"] * np.where(t["packs"] >= 10, 0.9, 1), 1_000_000)
```

## When to use it and when not

| Size | Tool |
|---|---|
| up to hundreds of megabytes | pandas as is |
| up to the size of memory | types, Parquet, needed columns |
| larger than memory | portions, [Polars](../../overview.en.md), DuckDB |
| many machines | [Spark](../../../data-engineering/modules/07-distributed-processing/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | loops and columns, narrow types, Parquet |
| [2. Advanced](advanced.en.md) | reading in portions, building a table, replacing `apply` |
| [3. Expert](expert.en.md) | type traps, the memory layout, profiling, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 10-performance-and-memory level 5` |
| 6. Tests | not created yet — `/learn pandas 10-performance-and-memory level 6` |

## Related materials

- [NumPy arrays](../01-numpy-arrays/overview.en.md)
- [Loading and saving](../03-loading-data/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [File formats](../../../data-engineering/modules/02-file-formats/overview.en.md)
- [11 · Performance (NumPy)](../../../numpy/modules/11-performance/overview.en.md)
