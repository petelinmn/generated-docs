---
title: "Data analysis: expert"
lang: en
track: python
kind: module
doc: expert
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-04
---

# Data analysis: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, NumPy 2.5, pandas 3.1, Polars 2.2.

## Reference

| Operation | pandas | Polars |
|---|---|---|
| reading | `read_csv`, `read_parquet`, `read_sql` | `read_csv`/`scan_csv`, `read_parquet`/`scan_parquet`, `read_database` |
| selecting columns | `df[cols]` | `select` |
| new columns | `assign`, `df["x"] = …` | `with_columns` |
| filter | `df[mask]`, `query` | `filter` |
| grouping | `groupby().agg()` | `group_by().agg()` |
| window functions | `groupby().transform()`, `rolling` | `pl.col(...).over(...)`, `rolling_*` |
| join | `merge`, `join`, `concat` | `join`, `concat` |
| pivot table | `pivot_table`, `melt` | `pivot`, `unpivot` |
| sorting | `sort_values` | `sort` |
| unique values | `drop_duplicates`, `nunique` | `unique`, `n_unique` |

| pandas type | Purpose |
|---|---|
| `int64`, `float64`, `bool` | NumPy types (no missing values for `int`/`bool`) |
| `Int64`, `Float64`, `boolean` | nullable types with `<NA>` |
| `str` (StringDtype) | strings by default since pandas 3 |
| `category` | repeated values |
| `datetime64[us]` (how `read_csv` reads dates in pandas 3), `datetime64[ns]`, `timedelta64`, `period` | time |
| `int64[pyarrow]` etc. | Arrow types |

## Internals

### Copy-on-Write

```python
import pandas as pd

df = pd.DataFrame({"a": [1, 2, 3], "b": [10, 20, 30]})
subset = df[df["a"] > 1]
subset["b"] = 0                       # pandas 3: modifies only `subset`, never `df`
print(df["b"].tolist(), subset["b"].tolist())

col = df["a"]
col.iloc[0] = 100                     # a modified copy, the DataFrame is untouched
print(df["a"].tolist())
df.loc[df["a"] > 1, "b"] = -1         # the right way to change the original
print(df["b"].tolist())
```

```text
[10, 20, 30] [0, 0]
[1, 2, 3]
[10, -1, -1]
```

In pandas 3 Copy-on-Write is always on: any selection (`df[...]`, a column, `loc`) behaves like an independent copy, and the actual copying is deferred until the first write. Chained assignment `df[mask]["b"] = 0` never changes `df`; the original is changed with a single operation `df.loc[mask, "b"] = …`. `SettingWithCopyWarning` is gone.

### The string type

```python
import pandas as pd

s = pd.Series(["pen", "cup", None])
print(s.dtype, s.dtype.storage, s.str.upper().tolist())
print(pd.Series(["a"], dtype=object).dtype, pd.Series(["a"], dtype="string[pyarrow]").dtype)
```

```text
str pyarrow ['PEN', 'CUP', nan]
object string
```

Since pandas 3 strings are stored in `StringDtype` (`str`) by default; here, with PyArrow installed, `dtype.storage` is `"pyarrow"`. It is faster and leaner than `object`.

### Views and copies in NumPy

```python
import numpy as np

a = np.arange(6)
view = a[1:4]                  # slicing gives a view: shared memory
view[0] = 99
print(a, np.shares_memory(a, view))
copy = a[[1, 2, 3]]            # fancy indexing gives a copy
copy[0] = -1
print(a, np.shares_memory(a, copy))
```

```text
[ 0 99  2  3  4  5] True
[ 0 99  2  3  4  5] False
```

Slices are views sharing memory, "fancy" indices and masks are copies. `np.shares_memory` checks it. If you need an independent copy — `.copy()`.

### The Polars optimizer

```python
import polars as pl

lf = (pl.scan_csv("sales.csv")
      .with_columns(revenue=pl.col("qty") * pl.col("price"))
      .filter(pl.col("region") == "south")
      .select("product", "revenue"))
print(lf.explain())
```

```text
simple π 2/2 ["product", "revenue"]
   WITH_COLUMNS:
   [(col("qty").cast(Float64) * col("price")).alias("revenue")] 
    simple π 3/3 ["product", "qty", "price"]
      Csv SCAN [sales.csv]
      PROJECT 4/5 COLUMNS
      SELECTION: col("region") == "south"
      ESTIMATED ROWS: 9
```

The plan reads bottom to top: the filter has been moved into the file scan (`SELECTION`), only the needed columns are read (`PROJECT`). This is how the lazy mode saves memory and time.

### Memory

```python
import pandas as pd

df = pd.DataFrame({"region": ["north", "south"] * 50_000, "qty": range(100_000)})
before = df.memory_usage(deep=True).sum()
df["region"] = df["region"].astype("category")
after = df.memory_usage(deep=True).sum()
print(df["region"].cat.categories.tolist(), "category saves over 50%:", after < before / 2)
```

```text
['north', 'south'] category saves over 50%: True
```

`memory_usage(deep=True)` accounts for strings. `category` stores each value once plus codes; `pd.to_numeric(..., downcast=)` shrinks numeric types.

## Gotchas

### Integers and NaN

```python
import pandas as pd

df = pd.DataFrame({"id": [1, 2, 3]})
other = pd.DataFrame({"id": [1, 2], "score": [10, 20]})
merged = df.merge(other, on="id", how="left")
print(merged["score"].dtype, merged["score"].tolist())     # int became float because of NaN
print(merged["score"].astype("Int64").tolist())
```

```text
float64 [10.0, 20.0, nan]
[10, 20, <NA>]
```

### Index alignment

```python
import pandas as pd

q1 = pd.Series({"pen": 10, "cup": 3})
q2 = pd.Series({"cup": 5, "book": 2})
print(q1 + q2)                          # aligned by index, missing -> NaN
print(q1.add(q2, fill_value=0))
```

```text
book    NaN
cup     8.0
pen     NaN
dtype: float64
book     2.0
cup      8.0
pen     10.0
dtype: float64
```

Operations between `Series` are aligned by index labels, not positions: unmatched labels give NaN. This is a frequent cause of "sudden" missing values after arithmetic.

### Overflow and float comparison

```python
import numpy as np

a = np.array([2_000_000_000, 2_000_000_000], dtype=np.int32)
print(a.sum(), a.sum(dtype=np.int64), a + a)                 # wraps around silently
print(0.1 + 0.2 == 0.3, np.isclose(0.1 + 0.2, 0.3))
```

```text
4000000000 4000000000 [-294967296 -294967296]
False True
```

Fixed-size NumPy integers overflow **silently**; floats are compared with a tolerance (`np.isclose`).

### More

- `groupby` sorts keys by default and drops NaN keys (`dropna=False` keeps them).
- `inplace=True` almost never saves memory and gets in the way of chains.
- `df.loc[0:2]` includes label 2, `df.iloc[0:2]` does not.
- Reading a CSV with `,` as the decimal separator needs `decimal=","`.

## Trade-offs and alternatives

- **pandas or Polars**: pandas — the ecosystem, Jupyter, compatibility with libraries; Polars — speed, multithreading, a strict API, lazy queries. Exchange between them goes through Arrow (`pl.from_pandas`, `df.to_pandas()`).
- **DuckDB**: SQL over Parquet, CSV and in-memory `DataFrame`s — often simpler for analytical queries.
- **Dask, Spark, Ray**: distributed processing when the data does not fit on one machine.
- **NumPy or plain Python**: small data and simple logic do not need a library; NumPy pays off at thousands of elements and more.

## Interview questions

<details><summary>1. Why is NumPy faster than Python lists?</summary>

Uniformly typed data in contiguous memory and operations run in compiled code over the whole array at once — no Python object per element and no interpreter in the loop.

→ [basics](basics.en.md#numpy)

</details>

<details><summary>2. What is broadcasting?</summary>

The rule by which NumPy performs operations on arrays of different shapes: dimensions are compared from the end, a size of 1 is stretched. So `(2, 2) * (2,)` multiplies each row.

→ [basics](basics.en.md#broadcasting)

</details>

<details><summary>3. How does `loc` differ from `iloc`?</summary>

`loc` works by index labels and column names (a slice includes the end), `iloc` by positions (a slice excludes the end).

→ [basics](basics.en.md#selection-and-filters)

</details>

<details><summary>4. How does `groupby` work?</summary>

Split–apply–combine: rows are split into groups by a key, an aggregation or transformation is applied to each, and the results are combined. Named aggregations — `agg(name=(column, func))`.

→ [basics](basics.en.md#grouping)

</details>

<details><summary>5. What changed in pandas 3.0?</summary>

Copy-on-Write is always on: any selection behaves like a copy, `SettingWithCopyWarning` and chained assignment no longer work; strings are stored in the `str` type (StringDtype) by default.

→ [expert](expert.en.md#copy-on-write)

</details>

<details><summary>6. Why did an integer column become `float64` after `merge`?</summary>

Missing values appeared, and NumPy's `int64` cannot hold NaN. The fix is the nullable `Int64` type or Arrow types.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>7. Why is `apply(axis=1)` a bad idea?</summary>

It is a Python loop over rows creating a `Series` for each — orders of magnitude slower than vector operations on columns.

→ [advanced](advanced.en.md#vectorization-instead-of-apply)

</details>

<details><summary>8. How does Polars differ from pandas?</summary>

Polars is written in Rust, uses Apache Arrow, is multithreaded, has no row index, offers an expression API and a lazy mode where the optimizer reorders filters and selects only the needed columns.

→ [advanced](advanced.en.md#polars-lazy-queries)

</details>

<details><summary>9. What is lazy execution in Polars?</summary>

`scan_*`/`.lazy()` build a query plan; `collect()` optimizes it (pushing down filters and projections) and runs it. `explain()` shows the plan.

→ [expert](expert.en.md#the-polars-optimizer)

</details>

<details><summary>10. Why is Parquet better than CSV?</summary>

A columnar, typed, compressed format: faster reads, smaller size, types are preserved, you can read only the needed columns.

→ [advanced](advanced.en.md#file-formats)

</details>

<details><summary>11. How does a NumPy slice differ from selecting by a list of indices?</summary>

A slice is a view sharing memory, a change is visible in the original array; fancy indexing and masks create a copy.

→ [expert](expert.en.md#views-and-copies-in-numpy)

</details>

<details><summary>12. How do you reduce the memory of a `DataFrame`?</summary>

A categorical type for repeated strings, smaller numeric types (`downcast`), Arrow types, reading only the needed columns.

→ [expert](expert.en.md#memory)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [18 · Performance](../18-performance/overview.en.md)
- [C#: LINQ](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [pandas 3.0: What's new](https://pandas.pydata.org/docs/whatsnew/v3.0.0.html)
- [pandas: Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
- [pandas: Nullable integer data type](https://pandas.pydata.org/docs/user_guide/integer_na.html)
- [pandas: Scaling to large datasets](https://pandas.pydata.org/docs/user_guide/scale.html)
- [NumPy: Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
- [Polars: Query plan](https://docs.pola.rs/user-guide/lazy/query-plan/)
- [DuckDB: Python API](https://duckdb.org/docs/stable/clients/python/overview.html)
