---
title: "10 · Производительность и память: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Производительность и память: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Ловушки узких типов

```python
import pandas as pd

city = pd.Series(["Riga", "Porto", "Riga"], dtype="category")
print("codes:", city.cat.codes.tolist(), "categories:", city.cat.categories.tolist())
only = city[city == "Riga"]
print("after a filter:", only.value_counts().to_dict())
print("cleaned:", only.cat.remove_unused_categories().value_counts().to_dict())
other = pd.Series(["Turin"], dtype="category")
print("concat of different categories:", pd.concat([city, other]).dtype)
try:
    city[0] = "Oslo"
except TypeError as error:
    print("TypeError:", str(error).split(",")[0])
small = pd.Series([100, 100], dtype="int8")
print("int8:", (small + small).tolist(), "| sum:", small.sum())
```

```bash
python cats.py
```

```text
codes: [1, 0, 1] categories: ['Porto', 'Riga']
after a filter: {'Riga': 2, 'Porto': 0}
cleaned: {'Riga': 2}
concat of different categories: str
TypeError: Cannot setitem on a Categorical with a new category (Oslo)
int8: [-56, -56] | sum: 200
```

- После фильтра старые категории остаются: в `groupby` они дадут пустые группы, если `observed=False`.
- Разные наборы категорий при склейке возвращают обычный текст: задайте общий `CategoricalDtype`.
- `int8` молча переполнился: 100 + 100 = −56. `sum()` считает в `int64`, а сложение столбцов — нет.

## Как лежат данные

- Числовые столбцы NumPy одного типа pandas хранит **блоком**. Много вставок столбцов по одному дробят его: предупреждение `PerformanceWarning: DataFrame is highly fragmented`, лечится `concat(axis=1)` или `copy()`.
- Строки в pandas 3 — тип `str` поверх Arrow: одна лента символов вместо объектов Python.
- Copy-on-write: срезы и `assign` не копируют данные, пока их не изменили.

## Профилирование

| Инструмент | Что показывает |
|---|---|
| `%timeit`, `perf_counter` | время выражения |
| `cProfile`, `py-spy` | какие функции заняли время |
| `memory_usage(deep=True)`, `info(memory_usage="deep")` | память таблицы |
| `tracemalloc` | пик выделений Python и NumPy, но не Arrow |

## Другие двигатели

| Средство | Когда |
|---|---|
| `df.eval`, `df.query` | длинные выражения на больших таблицах |
| Numba | пошаговая логика над массивами |
| DuckDB | SQL по DataFrame и Parquet |
| Polars | все ядра и план запроса |
| Dask, Spark | кластер |

## Подвохи

- Замер на тысяче строк обманывает: накладные расходы pandas велики для маленьких таблиц.
- `inplace=True` не экономит память.
- `category` для почти уникальных значений занимает больше текста.
- `low_memory` в `read_csv` может дать столбец разных типов: задайте `dtype`.
- `sort=False` в `groupby` ускоряет, если порядок не важен.

## Вопросы с собеседований

<details>
<summary>Почему векторные операции быстрее цикла?</summary>


Скомпилированный код идёт по плотной памяти без объектов Python.


</details>

<details>
<summary>Ускоряет ли `apply`?</summary>


Нет, это цикл Python.


</details>

<details>
<summary>Когда выгоден `category`?</summary>


Мало разных значений и много повторов.


</details>

<details>
<summary>Чем Parquet лучше CSV?</summary>


Типы, сжатие, чтение отдельных столбцов и отбор строк.


</details>

<details>
<summary>Как посчитать среднее по порциям?</summary>


Сложить суммы и количества, потом разделить.


</details>

<details>
<summary>Как обработать файл больше памяти?</summary>


Нужные столбцы, порции, Polars или DuckDB.


</details>

<details>
<summary>Чем опасен `int8`?</summary>


Переполнением без предупреждения.


</details>

<details>
<summary>Почему нельзя добавлять строки в цикле?</summary>


Каждый раз копируется вся таблица.


</details>

<details>
<summary>С чего начать ускорение?</summary>


С замера самого медленного шага.


</details>

<details>
<summary>Помогают ли потоки?</summary>


pandas почти всё считает в одном; параллельность дают Polars, DuckDB или процессы.


</details>

## Чек-лист code review

- Нет `iterrows` и `apply(axis=1)` в расчётах.
- Читаются только нужные столбцы.
- Узкие типы проверены на переполнение и точность.
- Ускорение подтверждено замером на настоящем объёме.
- Результат сверен со старым кодом.

## Связанные материалы

- [Массивы NumPy](../01-numpy-arrays/overview.ru.md)
- [Загрузка и сохранение](../03-loading-data/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Форматы файлов](../../../data-engineering/modules/02-file-formats/overview.ru.md)

## Источники

- [Categorical data](https://pandas.pydata.org/docs/user_guide/categorical.html)
- [PyArrow functionality](https://pandas.pydata.org/docs/user_guide/pyarrow.html)
