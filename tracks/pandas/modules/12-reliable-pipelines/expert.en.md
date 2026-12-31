---
title: "12 · Reliable pipelines: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Reliable pipelines: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## A schema as a type

```python
import pandas as pd
import pandera.pandas as pa
from pandera.typing import DataFrame, Series


class Orders(pa.DataFrameModel):
    packs: Series[int] = pa.Field(ge=1)
    price: Series[float] = pa.Field(gt=0)

    class Config:
        coerce = True

    @pa.dataframe_check
    def reasonable_total(cls, table):
        return table["packs"] * table["price"] < 1000


@pa.check_types
def revenue(orders: DataFrame[Orders]) -> float:
    return float((orders["packs"] * orders["price"]).sum())


print(revenue(pd.DataFrame({"packs": ["2", "3"], "price": [4.5, 3]})))
try:
    revenue(pd.DataFrame({"packs": [100], "price": [50.0]}))
except pa.errors.SchemaError as error:
    print("rejected:", error.check.name)
```

```bash
python model.py
```

```text
18.0
rejected: reasonable_total
```

The class reads like a description of a table and is checked at the entrance of a function. `coerce=True` converts types: convenient, but `"2"` instead of `2` passes unnoticed. `dataframe_check` compares several columns.

## A right schema, a wrong meaning

The source began to send cents instead of euros. All numbers are positive, the schema is content. A comparison with the previous days helps:

```python
import pandas as pd

history = pd.DataFrame({"rows": [980, 1010, 1005, 990, 1020], "mean_price": [4.4, 4.5, 4.7, 4.6, 4.3]})
today = pd.Series({"rows": 1003, "mean_price": 450.0})  # the source began to send cents

middle = history.median()
spread = (history - middle).abs().median() * 1.48
distance = ((today - middle).abs() / spread).round(1)
print(distance.to_dict())
print("suspicious:", distance[distance > 5].index.tolist())
```

```bash
python drift.py
```

```text
{'rows': 0.1, 'mean_price': 3010.1}
suspicious: ['mean_price']
```

A median and a median deviation are taken instead of a mean: one past outlier does not spoil them. The threshold is chosen so that people do not stop looking at false alarms.

## Reproducibility

| What changes | How to pin it |
|---|---|
| library versions | a lock file (`uv.lock`, `requirements.txt` with exact versions) |
| randomness | `np.random.default_rng(seed)` |
| the order of rows | sorting by a unique key |
| "today" | the date is a parameter of the run |
| source data | an immutable copy of the raw file |
| code | the commit number in the log and the result |

## Observation

Write into the log of every run: the date of the data, rows read, rejected and written, the time of a step, the version of the code. Watch the freshness separately: a crashed pipeline is silent, and the report shows yesterday.

## Gotchas

- `assert_frame_equal` compares fractions with a tolerance by default; `check_exact=True` turns it off.
- `dt.date.today()` inside a calculation prevents recomputing a past day.
- `coerce` hides a change of a type in the source.
- Repeats: `drop_duplicates()` removes only fully equal rows.
- `os.replace` is atomic within one disk; S3 has no renaming, there a new key is written and a pointer is changed.
- `assert` in production code disappears with `python -O`.

## Interview questions

<details>
<summary>What do you check in input data?</summary>


Columns, types, missing values, uniqueness, limits, relations and volume.


</details>

<details>
<summary>What is an idempotent pipeline?</summary>


A repeated run gives the same state.


</details>

<details>
<summary>How do you write a file atomically?</summary>


A temporary file and `os.replace`.


</details>

<details>
<summary>Stop or put bad rows aside?</summary>


It depends on the price of an error; put aside with a limit and a report.


</details>

<details>
<summary>How do you test transformations?</summary>


Small tables in the test, `assert_frame_equal`, properties.


</details>

<details>
<summary>How do you catch a change of units?</summary>


Compare the distribution with history.


</details>

<details>
<summary>Why is the date a parameter?</summary>


Otherwise the past cannot be recomputed.


</details>

<details>
<summary>Why keep the raw file?</summary>


To fix an error in the code and recompute without the source.


</details>

<details>
<summary>What do you put into the log?</summary>


The numbers of rows at every step, the version of the code, the date of the data.


</details>

<details>
<summary>What is bad about a notebook in production?</summary>


The order of cells, hidden state, hard to check and compare.


</details>

## Code review checklist

- Steps are functions without side effects.
- The input and output are checked with a schema.
- A repeated run is safe.
- The number of rejected rows is visible.
- There are tests for an empty table and missing values.
- The date and paths are parameters.

## Related materials

- [Cleaning data](../05-cleaning/overview.en.md)
- [Data pipelines](../../../data-engineering/modules/01-data-pipelines/overview.en.md)
- [Data quality](../../../data-engineering/modules/10-data-quality/overview.en.md)
- [ML in production](../../../machine-learning/modules/12-ml-in-production/overview.en.md)

## Sources

- [pandera: DataFrame models](https://pandera.readthedocs.io/en/stable/dataframe_models.html)
- [assert_frame_equal](https://pandas.pydata.org/docs/reference/api/pandas.testing.assert_frame_equal.html)
