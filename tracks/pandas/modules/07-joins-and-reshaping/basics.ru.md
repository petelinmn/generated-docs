---
title: "07 · Соединения и форма таблиц: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Соединения и форма таблиц: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [группировки](../06-groupby/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Заказы лежат в одном файле, цены — в другом, а отчёт за год прислали таблицей, где каждый месяц — столбец. К концу модуля читатель умеет:

- присоединить справочник и не потерять строки;
- заметить, что строк стало больше, чем было;
- менять форму таблицы под задачу.

## Модель: две стопки карточек

**Соединение** (`merge`) — взять карточку заказа и найти в стопке цен карточку с тем же названием чая. Возможны три неприятности: пары нет; пар две; ключи записаны по-разному. **Склейка** (`concat`) проще: одна стопка кладётся на другую.

```mermaid
flowchart LR
  O[orders: 4 rows] --> M{merge on tea}
  T[teas: 3 rows] --> M
  M -->|inner| I[3 rows: only pairs]
  M -->|left| L[4 rows: every order]
```

## Подготовка

`python -m pip install pandas`. Файл `data.py`:

```python
import pandas as pd

orders = pd.DataFrame(
    {"order": [1, 2, 3, 4], "customer": ["anna", "boris", "anna", "zoe"], "tea": ["sencha", "assam", "oolong", "sencha"],
     "packs": [2, 1, 3, 1]}
)
teas = pd.DataFrame({"tea": ["sencha", "assam", "matcha"], "price": [450, 300, 900]})
```

## Соединение

```python
from data import orders, teas

print(orders.merge(teas, on="tea"))
print()
full = orders.merge(teas, on="tea", how="left", validate="many_to_one", indicator=True)
full["total"] = full["packs"] * full["price"]
print(full)
print()
print("orders with an unknown tea:", full.loc[full["_merge"] == "left_only", "order"].tolist())
```

```bash
python merge.py
```

```text
   order customer     tea  packs  price
0      1     anna  sencha      2    450
1      2    boris   assam      1    300
2      4      zoe  sencha      1    450

   order customer     tea  packs  price     _merge  total
0      1     anna  sencha      2  450.0       both  900.0
1      2    boris   assam      1  300.0       both  300.0
2      3     anna  oolong      3    NaN  left_only    NaN
3      4      zoe  sencha      1  450.0       both  450.0

orders with an unknown tea: [3]
```

Разбор:

- По умолчанию `how="inner"`: заказ 3 молча исчез, потому что олонга нет в прайсе.
- `how="left"` сохранил все заказы. Цены нет — `NaN`, и столбец стал дробным.
- `_merge` показывает строки без пары: их список — первое, что стоит посмотреть.

| `how` | Остаются |
|---|---|
| `inner` | только пары |
| `left` | все слева |
| `right` | все справа |
| `outer` | все |
| `cross` | каждая с каждой, без ключа |

## Лишние строки

```python
import pandas as pd

from data import orders, teas

prices = pd.concat([teas, pd.DataFrame({"tea": ["sencha"], "price": [470]})])  # sencha is there twice
print("rows before:", len(orders), "after:", len(orders.merge(prices, on="tea", how="left")))
try:
    orders.merge(prices, on="tea", how="left", validate="many_to_one")
except pd.errors.MergeError as error:
    print("MergeError:", str(error).splitlines()[0])
```

```bash
python dup.py
```

```text
rows before: 4 after: 6
MergeError: Merge keys are not unique in right dataset; not a many-to-one merge
```

Сенча записана в прайсе дважды, поэтому каждый её заказ удвоился, и выручка завышена. Ошибки pandas не выдаёт: такое соединение законно. `validate="many_to_one"` требует уникальных ключей справа.

## Склейка

```python
import pandas as pd

january = pd.DataFrame({"tea": ["sencha", "assam"], "packs": [5, 2]})
february = pd.DataFrame({"tea": ["sencha", "oolong"], "packs": [7, 1], "discount": [10, 0]})
year = pd.concat({"jan": january, "feb": february}, names=["month"]).reset_index(level="month")
print(year)
print(year.index.tolist(), "→ ignore_index:", pd.concat([january, february], ignore_index=True).index.tolist())
```

```bash
python concat.py
```

```text
  month     tea  packs  discount
0   jan  sencha      5       NaN
1   jan   assam      2       NaN
0   feb  sencha      7      10.0
1   feb  oolong      1       0.0
[0, 1, 0, 1] → ignore_index: [0, 1, 2, 3]
```

- Столбца `discount` в январе не было — там `NaN`.
- Ключи словаря стали столбцом `month`: видно, откуда строка.
- Номера строк повторяются; если они не нужны, берите `ignore_index=True`.

## Длинная и широкая форма

```python
import pandas as pd

wide = pd.DataFrame({"tea": ["sencha", "assam"], "jan": [5, 2], "feb": [7, 3]})
long = wide.melt(id_vars="tea", var_name="month", value_name="packs")
print(long)
print()
print(long.pivot(index="tea", columns="month", values="packs"))
print()
again = pd.concat([long, pd.DataFrame({"tea": ["assam"], "month": ["jan"], "packs": [4]})])
try:
    again.pivot(index="tea", columns="month", values="packs")
except ValueError as error:
    print("pivot:", error)
print(again.pivot_table(index="tea", columns="month", values="packs", aggfunc="sum"))
```

```bash
python shape.py
```

```text
      tea month  packs
0  sencha   jan      5
1   assam   jan      2
2  sencha   feb      7
3   assam   feb      3

month   feb  jan
tea             
assam     3    2
sencha    7    5

pivot: Index contains duplicate entries, cannot reshape
month   feb  jan
tea             
assam     3    6
sencha    7    5
```

- `melt` превратил столбцы-месяцы в значения: теперь по месяцу можно группировать и фильтровать.
- `pivot` вернул прежний вид; месяцы встали по алфавиту.
- Две записи для ассама в январе: `pivot` отказался, `pivot_table` сложил их.

## Когда использовать

| Критерий | `merge` | `map` по Series | SQL `JOIN` |
|---|---|---|---|
| несколько столбцов | да | по одному | да |
| проверка повторов | `validate` | ошибка при повторе | ограничение `UNIQUE` |
| данные больше памяти | нет | нет | да |

## Попробуйте сами

<details>
<summary>Замените `how="left"` на `how="outer"` в первом примере.</summary>


Появится строка матчи без заказа: пять строк, у неё пустые `order` и `packs`.


</details>

<details>
<summary>Напишите в заказе `"Sencha "` вместо `"sencha"`.</summary>


Пары не будет: ключи сравниваются точно. Сначала `str.strip().str.lower()`.


</details>

## Ошибки новичка

- ❌ Не считать строки до и после → ✅ `validate` и сравнение `len`.
- ❌ `inner` по умолчанию для справочника → ✅ `left` и проверка `_merge`.
- ❌ Соединять в цикле по одному файлу → ✅ список и один `concat`.

## Итоги

- Вид соединения решает судьбу строк без пары.
- Уникальность ключа нужно проверять.
- Считают в длинной форме, показывают в широкой.

**Дальше:** данные с датами: недели, месяцы, часовые пояса — [модуль 08](../08-time-series/overview.ru.md).

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Очистка данных](../05-cleaning/overview.ru.md)
- [Соединения в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)

## Источники

- [Merge, join, concatenate and compare](https://pandas.pydata.org/docs/user_guide/merging.html)
- [Reshaping and pivot tables](https://pandas.pydata.org/docs/user_guide/reshaping.html)
