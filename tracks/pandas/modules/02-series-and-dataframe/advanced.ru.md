---
title: "02 · Series и DataFrame: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Series и DataFrame: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Выравнивание по индексу

Операции между `Series` и `DataFrame` совмещают элементы с одинаковыми метками. Это защищает от перепутанных строк, но удивляет, когда метки не совпадают.

```python
import pandas as pd

monday = pd.Series({"Sencha": 3, "Assam": 5})
tuesday = pd.Series({"Assam": 1, "Gyokuro": 2})

print(monday + tuesday)
print(monday.add(tuesday, fill_value=0).astype(int))

left = pd.Series([1, 2], index=[0, 1])
right = pd.Series([10, 20], index=[1, 2])
print((left + right).tolist(), (left + right.to_numpy()).tolist())
```

```text
Assam      6.0
Gyokuro    NaN
Sencha     NaN
dtype: float64
Assam      6
Gyokuro    2
Sencha     3
dtype: int64
[nan, 12.0, nan] [11, 22]
```

- Метки, которых нет с одной стороны, дали `NaN`, и тип стал дробным.
- `fill_value=0` считает отсутствующее нулём.
- `to_numpy()` отбрасывает метки: сложение становится позиционным.

## Типы столбцов

```python
import pandas as pd

df = pd.DataFrame({
    "name": ["Sencha", "Assam"],
    "price": [500, None],
    "stock": pd.array([10, None], dtype="Int64"),
    "added": pd.to_datetime(["2026-01-05", "2026-02-01"]),
    "kind": pd.Categorical(["green", "black"]),
})
print(df.dtypes)
print(df)
print(df["name"].str.upper().tolist(), df["added"].dt.month.tolist())
mixed = pd.Series([1, "2", 3.0])
print(mixed.dtype, pd.to_numeric(mixed).dtype)
```

```text
name                str
price           float64
stock             Int64
added    datetime64[us]
kind           category
dtype: object
     name  price  stock      added   kind
0  Sencha  500.0     10 2026-01-05  green
1   Assam    NaN   <NA> 2026-02-01  black
['SENCHA', 'ASSAM'] [1, 2]
object float64
```

| dtype | Значения | Пропуск |
|---|---|---|
| `int64`, `float64`, `bool` | числа NumPy | у `int64` и `bool` нет |
| `Int64`, `boolean`, `Float64` | расширенные типы | `<NA>` |
| `str` | строки (по умолчанию с pandas 3.0) | `NaN` |
| `datetime64` | даты и время | `NaT` |
| `category` | повторяющиеся значения | `NaN` |
| `object` | произвольные объекты Python | любой |

Целый столбец с пропуском по умолчанию становится `float64`. Столбец `object` — частый признак грязных данных.

## Цепочки преобразований

```python
import pandas as pd

sales = pd.DataFrame({"product": ["Sencha", "Assam"], "price": [500, 400], "qty": [3, 5]})
report = (
    sales
    .assign(revenue=lambda df: df.price * df.qty,
            share=lambda df: (df.revenue / df.revenue.sum()).round(2))
    .rename(columns={"qty": "units"})
    .set_index("product")
)
print(report)
print(list(sales.columns))  # the original is unchanged
print(sales.apply(lambda row: f"{row['product']}:{row.qty}", axis=1).tolist())
print(sales["price"].map({500: "mid", 400: "low"}).tolist())
```

```text
         price  units  revenue  share
product                              
Sencha     500      3     1500   0.43
Assam      400      5     2000   0.57
['product', 'price', 'qty']
['Sencha:3', 'Assam:5']
['mid', 'low']
```

- `assign` с `lambda` видит столбцы, созданные раньше в том же вызове.
- `map` заменяет значения `Series` по словарю или функции.
- `apply(axis=1)` — цикл Python по строкам: удобно, но медленно.

## Типичные ошибки

- `apply` там, где есть векторная операция.
- Сложить два столбца из разных таблиц с разными индексами.
- `inplace=True` в расчёте на экономию памяти: выигрыша обычно нет.

## Связанные материалы

- [01 · Массивы NumPy](../01-numpy-arrays/overview.ru.md)
- [Анализ данных на Python](../../../python/modules/21-data-analysis/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)

## Источники

- [Data alignment and arithmetic](https://pandas.pydata.org/docs/user_guide/dsintro.html#data-alignment-and-arithmetic)
- [dtypes](https://pandas.pydata.org/docs/user_guide/basics.html#dtypes)
- [Working with text data](https://pandas.pydata.org/docs/user_guide/text.html)
