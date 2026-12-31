---
title: "Упражнения: 06 · Группировки"
lang: ru
track: pandas
kind: module
doc: exercises
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 06 · Группировки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `data.py` — из [базовой теории](basics.ru.md).

## 1. Средняя цена пачки

**Задача:** найдите среднюю выручку на единицу по каждому товару.

<details>
<summary>Подсказка</summary>


Сначала суммы, потом деление.


</details>

<details>
<summary>Решение</summary>


```python
from data import sales

by_product = sales.groupby("product")[["revenue", "quantity"]].sum()
print((by_product["revenue"] / by_product["quantity"]).round(1))
```

```bash
python ex1.py
```

```text
product
assam     300.0
sencha    450.0
dtype: float64
```

Среднее от цен по строкам дало бы другой ответ: строки содержат разное количество.


</details>

## 2. Рост по городам

**Задача:** на сколько процентов изменилась выручка в феврале к январю по городам.

<details>
<summary>Подсказка</summary>


`pivot_table`, месяцы — в столбцах.


</details>

<details>
<summary>Решение</summary>


```python
import pandas as pd

from data import sales

table = sales.pivot_table(index="city", columns="month", values="revenue", aggfunc="sum")
table = table[["jan", "feb"]]
table["growth_%"] = ((table["feb"] / table["jan"] - 1) * 100).round(1)
print(table)
```

```bash
python ex2.py
```

```text
month    jan   feb  growth_%
city                        
Kazan    900  1200      33.3
Moscow  3450  3150      -8.7
```

Столбцы переставлены явно: по алфавиту `feb` идёт раньше `jan`.


</details>

## 3. Два лучших

**Задача:** две самые крупные продажи в каждом городе.

<details>
<summary>Решение</summary>


```python
sales.sort_values("revenue", ascending=False).groupby("city").head(2)
```


</details>
