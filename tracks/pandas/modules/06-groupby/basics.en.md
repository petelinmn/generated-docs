---
title: "06 · Grouping: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Grouping: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-selecting-and-filtering/basics.en.md), [module 05](../05-cleaning/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" owner asks not about rows but about groups: revenue per product, per city, per month. Writing a loop accumulating into a dictionary is long and error-prone. By the end of the module the reader can:

- compute totals by one and several keys;
- build a report with clear column names;
- make a pivot table.

## Model: split, apply, combine

```mermaid
flowchart LR
  T[table] --> S1["split: Moscow"] --> A1["apply: sum"]
  T --> S2["split: Kazan"] --> A2["apply: sum"]
  A1 --> C[combine: one row per city]
  A2 --> C
```

`groupby` computes nothing by itself: it describes the split. The computation happens when an aggregate is given — a function turning many values into one.

## Setup

The `data.py` file:

```python
import pandas as pd

sales = pd.DataFrame(
    {
        "month": ["jan", "jan", "jan", "feb", "feb", "feb"],
        "city": ["Moscow", "Kazan", "Moscow", "Moscow", "Kazan", "Kazan"],
        "product": ["sencha", "sencha", "assam", "sencha", "assam", "assam"],
        "quantity": [5, 2, 4, 7, 3, 1],
        "revenue": [2250, 900, 1200, 3150, 900, 300],
    }
)
```

## Aggregates

```python
from data import sales

print(sales.groupby("product")["revenue"].sum())
print(sales.groupby(["city", "product"], as_index=False)["quantity"].sum())
report = sales.groupby("city").agg(
    orders=("revenue", "size"),
    revenue=("revenue", "sum"),
    biggest=("quantity", "max"),
    products=("product", "nunique"),
)
print(report)
for city, part in sales.groupby("city"):
    print(city, part["quantity"].tolist())
```

```bash
python group.py
```

```text
product
assam     2400
sencha    6300
Name: revenue, dtype: int64
     city product  quantity
0   Kazan   assam         4
1   Kazan  sencha         2
2  Moscow   assam         4
3  Moscow  sencha        12
        orders  revenue  biggest  products
city                                      
Kazan        3     2100        3         2
Moscow       3     6600        7         2
Kazan [2, 3, 1]
Moscow [5, 4, 7]
```

Walkthrough:

- The grouping key became the index of the result. `as_index=False` keeps the keys as ordinary columns.
- `agg` with `name=(column, function)` builds a report with the needed names.
- `size` counts rows, `nunique` distinct values.
- A `groupby` object can be iterated: these are "key, part of the table" pairs. Computations need no loop.

## A pivot table

```python
from data import sales

table = sales.pivot_table(
    index="city", columns="month", values="revenue", aggfunc="sum", margins=True, margins_name="total"
)
print(table)
wide = sales.groupby(["city", "product"])["revenue"].sum().unstack(fill_value=0)
print(wide)
```

```bash
python pivot.py
```

```text
month    feb   jan  total
city                     
Kazan   1200   900   2100
Moscow  3150  3450   6600
total   4350  4350   8700
product  assam  sencha
city                  
Kazan     1200     900
Moscow    1200    5400
```

- `pivot_table` is the same grouping by two keys laid out as a rectangle; `margins` adds totals.
- `unstack` turns the inner index level into columns; `fill_value` replaces missing combinations.

## When to use

| Need | Tool | SQL analogue |
|---|---|---|
| a sum by key | `groupby().sum()` | `GROUP BY` |
| several totals | `agg` | several aggregates |
| filter groups | `filter` | `HAVING` |
| a total at every row | `transform` | a window function |

If the data is in a database, it is often better to group there and fetch the result.

## Try it yourself

<details>
<summary>What does `sales.groupby("month")["revenue"].mean()` return?</summary>


`feb` 1450, `jan` 1450: the sums equal 4350 in each month with three rows.


</details>

<details>
<summary>Add `"month"` to the keys of the `agg` report. How many rows result?</summary>


Four: all city and month combinations that occur in the data.


</details>

## Beginner mistakes

- ❌ `df.groupby("city").sum()` over the whole table → ✅ select numeric columns: strings get concatenated.
- ❌ A loop over groups for a sum → ✅ an aggregate.
- ❌ An average of averages → ✅ sums and division.
- ❌ Expecting a result as long as the table → ✅ that is `transform`.

## Summary

- `groupby` describes the split, the aggregate computes.
- `agg` names the report columns.
- `pivot_table` lays two keys out as a table.
- Keys go to the index by default.

**Next:** prices and stock are in different tables and must be joined: [module 07](../07-joins-and-reshaping/overview.en.md).

## Related materials

- [Data cleaning](../05-cleaning/overview.en.md)
- [Aggregation in SQL](../../../sql/modules/04-aggregation/overview.en.md)
- [Window functions](../../../sql/modules/08-window-functions/overview.en.md)

## Sources

- [Group by: split-apply-combine](https://pandas.pydata.org/docs/user_guide/groupby.html)
- [Aggregation](https://pandas.pydata.org/docs/user_guide/groupby.html#aggregation)
- [Reshaping and pivot tables](https://pandas.pydata.org/docs/user_guide/reshaping.html)
