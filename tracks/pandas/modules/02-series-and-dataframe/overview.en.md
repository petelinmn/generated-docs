---
title: "02 · Series and DataFrame"
lang: en
track: pandas
kind: module
doc: overview
slug: 02-series-and-dataframe
part: 1
levels: [1, 2, 3, 4]
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Series and DataFrame

🌐 [Русский](overview.ru.md) · **English**

> A `DataFrame` is a table with named columns of different types and a row index; a `Series` is one such column with the same index.

## In short

The module is about the two main pandas structures: how they are built, how they are created and why operations align by labels rather than positions.

## Key ideas

- A `DataFrame` has a row index and column names.
- A column is a `Series` with its own `dtype`.
- Arithmetic combines data by index labels.
- Unmatched labels give a missing value.
- A derived object behaves as a copy (copy-on-write).

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| a table up to several gigabytes in memory | pandas |
| pure numeric matrices | [NumPy](../01-numpy-arrays/overview.en.md) |
| data larger than memory | a database or [Polars](../../overview.en.md) with lazy queries |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | table, column, index, first operations |
| [2. Advanced](advanced.en.md) | index alignment, column dtypes, `assign`, `apply` |
| [3. Expert](expert.en.md) | copy-on-write, MultiIndex, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 02-series-and-dataframe level 5` |
| 6. Tests | not created yet — `/learn pandas 02-series-and-dataframe level 6` |

## Related materials

- [01 · NumPy arrays](../01-numpy-arrays/overview.en.md)
- [Data analysis in Python](../../../python/modules/21-data-analysis/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [12 · Working with other tools (NumPy)](../../../numpy/modules/12-interop/overview.en.md)
