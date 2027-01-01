---
title: "11 · Polars"
lang: en
track: pandas
kind: module
doc: overview
slug: 11-polars
part: 3
levels: [1, 2, 3, 4]
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Polars

🌐 [Русский](overview.ru.md) · **English**

> Polars is a table library written in Rust. You describe what to get, and it decides in which order and on how many cores to compute it.

## In short

The module solves the stall's familiar tasks with Polars expressions, looks at the plan of a lazy query and compares the time with pandas.

## Key ideas

- An expression (`pl.col("packs").sum()`) is a description of a calculation and not a result.
- There is no index: rows are found by columns.
- A lazy query is first optimized and then run.
- `null` and `NaN` are different things.
- `over` is a window calculation inside a group.

## Minimal example

```python
import polars as pl

sales = pl.DataFrame({
    "tea": ["sencha", "assam", "sencha", "oolong"],
    "packs": [2, 1, 3, 1],
    "price": [450, 300, 450, None],
})
report = (
    sales.with_columns(total=pl.col("packs") * pl.col("price"))
    .filter(pl.col("total").is_not_null())
    .group_by("tea", maintain_order=True)
    .agg(pl.col("packs").sum(), pl.col("total").sum(), orders=pl.len())
    .sort("total", descending=True)
)
print(sales)
print(report)
```

## When to use it and when not

| Task | Choice |
|---|---|
| large files, heavy grouping | Polars |
| libraries expect pandas (seaborn, statsmodels) | pandas or `to_pandas()` |
| a small analysis, the team knows pandas | pandas |
| queries in SQL | DuckDB or `pl.SQLContext` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | expressions, a lazy query, a comparison with pandas |
| [2. Advanced](advanced.en.md) | windows, conditions, the streaming mode, translating from pandas |
| [3. Expert](expert.en.md) | differences, the optimizer, a reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 11-polars level 5` |
| 6. Tests | not created yet — `/learn pandas 11-polars level 6` |

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Performance and memory](../10-performance-and-memory/overview.en.md)
- [File formats](../../../data-engineering/modules/02-file-formats/overview.en.md)
- [12 · Working with other tools (NumPy)](../../../numpy/modules/12-interop/overview.en.md)
