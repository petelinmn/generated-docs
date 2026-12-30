---
title: "Упражнения: 02 · Series и DataFrame"
lang: ru
track: pandas
kind: module
doc: exercises
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 02 · Series и DataFrame

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Выручка

**Задача:** таблица продаж; добавьте `revenue` и выведите товар с наибольшей.

<details>
<summary>Подсказка</summary>


`nlargest(1, "revenue")` или `idxmax`.


</details>

<details>
<summary>Решение</summary>


```python
sales["revenue"] = sales["price"] * sales["qty"]
print(sales.loc[sales["revenue"].idxmax(), "product"])
```


</details>

## 2. Стоимость склада

**Задача:** есть цены и остатки в двух `Series` с разным порядком и составом; посчитайте стоимость запаса и назовите товары без данных об остатке.

<details>
<summary>Подсказка</summary>


`mul(..., fill_value=0)` и разность множеств индексов.


</details>

<details>
<summary>Решение</summary>


```python
import pandas as pd

price = pd.Series({"Sencha": 500, "Assam": 400, "Gyokuro": 900})
stock = pd.Series({"Assam": 2, "Sencha": 0})
value = price.mul(stock, fill_value=0).astype(int)
print(value)
print("no stock data:", sorted(set(price.index) - set(stock.index)))
```

```text
Assam      800
Gyokuro      0
Sencha       0
dtype: int64
no stock data: ['Gyokuro']
```


</details>

## 3. Отчёт цепочкой

**Задача:** одной цепочкой получите таблицу с индексом `product` и столбцом доли выручки.

<details>
<summary>Подсказка</summary>


`assign` с `lambda`, затем `set_index`.


</details>

<details>
<summary>Решение</summary>


```python
report = (sales
          .assign(revenue=lambda d: d.price * d.qty, share=lambda d: d.revenue / d.revenue.sum())
          .set_index("product")[["revenue", "share"]])
```


</details>

## 4. Скидка по условию

**Задача:** снизьте на 10% цену товаров, проданных меньше 2 штук, не создавая цепочку присваивания.

<details>
<summary>Подсказка</summary>


`loc` с маской; тип столбца должен допускать дроби.


</details>

<details>
<summary>Решение</summary>


```python
sales["price"] = sales["price"].astype(float)
sales.loc[sales["qty"] < 2, "price"] *= 0.9
```


</details>
