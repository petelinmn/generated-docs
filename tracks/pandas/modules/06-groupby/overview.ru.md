---
title: "06 · Группировки"
lang: ru
track: pandas
kind: module
doc: overview
slug: 06-groupby
part: 2
levels: [1, 2, 3, 4]
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Группировки

🌐 **Русский** · [English](overview.en.md)

> `groupby` делит таблицу на группы по ключу, считает по каждой и собирает результат.

## Коротко

Модуль разбирает агрегаты, `agg` с именованными результатами, сводные таблицы, `transform` и `filter`.

## Ключевые идеи

- Разделить, применить, объединить.
- Агрегат даёт строку на группу.
- `transform` возвращает значения по числу исходных строк.
- `pivot_table` раскладывает один ключ по строкам, другой по столбцам.
- Встроенные агрегаты быстрее своих функций в `apply`.

## Минимальный пример

```python
import pandas as pd

sales = pd.DataFrame(
    {
        "month": ["jan", "jan", "jan", "feb", "feb", "feb"],
        "city": ["Moscow", "Kazan", "Moscow", "Moscow", "Kazan", "Kazan"],
        "product": ["sencha", "sencha", "assam", "sencha", "assam", "assam"],
        "quantity": [5, 2, 4, 7, 3, 1],
        "revenue": [2250, 900, 1200, 3150, 900, 300],
    }
)
```

```python
from data import sales

print(sales.groupby("product")["revenue"].sum())
print(sales.groupby(["city", "product"], as_index=False)["quantity"].sum())
report = sales.groupby("city").agg(
    orders=("revenue", "size"),
    revenue=("revenue", "sum"),
    biggest=("quantity", "max"),
    products=("product", "nunique"),
)
print(report)
for city, part in sales.groupby("city"):
    print(city, part["quantity"].tolist())
```

```bash
python group.py
```

```text
product
assam     2400
sencha    6300
Name: revenue, dtype: int64
     city product  quantity
0   Kazan   assam         4
1   Kazan  sencha         2
2  Moscow   assam         4
3  Moscow  sencha        12
        orders  revenue  biggest  products
city                                      
Kazan        3     2100        3         2
Moscow       3     6600        7         2
Kazan [2, 3, 1]
Moscow [5, 4, 7]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| итог по группе | `agg`, `sum` |
| итог рядом с каждой строкой | `transform` |
| таблица «строки × столбцы» | `pivot_table` |
| данные в базе и не помещаются в память | `GROUP BY` в SQL |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `groupby`, агрегаты, `agg`, сводные таблицы |
| [2. Продвинутая теория](advanced.ru.md) | `transform`, `filter`, доли, накопительные итоги |
| [3. Экспертная теория](expert.ru.md) | `apply`, категории и пропуски в ключах, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 06-groupby level 5` |
| 6. Тесты | пока не создан — `/learn pandas 06-groupby level 6` |

## Связанные материалы

- [Очистка данных](../05-cleaning/overview.ru.md)
- [Агрегация в SQL](../../../sql/modules/04-aggregation/overview.ru.md)
- [Оконные функции](../../../sql/modules/08-window-functions/overview.ru.md)
- [07 · Соединения и форма таблиц (pandas)](../07-joins-and-reshaping/overview.ru.md)
- [08 · Временные ряды (pandas)](../08-time-series/overview.ru.md)
- [09 · Визуализация (pandas)](../09-visualization/overview.ru.md)
