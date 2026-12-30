---
title: "03 · Загрузка и сохранение: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Загрузка и сохранение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-series-and-dataframe/basics.ru.md); [файлы в Python](../../../python/modules/11-files-and-io/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Выгрузка продаж «Лавки чая» приходит файлом: разделитель — точка с запятой, дроби через запятую, пропуски обозначены как попало. Если прочитать её без настроек, числа станут строками, а столбцы склеятся. К концу модуля читатель умеет:

- читать и сохранять CSV, JSON и Excel;
- описывать особенности файла параметрами;
- проверять, что загрузилось.

## Модель: приёмка товара

Файл — это поставка без гарантии: прежде чем пустить данные дальше, их распаковывают по описи (`sep`, `decimal`, типы) и сверяют (`shape`, `dtypes`, пропуски). **Вывод типов** (type inference) — догадка pandas о типе столбца по содержимому.

```mermaid
flowchart LR
  F["file"] -->|"read_csv + options"| D["DataFrame"] --> C["check shape, dtypes, NaN"] --> P["processing"] -->|"to_*"| O["result file"]
```

## Подготовка

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "pandas==3.1.*" openpyxl pyarrow
```

`openpyxl` нужен для Excel, `pyarrow` — для Parquet.

## Чтение CSV

`StringIO` позволяет передать текст вместо файла; с путём всё то же.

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

Разбор:

- Без `sep=";"` строка разрезана по запятым: получилась бессмыслица.
- `decimal=","` превратил `500,50` в число.
- `parse_dates` дал столбец дат.
- `n/a` и пустое поле стали пропусками; из-за них `qty` — дробный столбец.

## Сохранение

```python
from pathlib import Path

import pandas as pd

df = pd.DataFrame({"product": ["Sencha", "Assam"], "price": [500, 400]})

df.to_csv("sales.csv", index=False, encoding="utf-8")
print(Path("sales.csv").read_text(encoding="utf-8"))
df.to_csv("indexed.csv")
print(list(pd.read_csv("indexed.csv").columns))

df.to_json("sales.json", orient="records")
print(Path("sales.json").read_text())
print(pd.read_json("sales.json").equals(df))

with pd.ExcelWriter("sales.xlsx") as writer:
    df.to_excel(writer, sheet_name="january", index=False)
    df.head(1).to_excel(writer, sheet_name="february", index=False)
book = pd.read_excel("sales.xlsx", sheet_name=None)
print({name: frame.shape for name, frame in book.items()})
```

```text
product,price
Sencha,500
Assam,400

['Unnamed: 0', 'product', 'price']
[{"product":"Sencha","price":500},{"product":"Assam","price":400}]
True
{'january': (2, 2), 'february': (1, 2)}
```

- `index=False`: иначе при следующем чтении появится столбец `Unnamed: 0`.
- `orient="records"` — список объектов, привычный для API.
- `sheet_name=None` читает все листы в словарь.

## Когда использовать

**CSV подходит:** простой обмен. **Не подходит:** хранение типов, вложенных структур и больших объёмов.

| Формат | Типы | Читается человеком | Размер |
|---|---|---|---|
| CSV | нет | да | большой |
| JSON | частично | да | большой |
| Excel | частично | в редакторе | средний |
| Parquet | да | нет | малый |

## Попробуйте сами

<details>
<summary>Что изменится, если убрать `na_values=["n/a"]`?</summary>


Ничего: `n/a` входит в список обозначений пропуска по умолчанию. Параметр нужен для своих обозначений, например `-` или `нет`.


</details>

<details>
<summary>Что вернёт `pd.read_csv("sales.csv", usecols=["price"])`?</summary>


Таблицу из одного столбца `price`.


</details>

## Ошибки новичка

- ❌ Не проверять `dtypes` после чтения → ✅ проверять сразу.
- ❌ Сохранять с индексом по умолчанию → ✅ `index=False`, если индекс не несёт смысла.
- ❌ Не задавать кодировку → ✅ `encoding="utf-8"` и знать, в чём файл.
- ❌ Читать идентификаторы числами → ✅ `dtype={"id": "str"}`.

## Итоги

- `read_csv` настраивается под файл, а не наоборот.
- После загрузки проверяют форму, типы и пропуски.
- Индекс сохраняют только осмысленный.

**Дальше:** данные загружены, нужно выбирать из них нужное — модуль 04 в [дорожной карте](../../overview.ru.md).

## Связанные материалы

- [02 · Series и DataFrame](../02-series-and-dataframe/overview.ru.md)
- [Файлы и ввод-вывод](../../../python/modules/11-files-and-io/overview.ru.md)
- [Трек SQLAlchemy](../../../sqlalchemy/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)

## Источники

- [IO tools](https://pandas.pydata.org/docs/user_guide/io.html)
- [pandas.read_csv](https://pandas.pydata.org/docs/reference/api/pandas.read_csv.html)
