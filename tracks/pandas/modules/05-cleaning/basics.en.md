---
title: "05 · Data cleaning: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Data cleaning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-loading-data/basics.en.md), [module 04](../04-selecting-and-filtering/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" order export is assembled by hand: `Sencha` with spaces and `sencha` are different products, a price is written as `300 rub`, one order is repeated, a date has a thirteenth month. A sum over such a table either does not compute or is wrong. By the end of the module the reader can:

- find the problems in a table;
- normalise strings and types;
- treat missing values deliberately.

## Model: sorting at a warehouse

Cleaning is like receiving goods: first everything is inspected, then repeats are removed, labels brought to one form, and doubtful items set aside for checking rather than silently thrown away.

```mermaid
flowchart LR
  A[inspect] --> B[duplicates] --> C[strings] --> D[types] --> E[missing values] --> F[checks]
```

A **missing value** is an absent value: `NaN` for numbers and strings, `NaT` for dates.

A column's **dtype** determines what can be done with it: adding `"300 rub"` strings is meaningless.

## Setup

The `raw.py` file:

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

## Inspection

```python
from raw import raw

print(raw.dtypes)
print(raw.isna().sum())
print("duplicates:", raw.duplicated().sum())
print(raw["product"].unique().tolist())
```

```bash
python inspect_data.py
```

```text
order_id      int64
product         str
price           str
quantity    float64
ordered         str
city            str
dtype: object
order_id    0
product     0
price       1
quantity    2
ordered     0
city        1
dtype: int64
duplicates: 1
[' Sencha ', 'assam', 'PUER', 'sencha', 'Assam']
```

- `price` was read as a string (`str`) because of a single `300 rub`.
- `quantity` became `float64`: the NumPy integer type has no room for a gap.
- One full duplicate.
- Five spellings for three products.

## Cleaning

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

Walkthrough:

- `drop_duplicates` removes rows equal in all columns.
- `.str` applies a string method to every value; gaps stay gaps.
- `replace` merges synonyms, `fillna` sets an explicit value for the city.
- `to_numeric(..., errors="coerce")` and `to_datetime(..., errors="coerce")`: what cannot be parsed became a gap. The date `2026-13-01` is `NaT`.
- Rows with gaps in important columns are not removed silently but listed; the sum is computed over the reliable ones.

`copy()` is not required here under copy-on-write but shows that further work is on a separate table.

## When to use

| What to do with a gap | When appropriate |
|---|---|
| leave it | the value is unknown, aggregates skip it |
| `dropna(subset=...)` | without this field the row is useless |
| fill with a constant | there is an obvious value ("unknown", 1 item) |
| fill from statistics | analysis where an estimate is acceptable; mark with a flag |
| return to the source | money, legally significant data |

Filling a price with zero is almost always a mistake: the sum computes and is untrue.

## Try it yourself

<details>
<summary>What changes if `drop_duplicates` is called after the string cleaning?</summary>


Nothing in this data; in general rows differing only in spaces or case would become duplicates and be removed.


</details>

<details>
<summary>Remove `errors="coerce"` from the dates. What happens?</summary>


`to_datetime` raises `ValueError` on `2026-13-01`.


</details>

## Beginner mistakes

- ❌ `df[df["price"] == np.nan]` → ✅ `df["price"].isna()`.
- ❌ `fillna(0)` for everything → ✅ a decision per column.
- ❌ `dropna()` without `subset` → ✅ you lose rows because of unimportant fields.
- ❌ Removing duplicates before normalising → ✅ bring to one form first.

## Summary

- Inspect before fixing.
- Strings and types are brought to one form.
- `coerce` makes garbage a visible gap.
- Gaps are handled by meaning.

**Next:** on a clean table one can answer "how much per product": [module 06](../06-groupby/overview.en.md).

## Related materials

- [Selecting and filtering](../04-selecting-and-filtering/overview.en.md)
- [Grouping](../06-groupby/overview.en.md)
- [Data engineering](../../../data-engineering/overview.en.md)

## Sources

- [Working with missing data](https://pandas.pydata.org/docs/user_guide/missing_data.html)
- [Working with text data](https://pandas.pydata.org/docs/user_guide/text.html)
- [Duplicate labels and data](https://pandas.pydata.org/docs/user_guide/indexing.html#duplicate-data)
