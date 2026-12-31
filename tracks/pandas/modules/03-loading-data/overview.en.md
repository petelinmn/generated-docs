---
title: "03 · Loading and saving"
lang: en
track: pandas
kind: module
doc: overview
slug: 03-loading-data
part: 1
levels: [1, 2, 3, 4]
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Loading and saving

🌐 [Русский](overview.ru.md) · **English**

> The `read_*` functions turn a file or a query into a `DataFrame`, the `to_*` methods save it back. The main thing when loading is not to let the library guess types wrong.

## In short

The module is about CSV, JSON, Excel, Parquet and SQL: how to read, which options to set and what to check after loading.

## Key ideas

- CSV stores no types: they are inferred while reading.
- `sep`, `decimal`, `dtype`, `parse_dates`, `na_values` describe the format explicitly.
- Parquet stores types and reads only the needed columns.
- `index=False` keeps the index from becoming an extra column.
- Large files are read in chunks.

## Minimal example

```python
from io import StringIO

import pandas as pd

raw = """date;product;price;qty
2026-01-05;Sencha;500,50;3
2026-01-06;Assam;400,00;
2026-01-06;Gyokuro;n/a;1
"""

naive = pd.read_csv(StringIO(raw))
print(naive.shape, list(naive.columns)[:2])

sales = pd.read_csv(StringIO(raw), sep=";", decimal=",", parse_dates=["date"], na_values=["n/a"])
print(sales)
print(sales.dtypes)
```

```text
(3, 1) ['date;product;price;qty']
        date  product  price  qty
0 2026-01-05   Sencha  500.5  3.0
1 2026-01-06    Assam  400.0  NaN
2 2026-01-06  Gyokuro    NaN  1.0
date       datetime64[us]
product               str
price             float64
qty               float64
dtype: object
```

## When to use it and when not

| Task | Format |
|---|---|
| exchange with people and any program | CSV |
| storage between processing steps | Parquet |
| a business report | Excel |
| data already in a database | SQL |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `read_csv`, `to_csv`, JSON, Excel, a first look at data |
| [2. Advanced](advanced.en.md) | reading options, Parquet, SQL, reading in chunks |
| [3. Expert](expert.en.md) | type inference, formats, errors and gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 03-loading-data level 5` |
| 6. Tests | not created yet — `/learn pandas 03-loading-data level 6` |

## Related materials

- [02 · Series and DataFrame](../02-series-and-dataframe/overview.en.md)
- [Files and I/O](../../../python/modules/11-files-and-io/overview.en.md)
- [SQLAlchemy track](../../../sqlalchemy/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [10 · Performance and memory (pandas)](../10-performance-and-memory/overview.en.md)
