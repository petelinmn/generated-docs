---
title: "03 · Загрузка и сохранение"
lang: ru
track: pandas
kind: module
doc: overview
slug: 03-loading-data
part: 1
levels: [1, 2, 3, 4]
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Загрузка и сохранение

🌐 **Русский** · [English](overview.en.md)

> Функции `read_*` превращают файл или запрос в `DataFrame`, методы `to_*` сохраняют обратно. Главное при загрузке — не дать библиотеке угадать типы неправильно.

## Коротко

Модуль про форматы CSV, JSON, Excel, Parquet и SQL: как читать, какие параметры задавать и что проверять после загрузки.

## Ключевые идеи

- CSV не хранит типы: их выводят при чтении.
- `sep`, `decimal`, `dtype`, `parse_dates`, `na_values` описывают формат явно.
- Parquet хранит типы и читает только нужные столбцы.
- `index=False` не даёт индексу стать лишним столбцом.
- Большие файлы читают порциями.

## Минимальный пример

```python
from io import StringIO

import pandas as pd

raw = """date;product;price;qty
2026-01-05;Sencha;500,50;3
2026-01-06;Assam;400,00;
2026-01-06;Gyokuro;n/a;1
"""

naive = pd.read_csv(StringIO(raw))
print(naive.shape, list(naive.columns)[:2])

sales = pd.read_csv(StringIO(raw), sep=";", decimal=",", parse_dates=["date"], na_values=["n/a"])
print(sales)
print(sales.dtypes)
```

```text
(3, 1) ['date;product;price;qty']
        date  product  price  qty
0 2026-01-05   Sencha  500.5  3.0
1 2026-01-06    Assam  400.0  NaN
2 2026-01-06  Gyokuro    NaN  1.0
date       datetime64[us]
product               str
price             float64
qty               float64
dtype: object
```

## Когда использовать и когда нет

| Задача | Формат |
|---|---|
| обмен с людьми и любыми программами | CSV |
| хранение между шагами обработки | Parquet |
| отчёт для бизнеса | Excel |
| данные уже в базе | SQL |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `read_csv`, `to_csv`, JSON, Excel, первый осмотр данных |
| [2. Продвинутая теория](advanced.ru.md) | параметры чтения, Parquet, SQL, чтение порциями |
| [3. Экспертная теория](expert.ru.md) | вывод типов, форматы, ошибки и подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 03-loading-data level 5` |
| 6. Тесты | пока не создан — `/learn pandas 03-loading-data level 6` |

## Связанные материалы

- [02 · Series и DataFrame](../02-series-and-dataframe/overview.ru.md)
- [Файлы и ввод-вывод](../../../python/modules/11-files-and-io/overview.ru.md)
- [Трек SQLAlchemy](../../../sqlalchemy/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [10 · Производительность и память (pandas)](../10-performance-and-memory/overview.ru.md)
