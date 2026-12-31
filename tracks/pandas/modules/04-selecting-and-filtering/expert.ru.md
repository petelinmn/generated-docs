---
title: "04 · Выбор и фильтрация: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Выбор и фильтрация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Выравнивание и отсутствующие метки

```python
import pandas as pd

from shop import sales

bonus = pd.Series({"p3": 1, "p1": 2, "p9": 3})
sales["bonus"] = bonus
print(sales["bonus"].tolist())
print(sales["price"].where(sales["price"] < 500, 500).tolist())
print(sales["price"].mask(sales["price"] < 500).isna().sum())
print(sales.at["p3", "price"], sales.iat[2, 2])
try:
    sales.loc["p9"]
except KeyError as error:
    print("KeyError", error)
print(sales.reindex(["p1", "p9"])["product"].tolist())
```

```bash
python align.py
```

```text
[2.0, nan, 1.0, nan, nan]
[450, 300, 500, 500, 250]
3
900 900
KeyError 'p9'
['sencha', nan]
```

- Присваивание `Series` идёт **по меткам**, а не по порядку: `p9` отброшен, остальным строкам достался пропуск.
- `where` сохраняет значения, где условие истинно, `mask` — наоборот.
- `loc` с отсутствующей меткой — `KeyError`; `reindex` создаёт строку с пропусками.

## Справочник

| Средство | Принимает | Особенность |
|---|---|---|
| `[]` | имя, список имён, маску, срез строк | смысл зависит от аргумента |
| `loc` | метки, маску, вызываемый объект | конец среза включён |
| `iloc` | позиции, булев массив | конец не включён |
| `at`, `iat` | одну ячейку | быстрее для скаляра |
| `xs` | уровень `MultiIndex` | выбор по одному уровню |

Вызываемый объект удобен в цепочках: `df.loc[lambda d: d["price"] < 500]`.

## Подвохи

- Индекс с целыми метками: `s[0]` — это метка, а не позиция; пишите `loc` или `iloc` явно.
- Повторяющиеся метки: `loc` вернёт несколько строк вместо одной.
- Срез по меткам неотсортированного индекса с отсутствующей границей — `KeyError`.
- Маска с другим индексом выравнивается по меткам и может не совпасть по длине.
- `inplace=True` не экономит память и мешает цепочкам.

## Вопросы с собеседований

<details>
<summary>`loc` и `iloc`?</summary>


Метки и позиции.


</details>

<details>
<summary>Почему срез `loc` включает конец?</summary>


Метки не обязаны быть упорядоченными числами.


</details>

<details>
<summary>Почему не работает `and`?</summary>


У `Series` нет одного значения истинности.


</details>

<details>
<summary>Что такое булева маска?</summary>


`Series` из `True`/`False` для отбора строк.


</details>

<details>
<summary>Что такое copy-on-write?</summary>


Выборка копируется при изменении; источник не меняется.


</details>

<details>
<summary>Почему `df[m]["a"] = 1` не работает?</summary>


Присваивание идёт во временный объект.


</details>

<details>
<summary>Что делает `where`?</summary>


Оставляет значения по условию, прочие заменяет.


</details>

<details>
<summary>Как присваивается `Series` в столбец?</summary>


По меткам индекса.


</details>

<details>
<summary>Когда `at`?</summary>


Одна ячейка.


</details>

<details>
<summary>Как выбрать числовые столбцы?</summary>


`select_dtypes("number")`.


</details>

## Чек-лист code review

- Присваивание через `loc`, без цепочек.
- Явно `loc` или `iloc` при целых метках.
- Условия в скобках.
- Нет циклов по строкам там, где есть операция над столбцом.
- `query` не получает пользовательский ввод.

## Связанные материалы

- [Series и DataFrame](../02-series-and-dataframe/overview.ru.md)
- [Очистка данных](../05-cleaning/overview.ru.md)
- [SELECT в SQL](../../../sql/modules/02-select/overview.ru.md)

## Источники

- [Indexing: returning a view versus a copy](https://pandas.pydata.org/docs/user_guide/indexing.html)
- [MultiIndex / advanced indexing](https://pandas.pydata.org/docs/user_guide/advanced.html)
- [DataFrame.where](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.where.html)
