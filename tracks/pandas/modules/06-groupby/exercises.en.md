---
title: "Exercises: 06 · Grouping"
lang: en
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

# Exercises: 06 · Grouping

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The `data.py` file is from the [basics](basics.en.md).

## 1. The average price of a pack

**Task:** find the average revenue per unit for each product.

<details>
<summary>Hint</summary>


Sums first, then division.


</details>

<details>
<summary>Solution</summary>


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

An average of per-row prices would give another answer: rows contain different quantities.


</details>

## 2. Growth by city

**Task:** by how many percent revenue changed in February against January per city.

<details>
<summary>Hint</summary>


`pivot_table`, months in columns.


</details>

<details>
<summary>Solution</summary>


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

The columns are reordered explicitly: alphabetically `feb` comes before `jan`.


</details>

## 3. The top two

**Task:** the two largest sales in each city.

<details>
<summary>Solution</summary>


```python
sales.sort_values("revenue", ascending=False).groupby("city").head(2)
```


</details>
