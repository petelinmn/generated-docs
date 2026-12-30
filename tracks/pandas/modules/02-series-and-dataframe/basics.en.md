---
title: "02 · Series and DataFrame: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Series and DataFrame: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-numpy-arrays/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" sales are a table: name, price, quantity. In a [NumPy](../01-numpy-arrays/basics.en.md) array all elements have one type and there are no names. **pandas** adds column names, row labels and a type per column. By the end of the module the reader can:

- create a table and add a computed column;
- look at the shape, types and summary;
- sort and take a part of the rows.

## Model: a spreadsheet sheet

A **`DataFrame`** is a sheet: columns with headers and rows with labels. A **`Series`** is one column together with the row labels. The **index** is the labels themselves; by default numbers 0, 1, 2.

```mermaid
flowchart LR
  I["index: 0 1 2"] --- A["product: str"] --- B["price: int64"] --- C["qty: int64"]
```

## Preparation

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "pandas==3.1.*"
```

## The first table

```python
import pandas as pd

sales = pd.DataFrame(
    {"product": ["Sencha", "Assam", "Gyokuro"], "price": [500, 400, 900], "qty": [3, 5, 1]})
sales["revenue"] = sales["price"] * sales["qty"]
print(sales)
print(sales.sort_values("revenue", ascending=False).head(2))
print("total:", sales["revenue"].sum())
```

```text
   product  price  qty  revenue
0   Sencha    500    3     1500
1    Assam    400    5     2000
2  Gyokuro    900    1      900
  product  price  qty  revenue
1   Assam    400    5     2000
0  Sencha    500    3     1500
total: 4400
```

Walkthrough:

- A dictionary "column name → list of values" became a table.
- `sales["price"] * sales["qty"]` is a vector operation on columns.
- `sort_values` returned a new table; the order of `sales` did not change.
- To the left of the rows is the index: after sorting, the labels moved with their rows.

## What a table consists of

```python
import pandas as pd

sales = pd.DataFrame({"price": [500, 400], "qty": [3, 5]}, index=["Sencha", "Assam"])
print(sales.shape, list(sales.columns), list(sales.index))
print(sales.dtypes)
column = sales["price"]
print(type(column).__name__, column.name, column.to_numpy())
print(sales.loc["Assam"])
print(sales.describe())
```

```text
(2, 2) ['price', 'qty'] ['Sencha', 'Assam']
price    int64
qty      int64
dtype: object
Series price [500 400]
price    400
qty        5
Name: Assam, dtype: int64
            price       qty
count    2.000000  2.000000
mean   450.000000  4.000000
std     70.710678  1.414214
min    400.000000  3.000000
25%    425.000000  3.500000
50%    450.000000  4.000000
75%    475.000000  4.500000
max    500.000000  5.000000
```

| Action | Gives |
|---|---|
| `df.shape`, `df.dtypes` | size and types |
| `df.head(n)`, `df.tail(n)` | first and last rows |
| `df.describe()` | statistics of numeric columns |
| `df["col"]` | a column (`Series`) |
| `df.loc["label"]` | a row by label |

## A Series on its own

```python
import pandas as pd

stock = pd.Series({"Sencha": 10, "Assam": 4})
print(stock)
print(stock["Assam"], stock.max(), stock[stock > 5].index.tolist())
```

```text
Sencha    10
Assam      4
dtype: int64
4 10 ['Sencha']
```

A `Series` resembles both an array and a dictionary: access by label, masks, aggregates.

## When to use

**Fits:** exploratory analysis, reports, data preparation, CSV files and database exports.

**Does not fit:** transaction processing and shared access — that is a database's job.

| Tool | Data | Strength |
|---|---|---|
| pandas | in memory | convenience and ecosystem |
| Polars | in memory and streaming | speed, lazy queries |
| SQL | in a database | large volumes, integrity |
| Excel sheets | in a file | manual work |

## Try it yourself

<details>
<summary>What does `sales["qty"] > 2` print in the first example?</summary>


A `Series` of `True`, `True`, `False` with the same index.


</details>

<details>
<summary>How does `sales["price"]` differ from `sales[["price"]]`?</summary>


The first is a `Series`, the second a `DataFrame` with one column.


</details>

## Beginner mistakes

- ❌ Looping over rows → ✅ operations on columns.
- ❌ Expecting methods to change the table → ✅ assign the result.
- ❌ Treating the index as a row number → ✅ it is labels.
- ❌ Printing a whole large table → ✅ `head`, `info`, `describe`.

## Summary

- A `DataFrame` is columns of different types with a shared index.
- A column is a `Series`.
- Methods usually return a new object.
- Computations are done on whole columns.

**Next:** data is rarely typed by hand. [Module 03](../03-loading-data/overview.en.md) loads it from files and databases.

## Related materials

- [01 · NumPy arrays](../01-numpy-arrays/overview.en.md)
- [Data analysis in Python](../../../python/modules/21-data-analysis/overview.en.md)
- [SQL track](../../../sql/overview.en.md)

## Sources

- [10 minutes to pandas](https://pandas.pydata.org/docs/user_guide/10min.html)
- [Intro to data structures](https://pandas.pydata.org/docs/user_guide/dsintro.html)
- [Essential basic functionality](https://pandas.pydata.org/docs/user_guide/basics.html)
