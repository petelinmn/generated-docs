---
title: "Упражнения: 10 · Производительность и память"
lang: ru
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

# Упражнения: 10 · Производительность и память

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `sales.parquet` создаёт `data.py`.

## 1. Размер заказа

**Задача:** разделите продажи на `small` (до 5), `medium` (до 12) и `large` без `apply` и сравните время.

<details>
<summary>Подсказка</summary>


`pd.cut` с `right=False`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Среднее по порциям

**Задача:** посчитайте среднюю цену по чаям, читая CSV частями.

<details>
<summary>Решение</summary>


```python
parts = [p.groupby("tea")["price"].agg(["sum", "count"]) for p in pd.read_csv("sales.csv", chunksize=100_000)]
total = pd.concat(parts).groupby("tea").sum()
print(total["sum"] / total["count"])
```


</details>

## 3. Уменьшить любую таблицу

**Задача:** функция `shrink(frame)` подбирает типы сама, не теряя данных.

<details>
<summary>Решение</summary>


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

Перед сложением узких столбцов верните `int64`.


</details>
