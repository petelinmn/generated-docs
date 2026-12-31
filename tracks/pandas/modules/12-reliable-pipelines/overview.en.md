---
title: "12 · Reliable pipelines"
lang: en
track: pandas
kind: module
doc: overview
slug: 12-reliable-pipelines
part: 3
levels: [1, 2, 3, 4]
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Reliable pipelines

🌐 [Русский](overview.ru.md) · **English**

> A pipeline is reliable if bad data stops it with a clear message and a repeated run gives the same result.

## In short

The module turns a notebook with a calculation into a pipeline: pure functions, a schema check, tests, quarantine and an atomic write.

## Key ideas

- A step is a function: a table in, a new table out.
- A schema checks the input before the calculations.
- A test builds a small table and changes one value in it.
- A repeated run replaces the result and does not add to it.
- A silent error is worse than a failed run.

## Minimal example

The file `pipeline.py` is in [the basics](basics.en.md):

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

## When to use it and when not

| Task | Approach |
|---|---|
| a one-off question | a notebook |
| a report every day | a pipeline with checks |
| dozens of dependent steps | [an orchestrator](../../../data-engineering/modules/05-orchestration/overview.en.md) |
| transformations inside a warehouse | [dbt](../../../data-engineering/modules/06-transformations-with-dbt/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | functions, a schema, tests |
| [2. Advanced](advanced.en.md) | quarantine, a repeatable write, properties |
| [3. Expert](expert.en.md) | a schema as a type, a comparison with history, reproducibility, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 12-reliable-pipelines level 5` |
| 6. Tests | not created yet — `/learn pandas 12-reliable-pipelines level 6` |

## Related materials

- [Cleaning data](../05-cleaning/overview.en.md)
- [Data pipelines](../../../data-engineering/modules/01-data-pipelines/overview.en.md)
- [Data quality](../../../data-engineering/modules/10-data-quality/overview.en.md)
- [ML in production](../../../machine-learning/modules/12-ml-in-production/overview.en.md)
