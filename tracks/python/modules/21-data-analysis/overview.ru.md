---
title: "Анализ данных"
lang: ru
track: python
kind: module
doc: overview
slug: 21-data-analysis
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-11
---

# Анализ данных

🌐 **Русский** · [English](overview.en.md)

> Анализ табличных данных в Python: массивы NumPy, `DataFrame` в pandas и Polars — чтение, фильтрация, группировка, соединения, даты и производительность.

## Коротко

**NumPy** даёт быстрые однотипные массивы и векторные операции — фундамент всего научного стека. **pandas** добавляет таблицы (`DataFrame`) с индексом, типами столбцов, группировкой, соединениями и временными рядами. **Polars** — более новая библиотека на Rust с API выражений, многопоточностью и ленивыми оптимизируемыми запросами. Общий принцип: работать столбцами целиком, а не циклами по строкам.

## Ключевые идеи

- Векторные операции вместо циклов Python.
- `DataFrame` = столбцы со своими типами + индекс строк (в pandas).
- Выборка: `loc` по меткам, `iloc` по позициям, маски для фильтров.
- `groupby` → агрегации; `merge` → соединения; `pivot_table` → сводные таблицы.
- pandas 3: Copy-on-Write всегда, строковый тип `str` по умолчанию.
- Polars: выражения `pl.col(...)`, ленивый режим `scan_*` + `collect()`.

## Минимальный пример

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["revenue"] = df["qty"] * df["price"]
print(df.groupby("product")["revenue"].sum())
print(df.groupby(["region", "product"]).agg(orders=("qty", "size"), qty=("qty", "sum"), avg_price=("price", "mean")))
```

```text
product
book    84.0
cup     66.0
pen     46.6
Name: revenue, dtype: float64
                orders  qty  avg_price
region product                        
north  book          1    5      12.00
       cup           1    3       6.00
       pen           2   17       1.55
south  book          1    2      12.00
       cup           1    8       6.00
       pen           2   13       1.55
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Численные расчёты, матрицы | NumPy |
| Исследование данных, отчёты, Jupyter | pandas (самая большая экосистема) |
| Большие файлы, скорость, конвейеры обработки | Polars (ленивый режим) |
| Данные больше памяти | Polars streaming, DuckDB, Dask, Spark |
| Транзакционные данные приложения | БД ([20](../20-databases/overview.ru.md)) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | массивы NumPy и векторизация, `Series` и `DataFrame` в pandas: чтение, выборка, фильтры, группировка; первые шаги в Polars |
| [2. Продвинутая теория](advanced.ru.md) | соединения и сводные таблицы, пропуски, даты и `resample`, цепочки методов, ленивые запросы Polars, форматы файлов |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [18 · Производительность](../18-performance/overview.ru.md), [20 · Работа с БД](../20-databases/overview.ru.md)
- Связанные треки: [PostgreSQL](../../../postgresql/overview.ru.md)
- Аналоги: [C#: LINQ](../../../csharp/modules/07-linq/overview.ru.md) — запросы к коллекциям в похожем стиле
- [clickhouse-connect — клиент ClickHouse для Python](../../../clickhouse/libraries/clickhouse-connect/overview.ru.md)
- [02 · Series и DataFrame (pandas)](../../../pandas/modules/02-series-and-dataframe/overview.ru.md)
- [09 · Визуализация (pandas)](../../../pandas/modules/09-visualization/overview.ru.md)
- [01 · Массивы (NumPy)](../../../numpy/modules/01-arrays/overview.ru.md)
