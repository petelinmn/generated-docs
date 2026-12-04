---
title: "Упражнения: Анализ данных"
lang: ru
track: python
kind: module
doc: exercises
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-04
---

# Упражнения: Анализ данных

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Нормализация оценок

**Задача:** массив оценок 3 студентов по 4 предметам; нормализуйте каждый предмет к диапазону 0–1 (min-max по столбцам) без циклов и выведите средний нормализованный балл каждого студента.

**Ожидаемый результат:** `[0.12 0.75 0.5 ]`.

<details><summary>Подсказка</summary>

`(a - a.min(axis=0)) / (a.max(axis=0) - a.min(axis=0))` — broadcasting.

</details>

<details><summary>Решение</summary>

```python
import numpy as np

scores = np.array([[50, 60, 70, 80],
                   [90, 80, 70, 100],
                   [70, 70, 90, 60]], dtype=float)
norm = (scores - scores.min(axis=0)) / (scores.max(axis=0) - scores.min(axis=0))
print(np.round(norm.mean(axis=1), 2))
```

```text
[0.12 0.75 0.5 ]
```

</details>

## 2. 🟡 Отчёт по продажам (pandas)

**Задача:** по `sales.csv` постройте таблицу «регион × месяц» с выручкой и строкой итогов; месяцы — в формате `2026-01`.

**Ожидаемый результат:** таблица регионов и месяцев со строкой и столбцом `total`, общий итог `196.6`.

<details><summary>Подсказка</summary>

`pivot_table(..., aggfunc="sum", margins=True, margins_name="total")`.

</details>

<details><summary>Решение</summary>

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

```python
import pandas as pd

df = (pd.read_csv("sales.csv", parse_dates=["date"])
      .assign(revenue=lambda d: d["qty"] * d["price"], month=lambda d: d["date"].dt.strftime("%Y-%m")))
report = df.pivot_table(index="region", columns="month", values="revenue", aggfunc="sum",
                        margins=True, margins_name="total")
print(report.round(1))
```

```text
month   2026-01  2026-02  total
region                         
north      33.0     71.2  104.2
south      54.0     38.4   92.4
total      87.0    109.6  196.6
```

</details>

## 3. 🟡 То же на Polars

**Задача:** лениво прочитайте `sales.csv`, посчитайте для каждого продукта общую выручку и долю от общей выручки (в процентах, 1 знак), отсортируйте по убыванию.

**Ожидаемый результат:** `book 84.0 42.7`, `cup 66.0 33.6`, `pen 46.6 23.7`.

<details><summary>Подсказка</summary>

Доля — `pl.col("revenue") / pl.col("revenue").sum()` после агрегации.

</details>

<details><summary>Решение</summary>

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

```python
import polars as pl

result = (
    pl.scan_csv("sales.csv")
    .group_by("product")
    .agg(revenue=(pl.col("qty") * pl.col("price")).sum())
    .with_columns(share=(pl.col("revenue") / pl.col("revenue").sum() * 100).round(1))
    .sort("revenue", descending=True)
    .collect()
)
print(result)
```

```text
shape: (3, 3)
┌─────────┬─────────┬───────┐
│ product ┆ revenue ┆ share │
│ ---     ┆ ---     ┆ ---   │
│ str     ┆ f64     ┆ f64   │
╞═════════╪═════════╪═══════╡
│ book    ┆ 84.0    ┆ 42.7  │
│ cup     ┆ 66.0    ┆ 33.6  │
│ pen     ┆ 46.6    ┆ 23.7  │
└─────────┴─────────┴───────┘
```

</details>

## 4. 🔴 Очистка данных

**Задача:** сырые заказы: дубликаты, пропуски количества, цены строками с запятой (`"1,5"`), регион в разном регистре и с пробелами. Приведите к чистому виду: без дубликатов, `qty` — `Int64` с пропусками, `price` — `float`, регион — нижний регистр без пробелов; выведите итог и `dtypes`.

**Ожидаемый результат:** 3 строки, `qty: Int64`, `price: float64`, `region: str`.

<details><summary>Подсказка</summary>

`.str.strip().str.lower()`, `.str.replace(",", ".").astype(float)`, `astype("Int64")`, `drop_duplicates()` после нормализации.

</details>

<details><summary>Решение</summary>

```python
import pandas as pd

raw = pd.DataFrame({
    "order": [1, 2, 2, 3],
    "region": [" North", "south ", "south ", "NORTH"],
    "qty": [10, None, None, 3],
    "price": ["1,5", "6", "6", "12,0"],
})
clean = (
    raw.assign(
        region=lambda d: d["region"].str.strip().str.lower(),
        price=lambda d: d["price"].str.replace(",", ".").astype(float),
        qty=lambda d: d["qty"].astype("Int64"),
    )
    .drop_duplicates()
    .reset_index(drop=True)
)
print(clean)
print(clean.dtypes.astype(str).to_dict())
```

```text
   order region   qty  price
0      1  north    10    1.5
1      2  south  <NA>    6.0
2      3  north     3   12.0
{'order': 'int64', 'region': 'str', 'qty': 'Int64', 'price': 'float64'}
```

</details>
