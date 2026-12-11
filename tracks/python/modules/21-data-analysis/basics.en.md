---
title: "Data analysis: basics"
lang: en
track: python
kind: module
doc: basics
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-11
---

# Data analysis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [08 · Comprehensions and functional style](../08-comprehensions-and-functional/basics.en.md). The examples were run on Python 3.15.2, NumPy 2.5, pandas 3.1, Polars 2.2. The data for the examples:

`sales.csv`:

```text
date,region,product,qty,price
2026-01-05,north,pen,10,1.5
2026-01-05,south,pen,4,1.5
2026-01-12,north,cup,3,6.0
2026-01-19,south,cup,8,6.0
2026-02-02,north,pen,7,1.6
2026-02-09,south,book,2,12.0
2026-02-16,north,book,5,12.0
2026-02-23,south,pen,9,1.6
```

## NumPy

```python
import numpy as np

a = np.array([[1, 2, 3], [4, 5, 6]])
print(a.shape, a.dtype, a.ndim)
print(a * 10)                          # element-wise, no Python loop
print(a.sum(), a.sum(axis=0), a.mean(axis=1))
print(a[a > 2])                        # boolean mask
print(a[:, 1], a.T.shape)
```

```text
(2, 3) int64 2
[[10 20 30]
 [40 50 60]]
21 [5 7 9] [2. 5.]
[3 4 5 6]
[2 5] (3, 2)
```

- An `ndarray` is a uniformly typed multidimensional array: `shape`, `dtype`, `ndim`.
- Arithmetic and comparisons work element-wise; aggregations take `axis` (0 — over columns, 1 — over rows).
- The mask `a > 2` is a `bool` array used to select elements.

## Broadcasting

```python
import numpy as np

prices = np.array([[1.5, 6.0], [1.6, 6.2]])     # 2 months x 2 products
discount = np.array([0.9, 0.8])                 # per product
print(prices * discount)                        # (2, 2) * (2,) -> broadcast over rows
print(np.round(prices - prices.mean(axis=0), 2))
```

```text
[[1.35 4.8 ]
 [1.44 4.96]]
[[-0.05 -0.1 ]
 [ 0.05  0.1 ]]
```

Arrays of different shapes are matched from the end: `(2, 2)` and `(2,)` are compatible — the vector is applied to each row. If sizes differ and neither is 1, you get an error.

## pandas: reading data

**Code:** [`examples/ex01_sales_pandas.py`](code/examples/ex01_sales_pandas.py) (data: [`examples/sales.csv`](code/examples/sales.csv))

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
print(df.head(3))
print(df.dtypes)
print(df.shape)
```

```text
        date region product  qty  price
0 2026-01-05  north     pen   10    1.5
1 2026-01-05  south     pen    4    1.5
2 2026-01-12  north     cup    3    6.0
date       datetime64[us]
region                str
product               str
qty                 int64
price             float64
dtype: object
(8, 5)
```

`read_csv` infers column types; `parse_dates` turns strings into dates. In pandas 3 strings get the `str` type (not `object` as before). There are also `read_excel`, `read_json`, `read_parquet`, `read_sql`.

## Selection and filters

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
print(df["qty"].sum(), df[["region", "qty"]].shape)
print(df.loc[df["qty"] >= 8, ["date", "region", "qty"]])
print(df.iloc[0, 1], df.loc[2, "product"])
print(df.query("region == 'north' and price > 5")[["product", "qty"]])
```

```text
48 (8, 2)
        date region  qty
0 2026-01-05  north   10
3 2026-01-19  south    8
7 2026-02-23  south    9
north cup
  product  qty
2     cup    3
6    book    5
```

| Notation | What it selects |
|---|---|
| `df["col"]` | a column (`Series`) |
| `df[["a", "b"]]` | several columns |
| `df[mask]`, `df.loc[mask, cols]` | rows by a condition |
| `df.loc[label, col]` | by an index label and a column name |
| `df.iloc[i, j]` | by position |
| `df.query("…")` | a condition as a string |

Conditions are combined with `&`, `|`, `~` and parentheses: `(df.a > 1) & (df.b < 5)` — `and`/`or` do not work with `Series`.

## New columns and sorting

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["revenue"] = df["qty"] * df["price"]
df["month"] = df["date"].dt.strftime("%Y-%m")
print(df[["month", "product", "revenue"]].sort_values("revenue", ascending=False).head(3))
```

```text
     month product  revenue
6  2026-02    book     60.0
3  2026-01     cup     48.0
5  2026-02    book     24.0
```

Column operations are vectorized; `.dt` opens date methods, `.str` — string methods.

## Grouping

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

`groupby` splits rows into groups and aggregates: `sum`, `mean`, `size`, `count`, `min`, `max`, `agg(...)`. Named aggregations `agg(name=(column, func))` give clear column names.

## Polars

```python
import polars as pl

df = pl.read_csv("sales.csv", try_parse_dates=True)
result = (
    df.with_columns(revenue=pl.col("qty") * pl.col("price"))
    .filter(pl.col("region") == "north")
    .group_by("product")
    .agg(pl.col("revenue").sum(), pl.len().alias("orders"))
    .sort("revenue", descending=True)
)
print(result)
```

```text
shape: (3, 3)
┌─────────┬─────────┬────────┐
│ product ┆ revenue ┆ orders │
│ ---     ┆ ---     ┆ ---    │
│ str     ┆ f64     ┆ u32    │
╞═════════╪═════════╪════════╡
│ book    ┆ 60.0    ┆ 1      │
│ pen     ┆ 26.2    ┆ 2      │
│ cup     ┆ 18.0    ┆ 1      │
└─────────┴─────────┴────────┘
```

Polars has no row index; computations are written as **expressions** `pl.col(...)` inside `select`, `with_columns`, `filter`, `group_by().agg()`. Expressions run in parallel.

## Common mistakes

- `for` loops over rows instead of column operations.
- `and`/`or` instead of `&`/`|` in conditions; forgotten parentheses.
- Expecting `loc[0:2]` to return two rows: a label slice includes the end.
- Numbers or dates read as strings — check `dtypes`.
- Confusing `size` (all rows) and `count` (without missing values).

## Related materials

- [Advanced theory](advanced.en.md): joins, missing values, dates, lazy Polars
- [18 · Performance: NumPy and vectorization](../18-performance/advanced.en.md#numpy-and-vectorization)

## Sources

- [NumPy: the absolute basics for beginners](https://numpy.org/doc/stable/user/absolute_beginners.html)
- [NumPy: Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [pandas: 10 minutes to pandas](https://pandas.pydata.org/docs/user_guide/10min.html)
- [pandas: Indexing and selecting data](https://pandas.pydata.org/docs/user_guide/indexing.html)
- [pandas: Group by: split-apply-combine](https://pandas.pydata.org/docs/user_guide/groupby.html)
- [Polars: Getting started](https://docs.pola.rs/user-guide/getting-started/)
