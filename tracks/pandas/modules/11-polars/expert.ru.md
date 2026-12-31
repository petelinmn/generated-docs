---
title: "11 · Polars: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 11-polars
part: 3
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Polars: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Отличия, которые меняют результат

```python
import pandas as pd
import polars as pl

numbers = pl.Series("n", [1.0, None, float("nan")])
print("null and NaN are different:", numbers.is_null().to_list(), numbers.is_nan().to_list(), "mean:", numbers.mean())
print("pandas: ", pd.Series([1.0, None, float("nan")]).isna().tolist())
frame = pl.DataFrame({"a": [1, 2]})
try:
    frame.with_columns(a="x" + pl.col("a"))
except Exception as error:
    print(type(error).__name__)
print("join:", pl.DataFrame({"k": [1, None]}).join(pl.DataFrame({"k": [None, 1]}), on="k").height, "row: null keys do not match")
print("from pandas and back:", type(pl.from_pandas(pd.DataFrame({"a": [1]})).to_pandas()).__name__)
```

```bash
python differ.py
```

```text
null and NaN are different: [False, True, False] [False, None, True] mean: nan
pandas:  [False, True, True]
InvalidOperationError
join: 1 row: null keys do not match
from pandas and back: DataFrame
```

- `null` — пропуск, `NaN` — особое число. `mean` пропускает `null`, но `NaN` портит ответ. pandas считает пропуском оба. После `from_pandas` проверьте, что `NaN` стал `null`.
- Типы не смешиваются молча: сложить текст с числом нельзя.
- Пустые ключи в `join` не совпадают — как в SQL и не как в pandas.

## Что делает оптимизатор

| Приём | Смысл |
|---|---|
| predicate pushdown | фильтр — как можно ближе к файлу |
| projection pushdown | читать только нужные столбцы |
| common subplan elimination | одинаковое посчитать один раз |
| slice pushdown | `head(10)` не читает весь файл |
| порядок соединений | меньшие промежуточные таблицы |

Работает это только внутри одного ленивого запроса: `collect` в середине и `map_elements` ставят стену.

## Справочник выражений

| Задача | Выражение |
|---|---|
| предыдущая строка в группе | `pl.col("x").shift().over("k")` |
| место | `.rank("dense", descending=True)` |
| первое по дате | `.sort_by("date").first()` |
| строки | `.str.to_lowercase()`, `.str.extract(...)` |
| даты | `.dt.truncate("1mo")`, `.str.to_date("%d/%m/%Y")` |
| списки | `.list.len()`, `explode` |
| условная сумма | `pl.col("x").filter(pl.col("gift")).sum()` |
| скользящее окно | `.rolling_mean(7)` |

## Подвохи

- `count()` не считает `null`, `len()` считает все строки.
- Переполнение целых не проверяется, как и в NumPy.
- `group_by` не сохраняет порядок без `maintain_order`.
- `fork` в `multiprocessing` может зависнуть из-за потоков движка: используйте `spawn`.
- Библиотека меняется быстро: закрепите версию и читайте список изменений.

## Вопросы с собеседований

<details>
<summary>Почему Polars быстрее pandas?</summary>


Все ядра, план запроса, столбцы Arrow, код без интерпретатора.


</details>

<details>
<summary>Что такое выражение?</summary>


Описание расчёта над столбцами, которое выполняется в контексте `select`, `with_columns`, `filter`, `agg`.


</details>

<details>
<summary>Что даёт ленивый режим?</summary>


Оптимизацию всего запроса и чтение только нужного.


</details>

<details>
<summary>Почему `map_elements` медленный?</summary>


Вызывает функцию Python для каждого значения и непрозрачен для плана.


</details>

<details>
<summary>Чем `null` отличается от `NaN`?</summary>


Отсутствие значения против результата неопределённой операции.


</details>

<details>
<summary>Как обойтись без индекса?</summary>


Ключ — обычный столбец: `filter`, `join`, `over`.


</details>

<details>
<summary>Как обработать данные больше памяти?</summary>


`scan_*` и потоковый движок, `sink_parquet`.


</details>

<details>
<summary>Когда остаться на pandas?</summary>


Небольшие данные, зависимость от библиотек, команда без причин менять.


</details>

<details>
<summary>Как передать данные между ними?</summary>


`pl.from_pandas`, `to_pandas`; через Arrow часто без копирования.


</details>

<details>
<summary>Чем он отличается от DuckDB?</summary>


Выражениями Python вместо SQL; возможности движков близки.


</details>

## Чек-лист code review

- Большие файлы читаются через `scan_`.
- `collect` один, в конце.
- Нет `map_elements`, если есть выражение.
- Порядок задан явно там, где он важен.
- `NaN` и `null` различаются намеренно.

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Производительность и память](../10-performance-and-memory/overview.ru.md)
- [Форматы файлов](../../../data-engineering/modules/02-file-formats/overview.ru.md)

## Источники

- [Lazy optimizations](https://docs.pola.rs/user-guide/lazy/optimizations/)
- [Missing data](https://docs.pola.rs/user-guide/expressions/missing-data/)
- [Multiprocessing](https://docs.pola.rs/user-guide/misc/multiprocessing/)
