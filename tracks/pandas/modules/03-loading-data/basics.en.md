---
title: "03 · Loading and saving: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Loading and saving: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-series-and-dataframe/basics.en.md); [files in Python](../../../python/modules/11-files-and-io/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" sales export arrives as a file: the separator is a semicolon, fractions use a comma, missing values are written any old way. Read without settings, numbers become strings and columns stick together. By the end of the module the reader can:

- read and save CSV, JSON and Excel;
- describe the file's specifics with arguments;
- check what was loaded.

## Model: goods acceptance

A file is a delivery without a guarantee: before the data goes further it is unpacked by an inventory (`sep`, `decimal`, types) and checked (`shape`, `dtypes`, missing values). **Type inference** is pandas' guess about a column type from its contents.

```mermaid
flowchart LR
  F["file"] -->|"read_csv + options"| D["DataFrame"] --> C["check shape, dtypes, NaN"] --> P["processing"] -->|"to_*"| O["result file"]
```

## Preparation

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "pandas==3.1.*" openpyxl pyarrow
```

`openpyxl` is needed for Excel, `pyarrow` for Parquet.

## Reading CSV

`StringIO` lets you pass text instead of a file; with a path it is the same.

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

Walkthrough:

- Without `sep=";"` the line was cut at commas: nonsense came out.
- `decimal=","` turned `500,50` into a number.
- `parse_dates` gave a date column.
- `n/a` and the empty field became missing; because of them `qty` is a float column.

## Saving

```python
from pathlib import Path

import pandas as pd

df = pd.DataFrame({"product": ["Sencha", "Assam"], "price": [500, 400]})

df.to_csv("sales.csv", index=False, encoding="utf-8")
print(Path("sales.csv").read_text(encoding="utf-8"))
df.to_csv("indexed.csv")
print(list(pd.read_csv("indexed.csv").columns))

df.to_json("sales.json", orient="records")
print(Path("sales.json").read_text())
print(pd.read_json("sales.json").equals(df))

with pd.ExcelWriter("sales.xlsx") as writer:
    df.to_excel(writer, sheet_name="january", index=False)
    df.head(1).to_excel(writer, sheet_name="february", index=False)
book = pd.read_excel("sales.xlsx", sheet_name=None)
print({name: frame.shape for name, frame in book.items()})
```

```text
product,price
Sencha,500
Assam,400

['Unnamed: 0', 'product', 'price']
[{"product":"Sencha","price":500},{"product":"Assam","price":400}]
True
{'january': (2, 2), 'february': (1, 2)}
```

- `index=False`: otherwise the next read shows an `Unnamed: 0` column.
- `orient="records"` is a list of objects, familiar from APIs.
- `sheet_name=None` reads all sheets into a dictionary.

## When to use

**CSV fits:** simple exchange. **Does not fit:** keeping types, nested structures and large volumes.

| Format | Types | Human readable | Size |
|---|---|---|---|
| CSV | no | yes | large |
| JSON | partly | yes | large |
| Excel | partly | in an editor | medium |
| Parquet | yes | no | small |

## Try it yourself

<details>
<summary>What changes if `na_values=["n/a"]` is removed?</summary>


Nothing: `n/a` is in the default list of missing markers. The argument is for your own markers, such as `-` or `unknown`.


</details>

<details>
<summary>What does `pd.read_csv("sales.csv", usecols=["price"])` return?</summary>


A table with the single column `price`.


</details>

## Beginner mistakes

- ❌ Not checking `dtypes` after reading → ✅ check at once.
- ❌ Saving with the index by default → ✅ `index=False` when the index carries no meaning.
- ❌ Not setting the encoding → ✅ `encoding="utf-8"` and know what the file is in.
- ❌ Reading identifiers as numbers → ✅ `dtype={"id": "str"}`.

## Summary

- `read_csv` is configured for the file, not the other way round.
- After loading, check shape, types and missing values.
- Save only a meaningful index.

**Next:** the data is loaded, now the needed parts must be selected — module 04 in the [roadmap](../../overview.en.md).

## Related materials

- [02 · Series and DataFrame](../02-series-and-dataframe/overview.en.md)
- [Files and I/O](../../../python/modules/11-files-and-io/overview.en.md)
- [SQLAlchemy track](../../../sqlalchemy/overview.en.md)
- [SQL track](../../../sql/overview.en.md)

## Sources

- [IO tools](https://pandas.pydata.org/docs/user_guide/io.html)
- [pandas.read_csv](https://pandas.pydata.org/docs/reference/api/pandas.read_csv.html)
