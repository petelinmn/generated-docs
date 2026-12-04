---
title: "Data analysis: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-04
---

# Data analysis: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md) and the same `sales.csv` data. The examples were run on Python 3.15.2, pandas 3.1, Polars 2.2, PyArrow.

## Joins

```python
import pandas as pd

sales = pd.read_csv("sales.csv")
products = pd.DataFrame({"product": ["pen", "cup", "lamp"], "category": ["office", "kitchen", "home"]})
print(sales.merge(products, on="product", how="left")[["product", "category"]].drop_duplicates())
print(sales.merge(products, on="product", how="inner", validate="many_to_one").shape)
```

```text
  product category
0     pen   office
2     cup  kitchen
5    book      NaN
(6, 6)
```

`merge(on=, how=)`: `inner`, `left`, `right`, `outer`, `cross`. `validate="many_to_one"` checks the expected cardinality and catches unexpected duplicate keys that multiply rows. To stack tables on top of each other — `pd.concat`.

## Pivot tables

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["month"] = df["date"].dt.to_period("M")
print(df.pivot_table(index="product", columns="month", values="qty", aggfunc="sum", fill_value=0))
```

```text
month    2026-01  2026-02
product                  
book           0        7
cup           11        0
pen           14       16
```

`pivot_table` = grouping along two axes: rows, columns, values, an aggregation function. The reverse "wide → long" transformation is `melt`.

## Missing values

```python
import numpy as np
import pandas as pd

df = pd.DataFrame({"city": ["Oslo", None, "Rome", "Oslo"], "temp": [3.5, np.nan, 18.0, None]})
print(df.isna().sum().to_dict())
print(df["temp"].mean())                        # NaN is skipped
print(df.fillna({"city": "unknown", "temp": df["temp"].mean()}))
print(df.dropna().shape, pd.Series([1, 2, None]).dtype, pd.Series([1, 2, None], dtype="Int64").dtype)
```

```text
{'city': 1, 'temp': 2}
10.75
      city   temp
0     Oslo   3.50
1  unknown  10.75
2     Rome  18.00
3     Oslo  10.75
(2, 2) float64 Int64
```

- `isna`, `fillna`, `dropna`, `interpolate`.
- Aggregations skip NaN (`skipna=True`).
- An integer column with a missing value becomes `float64`; the nullable `Int64` type stores `<NA>` and stays integer.

## Dates and resample

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"]).set_index("date")
df["revenue"] = df["qty"] * df["price"]
print(df["revenue"].resample("MS").sum())                       # month start buckets
print(df.index.min().day_name(), (df.index.max() - df.index.min()).days)
```

```text
date
2026-01-01     87.0
2026-02-01    109.6
Freq: MS, Name: revenue, dtype: float64
Monday 49
```

With a date index you get `resample` (aggregation by periods: `D`, `W`, `MS`, `ME`, `QE`), `rolling` (a moving window), `shift`, and date slices `df.loc["2026-02"]`.

## Method chaining

```python
import pandas as pd

top = (
    pd.read_csv("sales.csv", parse_dates=["date"])
    .assign(revenue=lambda d: d["qty"] * d["price"])
    .query("qty > 2")
    .groupby("region", as_index=False)["revenue"].sum()
    .sort_values("revenue", ascending=False)
    .reset_index(drop=True)
)
print(top)
```

```text
  region  revenue
0  north    104.2
1  south     68.4
```

A chain without intermediate variables reads top to bottom, like a query. `assign` with a `lambda` refers to the current state of the table.

## Vectorization instead of apply

```python
import timeit

import numpy as np
import pandas as pd

df = pd.DataFrame({"qty": np.arange(100_000), "price": np.full(100_000, 1.5)})
vector = lambda: df["qty"] * df["price"]
rowwise = lambda: df.apply(lambda row: row["qty"] * row["price"], axis=1)
print(vector().equals(rowwise()))
print("vectorized at least 50x faster:", timeit.timeit(vector, number=3) * 50 < timeit.timeit(rowwise, number=3))
```

```text
True
vectorized at least 50x faster: True
```

`apply(axis=1)` calls a Python function for each row. Look for a vector replacement: column arithmetic, `np.where`, `Series.map` with a dict, `.str`/`.dt`, `pd.cut`.

## Polars lazy queries

```python
import polars as pl

query = (
    pl.scan_csv("sales.csv", try_parse_dates=True)        # nothing is read yet
    .filter(pl.col("qty") > 3)
    .group_by("region")
    .agg(revenue=(pl.col("qty") * pl.col("price")).sum())
    .sort("region")
)
print(query.collect())
```

```text
shape: (2, 2)
┌────────┬─────────┐
│ region ┆ revenue │
│ ---    ┆ ---     │
│ str    ┆ f64     │
╞════════╪═════════╡
│ north  ┆ 86.2    │
│ south  ┆ 68.4    │
└────────┴─────────┘
```

`scan_csv`/`scan_parquet` or `df.lazy()` build a plan, `collect()` runs it. The optimizer reads only the needed columns and applies filters as early as possible; there is a streaming mode for data larger than memory.

| pandas | Polars |
|---|---|
| `df["c"] * 2` | `pl.col("c") * 2` |
| `df.assign(x=...)` | `df.with_columns(x=...)` |
| `df[df.c > 1]` | `df.filter(pl.col("c") > 1)` |
| `df.groupby("k").agg(...)` | `df.group_by("k").agg(...)` |
| `df.merge(o, on="k")` | `df.join(o, on="k")` |
| a row index | no index |
| runs immediately | immediately or lazily (`lazy`/`scan_*`) |

## File formats

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df.to_parquet("sales.parquet")                       # columnar, typed, compressed
back = pd.read_parquet("sales.parquet", columns=["date", "qty"])
print(back.dtypes.to_dict())
print(pd.read_parquet("sales.parquet").equals(df))
```

```text
{'date': dtype('<M8[us]'), 'qty': dtype('int64')}
True
```

| Format | Pros | Cons |
|---|---|---|
| CSV | universal, human-readable | no types, slow, large |
| Parquet | columnar, compressed, typed, reading a subset of columns | binary |
| Feather/Arrow IPC | very fast exchange between processes | larger than Parquet |
| Excel | for people | slow, needs `openpyxl` |

Parquet in pandas requires PyArrow (or fastparquet).

## Best practices

- First `dtypes`, `shape`, `head`, `describe` — check that the data was read correctly.
- Explicit types when reading (`dtype=`, `parse_dates=`).
- Method chains and vector operations; no loops over rows.
- `validate=` in `merge`, checking the row count after joins.
- For large and recurring pipelines — Polars lazy or DuckDB, data in Parquet.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [20 · Databases](../20-databases/overview.en.md) — `pd.read_sql` and SQLAlchemy

## Sources

- [pandas: Merge, join, concatenate and compare](https://pandas.pydata.org/docs/user_guide/merging.html)
- [pandas: Reshaping and pivot tables](https://pandas.pydata.org/docs/user_guide/reshaping.html)
- [pandas: Working with missing data](https://pandas.pydata.org/docs/user_guide/missing_data.html)
- [pandas: Time series / date functionality](https://pandas.pydata.org/docs/user_guide/timeseries.html)
- [Polars: Lazy API](https://docs.pola.rs/user-guide/lazy/)
- [Polars: Coming from pandas](https://docs.pola.rs/user-guide/migration/pandas/)
- [pandas: IO tools (Parquet)](https://pandas.pydata.org/docs/user_guide/io.html#parquet)
