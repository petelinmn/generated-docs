---
title: "11 · Polars: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 11-polars
part: 3
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Polars: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Differences that change the result

```python
import pandas as pd
import polars as pl

numbers = pl.Series("n", [1.0, None, float("nan")])
print("null and NaN are different:", numbers.is_null().to_list(), numbers.is_nan().to_list(), "mean:", numbers.mean())
print("pandas: ", pd.Series([1.0, None, float("nan")]).isna().tolist())
frame = pl.DataFrame({"a": [1, 2]})
try:
    frame.with_columns(a="x" + pl.col("a"))
except Exception as error:
    print(type(error).__name__)
print("join:", pl.DataFrame({"k": [1, None]}).join(pl.DataFrame({"k": [None, 1]}), on="k").height, "row: null keys do not match")
print("from pandas and back:", type(pl.from_pandas(pd.DataFrame({"a": [1]})).to_pandas()).__name__)
```

```bash
python differ.py
```

```text
null and NaN are different: [False, True, False] [False, None, True] mean: nan
pandas:  [False, True, True]
InvalidOperationError
join: 1 row: null keys do not match
from pandas and back: DataFrame
```

- `null` is a missing value, `NaN` a special number. `mean` skips `null`, but `NaN` spoils the answer. pandas considers both missing. After `from_pandas` check that `NaN` became `null`.
- Types are not mixed silently: text cannot be added to a number.
- Empty keys in a `join` do not match, as in SQL and unlike pandas.

## What the optimizer does

| Technique | Meaning |
|---|---|
| predicate pushdown | the filter as close to the file as possible |
| projection pushdown | read only the needed columns |
| common subplan elimination | compute equal things once |
| slice pushdown | `head(10)` does not read the whole file |
| join ordering | smaller intermediate tables |

It works only inside one lazy query: a `collect` in the middle and `map_elements` put up a wall.

## A reference of expressions

| Task | Expression |
|---|---|
| the previous row in a group | `pl.col("x").shift().over("k")` |
| a place | `.rank("dense", descending=True)` |
| the first by date | `.sort_by("date").first()` |
| strings | `.str.to_lowercase()`, `.str.extract(...)` |
| dates | `.dt.truncate("1mo")`, `.str.to_date("%d/%m/%Y")` |
| lists | `.list.len()`, `explode` |
| a conditional sum | `pl.col("x").filter(pl.col("gift")).sum()` |
| a rolling window | `.rolling_mean(7)` |

## Gotchas

- `count()` does not count `null`, `len()` counts all rows.
- An overflow of integers is not checked, as in NumPy.
- `group_by` does not keep the order without `maintain_order`.
- `fork` in `multiprocessing` may hang because of the engine's threads: use `spawn`.
- The library changes fast: pin the version and read the changelog.

## Interview questions

<details>
<summary>Why is Polars faster than pandas?</summary>


All cores, a query plan, Arrow columns, code without an interpreter.


</details>

<details>
<summary>What is an expression?</summary>


A description of a calculation over columns that runs in the context of `select`, `with_columns`, `filter`, `agg`.


</details>

<details>
<summary>What does the lazy mode give?</summary>


Optimization of the whole query and reading only what is needed.


</details>

<details>
<summary>Why is `map_elements` slow?</summary>


It calls a Python function for every value and is opaque to the plan.


</details>

<details>
<summary>How does `null` differ from `NaN`?</summary>


The absence of a value against the result of an undefined operation.


</details>

<details>
<summary>How do you do without an index?</summary>


A key is an ordinary column: `filter`, `join`, `over`.


</details>

<details>
<summary>How do you process data larger than memory?</summary>


`scan_*` and the streaming engine, `sink_parquet`.


</details>

<details>
<summary>When do you stay with pandas?</summary>


Small data, a dependency on libraries, a team without reasons to change.


</details>

<details>
<summary>How do you pass data between them?</summary>


`pl.from_pandas`, `to_pandas`; through Arrow often without copying.


</details>

<details>
<summary>How does it differ from DuckDB?</summary>


Python expressions instead of SQL; the abilities of the engines are close.


</details>

## Code review checklist

- Large files are read through `scan_`.
- There is one `collect`, at the end.
- There is no `map_elements` if there is an expression.
- The order is set explicitly where it matters.
- `NaN` and `null` are distinguished on purpose.

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Performance and memory](../10-performance-and-memory/overview.en.md)
- [File formats](../../../data-engineering/modules/02-file-formats/overview.en.md)

## Sources

- [Lazy optimizations](https://docs.pola.rs/user-guide/lazy/optimizations/)
- [Missing data](https://docs.pola.rs/user-guide/expressions/missing-data/)
- [Multiprocessing](https://docs.pola.rs/user-guide/misc/multiprocessing/)
