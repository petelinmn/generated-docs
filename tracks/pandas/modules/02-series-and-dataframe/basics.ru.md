---
title: "02 · Series и DataFrame: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Series и DataFrame: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-numpy-arrays/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Продажи «Лавки чая» — это таблица: название, цена, количество. В массиве [NumPy](../01-numpy-arrays/basics.ru.md) все элементы одного типа и нет имён. **pandas** добавляет имена столбцов, метки строк и свой тип у каждого столбца. К концу модуля читатель умеет:

- создать таблицу и добавить вычисляемый столбец;
- посмотреть форму, типы и сводку;
- отсортировать и взять часть строк.

## Модель: лист электронной таблицы

**`DataFrame`** — лист: столбцы с заголовками и строки с метками. **`Series`** — один столбец вместе с метками строк. **Индекс** (index) — сами метки; по умолчанию это номера 0, 1, 2.

```mermaid
flowchart LR
  I["index: 0 1 2"] --- A["product: str"] --- B["price: int64"] --- C["qty: int64"]
```

## Подготовка

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "pandas==3.1.*"
```

## Первая таблица

```python
import pandas as pd

sales = pd.DataFrame(
    {"product": ["Sencha", "Assam", "Gyokuro"], "price": [500, 400, 900], "qty": [3, 5, 1]})
sales["revenue"] = sales["price"] * sales["qty"]
print(sales)
print(sales.sort_values("revenue", ascending=False).head(2))
print("total:", sales["revenue"].sum())
```

```text
   product  price  qty  revenue
0   Sencha    500    3     1500
1    Assam    400    5     2000
2  Gyokuro    900    1      900
  product  price  qty  revenue
1   Assam    400    5     2000
0  Sencha    500    3     1500
total: 4400
```

Разбор:

- Словарь «имя столбца → список значений» стал таблицей.
- `sales["price"] * sales["qty"]` — векторная операция над столбцами.
- `sort_values` вернул новую таблицу; порядок `sales` не изменился.
- Слева от строк — индекс: после сортировки метки переехали вместе со строками.

## Из чего состоит таблица

```python
import pandas as pd

sales = pd.DataFrame({"price": [500, 400], "qty": [3, 5]}, index=["Sencha", "Assam"])
print(sales.shape, list(sales.columns), list(sales.index))
print(sales.dtypes)
column = sales["price"]
print(type(column).__name__, column.name, column.to_numpy())
print(sales.loc["Assam"])
print(sales.describe())
```

```text
(2, 2) ['price', 'qty'] ['Sencha', 'Assam']
price    int64
qty      int64
dtype: object
Series price [500 400]
price    400
qty        5
Name: Assam, dtype: int64
            price       qty
count    2.000000  2.000000
mean   450.000000  4.000000
std     70.710678  1.414214
min    400.000000  3.000000
25%    425.000000  3.500000
50%    450.000000  4.000000
75%    475.000000  4.500000
max    500.000000  5.000000
```

| Действие | Что даёт |
|---|---|
| `df.shape`, `df.dtypes` | размеры и типы |
| `df.head(n)`, `df.tail(n)` | первые и последние строки |
| `df.describe()` | статистика числовых столбцов |
| `df["col"]` | столбец (`Series`) |
| `df.loc["метка"]` | строка по метке |

## Series сам по себе

```python
import pandas as pd

stock = pd.Series({"Sencha": 10, "Assam": 4})
print(stock)
print(stock["Assam"], stock.max(), stock[stock > 5].index.tolist())
```

```text
Sencha    10
Assam      4
dtype: int64
4 10 ['Sencha']
```

`Series` похож и на массив, и на словарь: обращение по метке, маски, агрегаты.

## Когда использовать

**Подходит:** разведочный анализ, отчёты, подготовка данных, CSV и выгрузки из баз.

**Не подходит:** транзакционная обработка и совместный доступ — это задача базы данных.

| Средство | Данные | Сильная сторона |
|---|---|---|
| pandas | в памяти | удобство и экосистема |
| Polars | в памяти и потоково | скорость, ленивые запросы |
| SQL | в базе | большие объёмы, целостность |
| таблицы Excel | в файле | ручная работа |

## Попробуйте сами

<details>
<summary>Что выведет `sales["qty"] > 2` в первом примере?</summary>


`Series` из `True`, `True`, `False` с тем же индексом.


</details>

<details>
<summary>Чем отличается `sales["price"]` от `sales[["price"]]`?</summary>


Первое — `Series`, второе — `DataFrame` из одного столбца.


</details>

## Ошибки новичка

- ❌ Обходить строки циклом → ✅ операции над столбцами.
- ❌ Ждать, что методы меняют таблицу → ✅ присваивать результат.
- ❌ Считать индекс номером строки → ✅ это метки.
- ❌ Печатать всю большую таблицу → ✅ `head`, `info`, `describe`.

## Итоги

- `DataFrame` — столбцы разных типов с общим индексом.
- Столбец — `Series`.
- Методы обычно возвращают новый объект.
- Вычисления делаются целыми столбцами.

**Дальше:** данные редко набирают руками. [Модуль 03](../03-loading-data/overview.ru.md) загружает их из файлов и баз.

## Связанные материалы

- [01 · Массивы NumPy](../01-numpy-arrays/overview.ru.md)
- [Анализ данных на Python](../../../python/modules/21-data-analysis/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)

## Источники

- [10 minutes to pandas](https://pandas.pydata.org/docs/user_guide/10min.html)
- [Intro to data structures](https://pandas.pydata.org/docs/user_guide/dsintro.html)
- [Essential basic functionality](https://pandas.pydata.org/docs/user_guide/basics.html)
