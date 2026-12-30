---
title: "02 · Series и DataFrame: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Series и DataFrame: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Copy-on-write

С pandas 3.0 любой производный объект ведёт себя как копия: изменение через него не затрагивает источник. Физическое копирование откладывается до первой записи.

```python
import pandas as pd

df = pd.DataFrame({"price": [500, 400], "qty": [3, 5]})

price = df["price"]
price.iloc[0] = 1            # changes only the derived object
print(df["price"].tolist(), price.tolist())

df[df["qty"] > 4]["price"] = 0   # chained assignment does nothing
print(df["price"].tolist())

df.loc[df["qty"] > 4, "price"] = 0
print(df["price"].tolist())

values = df.to_numpy()
print(values.flags.writeable, df["price"].to_numpy().flags.writeable)
```

```text
[500, 400] [1, 400]
[500, 400]
[500, 0]
False False
```

- Присваивание в два шага (`df[...]["col"] = …`) изменяет временный объект.
- Правильная форма — одно обращение `loc[строки, столбец]`.
- Массив из `to_numpy()` у одного столбца может быть доступен только для чтения: он разделяет память с таблицей.

## Составной индекс

```python
import pandas as pd

sales = pd.DataFrame({"city": ["Riga", "Riga", "Oslo"], "product": ["Sencha", "Assam", "Sencha"], "qty": [3, 5, 2]})
indexed = sales.set_index(["city", "product"]).sort_index()
print(indexed)
print(indexed.loc["Riga"])
print(indexed.loc[("Riga", "Assam"), "qty"])
print(indexed.xs("Sencha", level="product"))
```

```text
              qty
city product     
Oslo Sencha     2
Riga Assam      5
     Sencha     3
         qty
product     
Assam      5
Sencha     3
5
      qty
city     
Oslo    2
Riga    3
```

`MultiIndex` позволяет выбирать по внешнему уровню и по любому уровню через `xs`. Отсортированный индекс ускоряет выборку. Чаще всего он появляется после `groupby` и `pivot`; `reset_index()` возвращает обычные столбцы.

## Подвох: метки и позиции

```python
import pandas as pd

df = pd.DataFrame({"qty": [3, 5]}, index=[10, 20])
print(df["qty"][10], df["qty"].iloc[0])
try:
    df["qty"][0]
except KeyError as error:
    print("KeyError:", error)
dup = pd.Series([1, 2], index=["a", "a"])
print(dup["a"].tolist(), dup.index.is_unique)
if not df.empty and (df["qty"] > 4).any():
    print("some rows are large")
try:
    bool(df["qty"] > 4)
except ValueError:
    print("the truth value of a Series is ambiguous")
```

```text
3 3
KeyError: 0
[1, 2] False
some rows are large
the truth value of a Series is ambiguous
```

- `df["qty"][0]` ищет метку `0`, а не первую строку. Для позиций — `iloc`.
- Метки индекса могут повторяться, тогда обращение возвращает несколько значений.
- У `Series` нет истинностного значения: `any`, `all`, `empty`.

## Справочник

| Атрибут или метод | Назначение |
|---|---|
| `index`, `columns`, `dtypes`, `shape`, `empty` | описание |
| `info`, `describe`, `memory_usage` | сводка |
| `set_index`, `reset_index`, `rename`, `reindex` | работа с метками |
| `assign`, `drop`, `astype` | столбцы |
| `sort_values`, `sort_index`, `nlargest` | порядок |
| `to_numpy`, `to_dict`, `to_list` | выгрузка |

## Вопросы с собеседований

<details>
<summary>`Series` и `DataFrame`?</summary>


Одномерный размеченный массив и таблица из таких столбцов с общим индексом.


</details>

<details>
<summary>Зачем нужен индекс?</summary>


Метки строк для выравнивания, быстрого поиска и соединений.


</details>

<details>
<summary>Что такое copy-on-write?</summary>


Производный объект не изменяет источник; копия создаётся при записи.


</details>

<details>
<summary>Почему не работает `df[mask]["a"] = 1`?</summary>


Запись идёт во временный объект. Нужен `df.loc[mask, "a"] = 1`.


</details>

<details>
<summary>Почему целый столбец стал `float64`?</summary>


Появился пропуск: `NaN` — дробное значение. Есть тип `Int64`.


</details>

<details>
<summary>Что такое `object`?</summary>


Столбец ссылок на объекты Python: медленный и без гарантий типа.


</details>

<details>
<summary>`map`, `apply`, `agg`?</summary>


`map` — по элементам `Series`, `apply` — по строкам или столбцам, `agg` — свёртка.


</details>

<details>
<summary>Что произойдёт при сложении `Series` с разными метками?</summary>


Объединение меток, несовпавшие дают пропуск.


</details>

<details>
<summary>Как избежать циклов по строкам?</summary>


Векторные операции, `np.where`, `map`, соединения.


</details>

<details>
<summary>Чем `loc` отличается от обращения в квадратных скобках?</summary>


`loc` выбирает строки и столбцы по меткам одним действием; `df[...]` зависит от типа аргумента.


</details>

## Чек-лист code review

- Нет присваивания в два шага.
- Позиции и метки не смешаны.
- Типы столбцов заданы и проверены.
- `apply` по строкам обоснован.
- Выравнивание по индексу учтено.

## Связанные материалы

- [01 · Массивы NumPy](../01-numpy-arrays/overview.ru.md)
- [Анализ данных на Python](../../../python/modules/21-data-analysis/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)

## Источники

- [Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
- [MultiIndex / advanced indexing](https://pandas.pydata.org/docs/user_guide/advanced.html)
- [DataFrame API](https://pandas.pydata.org/docs/reference/frame.html)
