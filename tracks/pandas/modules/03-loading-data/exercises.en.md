---
title: "Exercises: 03 · Loading and saving"
lang: en
track: pandas
kind: module
doc: exercises
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 03 · Loading and saving

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A custom format

**Task:** read a string with `|` as the separator, a decimal comma and `-` for missing.

<details>
<summary>Hint</summary>


`sep`, `decimal`, `na_values`.


</details>

<details>
<summary>Solution</summary>


```python
df = pd.read_csv(StringIO("name|price\nSencha|500,5\nAssam|-\n"), sep="|", decimal=",", na_values=["-"])
```


</details>

## 2. A schema check

**Task:** a loading function that keeps leading zeros in `id` and fails when a needed column is absent.

<details>
<summary>Hint</summary>


`dtype` and a comparison of name sets.


</details>

<details>
<summary>Solution</summary>


```python
from io import StringIO

import pandas as pd

EXPECTED = {"id": "str", "amount": "int64"}


def load(source):
    df = pd.read_csv(source, dtype=EXPECTED)
    missing = set(EXPECTED) - set(df.columns)
    if missing:
        raise ValueError(f"missing columns: {sorted(missing)}")
    return df


print(load(StringIO("id,amount\n007,10\n")).to_dict("records"))
try:
    load(StringIO("id,total\n1,10\n"))
except ValueError as error:
    print(error)
```

```text
[{'id': '007', 'amount': 10}]
missing columns: ['amount']
```


</details>

## 3. Conversion to Parquet

**Task:** convert a large CSV to Parquet in parts without holding it all in memory.

<details>
<summary>Hint</summary>


`chunksize` and writing each chunk as a separate file.


</details>

<details>
<summary>Solution</summary>


```python
from pathlib import Path

Path("out").mkdir(exist_ok=True)
with pd.read_csv("big.csv", chunksize=100_000) as reader:
    for number, chunk in enumerate(reader):
        chunk.to_parquet(f"out/part-{number:05}.parquet", index=False)

data = pd.read_parquet("out")  # reads the whole folder
```

Types in the chunks must match — set `dtype`.


</details>

## 4. A report in Excel

**Task:** write a sheet per city.

<details>
<summary>Hint</summary>


`ExcelWriter` and `groupby`.


</details>

<details>
<summary>Solution</summary>


```python
with pd.ExcelWriter("report.xlsx") as writer:
    for city, part in sales.groupby("city"):
        part.to_excel(writer, sheet_name=city[:31], index=False)
```

An Excel sheet name is limited to 31 characters.


</details>
