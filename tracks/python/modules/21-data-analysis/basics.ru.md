---
title: "Анализ данных: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-24
---

# Анализ данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/basics.ru.md), [11 · Файлы и ввод-вывод](../11-files-and-io/basics.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В [модуле 20](../20-databases/basics.ru.md) данные о заказах научились хранить. Теперь на них нужно отвечать на вопросы: сколько выручки по месяцам, какой регион лидирует, как изменились продажи. Циклы `for` по строкам для этого медленны и громоздки ([модуль 18](../18-performance/basics.ru.md) показал, как дорого обходится лишняя работа в Python-цикле). Модуль знакомит с инструментами, которые выполняют операции над целыми столбцами за один вызов: NumPy для числовых массивов, pandas и Polars для таблиц.

К концу модуля читатель умеет:

- создавать массивы NumPy и применять к ним операции без циклов, включая broadcasting;
- читать таблицу в pandas, выбирать строки и столбцы, добавлять вычисляемые столбцы;
- группировать данные и считать агрегаты;
- написать тот же расчёт в Polars и понимать, чем подход отличается.

## Как устроен табличный анализ

Аналогия: электронная таблица. В ней операцию («умножить количество на цену») записывают один раз для столбца, а не для каждой ячейки; фильтры отбирают строки по условию, а сводная таблица группирует и суммирует. pandas и Polars — это такая таблица, которой управляют из кода.

```mermaid
flowchart LR
    A["CSV, SQL, Excel"] --> B["DataFrame (таблица)"]
    B --> C["Фильтр: отобрать строки"]
    B --> D["Новые столбцы: qty * price"]
    C --> E["groupby: разбить на группы"]
    D --> E
    E --> F["Агрегаты: sum, mean, size"]
    F --> G["Отчёт или график"]
```

Новые термины:

- **Векторизация** — выполнение операции над всем массивом сразу, без цикла в Python; внутри цикл работает в скомпилированном коде и быстрее на порядки.
- **`ndarray`** — массив NumPy: однотипные элементы в непрерывном блоке памяти.
- **`DataFrame`** — таблица со столбцами разных типов и индексом строк; **`Series`** — один столбец.
- **Агрегация** — свёртка группы значений в одно: сумма, среднее, число строк.
- **Broadcasting** — правило, по которому NumPy растягивает массив меньшей формы под большую при арифметике.
- **Выражение (Polars)** — описание вычисления над столбцом, которое движок выполняет сам, в том числе параллельно.

## Данные для примеров

Все примеры читают файл продаж. Установка: `pip install numpy pandas polars`. Данные для примеров:

`sales.csv`:

```text
date,region,product,qty,price
2026-01-05,north,pen,10,1.5
2026-01-05,south,pen,4,1.5
2026-01-12,north,cup,3,6.0
2026-01-19,south,cup,8,6.0
2026-02-02,north,pen,7,1.6
2026-02-09,south,book,2,12.0
2026-02-16,north,book,5,12.0
2026-02-23,south,pen,9,1.6
```

## NumPy

```python
import numpy as np

a = np.array([[1, 2, 3], [4, 5, 6]])
print(a.shape, a.dtype, a.ndim)
print(a * 10)                          # element-wise, no Python loop
print(a.sum(), a.sum(axis=0), a.mean(axis=1))
print(a[a > 2])                        # boolean mask
print(a[:, 1], a.T.shape)
```

```text
(2, 3) int64 2
[[10 20 30]
 [40 50 60]]
21 [5 7 9] [2. 5.]
[3 4 5 6]
[2 5] (3, 2)
```

- `ndarray` — однотипный многомерный массив: `shape`, `dtype`, `ndim`.
- Арифметика и сравнения работают поэлементно; агрегации принимают `axis` (0 — по столбцам, 1 — по строкам).
- Маска `a > 2` — массив `bool`, по нему выбираются элементы.

## Broadcasting

```python
import numpy as np

prices = np.array([[1.5, 6.0], [1.6, 6.2]])     # 2 months x 2 products
discount = np.array([0.9, 0.8])                 # per product
print(prices * discount)                        # (2, 2) * (2,) -> broadcast over rows
print(np.round(prices - prices.mean(axis=0), 2))
```

```text
[[1.35 4.8 ]
 [1.44 4.96]]
[[-0.05 -0.1 ]
 [ 0.05  0.1 ]]
```

Массивы разной формы согласуются с конца: `(2, 2)` и `(2,)` совместимы — вектор применяется к каждой строке. Если размеры не совпадают и ни один не равен 1, получится ошибка.

## pandas: чтение данных

**Код:** [`examples/ex01_sales_pandas.py`](code/examples/ex01_sales_pandas.py) (данные: [`examples/sales.csv`](code/examples/sales.csv))

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
print(df.head(3))
print(df.dtypes)
print(df.shape)
```

```text
        date region product  qty  price
0 2026-01-05  north     pen   10    1.5
1 2026-01-05  south     pen    4    1.5
2 2026-01-12  north     cup    3    6.0
date       datetime64[us]
region                str
product               str
qty                 int64
price             float64
dtype: object
(8, 5)
```

`read_csv` угадывает типы столбцов; `parse_dates` превращает строки в даты. В pandas 3 строки получают тип `str` (а не `object`, как раньше). Есть также `read_excel`, `read_json`, `read_parquet`, `read_sql`.

## Выборка и фильтры

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
print(df["qty"].sum(), df[["region", "qty"]].shape)
print(df.loc[df["qty"] >= 8, ["date", "region", "qty"]])
print(df.iloc[0, 1], df.loc[2, "product"])
print(df.query("region == 'north' and price > 5")[["product", "qty"]])
```

```text
48 (8, 2)
        date region  qty
0 2026-01-05  north   10
3 2026-01-19  south    8
7 2026-02-23  south    9
north cup
  product  qty
2     cup    3
6    book    5
```

| Запись | Что выбирает |
|---|---|
| `df["col"]` | столбец (`Series`) |
| `df[["a", "b"]]` | несколько столбцов |
| `df[mask]`, `df.loc[mask, cols]` | строки по условию |
| `df.loc[label, col]` | по метке индекса и имени столбца |
| `df.iloc[i, j]` | по позиции |
| `df.query("…")` | условие строкой |

Условия объединяют `&`, `|`, `~` со скобками: `(df.a > 1) & (df.b < 5)` — `and`/`or` с `Series` не работают.

## Новые столбцы и сортировка

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["revenue"] = df["qty"] * df["price"]
df["month"] = df["date"].dt.strftime("%Y-%m")
print(df[["month", "product", "revenue"]].sort_values("revenue", ascending=False).head(3))
```

```text
     month product  revenue
6  2026-02    book     60.0
3  2026-01     cup     48.0
5  2026-02    book     24.0
```

Операции над столбцами векторные; `.dt` открывает методы дат, `.str` — методы строк.

## Группировка

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["revenue"] = df["qty"] * df["price"]
print(df.groupby("product")["revenue"].sum())
print(df.groupby(["region", "product"]).agg(orders=("qty", "size"), qty=("qty", "sum"), avg_price=("price", "mean")))
```

```text
product
book    84.0
cup     66.0
pen     46.6
Name: revenue, dtype: float64
                orders  qty  avg_price
region product                        
north  book          1    5      12.00
       cup           1    3       6.00
       pen           2   17       1.55
south  book          1    2      12.00
       cup           1    8       6.00
       pen           2   13       1.55
```

`groupby` разбивает строки на группы и агрегирует: `sum`, `mean`, `size`, `count`, `min`, `max`, `agg(...)`. Именованные агрегации `agg(name=(column, func))` дают понятные имена столбцов.

## Polars

```python
import polars as pl

df = pl.read_csv("sales.csv", try_parse_dates=True)
result = (
    df.with_columns(revenue=pl.col("qty") * pl.col("price"))
    .filter(pl.col("region") == "north")
    .group_by("product")
    .agg(pl.col("revenue").sum(), pl.len().alias("orders"))
    .sort("revenue", descending=True)
)
print(result)
```

```text
shape: (3, 3)
┌─────────┬─────────┬────────┐
│ product ┆ revenue ┆ orders │
│ ---     ┆ ---     ┆ ---    │
│ str     ┆ f64     ┆ u32    │
╞═════════╪═════════╪════════╡
│ book    ┆ 60.0    ┆ 1      │
│ pen     ┆ 26.2    ┆ 2      │
│ cup     ┆ 18.0    ┆ 1      │
└─────────┴─────────┴────────┘
```

В Polars нет индекса строк; вычисления пишутся **выражениями** `pl.col(...)` внутри `select`, `with_columns`, `filter`, `group_by().agg()`. Выражения выполняются параллельно.

## Сценарий: отчёт о продажах

Вопросы руководителя: сколько выручки по товарам и месяцам, как выросла общая выручка, какова доля регионов и что лучше всего продаётся в каждом регионе. Файл `sales.csv` — тот же, что выше.

```python
import pandas as pd

df = pd.read_csv("sales.csv", parse_dates=["date"])
df["revenue"] = df["qty"] * df["price"]
df["month"] = df["date"].dt.strftime("%Y-%m")

# 1. revenue by month and product as a table
pivot = df.pivot_table(index="product", columns="month", values="revenue", aggfunc="sum", fill_value=0)
print(pivot)

# 2. month-over-month change of total revenue
monthly = df.groupby("month")["revenue"].sum()
print(monthly)
print(monthly.pct_change().round(3))

# 3. share of each region in revenue
share = df.groupby("region")["revenue"].sum() / df["revenue"].sum()
print(share.round(3))

# 4. the best product per region
best = df.groupby(["region", "product"])["revenue"].sum().reset_index().sort_values("revenue", ascending=False).drop_duplicates("region")
print(best.sort_values("region").to_string(index=False))
```

```text
month    2026-01  2026-02
product                  
book         0.0     84.0
cup         66.0      0.0
pen         21.0     25.6
month
2026-01     87.0
2026-02    109.6
Name: revenue, dtype: float64
month
2026-01     NaN
2026-02    0.26
Name: revenue, dtype: float64
region
north    0.53
south    0.47
Name: revenue, dtype: float64
region product  revenue
 north    book     60.0
 south     cup     48.0
```

### Разбор

- `pivot_table` превращает «длинную» таблицу в «широкую»: товары по строкам, месяцы по столбцам, значения — суммы выручки. `fill_value=0` заменяет отсутствующие сочетания (книг в январе не продавали) нулями; без него были бы `NaN`.
- Проверка вручную: ручки в январе — `10 × 1.5 + 4 × 1.5 = 21`, чашки — `3 × 6 + 8 × 6 = 66`; сумма за январь `87.0`.
- `pct_change()` считает относительное изменение к предыдущему значению: `109.6 / 87.0 − 1 ≈ 0.26`, то есть рост на 26 %. У первого месяца предыдущего значения нет, поэтому `NaN`.
- Доля региона — деление `Series` на число: операция применяется к каждому элементу сразу (векторизация). Север даёт 53 % выручки.
- Лучший товар по региону: суммы по паре «регион + товар» сортируются по убыванию, `drop_duplicates("region")` оставляет первую (наибольшую) строку каждого региона. В итоге на севере лидируют книги (60.0), на юге чашки (48.0).
- Весь расчёт — без единого цикла `for`; каждый шаг читается как предложение: сгруппировать, просуммировать, сравнить.

## Какие ошибки делают чаще всего

Самая частая ошибка новичка — писать цикл по строкам (`for _, row in df.iterrows()`) там, где есть операция над столбцом. Цикл на порядки медленнее и длиннее. Второй источник ошибок — типы: числа, прочитанные как строки (из-за пробела или запятой в данных), молча дают конкатенацию вместо сложения; после чтения всегда стоит проверить `df.dtypes`. Третий — неявные предположения о пропусках: `sum` пропускает `NaN`, а `count` не считает их, тогда как `size` считает все строки (`pd.Series([1, None, 3])` даёт `count() = 2` и `size = 3`). Четвёртый — копии и представления: изменение выборки может не затрагивать исходную таблицу, поэтому результат фильтра сохраняют в новую переменную явно.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| численные расчёты, матрицы, массивы одного типа | NumPy | быстрые операции над `ndarray` |
| таблица до нескольких миллионов строк, исследование данных | pandas | зрелая экосистема, много примеров |
| большие таблицы, скорость, параллельность | Polars | выражения, многопоточность, ленивый режим |
| данные уже в реляционной базе | SQL ([модуль 20](../20-databases/basics.ru.md)) | агрегация на стороне сервера, не нужно вытягивать всё |
| десяток строк и один раз | обычные списки и словари | библиотека избыточна |
| данные не помещаются в память одной машины | распределённые движки (Spark, Dask) | другой масштаб |

Сравнение с другими языками: pandas близок к `data.frame` в R; в .NET похожую роль играют LINQ-запросы над коллекциями, но без табличных типов и векторизации. SQL решает те же задачи группировки на стороне базы ([трек SQL](../../../sql/overview.ru.md)); pandas и Polars удобны, когда данные уже в файле или в памяти.

## Попробуйте сами

1. Выберите строки, где `qty > 5` и `region == "north"`, написав `df[df.qty > 5 and df.region == "north"]`. Что произойдёт?
2. Чем отличается `df.loc[0:2]` от `df.iloc[0:2]` по числу строк?
3. Посчитайте выручку по месяцам на Polars. Совпадёт ли результат с pandas?
4. Сложите массив формы `(2, 3)` с массивом `[1, 2]`. Что скажет NumPy?

<details>
<summary>Ответы</summary>

1. `ValueError: The truth value of a Series is ambiguous`: `and` требует одно значение истинности, а не столбец. Нужны `&` и скобки: `df[(df.qty > 5) & (df.region == "north")]`.
2. `loc[0:2]` включает конец и возвращает 3 строки (метки 0, 1, 2), `iloc[0:2]` — срез по позициям без конца: 2 строки.
3. Совпадёт: `2026-01 → 87.0`, `2026-02 → 109.6` (`group_by("month").agg(pl.col("revenue").sum())`, затем `sort("month")`; без сортировки порядок групп в Polars не гарантирован).
4. `ValueError: operands could not be broadcast together with shapes (2,3) (2,)`: формы сравниваются с конца, `3` и `2` не равны и ни одна не равна 1.

</details>

## Частые ошибки

- Циклы `for` по строкам вместо операций над столбцами.
- `and`/`or` вместо `&`/`|` в условиях; забытые скобки.
- Ожидать, что `loc[0:2]` вернёт две строки: срез по меткам включает конец.
- Числа или даты, прочитанные как строки, — проверяйте `dtypes`.
- Путать `size` (все строки) и `count` (без пропусков).

## Итоги

- Операции над целыми столбцами (векторизация) заменяют циклы и работают на порядки быстрее.
- NumPy хранит однотипные данные в `ndarray`; формы разной размерности согласуются правилом broadcasting.
- pandas: `DataFrame` и `Series`; выбор через `loc`, `iloc`, маски и `query`; условия объединяют `&`, `|`, `~`.
- `groupby` + агрегаты и `pivot_table` отвечают на вопросы «сколько по группам»; после чтения данных проверяйте `dtypes`.
- Polars задаёт вычисления выражениями `pl.col(...)` и подходит для больших таблиц.

**Дальше:** это последний модуль дорожной карты трека. Закрепить материал помогут квиз и упражнения модулей, [библиотеки трека](../../libraries/pydantic/overview.ru.md) и [обзор трека](../../overview.ru.md). Углубление по теме — [продвинутая теория этого модуля](advanced.ru.md): соединения таблиц, пропуски, даты, ленивый режим Polars.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): соединения, пропуски, даты, ленивый Polars
- [18 · Производительность: NumPy и векторизация](../18-performance/advanced.ru.md#numpy-и-векторизация)

## Источники

- [NumPy: the absolute basics for beginners](https://numpy.org/doc/stable/user/absolute_beginners.html)
- [NumPy: Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [pandas: 10 minutes to pandas](https://pandas.pydata.org/docs/user_guide/10min.html)
- [pandas: Indexing and selecting data](https://pandas.pydata.org/docs/user_guide/indexing.html)
- [pandas: Group by: split-apply-combine](https://pandas.pydata.org/docs/user_guide/groupby.html)
- [Polars: Getting started](https://docs.pola.rs/user-guide/getting-started/)
