---
title: "11 · Polars: продвинутая теория"
lang: ru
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

# 11 · Polars: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Окна, условия, наборы столбцов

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

- `over("tea")` считает внутри группы и сохраняет строки — как `groupby().transform()`.
- `when/then/otherwise` — условие для всего столбца. Текст оборачивают в `pl.lit`: иначе строка означает имя столбца.
- `pl.col("price").mean()` растянулось на все строки.
- Селекторы (`cs.numeric()`) применяют выражение ко многим столбцам.

Выражения внутри одного `with_columns` независимы и считаются параллельно. Ссылаться там на столбец, созданный рядом, нельзя: сделайте второй `with_columns`.

## Больше памяти и SQL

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

`sink_parquet` пишет результат частями, `collect(engine="streaming")` считает частями. SQL компилируется в тот же план.

## Перевод с pandas

| pandas | Polars |
|---|---|
| `df[df.x > 1]` | `df.filter(pl.col("x") > 1)` |
| `df.assign(y=...)` | `df.with_columns(y=...)` |
| `df.groupby("k").agg(s=("x", "sum"))` | `df.group_by("k").agg(s=pl.col("x").sum())` |
| `groupby("k")["x"].transform("sum")` | `pl.col("x").sum().over("k")` |
| `merge(how="left")` | `join(how="left")` |
| `melt`, `pivot` | `unpivot`, `pivot` |
| `resample` | `group_by_dynamic` |
| `loc`, `iloc`, `reset_index` | не нужны |

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Производительность и память](../10-performance-and-memory/overview.ru.md)
- [Форматы файлов](../../../data-engineering/modules/02-file-formats/overview.ru.md)

## Источники

- [Window functions](https://docs.pola.rs/user-guide/expressions/window-functions/)
- [Streaming](https://docs.pola.rs/user-guide/concepts/streaming/)
