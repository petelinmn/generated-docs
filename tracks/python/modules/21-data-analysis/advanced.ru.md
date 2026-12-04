---
title: "Анализ данных: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-04
---

# Анализ данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md) и те же данные `sales.csv`. Примеры запускались на Python 3.15.2, pandas 3.1, Polars 2.2, PyArrow.

## Соединения

```python
import pandas as pd

sales = pd.read_csv("sales.csv")
products = pd.DataFrame({"product": ["pen", "cup", "lamp"], "category": ["office", "kitchen", "home"]})
print(sales.merge(products, on="product", how="left")[["product", "category"]].drop_duplicates())
print(sales.merge(products, on="product", how="inner", validate="many_to_one").shape)
```

```text
  product category
0     pen   office
2     cup  kitchen
5    book      NaN
(6, 6)
```

`merge(on=, how=)`: `inner`, `left`, `right`, `outer`, `cross`. `validate="many_to_one"` проверяет ожидаемую кратность и ловит неожиданные дубликаты ключей, которые размножают строки. Для склейки таблиц друг под другом — `pd.concat`.

## Сводные таблицы

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["month"] = df["date"].dt.to_period("M")
print(df.pivot_table(index="product", columns="month", values="qty", aggfunc="sum", fill_value=0))
```

```text
month    2026-01  2026-02
product                  
book           0        7
cup           11        0
pen           14       16
```

`pivot_table` = группировка по двум осям: строки, столбцы, значения, агрегирующая функция. Обратное преобразование «широкий → длинный» — `melt`.

## Пропуски

```python
import numpy as np
import pandas as pd

df = pd.DataFrame({"city": ["Oslo", None, "Rome", "Oslo"], "temp": [3.5, np.nan, 18.0, None]})
print(df.isna().sum().to_dict())
print(df["temp"].mean())                        # NaN is skipped
print(df.fillna({"city": "unknown", "temp": df["temp"].mean()}))
print(df.dropna().shape, pd.Series([1, 2, None]).dtype, pd.Series([1, 2, None], dtype="Int64").dtype)
```

```text
{'city': 1, 'temp': 2}
10.75
      city   temp
0     Oslo   3.50
1  unknown  10.75
2     Rome  18.00
3     Oslo  10.75
(2, 2) float64 Int64
```

- `isna`, `fillna`, `dropna`, `interpolate`.
- Агрегации пропускают NaN (`skipna=True`).
- Целый столбец с пропуском становится `float64`; nullable-тип `Int64` хранит `<NA>` и остаётся целым.

## Даты и resample

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"]).set_index("date")
df["revenue"] = df["qty"] * df["price"]
print(df["revenue"].resample("MS").sum())                       # month start buckets
print(df.index.min().day_name(), (df.index.max() - df.index.min()).days)
```

```text
date
2026-01-01     87.0
2026-02-01    109.6
Freq: MS, Name: revenue, dtype: float64
Monday 49
```

С индексом дат доступны `resample` (агрегация по периодам: `D`, `W`, `MS`, `ME`, `QE`), `rolling` (скользящее окно), сдвиги `shift`, срезы по дате `df.loc["2026-02"]`.

## Цепочки методов

```python
import pandas as pd

top = (
    pd.read_csv("sales.csv", parse_dates=["date"])
    .assign(revenue=lambda d: d["qty"] * d["price"])
    .query("qty > 2")
    .groupby("region", as_index=False)["revenue"].sum()
    .sort_values("revenue", ascending=False)
    .reset_index(drop=True)
)
print(top)
```

```text
  region  revenue
0  north    104.2
1  south     68.4
```

Цепочка без промежуточных переменных читается сверху вниз, как запрос. `assign` с `lambda` ссылается на текущее состояние таблицы.

## Векторизация вместо apply

```python
import timeit

import numpy as np
import pandas as pd

df = pd.DataFrame({"qty": np.arange(100_000), "price": np.full(100_000, 1.5)})
vector = lambda: df["qty"] * df["price"]
rowwise = lambda: df.apply(lambda row: row["qty"] * row["price"], axis=1)
print(vector().equals(rowwise()))
print("vectorized at least 50x faster:", timeit.timeit(vector, number=3) * 50 < timeit.timeit(rowwise, number=3))
```

```text
True
vectorized at least 50x faster: True
```

`apply(axis=1)` вызывает функцию Python для каждой строки. Ищите векторную замену: арифметика столбцов, `np.where`, `Series.map` по словарю, `.str`/`.dt`, `pd.cut`.

## Ленивые запросы Polars

```python
import polars as pl

query = (
    pl.scan_csv("sales.csv", try_parse_dates=True)        # nothing is read yet
    .filter(pl.col("qty") > 3)
    .group_by("region")
    .agg(revenue=(pl.col("qty") * pl.col("price")).sum())
    .sort("region")
)
print(query.collect())
```

```text
shape: (2, 2)
┌────────┬─────────┐
│ region ┆ revenue │
│ ---    ┆ ---     │
│ str    ┆ f64     │
╞════════╪═════════╡
│ north  ┆ 86.2    │
│ south  ┆ 68.4    │
└────────┴─────────┘
```

`scan_csv`/`scan_parquet` или `df.lazy()` строят план, `collect()` выполняет его. Оптимизатор читает только нужные столбцы и применяет фильтры как можно раньше; есть потоковый режим для данных больше памяти.

| pandas | Polars |
|---|---|
| `df["c"] * 2` | `pl.col("c") * 2` |
| `df.assign(x=...)` | `df.with_columns(x=...)` |
| `df[df.c > 1]` | `df.filter(pl.col("c") > 1)` |
| `df.groupby("k").agg(...)` | `df.group_by("k").agg(...)` |
| `df.merge(o, on="k")` | `df.join(o, on="k")` |
| индекс строк | нет индекса |
| выполняется сразу | сразу или лениво (`lazy`/`scan_*`) |

## Форматы файлов

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df.to_parquet("sales.parquet")                       # columnar, typed, compressed
back = pd.read_parquet("sales.parquet", columns=["date", "qty"])
print(back.dtypes.to_dict())
print(pd.read_parquet("sales.parquet").equals(df))
```

```text
{'date': dtype('<M8[us]'), 'qty': dtype('int64')}
True
```

| Формат | Плюсы | Минусы |
|---|---|---|
| CSV | универсальный, читается человеком | нет типов, медленный, большой |
| Parquet | колоночный, сжатие, типы, чтение части столбцов | бинарный |
| Feather/Arrow IPC | очень быстрый обмен между процессами | крупнее Parquet |
| Excel | для людей | медленный, нужен `openpyxl` |

Parquet в pandas требует PyArrow (или fastparquet).

## Best practices

- Сначала `dtypes`, `shape`, `head`, `describe` — проверить, что данные прочитаны верно.
- Явные типы при чтении (`dtype=`, `parse_dates=`).
- Цепочки методов и векторные операции; никаких циклов по строкам.
- `validate=` в `merge`, проверка числа строк после соединений.
- Для больших и повторяющихся конвейеров — Polars lazy или DuckDB, данные — в Parquet.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [20 · Работа с БД](../20-databases/overview.ru.md) — `pd.read_sql` и SQLAlchemy

## Источники

- [pandas: Merge, join, concatenate and compare](https://pandas.pydata.org/docs/user_guide/merging.html)
- [pandas: Reshaping and pivot tables](https://pandas.pydata.org/docs/user_guide/reshaping.html)
- [pandas: Working with missing data](https://pandas.pydata.org/docs/user_guide/missing_data.html)
- [pandas: Time series / date functionality](https://pandas.pydata.org/docs/user_guide/timeseries.html)
- [Polars: Lazy API](https://docs.pola.rs/user-guide/lazy/)
- [Polars: Coming from pandas](https://docs.pola.rs/user-guide/migration/pandas/)
- [pandas: IO tools (Parquet)](https://pandas.pydata.org/docs/user_guide/io.html#parquet)
