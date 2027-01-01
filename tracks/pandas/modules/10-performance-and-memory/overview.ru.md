---
title: "10 · Производительность и память"
lang: ru
track: pandas
kind: module
doc: overview
slug: 10-performance-and-memory
part: 3
levels: [1, 2, 3, 4]
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Производительность и память

🌐 **Русский** · [English](overview.en.md)

> Медленный pandas — это обычно Python, который ходит по строкам. Вторая причина — лишняя память: текст и числа шире, чем нужно.

## Коротко

Модуль ускоряет обработку миллиона продаж: векторы вместо циклов, узкие типы, Parquet и чтение по частям.

## Ключевые идеи

- Сначала измерить, потом менять.
- Операции над столбцами в сотни раз быстрее циклов.
- Повторяющийся текст — `category`.
- Parquet хранит типы и читает только нужные столбцы.
- Файл больше памяти обрабатывают порциями или другим инструментом.

## Минимальный пример

Файлы описаны в [базовой теории](basics.ru.md):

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

## Когда использовать и когда нет

| Размер | Инструмент |
|---|---|
| до сотен мегабайт | pandas как есть |
| до размера памяти | типы, Parquet, нужные столбцы |
| больше памяти | порции, [Polars](../../overview.ru.md), DuckDB |
| много машин | [Spark](../../../data-engineering/modules/07-distributed-processing/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | циклы и столбцы, узкие типы, Parquet |
| [2. Продвинутая теория](advanced.ru.md) | чтение порциями, сборка таблицы, замена `apply` |
| [3. Экспертная теория](expert.ru.md) | ловушки типов, устройство памяти, профилирование, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 10-performance-and-memory level 5` |
| 6. Тесты | пока не создан — `/learn pandas 10-performance-and-memory level 6` |

## Связанные материалы

- [Массивы NumPy](../01-numpy-arrays/overview.ru.md)
- [Загрузка и сохранение](../03-loading-data/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Форматы файлов](../../../data-engineering/modules/02-file-formats/overview.ru.md)
- [11 · Производительность (NumPy)](../../../numpy/modules/11-performance/overview.ru.md)
