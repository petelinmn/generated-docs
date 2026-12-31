---
title: "12 · Reliable pipelines: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Reliable pipelines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [cleaning](../05-cleaning/basics.en.md), [grouping](../06-groupby/basics.en.md), [pytest](../../../python/modules/12-testing-pytest/basics.en.md) · **Time:** ~1 h

## What this module is about

A notebook computed the revenue, the boss is happy and asks for the same every morning. In a week the supplier sends a negative count, and the report silently becomes wrong. By the end of the module the reader can:

- split a calculation into functions;
- check input data with a schema;
- write tests for tables.

## Model: receiving at a warehouse

A truck is not unloaded straight onto the shelves. A **receiver** stands at the entrance with a list: which goods are expected, within which limits the count is. This is a **schema**. An unclear box is put aside and the supplier is called. Then the goods go along tables, and every table does one thing. These are **pure functions**: they do not change what they received and do not look into the next room.

```mermaid
flowchart LR
  R[read] --> C[clean] --> V{check the schema}
  V -->|right| S[summarize] --> W[write]
  V -->|wrong| E[clear message, stop]
```

## Setup

```bash
python -m pip install pandas pandera pyarrow pytest
```

## The pipeline

The file `pipeline.py`:

```python
"""Daily report of the tea stall: raw file → checked table → summary."""
import pandas as pd
import pandera.pandas as pa

RAW = pa.DataFrameSchema(
    {
        "order": pa.Column(int, unique=True),
        "date": pa.Column("datetime64[us]"),
        "tea": pa.Column(str, pa.Check.isin(["sencha", "assam", "oolong"])),
        "packs": pa.Column(int, pa.Check.in_range(1, 100)),
        "price": pa.Column(float, pa.Check.gt(0)),
    },
    strict=True,  # an unexpected column is an error too
)


def read(path) -> pd.DataFrame:
    return pd.read_csv(path, dtype={"tea": "str"}, parse_dates=["date"], date_format="%Y-%m-%d")


def clean(raw: pd.DataFrame) -> pd.DataFrame:
    return raw.assign(tea=raw["tea"].str.strip().str.lower()).drop_duplicates()


def check(table: pd.DataFrame) -> pd.DataFrame:
    return RAW.validate(table, lazy=True)  # lazy: collect all the errors


def summarize(table: pd.DataFrame) -> pd.DataFrame:
    return (
        table.assign(total=table["packs"] * table["price"])
        .groupby("tea", as_index=False)
        .agg(orders=("order", "size"), packs=("packs", "sum"), total=("total", "sum"))
        .sort_values("tea", ignore_index=True)
    )
```

Walkthrough:

- Every step takes a table and returns a new one. Reading is separate: the rest is checked without files.
- `RAW` describes the expectations: types, uniqueness, a list of kinds, limits.
- `strict=True` rejects an unfamiliar column: the source has changed, and it must be known.
- `lazy=True` collects all violations and not the first one.

## Two days

`2026-03-01.csv` is an ordinary day with an extra space and a repeated row:

```text
order,date,tea,packs,price
1,2026-03-01, Sencha,2,4.5
2,2026-03-01,assam,1,3
2,2026-03-01,assam,1,3
3,2026-03-01,sencha,3,4.5
```

`2026-03-02.csv` is a spoiled one:

```text
order,date,tea,packs,price
4,2026-03-02,sencha,2,4.5
5,2026-03-02,coffee,1,3
6,2026-03-02,assam,-1,3
6,2026-03-02,assam,2,0
```

```python
import sys

import pandera.errors

from pipeline import check, clean, read, summarize

for day in ("2026-03-01", "2026-03-02"):
    try:
        report = summarize(check(clean(read(f"{day}.csv"))))
    except pandera.errors.SchemaErrors as error:
        print(f"{day}: rejected")
        print(error.failure_cases[["column", "check", "failure_case", "index"]].to_string(index=False))
    else:
        print(f"{day}: accepted")
        print(report.to_string(index=False))
```

```bash
python run.py
```

```text
2026-03-01: accepted
   tea  orders  packs  total
 assam       1      1    3.0
sencha       2      5   22.5
2026-03-02: rejected
column                               check failure_case  index
 order                    field_uniqueness            6      2
 order                    field_uniqueness            6      3
   tea isin(['sencha', 'assam', 'oolong'])       coffee      1
 packs                    in_range(1, 100)           -1      2
 price                     greater_than(0)          0.0      3
```

The first day is cleaned and computed. The second is rejected, and the table shows which column, which rule and in which row was violated. Without the check there would be a report with coffee and negative sales.

## Tests

```python
import pandas as pd
import pandera.errors
import pytest
from pandas.testing import assert_frame_equal

from pipeline import check, clean, summarize


def orders(**changes) -> pd.DataFrame:
    """One right row; a test changes only what it is about."""
    row = {"order": 1, "date": pd.Timestamp("2026-03-01").as_unit("us"), "tea": "sencha", "packs": 2, "price": 4.5}
    return pd.DataFrame([row | changes])


def test_names_are_cleaned():
    assert clean(orders(tea="  Sencha "))["tea"].tolist() == ["sencha"]


def test_input_is_not_changed():
    raw = orders(tea=" Sencha")
    clean(raw)
    assert raw["tea"].tolist() == [" Sencha"]


@pytest.mark.parametrize("change", [{"packs": 0}, {"packs": 101}, {"price": 0.0}, {"tea": "coffee"}])
def test_wrong_rows_are_rejected(change):
    with pytest.raises(pandera.errors.SchemaErrors):
        check(orders(**change))


def test_summary():
    table = pd.concat([orders(), orders(order=2, packs=1), orders(order=3, tea="assam", packs=4, price=3.0)])
    expected = pd.DataFrame({"tea": ["assam", "sencha"], "orders": [1, 2], "packs": [4, 3], "total": [12.0, 13.5]})
    assert_frame_equal(summarize(table), expected)


def test_empty_day():
    assert summarize(orders().head(0)).empty
```

```bash
python -m pytest -q test_pipeline.py
```

```text
........                                                                 [100%]
8 passed in 2.34s
```

- `orders()` gives one right row; a test changes what it is about. The reason for a failure is visible at once.
- `assert_frame_equal` compares values, types and column names and shows the difference.
- An empty day is a case too, and it must not fail.

## When to use

| Criterion | pandera | `assert` checks | Great Expectations | Pydantic |
|---|---|---|---|---|
| unit | a table | anything | a data set | one record |
| all errors at once | yes | no | yes | within one record |
| a report for people | a table of errors | no | HTML | no |
| setup | little | none | a lot | little |

## Try it yourself

<details>
<summary>Remove `check` from `run.py`.</summary>


The second day is computed without errors: coffee appears, and assam has one pack and a negative revenue.


</details>

<details>
<summary>Add a column `discount` to the file.</summary>


`strict=True` rejects the file. Then it is a decision: add the column to the schema or ask the source to remove it.


</details>

## Beginner mistakes

- ❌ Notebook cells run in a random order → ✅ functions and one run.
- ❌ Checking by eye → ✅ a schema.
- ❌ A test on a large real file → ✅ two or three rows created in the test.
- ❌ `except: pass` → ✅ a stop with a message.

## Summary

- Pure functions are easy to check and rearrange.
- A schema is a written agreement with the source.
- An error must be loud.

**Next:** the track is complete. It continues in [data quality](../../../data-engineering/modules/10-data-quality/overview.en.md) and [machine learning](../../../machine-learning/overview.en.md).

## Related materials

- [Cleaning data](../05-cleaning/overview.en.md)
- [Data pipelines](../../../data-engineering/modules/01-data-pipelines/overview.en.md)
- [Data quality](../../../data-engineering/modules/10-data-quality/overview.en.md)
- [ML in production](../../../machine-learning/modules/12-ml-in-production/overview.en.md)

## Sources

- [pandera: DataFrameSchema](https://pandera.readthedocs.io/en/stable/dataframe_schemas.html)
- [pandas: testing](https://pandas.pydata.org/docs/reference/testing.html)
