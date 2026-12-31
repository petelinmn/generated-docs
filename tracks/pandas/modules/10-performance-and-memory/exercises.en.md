---
title: "Exercises: 10 · Performance and memory"
lang: en
track: pandas
kind: module
doc: exercises
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · Performance and memory

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. `data.py` creates the file `sales.parquet`.

## 1. The size of an order

**Task:** split sales into `small` (up to 5), `medium` (up to 12) and `large` without `apply` and compare the time.

<details>
<summary>Hint</summary>


`pd.cut` with `right=False`.


</details>

<details>
<summary>Solution</summary>


```python
import time

import numpy as np
import pandas as pd

sales = pd.read_parquet("sales.parquet")
sizes = {"small": 0, "medium": 5, "large": 12}


def by_apply(frame):
    return frame["packs"].apply(lambda p: "large" if p >= 12 else "medium" if p >= 5 else "small")


def by_cut(frame):
    return pd.cut(frame["packs"], [0, 5, 12, np.inf], right=False, labels=["small", "medium", "large"])


for function in (by_apply, by_cut):
    started = time.perf_counter()
    result = function(sales)
    print(f"{function.__name__}: {(time.perf_counter() - started) * 1000:.0f} ms", result.value_counts().sort_index().to_dict())
```

```bash
python ex.py
```

```text
by_apply: 209 ms {'large': 421215, 'medium': 367882, 'small': 210903}
by_cut: 36 ms {'small': 210903, 'medium': 367882, 'large': 421215}
```


</details>

## 2. A mean by portions

**Task:** compute the average price by tea reading the CSV in parts.

<details>
<summary>Solution</summary>


```python
parts = [p.groupby("tea")["price"].agg(["sum", "count"]) for p in pd.read_csv("sales.csv", chunksize=100_000)]
total = pd.concat(parts).groupby("tea").sum()
print(total["sum"] / total["count"])
```


</details>

## 3. Shrink any table

**Task:** the function `shrink(frame)` chooses types itself without losing data.

<details>
<summary>Solution</summary>


```python
def shrink(frame):
    result = {}
    for name, column in frame.items():
        if pd.api.types.is_integer_dtype(column):
            result[name] = pd.to_numeric(column, downcast="integer")
        elif pd.api.types.is_string_dtype(column) and column.nunique() < len(column) / 2:
            result[name] = column.astype("category")
        else:
            result[name] = column  # floats stay: a loss of precision must be a conscious choice
    return pd.DataFrame(result)
```

Before adding narrow columns return to `int64`.


</details>
