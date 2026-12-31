---
title: "06 · Группировки: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Группировки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-selecting-and-filtering/basics.ru.md), [модуль 05](../05-cleaning/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Владелец «Лавки чая» спрашивает не о строках, а о группах: выручка по товарам, по городам, по месяцам. Писать цикл с накоплением в словаре долго и легко ошибиться. К концу модуля читатель умеет:

- считать итоги по одному и нескольким ключам;
- строить отчёт с понятными именами столбцов;
- делать сводную таблицу.

## Модель: разделить, применить, объединить

```mermaid
flowchart LR
  T[table] --> S1["split: Moscow"] --> A1["apply: sum"]
  T --> S2["split: Kazan"] --> A2["apply: sum"]
  A1 --> C[combine: one row per city]
  A2 --> C
```

`groupby` сам ничего не считает: он описывает разбиение. Вычисление происходит, когда указан агрегат — функция, превращающая много значений в одно.

## Подготовка

Файл `data.py`:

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

## Агрегаты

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

Разбор:

- Ключ группировки стал индексом результата. `as_index=False` оставляет ключи обычными столбцами.
- `agg` с записью `имя=(столбец, функция)` строит отчёт с нужными названиями.
- `size` считает строки, `nunique` — разные значения.
- По объекту `groupby` можно пройти циклом: это пары «ключ, часть таблицы». Для расчётов цикл не нужен.

## Сводная таблица

```python
from data import sales

table = sales.pivot_table(
    index="city", columns="month", values="revenue", aggfunc="sum", margins=True, margins_name="total"
)
print(table)
wide = sales.groupby(["city", "product"])["revenue"].sum().unstack(fill_value=0)
print(wide)
```

```bash
python pivot.py
```

```text
month    feb   jan  total
city                     
Kazan   1200   900   2100
Moscow  3150  3450   6600
total   4350  4350   8700
product  assam  sencha
city                  
Kazan     1200     900
Moscow    1200    5400
```

- `pivot_table` — та же группировка по двум ключам, разложенная в прямоугольник; `margins` добавляет итоги.
- `unstack` превращает внутренний уровень индекса в столбцы; `fill_value` заменяет отсутствующие сочетания.

## Когда использовать

| Нужно | Средство | Аналог в SQL |
|---|---|---|
| сумма по ключу | `groupby().sum()` | `GROUP BY` |
| несколько итогов | `agg` | несколько агрегатов |
| отфильтровать группы | `filter` | `HAVING` |
| итог при каждой строке | `transform` | оконная функция |

Если данные лежат в базе, группировать часто выгоднее там и забирать уже итог.

## Попробуйте сами

<details>
<summary>Что вернёт `sales.groupby("month")["revenue"].mean()`?</summary>


`feb` — 1450, `jan` — 1450: суммы равны 4350 в каждом месяце при трёх строках.


</details>

<details>
<summary>Добавьте `"month"` в ключи отчёта `agg`. Сколько строк получится?</summary>


Четыре: все сочетания города и месяца, что встречаются в данных.


</details>

## Ошибки новичка

- ❌ `df.groupby("city").sum()` по всей таблице → ✅ выберите числовые столбцы: строки склеятся.
- ❌ Цикл по группам для суммы → ✅ агрегат.
- ❌ Среднее от средних → ✅ суммы и деление.
- ❌ Ждать итог той же длины, что таблица → ✅ для этого `transform`.

## Итоги

- `groupby` описывает разбиение, агрегат считает.
- `agg` называет столбцы отчёта.
- `pivot_table` раскладывает два ключа в таблицу.
- Ключи по умолчанию уходят в индекс.

**Дальше:** цены и остатки лежат в разных таблицах, их нужно соединить: [модуль 07](../07-joins-and-reshaping/overview.ru.md).

## Связанные материалы

- [Очистка данных](../05-cleaning/overview.ru.md)
- [Агрегация в SQL](../../../sql/modules/04-aggregation/overview.ru.md)
- [Оконные функции](../../../sql/modules/08-window-functions/overview.ru.md)

## Источники

- [Group by: split-apply-combine](https://pandas.pydata.org/docs/user_guide/groupby.html)
- [Aggregation](https://pandas.pydata.org/docs/user_guide/groupby.html#aggregation)
- [Reshaping and pivot tables](https://pandas.pydata.org/docs/user_guide/reshaping.html)
