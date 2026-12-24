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
updated: 2026-12-24
---

# Data analysis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Comprehensions and the functional style](../08-comprehensions-and-functional/basics.en.md), [11 · Files and I/O](../11-files-and-io/basics.en.md) · **Time:** ~3 h

## What this module is about

In [module 20](../20-databases/basics.en.md) we learned to store order data. Now questions must be answered from it: how much revenue per month, which region leads, how sales have changed. `for` loops over rows are slow and clumsy for this ([module 18](../18-performance/basics.en.md) showed how expensive extra work in a Python loop is). The module introduces tools that perform operations on whole columns in one call: NumPy for numeric arrays, pandas and Polars for tables.

By the end of the module the reader can:

- create NumPy arrays and apply operations to them without loops, including broadcasting;
- read a table into pandas, select rows and columns, add computed columns;
- group data and compute aggregates;
- write the same computation in Polars and understand how the approach differs.

## How tabular analysis works

An analogy: a spreadsheet. An operation ("multiply quantity by price") is written once for a column, not for each cell; filters select rows by a condition, and a pivot table groups and sums. pandas and Polars are such a spreadsheet controlled from code.

```mermaid
flowchart LR
    A["CSV, SQL, Excel"] --> B["DataFrame (table)"]
    B --> C["Filter: select rows"]
    B --> D["New columns: qty * price"]
    C --> E["groupby: split into groups"]
    D --> E
    E --> F["Aggregates: sum, mean, size"]
    F --> G["Report or chart"]
```

New terms:

- **Vectorisation** — performing an operation on a whole array at once, without a loop in Python; inside, the loop runs in compiled code and is orders of magnitude faster.
- **`ndarray`** — a NumPy array: elements of one type in a contiguous block of memory.
- **`DataFrame`** — a table with columns of different types and a row index; **`Series`** — one column.
- **Aggregation** — folding a group of values into one: a sum, an average, a row count.
- **Broadcasting** — the rule by which NumPy stretches an array of a smaller shape to a larger one in arithmetic.
- **Expression (Polars)** — a description of a computation over a column that the engine runs itself, including in parallel.

## Data for the examples

All examples read a sales file. Installation: `pip install numpy pandas polars`. The data for the examples:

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

## A scenario: a sales report

The manager's questions: how much revenue by product and month, how total revenue has grown, what the regions' shares are and what sells best in each region. The file `sales.csv` is the same as above.

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["revenue"] = df["qty"] * df["price"]
df["month"] = df["date"].dt.strftime("%Y-%m")

# 1. revenue by month and product as a table
pivot = df.pivot_table(index="product", columns="month", values="revenue", aggfunc="sum", fill_value=0)
print(pivot)

# 2. month-over-month change of total revenue
monthly = df.groupby("month")["revenue"].sum()
print(monthly)
print(monthly.pct_change().round(3))

# 3. share of each region in revenue
share = df.groupby("region")["revenue"].sum() / df["revenue"].sum()
print(share.round(3))

# 4. the best product per region
best = df.groupby(["region", "product"])["revenue"].sum().reset_index().sort_values("revenue", ascending=False).drop_duplicates("region")
print(best.sort_values("region").to_string(index=False))
```

```text
month    2026-01  2026-02
product                  
book         0.0     84.0
cup         66.0      0.0
pen         21.0     25.6
month
2026-01     87.0
2026-02    109.6
Name: revenue, dtype: float64
month
2026-01     NaN
2026-02    0.26
Name: revenue, dtype: float64
region
north    0.53
south    0.47
Name: revenue, dtype: float64
region product  revenue
 north    book     60.0
 south     cup     48.0
```

### Walkthrough

- `pivot_table` turns a "long" table into a "wide" one: products in rows, months in columns, values are revenue sums. `fill_value=0` replaces absent combinations (no books were sold in January) with zeros; without it there would be `NaN`.
- A manual check: pens in January — `10 × 1.5 + 4 × 1.5 = 21`, cups — `3 × 6 + 8 × 6 = 66`; the January total is `87.0`.
- `pct_change()` computes the relative change against the previous value: `109.6 / 87.0 − 1 ≈ 0.26`, that is growth of 26 %. The first month has no previous value, hence `NaN`.
- A region's share is a division of a `Series` by a number: the operation is applied to every element at once (vectorisation). The north gives 53 % of revenue.
- The best product per region: sums by the "region + product" pair are sorted in descending order, `drop_duplicates("region")` keeps the first (largest) row of each region. As a result books lead in the north (60.0), cups in the south (48.0).
- The whole computation has not a single `for` loop; each step reads like a sentence: group, sum, compare.

## The most common mistakes

The most frequent beginner mistake is writing a row loop (`for _, row in df.iterrows()`) where a column operation exists. A loop is orders of magnitude slower and longer. The second source of errors is types: numbers read as strings (because of a space or a comma in the data) silently give concatenation instead of addition; after reading it is always worth checking `df.dtypes`. The third is implicit assumptions about gaps: `sum` skips `NaN`, `count` does not count them, whereas `size` counts all rows (`pd.Series([1, None, 3])` gives `count() = 2` and `size = 3`). The fourth is copies and views: changing a selection may not affect the original table, so the result of a filter is saved into a new variable explicitly.

## When to use what

| Task | Tool | Why |
|---|---|---|
| numeric computation, matrices, arrays of one type | NumPy | fast operations on `ndarray` |
| a table up to several million rows, data exploration | pandas | a mature ecosystem, many examples |
| large tables, speed, parallelism | Polars | expressions, multithreading, lazy mode |
| data already in a relational database | SQL ([module 20](../20-databases/basics.en.md)) | aggregation on the server side, no need to pull everything |
| ten rows, once | ordinary lists and dictionaries | a library is excessive |
| data does not fit into one machine's memory | distributed engines (Spark, Dask) | a different scale |

Comparison with other languages: pandas is close to R's `data.frame`; in .NET a similar role is played by LINQ queries over collections, but without table types and vectorisation. SQL solves the same grouping tasks on the database side ([SQL track](../../../sql/overview.en.md)); pandas and Polars are convenient when the data is already in a file or in memory.

## Try it yourself

1. Select rows where `qty > 5` and `region == "north"` by writing `df[df.qty > 5 and df.region == "north"]`. What happens?
2. How does `df.loc[0:2]` differ from `df.iloc[0:2]` in the number of rows?
3. Compute revenue by month in Polars. Does the result match pandas?
4. Add an array of shape `(2, 3)` and the array `[1, 2]`. What does NumPy say?

<details>
<summary>Answers</summary>

1. `ValueError: The truth value of a Series is ambiguous`: `and` needs one truth value, not a column. Use `&` and parentheses: `df[(df.qty > 5) & (df.region == "north")]`.
2. `loc[0:2]` includes the end and returns 3 rows (labels 0, 1, 2), `iloc[0:2]` is a slice by positions without the end: 2 rows.
3. It matches: `2026-01 → 87.0`, `2026-02 → 109.6` (`group_by("month").agg(pl.col("revenue").sum())`, then `sort("month")`; without sorting the order of groups in Polars is not guaranteed).
4. `ValueError: operands could not be broadcast together with shapes (2,3) (2,)`: shapes are compared from the end, `3` and `2` are not equal and neither is 1.

</details>

## Common mistakes

- `for` loops over rows instead of column operations.
- `and`/`or` instead of `&`/`|` in conditions; forgotten parentheses.
- Expecting `loc[0:2]` to return two rows: a label slice includes the end.
- Numbers or dates read as strings — check `dtypes`.
- Confusing `size` (all rows) and `count` (without missing values).

## Summary

- Operations on whole columns (vectorisation) replace loops and run orders of magnitude faster.
- NumPy stores data of one type in an `ndarray`; shapes of different dimensions are reconciled by the broadcasting rule.
- pandas: `DataFrame` and `Series`; selection through `loc`, `iloc`, masks and `query`; conditions are joined with `&`, `|`, `~`.
- `groupby` + aggregates and `pivot_table` answer "how much by group" questions; check `dtypes` after reading data.
- Polars defines computations with `pl.col(...)` expressions and suits large tables.

**Next:** this is the last module of the track roadmap. The quiz and exercises of the modules, the [track libraries](../../libraries/pydantic/overview.en.md) and the [track overview](../../overview.en.md) help consolidate the material. To go deeper, see the [advanced theory of this module](advanced.en.md): table joins, missing values, dates, Polars lazy mode.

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
