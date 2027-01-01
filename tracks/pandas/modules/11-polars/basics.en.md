---
title: "11 · Polars: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 11-polars
part: 3
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Polars: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [grouping](../06-groupby/basics.en.md), [performance](../10-performance-and-memory/basics.en.md) · **Time:** ~1 h

## What this module is about

pandas runs every line of code at once and almost always on one core. A report of five steps creates five intermediate tables even if only a small part is needed. By the end of the module the reader can:

- write Polars expressions;
- read the plan of a lazy query;
- decide whether it is worth moving.

## Model: a shopping list

pandas goes to the shop for every product separately. Polars asks to write the whole **list** first, a lazy query, crosses out the extra, joins departments and sends several helpers (**cores**) at once. An **expression** is a line of the list: "the sum of packs by tea". Until `collect()` is said, nobody goes anywhere.

```mermaid
flowchart LR
  S[scan_parquet] --> P[plan: filter, columns, groups]
  P --> O[optimizer: filter while reading]
  O --> C[collect: all cores]
```

## Setup

```bash
python -m pip install polars
```

## The first expressions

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

Walkthrough:

- `with_columns` adds columns, `filter` selects rows, `group_by().agg()` folds.
- The name of a new column is simply the name of the argument: `total=...`.
- The price of oolong is `null`, so the total is `null` too; the row is filtered out explicitly.
- There is no column with numbers on the left: an index does not exist in Polars.

## A lazy query

```python
import polars as pl

query = (
    pl.scan_parquet("sales.parquet")
    .with_columns(total=pl.col("packs") * pl.col("price"))
    .filter(pl.col("city") == "Riga")
    .group_by("tea")
    .agg(pl.col("total").sum())
    .sort("tea")
)
print(type(query).__name__)
print(query.explain())
print(query.collect())
```

```bash
python data.py
python lazy.py
```

```text
LazyFrame
SORT BY [col("tea")]
  AGGREGATE[maintain_order: false]
    [col("total").sum()] BY [col("tea")]
    FROM
    simple π 2/2 ["tea", "total"]
       WITH_COLUMNS:
       [(col("packs") * col("price")).alias("total")] 
        simple π 3/3 ["tea", "packs", "price"]
          Parquet SCAN [sales.parquet]
          PROJECT 4/4 COLUMNS
          SELECTION: col("city") == "Riga"
          ESTIMATED ROWS: 1000000
shape: (4, 2)
┌────────┬───────────┐
│ tea    ┆ total     │
│ ---    ┆ ---       │
│ str    ┆ i64       │
╞════════╪═══════════╡
│ assam  ┆ 495952771 │
│ matcha ┆ 501693013 │
│ oolong ┆ 500977509 │
│ sencha ┆ 503038268 │
└────────┴───────────┘
```

The plan is read from the bottom up:

- `SELECTION` moved into reading the file: rows of other cities are not loaded.
- `PROJECT` lists the needed columns; in a large table the others would not be read.
- The order in the code was different: the filter stood after the calculation. The optimizer moved it.

## A comparison

```python
import time

import pandas as pd
import polars as pl


def with_pandas():
    sales = pd.read_parquet("sales.parquet")
    riga = sales[sales["city"] == "Riga"]
    return (riga["packs"] * riga["price"]).groupby(riga["tea"]).sum().sort_index().tolist()


def with_polars():
    return (
        pl.scan_parquet("sales.parquet").filter(pl.col("city") == "Riga")
        .group_by("tea").agg((pl.col("packs") * pl.col("price")).sum()).sort("tea")
        .collect()["packs"].to_list()
    )


for function in (with_pandas, with_polars):
    function()  # warm up
    started = time.perf_counter()
    for _ in range(5):
        result = function()
    print(f"{function.__name__}: {(time.perf_counter() - started) / 5 * 1000:.0f} ms", result[:2])
```

```bash
python race.py
```

```text
with_pandas: 237 ms [495952771, 501693013]
with_polars: 29 ms [495952771, 501693013]
```

A measurement on one computer. The gain comes from reading without extra and working on all cores; on a small table there is no difference.

## When to use

| Criterion | pandas | Polars | DuckDB |
|---|---|---|---|
| language | methods and an index | expressions | SQL |
| cores | one | all | all |
| a query plan | no | the lazy mode | yes |
| larger than memory | in portions | the streaming mode | yes |
| ecosystem | the widest | growing | any through Arrow |

## Try it yourself

<details>
<summary>Remove `sort("tea")` from the lazy query and run it several times.</summary>


The order of groups changes: `group_by` does not promise it. If an order is needed, sort or use `maintain_order=True`.


</details>

<details>
<summary>Replace `scan_parquet` with `read_parquet`.</summary>


The file is read whole, `collect` becomes unnecessary, and `explain` disappears: the query runs at once.


</details>

## Beginner mistakes

- ❌ `df[df["packs"] > 2]` out of habit → ✅ `df.filter(pl.col("packs") > 2)`.
- ❌ `map_elements(lambda …)` → ✅ an expression: a Python function turns off both the plan and the cores.
- ❌ `collect()` after every step → ✅ one at the end.

## Summary

- Expressions describe a calculation, the engine chooses how to do it.
- The lazy mode reads only what is needed.
- There is no index, the order of groups is not promised.

**Next:** a calculation is right while the data is right. How to check it every day: [module 12](../12-reliable-pipelines/overview.en.md).

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Performance and memory](../10-performance-and-memory/overview.en.md)
- [File formats](../../../data-engineering/modules/02-file-formats/overview.en.md)

## Sources

- [Polars: expressions](https://docs.pola.rs/user-guide/concepts/expressions-and-contexts/)
- [Polars: lazy API](https://docs.pola.rs/user-guide/concepts/lazy-api/)
- [Coming from pandas](https://docs.pola.rs/user-guide/migration/pandas/)
