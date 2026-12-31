---
title: "07 · Соединения и форма таблиц: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Соединения и форма таблиц: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Два признака в имени столбца

В файле столбцы `jan_packs`, `jan_revenue`: месяц и показатель склеены. Имя разрезают на два уровня, а потом один уровень опускают в строки:

```python
import pandas as pd

wide = pd.DataFrame({"tea": ["sencha", "assam"], "jan_packs": [5, 2], "jan_revenue": [2250, 600],
                     "feb_packs": [7, 3], "feb_revenue": [3150, 900]})
table = wide.set_index("tea")
table.columns = table.columns.str.split("_", expand=True).set_names(["month", "measure"])
print(table)
print()
long = table.stack("month").reset_index()
print(long)
```

```bash
python many.py
```

```text
month     jan           feb        
measure packs revenue packs revenue
tea                                
sencha      5    2250     7    3150
assam       2     600     3     900

measure     tea month  packs  revenue
0        sencha   jan      5     2250
1        sencha   feb      7     3150
2         assam   jan      2      600
3         assam   feb      3      900
```

`stack("month")` перенёс месяц в строки, показатели остались столбцами. `unstack` делает обратное.

## Цена, действовавшая на дату

```python
import pandas as pd

prices = pd.DataFrame({"since": pd.to_datetime(["2026-01-01", "2026-02-01"]), "price": [450, 500]})
orders = pd.DataFrame({"date": pd.to_datetime(["2025-12-30", "2026-01-20", "2026-02-01", "2026-03-05"]), "packs": [1, 2, 1, 4]})
print(pd.merge_asof(orders, prices, left_on="date", right_on="since"))
```

```bash
python asof.py
```

```text
        date  packs      since  price
0 2025-12-30      1        NaT    NaN
1 2026-01-20      2 2026-01-01  450.0
2 2026-02-01      1 2026-02-01  500.0
3 2026-03-05      4 2026-02-01  500.0
```

`merge_asof` берёт последнюю запись справа с датой не позже заказа. Обе таблицы должны быть отсортированы. Заказ до первого прайса остался без цены. Параметр `by` ищет внутри группы, `tolerance` ограничивает давность.

## Списки и вложенные словари

```python
import pandas as pd

raw = pd.DataFrame({"order": [1, 2], "teas": [["sencha", "assam"], ["oolong"]], "address": [{"city": "Riga"}, {"city": "Porto", "zip": "4000"}]})
print(raw.explode("teas", ignore_index=True)[["order", "teas"]])
print(pd.json_normalize([{"order": 1, "lines": [{"tea": "sencha", "packs": 2}, {"tea": "assam", "packs": 1}]}], record_path="lines", meta="order"))
print(raw["address"].apply(pd.Series))
```

```bash
python lists.py
```

```text
   order    teas
0      1  sencha
1      1   assam
2      2  oolong
      tea  packs order
0  sencha      2     1
1   assam      1     1
    city   zip
0   Riga   NaN
1  Porto  4000
```

- `explode` даёт каждому элементу списка свою строку.
- `json_normalize` разбирает ответ API: `record_path` — список, `meta` — поля родителя.

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Очистка данных](../05-cleaning/overview.ru.md)
- [Соединения в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)

## Источники

- [merge_asof](https://pandas.pydata.org/docs/reference/api/pandas.merge_asof.html)
- [json_normalize](https://pandas.pydata.org/docs/reference/api/pandas.json_normalize.html)
