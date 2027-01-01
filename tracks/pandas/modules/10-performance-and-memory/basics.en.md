---
title: "10 · Performance and memory: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Performance and memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [NumPy arrays](../01-numpy-arrays/basics.en.md), [loading data](../03-loading-data/basics.en.md) · **Time:** ~1 h

## What this module is about

A report for a day was computed instantly, for a year it takes ten minutes, and the laptop complains about memory. Most often a new computer is not needed. By the end of the module the reader can:

- find the slow place with a measurement;
- replace a loop with an operation on a column;
- make a table several times smaller with types.

## Model: a conveyor and a porter

A column in memory is a belt of equal boxes. NumPy and Arrow process the whole belt with a ready machine. A `for` loop is a porter: takes a box, unpacks it into a Python object, thinks what to do with it, packs it and goes for the next. The work itself is small, all the price is in the walking. The **type** of a column is the size of the box: a number from 1 to 19 does not need eight bytes.

```mermaid
flowchart LR
  M[measure] --> Q{what is slow?}
  Q -->|loop or apply| V[columns at once]
  Q -->|memory| T[narrow types, fewer columns]
  Q -->|reading| P[Parquet]
```

## Setup

```bash
python -m pip install pandas pyarrow
```

The file `data.py` creates a million sales in two formats:

```python
import numpy as np
import pandas as pd

rng = np.random.default_rng(1)
n = 1_000_000
sales = pd.DataFrame({
    "tea": rng.choice(["sencha", "assam", "oolong", "matcha"], n),
    "city": rng.choice(["Riga", "Porto", "Turin"], n),
    "packs": rng.integers(1, 20, n),
    "price": rng.integers(300, 900, n).astype(float),
})
sales.to_parquet("sales.parquet")
sales.to_csv("sales.csv", index=False)
```

## Loops and columns

```python
import time

import numpy as np
import pandas as pd

sales = pd.read_parquet("sales.parquet")


def measure(title, function, rows):
    started = time.perf_counter()
    function(sales.head(rows))
    spent = (time.perf_counter() - started) * 1e9 / rows
    print(f"{title:10} {spent:8.1f} ns per row")


def total(row):
    return row["packs"] * row["price"] * (0.9 if row["packs"] >= 10 else 1)


measure("iterrows", lambda t: [total(row) for _, row in t.iterrows()], 20_000)
measure("apply", lambda t: t.apply(total, axis=1), 20_000)
measure("itertuples", lambda t: [r.packs * r.price * (0.9 if r.packs >= 10 else 1) for r in t.itertuples()], 200_000)
measure("vectors", lambda t: t["packs"] * t["price"] * np.where(t["packs"] >= 10, 0.9, 1), 1_000_000)
```

```bash
python loops.py
```

```text
iterrows    29681.7 ns per row
apply        9792.8 ns per row
itertuples   3300.7 ns per row
vectors        14.8 ns per row
```

Walkthrough:

- `iterrows` creates a `Series` for every row, the worst way.
- `apply(axis=1)` looks modern, but inside there is the same loop.
- `np.where` chooses the multiplier for the whole column at once.
- The numbers are per row: fewer rows were taken for the slow ways.

The numbers depend on the computer, the order does not.

## Memory

```python
import pandas as pd

sales = pd.read_parquet("sales.parquet")


def megabytes(frame):
    return (frame.memory_usage(deep=True, index=False) / 1e6).round(1).to_dict()


print("before:", megabytes(sales), sales.dtypes.astype(str).to_dict())
small = sales.assign(
    tea=sales["tea"].astype("category"),
    city=sales["city"].astype("category"),
    packs=pd.to_numeric(sales["packs"], downcast="integer"),
    price=sales["price"].astype("float32"),
)
print("after: ", megabytes(small), small.dtypes.astype(str).to_dict())
```

```bash
python data.py
python memory.py
```

```text
before: {'tea': 13.8, 'city': 12.7, 'packs': 8.0, 'price': 8.0} {'tea': 'str', 'city': 'str', 'packs': 'int64', 'price': 'float64'}
after:  {'tea': 1.0, 'city': 1.0, 'packs': 1.0, 'price': 4.0} {'tea': 'category', 'city': 'category', 'packs': 'int8', 'price': 'float32'}
```

- `memory_usage(deep=True)` shows the real size, together with the text.
- `category` stores every name once, and short numbers in the rows.
- `downcast` chose the smallest whole type.
- `float32` is half the size but keeps about seven significant digits: it does not suit money.

## Reading

```python
import os
import time

import pandas as pd


def measure(title, function):
    started = time.perf_counter()
    result = function()
    print(f"{title:28} {time.perf_counter() - started:5.2f} s", result)


print("csv", os.path.getsize("sales.csv") // 1_000_000, "MB, parquet", os.path.getsize("sales.parquet") // 1_000_000, "MB")
measure("read_csv", lambda: pd.read_csv("sales.csv").shape)
measure("read_csv, engine=pyarrow", lambda: pd.read_csv("sales.csv", engine="pyarrow").shape)
measure("read_parquet", lambda: pd.read_parquet("sales.parquet").shape)
measure("read_parquet, two columns", lambda: pd.read_parquet("sales.parquet", columns=["tea", "packs"]).shape)
measure("read_parquet with a filter", lambda: pd.read_parquet("sales.parquet", filters=[("packs", ">=", 18)]).shape)
```

```bash
python read.py
```

```text
csv 21 MB, parquet 2 MB
read_csv                      0.08 s (1000000, 4)
read_csv, engine=pyarrow      0.05 s (1000000, 4)
read_parquet                  0.09 s (1000000, 4)
read_parquet, two columns     0.03 s (1000000, 2)
read_parquet with a filter    0.04 s (105395, 4)
```

- Parquet is compressed and keeps types: no need to guess what is a number and what is a date.
- It is laid out by columns, so two columns are read faster than four.
- `filters` drops rows during reading.

## When to use

| Criterion | Columns | `itertuples` | `apply(axis=1)` | Numba |
|---|---|---|---|---|
| speed | high | low | very low | high |
| complex step-by-step logic | hard | yes | yes | yes |
| a new dependency | no | no | no | yes |

## Try it yourself

<details>
<summary>Read the CSV with `dtype={"tea": "category", "city": "category"}`.</summary>


The table takes less at once: wide columns are not created at all.


</details>

<details>
<summary>Measure `sales["packs"].apply(lambda p: p * 2)` and `sales["packs"] * 2`.</summary>


The first is tens of times slower: the function is called a million times.


</details>

## Beginner mistakes

- ❌ Speeding up at random → ✅ `time.perf_counter()` or `%timeit`.
- ❌ `iterrows` for calculations → ✅ operations on columns.
- ❌ Adding rows to a table one by one → ✅ a list of dictionaries and one table.
- ❌ Reading all hundred columns → ✅ `columns=[...]`.

## Summary

- The price of a loop is unpacking every row.
- Types reduce memory several times.
- Parquet is better than CSV for intermediate files.

**Next:** a library that rearranges the steps itself and uses all cores: [module 11](../11-polars/overview.en.md).

## Related materials

- [NumPy arrays](../01-numpy-arrays/overview.en.md)
- [Loading and saving](../03-loading-data/overview.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)
- [File formats](../../../data-engineering/modules/02-file-formats/overview.en.md)

## Sources

- [Enhancing performance](https://pandas.pydata.org/docs/user_guide/enhancingperf.html)
- [Scaling to large datasets](https://pandas.pydata.org/docs/user_guide/scale.html)
