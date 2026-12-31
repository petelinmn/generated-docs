---
title: "10 · Производительность и память: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Производительность и память: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [группировки](../06-groupby/basics.ru.md) · **Время:** ~1 ч

## Файл больше памяти

```python
import tracemalloc

import pandas as pd


def whole():
    return pd.read_csv("sales.csv").groupby("tea")["packs"].sum()


def portions():
    parts = [part.groupby("tea")["packs"].sum() for part in pd.read_csv("sales.csv", chunksize=100_000)]
    return pd.concat(parts).groupby("tea").sum()


results = []
for function in (whole, portions):
    tracemalloc.start()
    results.append(function())
    print(f"{function.__name__:9} peak {tracemalloc.get_traced_memory()[1] / 1e6:6.1f} MB")
    tracemalloc.stop()
print("equal:", results[0].equals(results[1]))
```

```bash
python chunks.py
```

```text
whole     peak   32.5 MB
portions  peak    3.5 MB
equal: True
```

Каждая порция сворачивается сразу, в памяти остаются только итоги. Сумма, число, минимум и максимум складываются из частей. Среднее — нет: храните сумму и количество. Медиану и число уникальных значений так точно не посчитать.

## Таблица, которая растёт по строке

```python
import time

import pandas as pd

rows = [{"n": n, "tea": "sencha"} for n in range(2000)]

started = time.perf_counter()
table = pd.DataFrame(columns=["n", "tea"])
for row in rows:
    table.loc[len(table)] = row
print(f"row by row: {time.perf_counter() - started:.2f} s, type of n: {table['n'].dtype}")

started = time.perf_counter()
table = pd.DataFrame(rows)
print(f"from a list: {time.perf_counter() - started:.3f} s, type of n: {table['n'].dtype}")
```

```bash
python grow.py
```

```text
row by row: 3.79 s, type of n: int64
from a list: 0.002 s, type of n: int64
```

Каждое добавление проверяет индекс и копирует данные. То же с `concat` в цикле: общая работа растёт как квадрат числа шагов.

## Условия без `apply`

| Вместо | Возьмите |
|---|---|
| `if / else` | `np.where`, `Series.where` |
| нескольких `elif` | `np.select`, `Series.case_when`, `pd.cut` |
| словаря в функции | `Series.map(dict)` |
| разбора строк | `Series.str`, `str.extract` |
| работы с датами | `Series.dt` |
| функции на группу | встроенные агрегаты и `transform("sum")` |

## Связанные материалы

- [Массивы NumPy](../01-numpy-arrays/overview.ru.md)
- [Загрузка и сохранение](../03-loading-data/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Форматы файлов](../../../data-engineering/modules/02-file-formats/overview.ru.md)

## Источники

- [Iterating is slow: DataFrame.iterrows](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.iterrows.html)
- [Reading in chunks](https://pandas.pydata.org/docs/user_guide/io.html#iterating-through-files-chunk-by-chunk)
