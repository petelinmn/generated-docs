---
title: "12 · Reliable pipelines: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Reliable pipelines: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Quarantine

Dropping a whole day because of one bad row is not always right:

```python
import pandera.errors

from pipeline import check, clean, read


def split(table):
    """Good rows go on, bad ones are put aside together with the reasons."""
    try:
        return check(table), None
    except pandera.errors.SchemaErrors as error:
        cases = error.failure_cases
        reasons = cases.dropna(subset="index").groupby("index")["check"].agg(", ".join)
        bad = table.loc[reasons.index].assign(reason=reasons)
        return check(table.drop(index=reasons.index)), bad


good, bad = split(clean(read("2026-03-02.csv")))
print(good.to_string(index=False))
print(bad.to_string(index=False))
share = len(bad) / (len(good) + len(bad))
print(f"rejected {share:.0%}:", "stop, the source is broken" if share > 0.2 else "go on")
```

```bash
python quarantine.py
```

```text
 order       date    tea  packs  price
     4 2026-03-02 sencha      2    4.5
 order       date    tea  packs  price                              reason
     5 2026-03-02 coffee      1    3.0 isin(['sencha', 'assam', 'oolong'])
     6 2026-03-02  assam     -1    3.0  field_uniqueness, in_range(1, 100)
     6 2026-03-02  assam      2    0.0   field_uniqueness, greater_than(0)
rejected 75%: stop, the source is broken
```

Bad rows are kept together with the reason: they will be fixed and loaded again. A limit is needed: when three quarters are rejected, the source is broken and not the rows. And the report must say how much was skipped.

## A write that can be repeated

```python
import os
from pathlib import Path

import pandas as pd

from pipeline import check, clean, read, summarize


def save(report: pd.DataFrame, folder: Path, day: str) -> Path:
    """Readers see either the old file or the new one, but never half a file."""
    target = folder / f"day={day}" / "report.parquet"
    target.parent.mkdir(parents=True, exist_ok=True)
    temporary = target.with_suffix(".tmp")
    report.to_parquet(temporary, index=False)
    os.replace(temporary, target)  # one atomic step
    return target


day = "2026-03-01"
report = summarize(check(clean(read(f"{day}.csv"))))
for _ in range(2):  # a repeated run replaces the day and does not add to it
    save(report, Path("reports"), day)
print(sorted(p.as_posix() for p in Path("reports").rglob("*.parquet")))
print(pd.read_parquet("reports").to_string(index=False))
```

```bash
python write.py
```

```text
['reports/day=2026-03-01/report.parquet']
   tea  orders  packs  total        day
 assam       1      1    3.0 2026-03-01
sencha       2      5   22.5 2026-03-01
```

- The file of a day is replaced as a whole: a repeat does not double the sales. This property is called **idempotency**.
- A temporary file is written first and then renamed. A reader does not see half a file even if the process crashed.
- The folder `day=2026-03-01` became a column when reading.

## Properties instead of examples

```python
import numpy as np
import pandas as pd

from pipeline import summarize


def random_orders(rng, size):
    return pd.DataFrame({
        "order": np.arange(size),
        "tea": rng.choice(["sencha", "assam", "oolong"], size),
        "packs": rng.integers(1, 100, size),
        "price": rng.integers(1, 900, size) / 100,
    })


def test_nothing_is_lost():
    for seed in range(50):
        table = random_orders(np.random.default_rng(seed), size=seed)
        report = summarize(table)
        assert report["orders"].sum() == len(table)
        assert report["packs"].sum() == table["packs"].sum()
        np.testing.assert_allclose(report["total"].sum(), (table["packs"] * table["price"]).sum())


def test_order_of_rows_does_not_matter():
    table = random_orders(np.random.default_rng(1), size=200)
    shuffled = table.sample(frac=1, random_state=2)
    pd.testing.assert_frame_equal(summarize(table), summarize(shuffled))
```

```bash
python -m pytest -q test_properties.py
```

```text
..                                                                       [100%]
2 passed in 4.58s
```

Examples check known cases, properties any case: the sum over groups equals the total, the order of rows has no effect. The seed of the generator is fixed, so the test is repeatable.

## Related materials

- [Cleaning data](../05-cleaning/overview.en.md)
- [Data pipelines](../../../data-engineering/modules/01-data-pipelines/overview.en.md)
- [Data quality](../../../data-engineering/modules/10-data-quality/overview.en.md)
- [ML in production](../../../machine-learning/modules/12-ml-in-production/overview.en.md)

## Sources

- [pandera: lazy validation](https://pandera.readthedocs.io/en/stable/lazy_validation.html)
- [Python: os.replace](https://docs.python.org/3/library/os.html#os.replace)
