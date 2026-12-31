---
title: "10 · Performance and memory: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Performance and memory: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [grouping](../06-groupby/basics.en.md) · **Time:** ~1 h

## A file larger than memory

```python
import tracemalloc

import pandas as pd


def whole():
    return pd.read_csv("sales.csv").groupby("tea")["packs"].sum()


def portions():
    parts = [part.groupby("tea")["packs"].sum() for part in pd.read_csv("sales.csv", chunksize=100_000)]
    return pd.concat(parts).groupby("tea").sum()


results = []
for function in (whole, portions):
    tracemalloc.start()
    results.append(function())
    print(f"{function.__name__:9} peak {tracemalloc.get_traced_memory()[1] / 1e6:6.1f} MB")
    tracemalloc.stop()
print("equal:", results[0].equals(results[1]))
```

```bash
python chunks.py
```

```text
whole     peak   32.5 MB
portions  peak    3.5 MB
equal: True
```

Every portion is folded at once, only totals stay in memory. A sum, a count, a minimum and a maximum are assembled from parts. A mean is not: keep the sum and the count. A median and the number of unique values cannot be computed exactly this way.

## A table that grows by a row

```python
import time

import pandas as pd

rows = [{"n": n, "tea": "sencha"} for n in range(2000)]

started = time.perf_counter()
table = pd.DataFrame(columns=["n", "tea"])
for row in rows:
    table.loc[len(table)] = row
print(f"row by row: {time.perf_counter() - started:.2f} s, type of n: {table['n'].dtype}")

started = time.perf_counter()
table = pd.DataFrame(rows)
print(f"from a list: {time.perf_counter() - started:.3f} s, type of n: {table['n'].dtype}")
```

```bash
python grow.py
```

```text
row by row: 3.79 s, type of n: int64
from a list: 0.002 s, type of n: int64
```

Every addition checks the index and copies data. The same goes for `concat` in a loop: the total work grows as the square of the number of steps.

## Conditions without `apply`

| Instead of | Take |
|---|---|
| `if / else` | `np.where`, `Series.where` |
| several `elif`s | `np.select`, `Series.case_when`, `pd.cut` |
| a dictionary in a function | `Series.map(dict)` |
| parsing strings | `Series.str`, `str.extract` |
| work with dates | `Series.dt` |
| a function per group | built-in aggregates and `transform("sum")` |

## Related materials

- [NumPy arrays](../01-numpy-arrays/overview.en.md)
- [Loading and saving](../03-loading-data/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [File formats](../../../data-engineering/modules/02-file-formats/overview.en.md)

## Sources

- [Iterating is slow: DataFrame.iterrows](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.iterrows.html)
- [Reading in chunks](https://pandas.pydata.org/docs/user_guide/io.html#iterating-through-files-chunk-by-chunk)
