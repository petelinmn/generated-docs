---
title: "Анализ данных: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 21-data-analysis
part: 3
tags: [numpy,pandas,polars,dataframe,data-analysis,vectorization]
versions: "NumPy 2.5, pandas 3.1, Polars 2.2, Python 3.15"
status: draft
updated: 2026-12-04
---

# Анализ данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, NumPy 2.5, pandas 3.1, Polars 2.2.

## Справочник

| Операция | pandas | Polars |
|---|---|---|
| чтение | `read_csv`, `read_parquet`, `read_sql` | `read_csv`/`scan_csv`, `read_parquet`/`scan_parquet`, `read_database` |
| выбор столбцов | `df[cols]` | `select` |
| новые столбцы | `assign`, `df["x"] = …` | `with_columns` |
| фильтр | `df[mask]`, `query` | `filter` |
| группировка | `groupby().agg()` | `group_by().agg()` |
| оконные функции | `groupby().transform()`, `rolling` | `pl.col(...).over(...)`, `rolling_*` |
| соединение | `merge`, `join`, `concat` | `join`, `concat` |
| сводная таблица | `pivot_table`, `melt` | `pivot`, `unpivot` |
| сортировка | `sort_values` | `sort` |
| уникальные | `drop_duplicates`, `nunique` | `unique`, `n_unique` |

| Тип pandas | Назначение |
|---|---|
| `int64`, `float64`, `bool` | NumPy-типы (без пропусков у `int`/`bool`) |
| `Int64`, `Float64`, `boolean` | nullable-типы с `<NA>` |
| `str` (StringDtype) | строки по умолчанию с pandas 3 |
| `category` | повторяющиеся значения |
| `datetime64[us]` (так `read_csv` читает даты в pandas 3), `datetime64[ns]`, `timedelta64`, `period` | время |
| `int64[pyarrow]` и др. | Arrow-типы |

## Внутреннее устройство

### Copy-on-Write

```python
import pandas as pd

df = pd.DataFrame({"a": [1, 2, 3], "b": [10, 20, 30]})
subset = df[df["a"] > 1]
subset["b"] = 0                       # pandas 3: modifies only `subset`, never `df`
print(df["b"].tolist(), subset["b"].tolist())

col = df["a"]
col.iloc[0] = 100                     # a modified copy, the DataFrame is untouched
print(df["a"].tolist())
df.loc[df["a"] > 1, "b"] = -1         # the right way to change the original
print(df["b"].tolist())
```

```text
[10, 20, 30] [0, 0]
[1, 2, 3]
[10, -1, -1]
```

В pandas 3 Copy-on-Write включён всегда: любая выборка (`df[...]`, столбец, `loc`) ведёт себя как независимая копия, а реальное копирование откладывается до первой записи. Цепочное присваивание `df[mask]["b"] = 0` никогда не меняет `df`; меняют исходник одной операцией `df.loc[mask, "b"] = …`. `SettingWithCopyWarning` исчез.

### Строковый тип

```python
import pandas as pd

s = pd.Series(["pen", "cup", None])
print(s.dtype, s.dtype.storage, s.str.upper().tolist())
print(pd.Series(["a"], dtype=object).dtype, pd.Series(["a"], dtype="string[pyarrow]").dtype)
```

```text
str pyarrow ['PEN', 'CUP', nan]
object string
```

С pandas 3 строки по умолчанию хранятся в `StringDtype` (`str`); здесь, с установленным PyArrow, `dtype.storage` равен `"pyarrow"`. Это быстрее и экономнее `object`.

### Представления и копии в NumPy

```python
import numpy as np

a = np.arange(6)
view = a[1:4]                  # slicing gives a view: shared memory
view[0] = 99
print(a, np.shares_memory(a, view))
copy = a[[1, 2, 3]]            # fancy indexing gives a copy
copy[0] = -1
print(a, np.shares_memory(a, copy))
```

```text
[ 0 99  2  3  4  5] True
[ 0 99  2  3  4  5] False
```

Срезы — представления с общей памятью, «модные» индексы и маски — копии. `np.shares_memory` проверяет. Нужна независимая копия — `.copy()`.

### Оптимизатор Polars

```python
import polars as pl

lf = (pl.scan_csv("sales.csv")
      .with_columns(revenue=pl.col("qty") * pl.col("price"))
      .filter(pl.col("region") == "south")
      .select("product", "revenue"))
print(lf.explain())
```

```text
simple π 2/2 ["product", "revenue"]
   WITH_COLUMNS:
   [(col("qty").cast(Float64) * col("price")).alias("revenue")] 
    simple π 3/3 ["product", "qty", "price"]
      Csv SCAN [sales.csv]
      PROJECT 4/5 COLUMNS
      SELECTION: col("region") == "south"
      ESTIMATED ROWS: 9
```

План читается снизу вверх: фильтр перенесён в чтение файла (`SELECTION`), читаются только нужные столбцы (`PROJECT`). Так ленивый режим экономит память и время.

### Память

```python
import pandas as pd

df = pd.DataFrame({"region": ["north", "south"] * 50_000, "qty": range(100_000)})
before = df.memory_usage(deep=True).sum()
df["region"] = df["region"].astype("category")
after = df.memory_usage(deep=True).sum()
print(df["region"].cat.categories.tolist(), "category saves over 50%:", after < before / 2)
```

```text
['north', 'south'] category saves over 50%: True
```

`memory_usage(deep=True)` учитывает строки. `category` хранит каждое значение один раз и коды; `pd.to_numeric(..., downcast=)` уменьшает числовые типы.

## Подвохи

### Целые и NaN

```python
import pandas as pd

df = pd.DataFrame({"id": [1, 2, 3]})
other = pd.DataFrame({"id": [1, 2], "score": [10, 20]})
merged = df.merge(other, on="id", how="left")
print(merged["score"].dtype, merged["score"].tolist())     # int became float because of NaN
print(merged["score"].astype("Int64").tolist())
```

```text
float64 [10.0, 20.0, nan]
[10, 20, <NA>]
```

### Выравнивание по индексу

```python
import pandas as pd

q1 = pd.Series({"pen": 10, "cup": 3})
q2 = pd.Series({"cup": 5, "book": 2})
print(q1 + q2)                          # aligned by index, missing -> NaN
print(q1.add(q2, fill_value=0))
```

```text
book    NaN
cup     8.0
pen     NaN
dtype: float64
book     2.0
cup      8.0
pen     10.0
dtype: float64
```

Операции между `Series` выравниваются по меткам индекса, а не по позициям: несовпавшие метки дают NaN. Это частая причина «внезапных» пропусков после арифметики.

### Переполнение и сравнение float

```python
import numpy as np

a = np.array([2_000_000_000, 2_000_000_000], dtype=np.int32)
print(a.sum(), a.sum(dtype=np.int64), a + a)                 # wraps around silently
print(0.1 + 0.2 == 0.3, np.isclose(0.1 + 0.2, 0.3))
```

```text
4000000000 4000000000 [-294967296 -294967296]
False True
```

Целые NumPy фиксированного размера переполняются **молча**; для float сравнивают с допуском (`np.isclose`).

### Ещё

- `groupby` по умолчанию сортирует ключи и исключает NaN-ключи (`dropna=False` — оставить).
- `inplace=True` почти никогда не экономит память и мешает цепочкам.
- `df.loc[0:2]` включает метку 2, `df.iloc[0:2]` — нет.
- Чтение CSV с `,` как десятичным разделителем требует `decimal=","`.

## Компромиссы и альтернативы

- **pandas или Polars**: pandas — экосистема, Jupyter, совместимость с библиотеками; Polars — скорость, многопоточность, строгий API, ленивые запросы. Обмен между ними — через Arrow (`pl.from_pandas`, `df.to_pandas()`).
- **DuckDB**: SQL поверх Parquet, CSV и `DataFrame` в памяти — часто проще для аналитических запросов.
- **Dask, Spark, Ray**: распределённая обработка, когда данные не помещаются на одну машину.
- **NumPy или чистый Python**: для маленьких данных и простой логики библиотека не нужна; NumPy окупается на тысячах элементов и больше.

## Вопросы с собеседований

<details><summary>1. Почему NumPy быстрее списков Python?</summary>

Однотипные данные в непрерывной памяти и операции, выполняемые в скомпилированном коде для всего массива сразу — без объектов Python на элемент и интерпретатора в цикле.

→ [basics](basics.ru.md#numpy)

</details>

<details><summary>2. Что такое broadcasting?</summary>

Правило, по которому NumPy выполняет операции над массивами разной формы: размерности сравниваются с конца, размер 1 растягивается. Так `(2, 2) * (2,)` умножает каждую строку.

→ [basics](basics.ru.md#broadcasting)

</details>

<details><summary>3. Чем `loc` отличается от `iloc`?</summary>

`loc` — по меткам индекса и именам столбцов (срез включает конец), `iloc` — по позициям (срез не включает конец).

→ [basics](basics.ru.md#выборка-и-фильтры)

</details>

<details><summary>4. Как работает `groupby`?</summary>

Split–apply–combine: строки разбиваются на группы по ключу, к каждой применяется агрегация или преобразование, результаты объединяются. Именованные агрегации — `agg(name=(column, func))`.

→ [basics](basics.ru.md#группировка)

</details>

<details><summary>5. Что изменилось в pandas 3.0?</summary>

Copy-on-Write всегда включён: любая выборка ведёт себя как копия, `SettingWithCopyWarning` и цепочное присваивание больше не работают; строки по умолчанию хранятся в типе `str` (StringDtype).

→ [expert](expert.ru.md#copy-on-write)

</details>

<details><summary>6. Почему целый столбец стал `float64` после `merge`?</summary>

Появились пропуски, а `int64` из NumPy не умеет хранить NaN. Решение — nullable-тип `Int64` или Arrow-типы.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>7. Зачем `apply(axis=1)` — плохая идея?</summary>

Это цикл Python по строкам с созданием `Series` на каждую — на порядки медленнее векторных операций над столбцами.

→ [advanced](advanced.ru.md#векторизация-вместо-apply)

</details>

<details><summary>8. Чем Polars отличается от pandas?</summary>

Polars написан на Rust, использует Apache Arrow, многопоточный, без индекса строк, с API выражений и ленивым режимом, где оптимизатор переставляет фильтры и выбирает только нужные столбцы.

→ [advanced](advanced.ru.md#ленивые-запросы-polars)

</details>

<details><summary>9. Что такое ленивое выполнение в Polars?</summary>

`scan_*`/`.lazy()` строят план запроса; `collect()` оптимизирует его (проталкивание фильтров и проекций) и выполняет. `explain()` показывает план.

→ [expert](expert.ru.md#оптимизатор-polars)

</details>

<details><summary>10. Чем Parquet лучше CSV?</summary>

Колоночный, типизированный, сжатый формат: быстрее чтение, меньше размер, сохраняются типы, можно читать только нужные столбцы.

→ [advanced](advanced.ru.md#форматы-файлов)

</details>

<details><summary>11. Чем срез массива NumPy отличается от выборки списком индексов?</summary>

Срез — представление (view) с общей памятью, изменение видно в исходном массиве; fancy indexing и маски создают копию.

→ [expert](expert.ru.md#представления-и-копии-в-numpy)

</details>

<details><summary>12. Как уменьшить память `DataFrame`?</summary>

Категориальный тип для повторяющихся строк, меньшие числовые типы (`downcast`), Arrow-типы, чтение только нужных столбцов.

→ [expert](expert.ru.md#память)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [18 · Производительность](../18-performance/overview.ru.md)
- [C#: LINQ](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [pandas 3.0: What's new](https://pandas.pydata.org/docs/whatsnew/v3.0.0.html)
- [pandas: Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
- [pandas: Nullable integer data type](https://pandas.pydata.org/docs/user_guide/integer_na.html)
- [pandas: Scaling to large datasets](https://pandas.pydata.org/docs/user_guide/scale.html)
- [NumPy: Copies and views](https://numpy.org/doc/stable/user/basics.copies.html)
- [Polars: Query plan](https://docs.pola.rs/user-guide/lazy/query-plan/)
- [DuckDB: Python API](https://duckdb.org/docs/stable/clients/python/overview.html)
