---
title: "Exercises: 02 · Series and DataFrame"
lang: en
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

# Exercises: 02 · Series and DataFrame

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Revenue

**Task:** a sales table; add `revenue` and print the product with the largest.

<details>
<summary>Hint</summary>


`nlargest(1, "revenue")` or `idxmax`.


</details>

<details>
<summary>Solution</summary>


```python
sales["revenue"] = sales["price"] * sales["qty"]
print(sales.loc[sales["revenue"].idxmax(), "product"])
```


</details>

## 2. Stock value

**Task:** prices and stock levels are in two `Series` with different order and content; compute the value of the stock and name products without stock data.

<details>
<summary>Hint</summary>


`mul(..., fill_value=0)` and the difference of index sets.


</details>

<details>
<summary>Solution</summary>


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

## 3. A report as a chain

**Task:** with one chain get a table indexed by `product` with a revenue share column.

<details>
<summary>Hint</summary>


`assign` with a `lambda`, then `set_index`.


</details>

<details>
<summary>Solution</summary>


```python
report = (sales
          .assign(revenue=lambda d: d.price * d.qty, share=lambda d: d.revenue / d.revenue.sum())
          .set_index("product")[["revenue", "share"]])
```


</details>

## 4. A conditional discount

**Task:** lower by 10% the price of products sold in fewer than 2 units, without chained assignment.

<details>
<summary>Hint</summary>


`loc` with a mask; the column type must allow fractions.


</details>

<details>
<summary>Solution</summary>


```python
sales["price"] = sales["price"].astype(float)
sales.loc[sales["qty"] < 2, "price"] *= 0.9
```


</details>
