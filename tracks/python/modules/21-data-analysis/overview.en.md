---
title: "Data analysis"
lang: en
track: python
kind: module
doc: overview
slug: 21-data-analysis
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-11
---

# Data analysis

🌐 [Русский](overview.ru.md) · **English**

> Tabular data analysis in Python: NumPy arrays, `DataFrame`s in pandas and Polars — reading, filtering, grouping, joins, dates and performance.

## In short

**NumPy** provides fast uniformly typed arrays and vector operations — the foundation of the whole scientific stack. **pandas** adds tables (`DataFrame`) with an index, column types, grouping, joins and time series. **Polars** is a newer library in Rust with an expression API, multithreading and lazy optimizable queries. The common principle: work with whole columns, not with loops over rows.

## Key ideas

- Vector operations instead of Python loops.
- A `DataFrame` = columns with their own types + a row index (in pandas).
- Selection: `loc` by labels, `iloc` by positions, masks for filters.
- `groupby` → aggregations; `merge` → joins; `pivot_table` → pivot tables.
- pandas 3: Copy-on-Write always, the `str` string type by default.
- Polars: `pl.col(...)` expressions, the lazy mode `scan_*` + `collect()`.

## Minimal example

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["revenue"] = df["qty"] * df["price"]
print(df.groupby("product")["revenue"].sum())
print(df.groupby(["region", "product"]).agg(orders=("qty", "size"), qty=("qty", "sum"), avg_price=("price", "mean")))
```

```text
product
book    84.0
cup     66.0
pen     46.6
Name: revenue, dtype: float64
                orders  qty  avg_price
region product                        
north  book          1    5      12.00
       cup           1    3       6.00
       pen           2   17       1.55
south  book          1    2      12.00
       cup           1    8       6.00
       pen           2   13       1.55
```

## When to use and when not

| Task | Choice |
|---|---|
| Numeric computation, matrices | NumPy |
| Data exploration, reports, Jupyter | pandas (the largest ecosystem) |
| Large files, speed, processing pipelines | Polars (lazy mode) |
| Data larger than memory | Polars streaming, DuckDB, Dask, Spark |
| An application's transactional data | a DB ([20](../20-databases/overview.en.md)) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | NumPy arrays and vectorization, pandas `Series` and `DataFrame`: reading, selection, filters, grouping; first steps in Polars |
| [2. Advanced theory](advanced.en.md) | joins and pivot tables, missing values, dates and `resample`, method chaining, Polars lazy queries, file formats |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [18 · Performance](../18-performance/overview.en.md), [20 · Databases](../20-databases/overview.en.md)
- Related tracks: [PostgreSQL](../../../postgresql/overview.en.md)
- Analogues: [C#: LINQ](../../../csharp/modules/07-linq/overview.en.md) — queries over collections in a similar style
- [clickhouse-connect — the Python ClickHouse client](../../../clickhouse/libraries/clickhouse-connect/overview.en.md)
- [02 · Series and DataFrame (pandas)](../../../pandas/modules/02-series-and-dataframe/overview.en.md)
- [09 · Visualization (pandas)](../../../pandas/modules/09-visualization/overview.en.md)
- [01 · Arrays (NumPy)](../../../numpy/modules/01-arrays/overview.en.md)
