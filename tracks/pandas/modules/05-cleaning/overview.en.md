---
title: "05 · Data cleaning"
lang: en
track: pandas
kind: module
doc: overview
slug: 05-cleaning
part: 1
levels: [1, 2, 3, 4]
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Data cleaning

🌐 [Русский](overview.ru.md) · **English**

> Real data comes with gaps, repeats and wrong types. Cleaning brings it to a shape you can compute on.

## In short

The module covers inspecting a table, removing duplicates, working with strings, type conversion and missing values.

## Key ideas

- Inspect first: types, gaps, repeats, unique values.
- Strings are normalised through `str`.
- `errors="coerce"` turns garbage into a gap rather than an exception.
- A gap is not zero: aggregates skip it.
- What to do with a gap is decided by the meaning of the data.

## Minimal example

```python
import io

import pandas as pd

CSV = """order_id,product,price,quantity,ordered,city
1, Sencha ,450,2,2026-01-05,Moscow
2,assam,300 rub,1,2026-01-06,moscow
3,PUER,900,,2026-13-01,Kazan
3,PUER,900,,2026-13-01,Kazan
4,sencha,,3,2026-01-09,
5,Assam,300,1,2026-01-10,SPb
"""

raw = pd.read_csv(io.StringIO(CSV))
```

```python
import pandas as pd

from raw import raw

orders = raw.drop_duplicates().copy()
orders["product"] = orders["product"].str.strip().str.lower()
orders["city"] = orders["city"].str.title().replace({"Spb": "Saint Petersburg"}).fillna("unknown")
orders["price"] = pd.to_numeric(orders["price"].str.removesuffix(" rub"), errors="coerce")
orders["quantity"] = orders["quantity"].fillna(1).astype("int64")
orders["ordered"] = pd.to_datetime(orders["ordered"], format="%Y-%m-%d", errors="coerce")
```

```python
from clean import orders

print(orders.to_string(index=False))
print(orders.dtypes)
problems = orders[orders[["price", "ordered"]].isna().any(axis=1)]
print("to check:", problems["order_id"].tolist())
good = orders.dropna(subset=["price", "ordered"])
print("good rows:", len(good), "total:", (good["price"] * good["quantity"]).sum())
```

```bash
python show.py
```

```text
 order_id product  price  quantity    ordered             city
        1  sencha  450.0         2 2026-01-05           Moscow
        2   assam  300.0         1 2026-01-06           Moscow
        3    puer  900.0         1        NaT            Kazan
        4  sencha    NaN         3 2026-01-09          unknown
        5   assam  300.0         1 2026-01-10 Saint Petersburg
order_id             int64
product                str
price              float64
quantity             int64
ordered     datetime64[us]
city                   str
dtype: object
to check: [3, 4]
good rows: 3 total: 1500.0
```

## When to use it and when not

| Problem | Tool |
|---|---|
| extra spaces and case | `str.strip`, `str.lower` |
| numbers as strings | `to_numeric` |
| repeats | `drop_duplicates` |
| gaps | `fillna`, `dropna` or leave them |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | missing values, duplicates, strings, type conversion |
| [2. Advanced](advanced.en.md) | dates, categories, `replace` and `map`, checks |
| [3. Expert](expert.en.md) | `NaN` and `pd.NA`, the string dtype, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 05-cleaning level 5` |
| 6. Tests | not created yet — `/learn pandas 05-cleaning level 6` |

## Related materials

- [Selecting and filtering](../04-selecting-and-filtering/overview.en.md)
- [Grouping](../06-groupby/overview.en.md)
- [Data engineering](../../../data-engineering/overview.en.md)
- [12 · Reliable pipelines (pandas)](../12-reliable-pipelines/overview.en.md)
