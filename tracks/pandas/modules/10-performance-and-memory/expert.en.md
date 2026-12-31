---
title: "10 · Performance and memory: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Performance and memory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Traps of narrow types

```python
import pandas as pd

city = pd.Series(["Riga", "Porto", "Riga"], dtype="category")
print("codes:", city.cat.codes.tolist(), "categories:", city.cat.categories.tolist())
only = city[city == "Riga"]
print("after a filter:", only.value_counts().to_dict())
print("cleaned:", only.cat.remove_unused_categories().value_counts().to_dict())
other = pd.Series(["Turin"], dtype="category")
print("concat of different categories:", pd.concat([city, other]).dtype)
try:
    city[0] = "Oslo"
except TypeError as error:
    print("TypeError:", str(error).split(",")[0])
small = pd.Series([100, 100], dtype="int8")
print("int8:", (small + small).tolist(), "| sum:", small.sum())
```

```bash
python cats.py
```

```text
codes: [1, 0, 1] categories: ['Porto', 'Riga']
after a filter: {'Riga': 2, 'Porto': 0}
cleaned: {'Riga': 2}
concat of different categories: str
TypeError: Cannot setitem on a Categorical with a new category (Oslo)
int8: [-56, -56] | sum: 200
```

- Old categories stay after a filter: in a `groupby` they give empty groups if `observed=False`.
- Different sets of categories return ordinary text on stacking: set a common `CategoricalDtype`.
- `int8` overflowed silently: 100 + 100 = −56. `sum()` counts in `int64`, and adding columns does not.

## How the data lies

- pandas stores numeric NumPy columns of one type as a **block**. Many insertions of columns one by one fragment it: the warning `PerformanceWarning: DataFrame is highly fragmented`, cured with `concat(axis=1)` or `copy()`.
- Strings in pandas 3 are the type `str` on top of Arrow: one belt of characters instead of Python objects.
- Copy-on-write: slices and `assign` do not copy data until it is changed.

## Profiling

| Tool | What it shows |
|---|---|
| `%timeit`, `perf_counter` | the time of an expression |
| `cProfile`, `py-spy` | which functions took the time |
| `memory_usage(deep=True)`, `info(memory_usage="deep")` | the memory of a table |
| `tracemalloc` | the peak of allocations of Python and NumPy but not Arrow |

## Other engines

| Tool | When |
|---|---|
| `df.eval`, `df.query` | long expressions on large tables |
| Numba | step-by-step logic over arrays |
| DuckDB | SQL over a DataFrame and Parquet |
| Polars | all cores and a query plan |
| Dask, Spark | a cluster |

## Gotchas

- A measurement on a thousand rows deceives: the overhead of pandas is large for small tables.
- `inplace=True` does not save memory.
- `category` for almost unique values takes more than text.
- `low_memory` in `read_csv` may give a column of mixed types: set `dtype`.
- `sort=False` in `groupby` speeds it up if the order does not matter.

## Interview questions

<details>
<summary>Why are vector operations faster than a loop?</summary>


Compiled code goes over dense memory without Python objects.


</details>

<details>
<summary>Does `apply` speed things up?</summary>


No, it is a Python loop.


</details>

<details>
<summary>When does `category` pay off?</summary>


Few different values and many repetitions.


</details>

<details>
<summary>Why is Parquet better than CSV?</summary>


Types, compression, reading separate columns and selecting rows.


</details>

<details>
<summary>How do you compute a mean by portions?</summary>


Add the sums and the counts, then divide.


</details>

<details>
<summary>How do you process a file larger than memory?</summary>


The needed columns, portions, Polars or DuckDB.


</details>

<details>
<summary>What is dangerous about `int8`?</summary>


An overflow without a warning.


</details>

<details>
<summary>Why must rows not be added in a loop?</summary>


The whole table is copied every time.


</details>

<details>
<summary>Where do you start speeding up?</summary>


From measuring the slowest step.


</details>

<details>
<summary>Do threads help?</summary>


pandas computes almost everything in one; parallelism comes from Polars, DuckDB or processes.


</details>

## Code review checklist

- There are no `iterrows` and `apply(axis=1)` in calculations.
- Only the needed columns are read.
- Narrow types are checked for overflow and precision.
- The speedup is confirmed by a measurement on a real volume.
- The result is compared with the old code.

## Related materials

- [NumPy arrays](../01-numpy-arrays/overview.en.md)
- [Loading and saving](../03-loading-data/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [File formats](../../../data-engineering/modules/02-file-formats/overview.en.md)

## Sources

- [Categorical data](https://pandas.pydata.org/docs/user_guide/categorical.html)
- [PyArrow functionality](https://pandas.pydata.org/docs/user_guide/pyarrow.html)
