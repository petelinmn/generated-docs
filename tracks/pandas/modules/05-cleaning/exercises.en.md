---
title: "Exercises: 05 · Data cleaning"
lang: en
track: pandas
kind: module
doc: exercises
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 05 · Data cleaning

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The `raw.py` and `clean.py` files are from the [basics](basics.en.md).

## 1. Fill the price by product

**Task:** replace a missing price with the median of the same product.

<details>
<summary>Hint</summary>


`groupby(...).transform("median")` ([module 06](../06-groupby/basics.en.md)).


</details>

<details>
<summary>Solution</summary>


```python
from clean import orders

typical = orders.groupby("product")["price"].transform("median")
filled = orders["price"].fillna(typical)
print(dict(zip(orders["order_id"], filled)))
```

```bash
python ex1.py
```

```text
{1: 450.0, 2: 300.0, 3: 900.0, 4: 450.0, 5: 300.0}
```


</details>

## 2. Checks

**Task:** a function returning a list of problems of the cleaned table.

<details>
<summary>Hint</summary>


`duplicated().any()`, `isna().any()`.


</details>

<details>
<summary>Solution</summary>


```python
from clean import orders


def problems(frame):
    found = []
    if frame["order_id"].duplicated().any():
        found.append("duplicate ids")
    if (frame["quantity"] <= 0).any():
        found.append("bad quantity")
    if frame["price"].isna().any():
        found.append("missing price")
    return found


print(problems(orders))
```

```bash
python ex2.py
```

```text
['missing price']
```


</details>

## 3. A fill flag

**Task:** while filling gaps, keep the information about where they were.

<details>
<summary>Solution</summary>


```python
orders["price_missing"] = orders["price"].isna()
orders["price"] = orders["price"].fillna(orders["price"].median())
```

The flag is created **before** filling.


</details>
