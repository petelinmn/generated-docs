---
title: "07 · Соединения и форма таблиц: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Соединения и форма таблиц: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Подвохи с выводом

```python
import pandas as pd

left = pd.DataFrame({"code": [1, 2, None], "a": ["x", "y", "z"]})
right = pd.DataFrame({"code": [1, None, None], "b": ["p", "q", "r"]})
print("NaN keys match each other:", len(left.merge(right, on="code")), "rows")

numbers = pd.DataFrame({"code": [1, 2]})
strings = pd.DataFrame({"code": ["1", "2"]})
try:
    numbers.merge(strings, on="code")
except ValueError as error:
    print("ValueError:", str(error).split(".")[0])

counts = pd.DataFrame({"code": [1, 2], "packs": [5, 6]})
joined = pd.DataFrame({"code": [1, 3]}).merge(counts, on="code", how="left")
print("int became", joined["packs"].dtype)

same = pd.DataFrame({"code": [1], "name": ["old"]}).merge(pd.DataFrame({"code": [1], "name": ["new"]}), on="code")
print("same names:", same.columns.tolist())
```

```bash
python traps.py
```

```text
NaN keys match each other: 3 rows
ValueError: You are trying to merge on int64 and str columns for key 'code'
int became float64
same names: ['code', 'name_x', 'name_y']
```

- Пустые ключи в pandas **совпадают** друг с другом, в SQL — нет. Удалите их до соединения.
- Ключи разных типов: число и строка — ошибка; приведите типы явно.
- Целые стали дробными из-за `NaN`; тип `Int64` хранит пропуски без этого.
- Одинаковые столбцы получили `_x` и `_y`; задайте `suffixes` или уберите лишний столбец заранее.

## Справочник

| Функция | Что делает |
|---|---|
| `merge(left_on=, right_on=)` | ключи с разными именами |
| `merge(how="left_anti")` | строки слева без пары |
| `merge(validate=)` | `one_to_one`, `one_to_many`, `many_to_one` |
| `join` | соединение по индексу |
| `merge_ordered` | с сортировкой и заполнением пропусков |
| `merge_asof` | ближайшая по порядку запись |
| `concat(axis=1)` | рядом, выравнивая по индексу |
| `melt`, `pivot`, `pivot_table` | форма |
| `stack`, `unstack` | уровень индекса ↔ столбцы |
| `wide_to_long` | имена вида `packs2025` |
| `crosstab` | таблица частот |
| `combine_first`, `update` | заполнить пропуски из другой таблицы |

## Ещё подвохи

- `concat(axis=1)` соединяет по индексу, а не по порядку: после фильтра строки не совпадут.
- `pivot_table` по умолчанию считает **среднее**, а не сумму.
- `pivot_table` молча отбрасывает строки с пустым ключом (`dropna=True`).
- Соединение «многие ко многим» растёт как произведение: 10 000 одинаковых ключей с двух сторон — 100 миллионов строк.
- Ключи типа `category` с разными категориями теряют тип.

## Вопросы с собеседований

<details>
<summary>Чем `merge` отличается от `concat`?</summary>


Первый ищет пары по ключу, второй складывает таблицы.


</details>

<details>
<summary>Почему после соединения строк больше?</summary>


Ключ справа повторяется.


</details>

<details>
<summary>Как это предотвратить?</summary>


`validate="many_to_one"` и сравнение числа строк.


</details>

<details>
<summary>Как найти строки без пары?</summary>


`indicator=True` или `how="left_anti"`.


</details>

<details>
<summary>Совпадают ли `NaN` в ключах?</summary>


В pandas да, в отличие от SQL.


</details>

<details>
<summary>Чем `pivot` отличается от `pivot_table`?</summary>


Первый только меняет форму, второй ещё и агрегирует.


</details>

<details>
<summary>Что такое длинная форма?</summary>


Одна строка — одно наблюдение, имена измерений стали значениями.


</details>

<details>
<summary>Как присоединить курс валюты на дату?</summary>


`merge_asof`.


</details>

<details>
<summary>Что делает `stack`?</summary>


Переносит уровень столбцов в индекс строк.


</details>

<details>
<summary>Когда соединять в базе?</summary>


Когда таблицы уже там и нужна малая часть результата.


</details>

## Чек-лист code review

- У каждого `merge` указаны `how` и `validate`.
- Строки без пары посчитаны и объяснены.
- Типы и регистр ключей приведены.
- В `pivot_table` явно указан `aggfunc`.
- Нет соединений в цикле.

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Очистка данных](../05-cleaning/overview.ru.md)
- [Соединения в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)

## Источники

- [DataFrame.merge](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.merge.html)
- [DataFrame.pivot_table](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.pivot_table.html)
