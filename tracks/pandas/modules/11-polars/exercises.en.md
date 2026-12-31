---
title: "Exercises: 11 · Polars"
lang: en
track: pandas
kind: module
doc: exercises
slug: 11-polars
part: 3
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · Polars

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A change and a running total

**Task:** compute the change against the previous day and a running total for every shop.

<details>
<summary>Hint</summary>


`diff()` and `cum_sum()` with `over("shop")`, the rows are sorted.


</details>

<details>
<summary>Solution</summary>


```python
import polars as pl

visits = pl.DataFrame({"shop": ["Riga"] * 3 + ["Porto"] * 2, "day": [1, 2, 3, 1, 2], "packs": [5, 7, 4, 2, 9]})
print(visits.sort("shop", "day").with_columns(
    change=pl.col("packs").diff().over("shop"),
    running=pl.col("packs").cum_sum().over("shop"),
))
best = visits.filter(pl.col("packs") == pl.col("packs").max().over("shop")).sort("shop")
print(best)
```

```bash
python ex.py
```

```text
shape: (5, 5)
┌───────┬─────┬───────┬────────┬─────────┐
│ shop  ┆ day ┆ packs ┆ change ┆ running │
│ ---   ┆ --- ┆ ---   ┆ ---    ┆ ---     │
│ str   ┆ i64 ┆ i64   ┆ i64    ┆ i64     │
╞═══════╪═════╪═══════╪════════╪═════════╡
│ Porto ┆ 1   ┆ 2     ┆ null   ┆ 2       │
│ Porto ┆ 2   ┆ 9     ┆ 7      ┆ 11      │
│ Riga  ┆ 1   ┆ 5     ┆ null   ┆ 5       │
│ Riga  ┆ 2   ┆ 7     ┆ 2      ┆ 12      │
│ Riga  ┆ 3   ┆ 4     ┆ -3     ┆ 16      │
└───────┴─────┴───────┴────────┴─────────┘
shape: (2, 3)
┌───────┬─────┬───────┐
│ shop  ┆ day ┆ packs │
│ ---   ┆ --- ┆ ---   │
│ str   ┆ i64 ┆ i64   │
╞═══════╪═════╪═══════╡
│ Porto ┆ 2   ┆ 9     │
│ Riga  ┆ 2   ┆ 7     │
└───────┴─────┴───────┘
```


</details>

## 2. The best day

**Task:** keep the day with the largest sales for every shop.

<details>
<summary>Solution</summary>


The variable `best` above: a filter by `max().over("shop")`. In a tie both days stay.


</details>

## 3. Translate a report

**Task:** rewrite in lazy Polars: read a CSV, take March, compute the revenue by tea, save.

<details>
<summary>Solution</summary>


```python
(
    pl.scan_csv("sales.csv", try_parse_dates=True)
    .filter(pl.col("date").is_between(pl.date(2026, 3, 1), pl.date(2026, 3, 31)))
    .group_by("tea")
    .agg(revenue=(pl.col("packs") * pl.col("price")).sum())
    .sort("revenue", descending=True)
    .sink_parquet("march.parquet")
)
```

`sink_parquet` runs the query itself.


</details>
