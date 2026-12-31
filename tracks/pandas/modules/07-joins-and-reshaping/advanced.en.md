---
title: "07 · Joins and reshaping: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Joins and reshaping: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Two features in a column name

A file has columns `jan_packs`, `jan_revenue`: the month and the measure are glued. The name is cut into two levels, and then one level is moved down into rows:

```python
import pandas as pd

wide = pd.DataFrame({"tea": ["sencha", "assam"], "jan_packs": [5, 2], "jan_revenue": [2250, 600],
                     "feb_packs": [7, 3], "feb_revenue": [3150, 900]})
table = wide.set_index("tea")
table.columns = table.columns.str.split("_", expand=True).set_names(["month", "measure"])
print(table)
print()
long = table.stack("month").reset_index()
print(long)
```

```bash
python many.py
```

```text
month     jan           feb        
measure packs revenue packs revenue
tea                                
sencha      5    2250     7    3150
assam       2     600     3     900

measure     tea month  packs  revenue
0        sencha   jan      5     2250
1        sencha   feb      7     3150
2         assam   jan      2      600
3         assam   feb      3      900
```

`stack("month")` moved the month into rows, the measures stayed as columns. `unstack` does the opposite.

## The price valid on a date

```python
import pandas as pd

prices = pd.DataFrame({"since": pd.to_datetime(["2026-01-01", "2026-02-01"]), "price": [450, 500]})
orders = pd.DataFrame({"date": pd.to_datetime(["2025-12-30", "2026-01-20", "2026-02-01", "2026-03-05"]), "packs": [1, 2, 1, 4]})
print(pd.merge_asof(orders, prices, left_on="date", right_on="since"))
```

```bash
python asof.py
```

```text
        date  packs      since  price
0 2025-12-30      1        NaT    NaN
1 2026-01-20      2 2026-01-01  450.0
2 2026-02-01      1 2026-02-01  500.0
3 2026-03-05      4 2026-02-01  500.0
```

`merge_asof` takes the last record on the right with a date not later than the order. Both tables must be sorted. The order before the first price list was left without a price. The parameter `by` searches inside a group, `tolerance` limits the age.

## Lists and nested dictionaries

```python
import pandas as pd

raw = pd.DataFrame({"order": [1, 2], "teas": [["sencha", "assam"], ["oolong"]], "address": [{"city": "Riga"}, {"city": "Porto", "zip": "4000"}]})
print(raw.explode("teas", ignore_index=True)[["order", "teas"]])
print(pd.json_normalize([{"order": 1, "lines": [{"tea": "sencha", "packs": 2}, {"tea": "assam", "packs": 1}]}], record_path="lines", meta="order"))
print(raw["address"].apply(pd.Series))
```

```bash
python lists.py
```

```text
   order    teas
0      1  sencha
1      1   assam
2      2  oolong
      tea  packs order
0  sencha      2     1
1   assam      1     1
    city   zip
0   Riga   NaN
1  Porto  4000
```

- `explode` gives every element of a list its own row.
- `json_normalize` parses an API response: `record_path` is the list, `meta` the fields of the parent.

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Cleaning data](../05-cleaning/overview.en.md)
- [Joins in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)

## Sources

- [merge_asof](https://pandas.pydata.org/docs/reference/api/pandas.merge_asof.html)
- [json_normalize](https://pandas.pydata.org/docs/reference/api/pandas.json_normalize.html)
