---
title: "Exercises: 12 · Reliable pipelines"
lang: en
track: pandas
kind: module
doc: exercises
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · Reliable pipelines

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Check the output

**Task:** describe a schema of the report: tea is unique, the numbers are not negative.

<details>
<summary>Solution</summary>


```python
REPORT = pa.DataFrameSchema(
    {
        "tea": pa.Column(str, unique=True),
        "orders": pa.Column(int, pa.Check.ge(1)),
        "packs": pa.Column(int, pa.Check.ge(1)),
        "total": pa.Column(float, pa.Check.ge(0)),
    },
    strict=True,
)
```

Checking the output catches errors of your own code and not of the source.


</details>

## 2. A discount not larger than the total

**Task:** a rule over two columns: `discount <= packs * price`.

<details>
<summary>Hint</summary>


A table-level check: `checks=` of `DataFrameSchema`.


</details>

<details>
<summary>Solution</summary>


```python
RAW_WITH_DISCOUNT = pa.DataFrameSchema(
    {...},
    checks=pa.Check(lambda t: t["discount"] <= t["packs"] * t["price"], error="the discount is larger than the total"),
)
```

The function returns a `True/False` column, so the report has the row number.


</details>

## 3. Recompute a month

**Task:** describe how to fix an error in `summarize` if there are already reports for a month.

<details>
<summary>Solution</summary>


Fix the code and add a test for the case found. Run the pipeline for every day of the month from the saved raw files: the date is a parameter, the write replaces the file of the day, so the order and repeats do not matter. Compare the old and new reports and make sure that only the expected changed.


</details>
