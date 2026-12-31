---
title: "04 · Выбор и фильтрация: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Выбор и фильтрация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-series-and-dataframe/basics.ru.md), [модуль 03](../03-loading-data/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Таблица продаж «Лавки чая» загружена. Вопросы начинаются сразу: какие зелёные чаи дешевле 500, поднять цены на них на 50, убрать лишние столбцы. Всё это — выбор части таблицы. К концу модуля читатель умеет:

- выбирать столбцы и строки по именам, позициям и условиям;
- изменять выбранные значения;
- понимать, когда изменение затрагивает исходную таблицу.

## Модель: адрес ячейки

У строки `DataFrame` два «адреса»: **метка** из индекса и **позиция** по счёту с нуля. Это как номер квартиры и порядковый номер двери от входа.

```mermaid
flowchart LR
  D[DataFrame] --> C["df[column]<br/>columns by name"]
  D --> L["df.loc[rows, columns]<br/>by label or mask"]
  D --> I["df.iloc[rows, columns]<br/>by position"]
```

## Подготовка

Файл `shop.py`:

```python
import pandas as pd

sales = pd.DataFrame(
    {
        "product": ["sencha", "assam", "puer", "longjing", "gunpowder"],
        "kind": ["green", "black", "dark", "green", "green"],
        "price": [450, 300, 900, 650, 250],
        "sold": [12, 30, 4, 7, 19],
    },
    index=["p1", "p2", "p3", "p4", "p5"],
)
```

## Столбцы и строки

```python
from shop import sales

print(type(sales["price"]).__name__, type(sales[["price"]]).__name__)
print(sales[["product", "price"]].head(2))
print(sales.loc["p2", "product"], sales.iloc[1, 0])
print(sales.loc["p2":"p4", ["product", "sold"]])
print(sales.iloc[1:3, [0, 3]])
```

```bash
python columns.py
```

```text
Series DataFrame
   product  price
p1  sencha    450
p2   assam    300
assam assam
     product  sold
p2     assam    30
p3      puer     4
p4  longjing     7
   product  sold
p2   assam    30
p3    puer     4
```

Разбор:

- Один столбец по имени — `Series`; список имён — `DataFrame`, даже если имя одно.
- `loc["p2", "product"]` и `iloc[1, 0]` указывают на одну ячейку.
- Срез `loc["p2":"p4"]` **включает** `p4`: метки не числа, «следующей после конца» может не быть.
- Срез `iloc[1:3]` **не включает** позицию 3, как у списков.

## Маски

Сравнение столбца со значением даёт `Series` из `True` и `False` — **маску**. Переданная в `loc`, она оставляет строки с `True`.

```python
from shop import sales

mask = sales["price"] < 500
print(mask.tolist())
print(sales.loc[mask, "product"].tolist())
both = sales[(sales["kind"] == "green") & (sales["price"] < 500)]
print(both["product"].tolist())
print(sales.loc[~sales["kind"].isin(["green", "black"]), "product"].tolist())
try:
    sales[sales["price"] > 300 and sales["sold"] > 5]
except ValueError as error:
    print(str(error).split(".")[0])
```

```bash
python mask.py
```

```text
[True, True, False, False, True]
['sencha', 'assam', 'gunpowder']
['sencha', 'gunpowder']
['puer']
The truth value of a Series is ambiguous
```

- `&` — «и», `|` — «или», `~` — «не». Скобки обязательны: `&` связывает сильнее, чем `<` и `==`.
- `and` и `or` не работают: им нужно одно значение истина или ложь, а здесь их пять.
- `isin` заменяет цепочку сравнений.

## Изменение значений

```python
from shop import sales

sales.loc[sales["kind"] == "green", "price"] += 50
print(sales["price"].tolist())

cheap = sales[sales["price"] < 500]
cheap.loc[:, "sold"] = 0
print(cheap["sold"].tolist(), sales["sold"].tolist())

sales["revenue"] = sales["price"] * sales["sold"]
print(sales.loc["p1", "revenue"])
```

```bash
python assign.py
```

```text
[500, 300, 900, 700, 300]
[0, 0] [12, 30, 4, 7, 19]
6000
```

- `loc[маска, столбец]` изменил нужные строки исходной таблицы.
- `cheap` получен выборкой и ведёт себя как отдельная таблица: обнуление не коснулось `sales`. Это правило **copy-on-write**: результат любого выбора при изменении не меняет источник.
- Присваивание новому имени добавляет столбец; расчёт идёт по всему столбцу без цикла.

## Когда использовать

| Нужно | Способ |
|---|---|
| строки по условию | `df[mask]` или `df.loc[mask]` |
| условие и часть столбцов | `df.loc[mask, ["a", "b"]]` |
| первые N | `head`, `nlargest` |
| изменить часть таблицы | `df.loc[mask, column] = value` |

Перебор строк циклом `for` уместен только для побочных действий (отправить письмо): для расчётов он медленнее и длиннее.

## Попробуйте сами

<details>
<summary>Что выведет `sales.loc["p2":"p2"]`, а что `sales.iloc[1:1]`?</summary>


Первое — одну строку (конец включён), второе — пустую таблицу.


</details>

<details>
<summary>Уберите скобки: `sales["kind"] == "green" & sales["price"] < 500`. Что произойдёт?</summary>


Ошибка: сначала вычислится `"green" & sales["price"]`.


</details>

## Ошибки новичка

- ❌ `df[mask]["a"] = 1` → ✅ `df.loc[mask, "a"] = 1`.
- ❌ `and`, `or`, `not` → ✅ `&`, `|`, `~`.
- ❌ Путать метку `loc[0]` и позицию `iloc[0]` → ✅ после фильтрации индекс уже не с нуля.
- ❌ Цикл по строкам для расчёта → ✅ операции над столбцами.

## Итоги

- `loc` — метки и маски, `iloc` — позиции.
- Маска — столбец булевых значений.
- Изменять — одним обращением к `loc`.
- Выборка ведёт себя как копия.

**Дальше:** в настоящих данных есть пропуски, повторы и числа, записанные строками: [модуль 05](../05-cleaning/overview.ru.md).

## Связанные материалы

- [Series и DataFrame](../02-series-and-dataframe/overview.ru.md)
- [Очистка данных](../05-cleaning/overview.ru.md)
- [SELECT в SQL](../../../sql/modules/02-select/overview.ru.md)

## Источники

- [Indexing and selecting data](https://pandas.pydata.org/docs/user_guide/indexing.html)
- [Boolean indexing](https://pandas.pydata.org/docs/user_guide/indexing.html#boolean-indexing)
- [Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
