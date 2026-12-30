---
title: "03 · Loading and saving: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Loading and saving: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Explicit types

Identifiers and postal codes look like numbers but are not numbers.

```python
from io import StringIO

import pandas as pd

raw = "id,zip,amount,comment\n007,00501,10,ok\n008,10001,20,\n"

default = pd.read_csv(StringIO(raw))
print(default.dtypes.astype(str).to_dict())
print(default[["id", "zip"]].to_dict("records")[0])

strict = pd.read_csv(StringIO(raw), dtype={"id": "str", "zip": "str", "amount": "int32"},
                     usecols=["id", "zip", "amount"], index_col="id")
print(strict)
print(strict.dtypes.astype(str).to_dict())
print(pd.read_csv(StringIO(raw), nrows=1).shape)
```

```text
{'id': 'int64', 'zip': 'int64', 'amount': 'int64', 'comment': 'str'}
{'id': 7, 'zip': 501}
       zip  amount
id                
007  00501      10
008  10001      20
{'zip': 'str', 'amount': 'int32'}
(1, 4)
```

Leading zeros disappeared with automatic inference. `usecols` and `nrows` save memory, and `nrows` is handy for a quick look at a large file.

## Parquet

A columnar binary format: it keeps types, compresses and allows reading some columns only.

```python
import os

import pandas as pd

df = pd.DataFrame({
    "zip": ["00501"] * 50_000,
    "price": range(50_000),
    "day": pd.to_datetime("2026-01-01") + pd.to_timedelta(range(50_000), unit="min"),
    "kind": pd.Categorical(["green", "black"] * 25_000),
})
df.to_csv("t.csv", index=False)
df.to_parquet("t.parquet", index=False)

for name, loaded in [("csv", pd.read_csv("t.csv")), ("parquet", pd.read_parquet("t.parquet"))]:
    print(name, loaded.dtypes.astype(str).tolist(), loaded["zip"].iloc[0])
print("parquet is smaller:", os.path.getsize("t.parquet") < os.path.getsize("t.csv") / 2)
print(pd.read_parquet("t.parquet", columns=["price"]).shape)
```

```text
csv ['int64', 'int64', 'str', 'str'] 501
parquet ['str', 'int64', 'datetime64[us]', 'category'] 00501
parquet is smaller: True
(50000, 1)
```

CSV returned the dates as strings and the code `00501` as a number; Parquet kept everything.

## SQL

`read_sql_query` runs a query and builds a table; `to_sql` writes.

```python
import sqlite3

import pandas as pd

with sqlite3.connect(":memory:") as conn:
    pd.DataFrame({"product": ["Sencha", "Assam", "Gyokuro"], "price": [500, 400, 900]}).to_sql(
        "product", conn, index=False)
    cheap = pd.read_sql_query("SELECT * FROM product WHERE price < ?", conn, params=(600,))
    print(cheap)
    try:
        cheap.to_sql("product", conn, index=False)
    except ValueError as error:
        print(error)
    cheap.to_sql("product", conn, index=False, if_exists="append")
    print(pd.read_sql_query("SELECT count(*) AS n FROM product", conn))
```

```text
  product  price
0  Sencha    500
1   Assam    400
Table 'product' already exists.
   n
0  5
```

- Pass values through `params`, not by string substitution.
- `if_exists`: `fail` (default), `replace`, `append`, `delete_rows`.
- Besides `sqlite3`, [SQLAlchemy](../../../sqlalchemy/overview.en.md) connections and engines are supported.
- Filtering and aggregation are cheaper in the database than pulling the whole table.

## Chunks

A file larger than memory is read in parts and the result accumulated.

```python
from io import StringIO

import pandas as pd

raw = "city,qty\n" + "".join(f"{'Riga' if i % 3 else 'Oslo'},{i}\n" for i in range(10))

total = None
with pd.read_csv(StringIO(raw), chunksize=4) as reader:
    for number, chunk in enumerate(reader, 1):
        part = chunk.groupby("city")["qty"].sum()
        print("chunk", number, len(chunk), part.to_dict())
        total = part if total is None else total.add(part, fill_value=0)
print(total.astype(int).to_dict())
```

```text
chunk 1 4 {'Oslo': 3, 'Riga': 3}
chunk 2 4 {'Oslo': 6, 'Riga': 16}
chunk 3 2 {'Oslo': 9, 'Riga': 8}
{'Oslo': 18, 'Riga': 27}
```

This works for sums and counts. A median or unique values cannot be combined across chunks by simple addition.

## Related materials

- [02 · Series and DataFrame](../02-series-and-dataframe/overview.en.md)
- [Files and I/O](../../../python/modules/11-files-and-io/overview.en.md)
- [SQLAlchemy track](../../../sqlalchemy/overview.en.md)
- [SQL track](../../../sql/overview.en.md)

## Sources

- [Parquet in pandas](https://pandas.pydata.org/docs/user_guide/io.html#parquet)
- [SQL queries](https://pandas.pydata.org/docs/user_guide/io.html#sql-queries)
- [Iterating through files chunk by chunk](https://pandas.pydata.org/docs/user_guide/io.html#iterating-through-files-chunk-by-chunk)
