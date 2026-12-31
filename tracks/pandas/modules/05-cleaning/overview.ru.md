---
title: "05 · Очистка данных"
lang: ru
track: pandas
kind: module
doc: overview
slug: 05-cleaning
part: 1
levels: [1, 2, 3, 4]
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Очистка данных

🌐 **Русский** · [English](overview.en.md)

> Настоящие данные приходят с пропусками, повторами и неверными типами. Очистка приводит их к виду, по которому можно считать.

## Коротко

Модуль разбирает осмотр таблицы, удаление дубликатов, работу со строками, преобразование типов и пропуски.

## Ключевые идеи

- Сначала осмотр: типы, пропуски, повторы, уникальные значения.
- Строки нормализуют через `str`.
- `errors="coerce"` превращает мусор в пропуск, а не в исключение.
- Пропуск — не ноль: агрегаты его пропускают.
- Что делать с пропуском, решает смысл данных.

## Минимальный пример

```python
import io

import pandas as pd

CSV = """order_id,product,price,quantity,ordered,city
1, Sencha ,450,2,2026-01-05,Moscow
2,assam,300 rub,1,2026-01-06,moscow
3,PUER,900,,2026-13-01,Kazan
3,PUER,900,,2026-13-01,Kazan
4,sencha,,3,2026-01-09,
5,Assam,300,1,2026-01-10,SPb
"""

raw = pd.read_csv(io.StringIO(CSV))
```

```python
import pandas as pd

from raw import raw

orders = raw.drop_duplicates().copy()
orders["product"] = orders["product"].str.strip().str.lower()
orders["city"] = orders["city"].str.title().replace({"Spb": "Saint Petersburg"}).fillna("unknown")
orders["price"] = pd.to_numeric(orders["price"].str.removesuffix(" rub"), errors="coerce")
orders["quantity"] = orders["quantity"].fillna(1).astype("int64")
orders["ordered"] = pd.to_datetime(orders["ordered"], format="%Y-%m-%d", errors="coerce")
```

```python
from clean import orders

print(orders.to_string(index=False))
print(orders.dtypes)
problems = orders[orders[["price", "ordered"]].isna().any(axis=1)]
print("to check:", problems["order_id"].tolist())
good = orders.dropna(subset=["price", "ordered"])
print("good rows:", len(good), "total:", (good["price"] * good["quantity"]).sum())
```

```bash
python show.py
```

```text
 order_id product  price  quantity    ordered             city
        1  sencha  450.0         2 2026-01-05           Moscow
        2   assam  300.0         1 2026-01-06           Moscow
        3    puer  900.0         1        NaT            Kazan
        4  sencha    NaN         3 2026-01-09          unknown
        5   assam  300.0         1 2026-01-10 Saint Petersburg
order_id             int64
product                str
price              float64
quantity             int64
ordered     datetime64[us]
city                   str
dtype: object
to check: [3, 4]
good rows: 3 total: 1500.0
```

## Когда использовать и когда нет

| Проблема | Средство |
|---|---|
| лишние пробелы и регистр | `str.strip`, `str.lower` |
| числа строками | `to_numeric` |
| повторы | `drop_duplicates` |
| пропуски | `fillna`, `dropna` или оставить |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пропуски, дубликаты, строки, преобразование типов |
| [2. Продвинутая теория](advanced.ru.md) | даты, категории, `replace` и `map`, проверки |
| [3. Экспертная теория](expert.ru.md) | `NaN` и `pd.NA`, строковый тип, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 05-cleaning level 5` |
| 6. Тесты | пока не создан — `/learn pandas 05-cleaning level 6` |

## Связанные материалы

- [Выбор и фильтрация](../04-selecting-and-filtering/overview.ru.md)
- [Группировки](../06-groupby/overview.ru.md)
- [Инженерия данных](../../../data-engineering/overview.ru.md)
- [12 · Надёжные конвейеры (pandas)](../12-reliable-pipelines/overview.ru.md)
