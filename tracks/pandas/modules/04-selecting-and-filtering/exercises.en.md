---
title: "Exercises: 04 · Selecting and filtering"
lang: en
track: pandas
kind: module
doc: exercises
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 04 · Selecting and filtering

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The `shop.py` file is from the [basics](basics.en.md).

## 1. Large revenue

**Task:** print products with revenue above 4000 and the revenue itself, without changing the table.

<details>
<summary>Hint</summary>


Compute the `Series` separately; `assign` adds a column to a copy.


</details>

<details>
<summary>Solution</summary>


```python
from shop import sales

revenue = sales["price"] * sales["sold"]
print(sales.loc[revenue > 4000, ["product"]].assign(revenue=revenue))
```

```bash
python ex1.py
```

```text
      product  revenue
p1     sencha     5400
p2      assam     9000
p4   longjing     4550
p5  gunpowder     4750
```


</details>

## 2. Markdown

**Task:** reduce by 10% the price of products sold fewer than 10 times.

<details>
<summary>Hint</summary>


`loc` by mask on both sides.


</details>

<details>
<summary>Solution</summary>


```python
from shop import sales

slow = sales["sold"] < 10
sales.loc[slow, "price"] = (sales.loc[slow, "price"] * 0.9).astype(int)
print(sales.loc[slow, ["product", "price"]].to_string(index=False))
```

```bash
python ex2.py
```

```text
 product  price
    puer    810
longjing    585
```

The price is cast to `int`: the column is integer, a fractional value cannot be written into it without changing the type.


</details>

## 3. A chain

**Task:** rewrite `df[df["kind"] == "green"]["price"] = 0` correctly.

<details>
<summary>Solution</summary>


```python
df.loc[df["kind"] == "green", "price"] = 0
```


</details>
