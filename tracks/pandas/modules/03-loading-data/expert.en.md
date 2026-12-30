---
title: "03 · Loading and saving: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Loading and saving: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Type inference gotchas

```python
from io import StringIO

import pandas as pd

print(pd.read_csv(StringIO("a\n1\n2\n"))["a"].dtype)
print(pd.read_csv(StringIO("a\n1\n\n"), skip_blank_lines=False)["a"].dtype)
print(pd.read_csv(StringIO("a\n1\nx\n"))["a"].dtype)
print(pd.read_csv(StringIO("a\nNA\nnull\nNone\n-\n"))["a"].isna().tolist())
countries = pd.read_csv(StringIO("code\nNA\nLV\n"))
print(countries["code"].isna().tolist())
print(pd.read_csv(StringIO("code\nNA\nLV\n"), keep_default_na=False, na_values=[""])["code"].tolist())
print(pd.read_csv(StringIO("d\n05/04/2026\n"), parse_dates=["d"])["d"][0].date())
print(pd.read_csv(StringIO("d\n05/04/2026\n"), parse_dates=["d"], dayfirst=True)["d"][0].date())
```

```text
int64
float64
str
[True, True, True, False]
[True, False]
['NA', 'LV']
2026-05-04
2026-04-05
```

- One stray character makes the whole column a string column.
- A missing value turns integers into floats.
- `NA` is the code of Namibia, but by default it means missing.
- The date `05/04/2026` is ambiguous: the order is set by `dayfirst` or `date_format`.

## Bad lines and encodings

```python
from io import StringIO

import pandas as pd

raw = "a,b\n1,2\n3,4,5\n6,7\n"
try:
    pd.read_csv(StringIO(raw))
except pd.errors.ParserError as error:
    print(str(error).strip().split("C error: ")[-1])
print(pd.read_csv(StringIO(raw), on_bad_lines="skip").values.tolist())

data = "name\nКофе\n".encode("cp1251")
with open("ru.csv", "wb") as f:
    f.write(data)
try:
    pd.read_csv("ru.csv")
except UnicodeDecodeError as error:
    print("UnicodeDecodeError")
print(pd.read_csv("ru.csv", encoding="cp1251")["name"][0] == "Кофе")
```

```text
Expected 2 fields in line 3, saw 3
[[1, 2], [6, 7]]
UnicodeDecodeError
True
```

`on_bad_lines="skip"` loses data silently: acceptable only after the loss is estimated; a function can be passed to handle such lines (with `engine="python"`).

## Reference: read_csv arguments

| Argument | Purpose |
|---|---|
| `sep`, `quotechar`, `escapechar` | line parsing |
| `header`, `names`, `skiprows`, `skipfooter` | header |
| `usecols`, `index_col`, `nrows` | what to read |
| `dtype`, `converters`, `dtype_backend` | types |
| `na_values`, `keep_default_na`, `true_values`, `false_values` | markers |
| `parse_dates`, `date_format`, `dayfirst` | dates |
| `decimal`, `thousands` | numbers |
| `encoding`, `compression` | the file |
| `chunksize`, `iterator` | chunks |
| `engine` | `c`, `python`, `pyarrow` |

`compression` is by default inferred from the extension: `sales.csv.gz` is read directly.

## Format safety

`read_pickle` executes code from the file — for your own files only. `read_excel` and `read_html` parse complex formats with third-party libraries: limit the size of files from outside.

## Interview questions

<details>
<summary>Why does CSV lose types?</summary>


It is text without a schema; types are inferred on reading.


</details>

<details>
<summary>How to keep leading zeros?</summary>


Set the `dtype` of those columns to string.


</details>

<details>
<summary>How is Parquet better than CSV?</summary>


Types, compression, reading single columns, speed.


</details>

<details>
<summary>What to do with a file larger than memory?</summary>


`chunksize`, selecting columns, Parquet, a database, Polars.


</details>

<details>
<summary>Where does `Unnamed: 0` come from?</summary>


The index was saved into CSV as a nameless column.


</details>

<details>
<summary>How to guard against a wrong day and month order?</summary>


Set `date_format` explicitly.


</details>

<details>
<summary>What does `keep_default_na=False` do?</summary>


Turns off the built-in missing markers.


</details>

<details>
<summary>Why is `read_pickle` dangerous?</summary>


Deserialization can execute arbitrary code.


</details>

<details>
<summary>What is a columnar format?</summary>


Values of one column lie together: better compression and reading a subset of columns.


</details>

<details>
<summary>How to check a load?</summary>


Expected columns, types, row count, share of missing values.


</details>

## Code review checklist

- Types of identifiers and dates are explicit.
- Encoding and separator are stated.
- Lines are not dropped silently.
- SQL uses parameters.
- There is a schema check after loading.

## Related materials

- [02 · Series and DataFrame](../02-series-and-dataframe/overview.en.md)
- [Files and I/O](../../../python/modules/11-files-and-io/overview.en.md)
- [SQLAlchemy track](../../../sqlalchemy/overview.en.md)
- [SQL track](../../../sql/overview.en.md)

## Sources

- [pandas.read_csv](https://pandas.pydata.org/docs/reference/api/pandas.read_csv.html)
- [Dealing with mixed data types](https://pandas.pydata.org/docs/user_guide/io.html#mixed-dtypes)
- [pickle: security warning](https://docs.python.org/3/library/pickle.html)
