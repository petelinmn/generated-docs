---
title: "06 · Grouping"
lang: en
track: pandas
kind: module
doc: overview
slug: 06-groupby
part: 2
levels: [1, 2, 3, 4]
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Grouping

🌐 [Русский](overview.ru.md) · **English**

> `groupby` splits a table into groups by a key, computes on each and combines the result.

## In short

The module covers aggregates, `agg` with named results, pivot tables, `transform` and `filter`.

## Key ideas

- Split, apply, combine.
- An aggregate gives a row per group.
- `transform` returns as many values as there are source rows.
- `pivot_table` lays one key over rows and another over columns.
- Built-in aggregates are faster than your functions in `apply`.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| a total per group | `agg`, `sum` |
| a total next to every row | `transform` |
| a "rows × columns" table | `pivot_table` |
| data in a database that does not fit in memory | `GROUP BY` in SQL |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `groupby`, aggregates, `agg`, pivot tables |
| [2. Advanced](advanced.en.md) | `transform`, `filter`, shares, running totals |
| [3. Expert](expert.en.md) | `apply`, categories and gaps in keys, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 06-groupby level 5` |
| 6. Tests | not created yet — `/learn pandas 06-groupby level 6` |

## Related materials

- [Data cleaning](../05-cleaning/overview.en.md)
- [Aggregation in SQL](../../../sql/modules/04-aggregation/overview.en.md)
- [Window functions](../../../sql/modules/08-window-functions/overview.en.md)
- [07 · Joins and reshaping (pandas)](../07-joins-and-reshaping/overview.en.md)
- [08 · Time series (pandas)](../08-time-series/overview.en.md)
- [09 · Visualization (pandas)](../09-visualization/overview.en.md)
