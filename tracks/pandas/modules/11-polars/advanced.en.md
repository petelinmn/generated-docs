---
title: "11 · Polars: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 11-polars
part: 3
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Polars: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Windows, conditions, sets of columns

```python
import polars as pl
import polars.selectors as cs

sales = pl.DataFrame({"tea": ["sencha", "assam", "sencha"], "packs": [2, 1, 3], "price": [450.0, 300.0, 470.0]})
print(sales.with_columns(
    share=(pl.col("packs") / pl.col("packs").sum().over("tea")).round(2),
    size=pl.when(pl.col("packs") >= 3).then(pl.lit("large")).otherwise(pl.lit("small")),
    dear=pl.col("price") > pl.col("price").mean(),
))
print(sales.select(cs.numeric().max().name.suffix("_max")))
```

```bash
python exprs.py
```

```text
shape: (3, 6)
┌────────┬───────┬───────┬───────┬───────┬───────┐
│ tea    ┆ packs ┆ price ┆ share ┆ size  ┆ dear  │
│ ---    ┆ ---   ┆ ---   ┆ ---   ┆ ---   ┆ ---   │
│ str    ┆ i64   ┆ f64   ┆ f64   ┆ str   ┆ bool  │
╞════════╪═══════╪═══════╪═══════╪═══════╪═══════╡
│ sencha ┆ 2     ┆ 450.0 ┆ 0.4   ┆ small ┆ true  │
│ assam  ┆ 1     ┆ 300.0 ┆ 1.0   ┆ small ┆ false │
│ sencha ┆ 3     ┆ 470.0 ┆ 0.6   ┆ large ┆ true  │
└────────┴───────┴───────┴───────┴───────┴───────┘
shape: (1, 2)
┌───────────┬───────────┐
│ packs_max ┆ price_max │
│ ---       ┆ ---       │
│ i64       ┆ f64       │
╞═══════════╪═══════════╡
│ 3         ┆ 470.0     │
└───────────┴───────────┘
```

- `over("tea")` calculates inside a group and keeps the rows, like `groupby().transform()`.
- `when/then/otherwise` is a condition for the whole column. Text is wrapped in `pl.lit`: otherwise a string means a column name.
- `pl.col("price").mean()` stretched to all rows.
- Selectors (`cs.numeric()`) apply an expression to many columns.

Expressions inside one `with_columns` are independent and are computed in parallel. A column created next to them cannot be referred to there: make a second `with_columns`.

## Larger than memory and SQL

```python
import polars as pl

query = pl.scan_parquet("sales.parquet").filter(pl.col("packs") > 15)
query.sink_parquet("large.parquet")  # the result does not pass through memory as a whole
print(pl.scan_parquet("large.parquet").select(pl.len()).collect(engine="streaming").item(), "rows")
context = pl.SQLContext(sales=pl.scan_parquet("sales.parquet"))
print(context.execute("SELECT city, count(*) AS n FROM sales GROUP BY city ORDER BY city", eager=True))
```

```bash
python stream.py
```

```text
210769 rows
shape: (3, 2)
┌───────┬────────┐
│ city  ┆ n      │
│ ---   ┆ ---    │
│ str   ┆ i64    │
╞═══════╪════════╡
│ Porto ┆ 333395 │
│ Riga  ┆ 333435 │
│ Turin ┆ 333170 │
└───────┴────────┘
```

`sink_parquet` writes the result in parts, `collect(engine="streaming")` calculates in parts. SQL is compiled into the same plan.

## Translating from pandas

| pandas | Polars |
|---|---|
| `df[df.x > 1]` | `df.filter(pl.col("x") > 1)` |
| `df.assign(y=...)` | `df.with_columns(y=...)` |
| `df.groupby("k").agg(s=("x", "sum"))` | `df.group_by("k").agg(s=pl.col("x").sum())` |
| `groupby("k")["x"].transform("sum")` | `pl.col("x").sum().over("k")` |
| `merge(how="left")` | `join(how="left")` |
| `melt`, `pivot` | `unpivot`, `pivot` |
| `resample` | `group_by_dynamic` |
| `loc`, `iloc`, `reset_index` | not needed |

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Performance and memory](../10-performance-and-memory/overview.en.md)
- [File formats](../../../data-engineering/modules/02-file-formats/overview.en.md)

## Sources

- [Window functions](https://docs.pola.rs/user-guide/expressions/window-functions/)
- [Streaming](https://docs.pola.rs/user-guide/concepts/streaming/)
