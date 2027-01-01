---
title: "11 · Polars: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 11-polars
part: 3
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Polars: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [группировки](../06-groupby/basics.ru.md), [производительность](../10-performance-and-memory/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

pandas выполняет каждую строку кода сразу и почти всегда на одном ядре. Отчёт из пяти шагов создаёт пять промежуточных таблиц, даже если нужна лишь малая часть. К концу модуля читатель умеет:

- писать выражения Polars;
- прочитать план ленивого запроса;
- решить, стоит ли переходить.

## Модель: список покупок

pandas ходит в магазин за каждым продуктом отдельно. Polars просит сначала написать весь **список** — ленивый запрос, — вычёркивает лишнее, объединяет отделы и посылает нескольких помощников (**ядра**) одновременно. **Выражение** — строка списка: «сумма пачек по чаям». Пока не сказано `collect()`, никто никуда не идёт.

```mermaid
flowchart LR
  S[scan_parquet] --> P[plan: filter, columns, groups]
  P --> O[optimizer: filter while reading]
  O --> C[collect: all cores]
```

## Подготовка

```bash
python -m pip install polars
```

## Первые выражения

```python
import polars as pl

sales = pl.DataFrame({
    "tea": ["sencha", "assam", "sencha", "oolong"],
    "packs": [2, 1, 3, 1],
    "price": [450, 300, 450, None],
})
report = (
    sales.with_columns(total=pl.col("packs") * pl.col("price"))
    .filter(pl.col("total").is_not_null())
    .group_by("tea", maintain_order=True)
    .agg(pl.col("packs").sum(), pl.col("total").sum(), orders=pl.len())
    .sort("total", descending=True)
)
print(sales)
print(report)
```

Разбор:

- `with_columns` добавляет столбцы, `filter` отбирает строки, `group_by().agg()` сворачивает.
- Имя нового столбца — просто имя аргумента: `total=...`.
- У олонга цена `null`, поэтому и итог `null`; строка отфильтрована явно.
- Слева нет столбца с номерами: индекса в Polars не существует.

## Ленивый запрос

```python
import polars as pl

query = (
    pl.scan_parquet("sales.parquet")
    .with_columns(total=pl.col("packs") * pl.col("price"))
    .filter(pl.col("city") == "Riga")
    .group_by("tea")
    .agg(pl.col("total").sum())
    .sort("tea")
)
print(type(query).__name__)
print(query.explain())
print(query.collect())
```

```bash
python data.py
python lazy.py
```

```text
LazyFrame
SORT BY [col("tea")]
  AGGREGATE[maintain_order: false]
    [col("total").sum()] BY [col("tea")]
    FROM
    simple π 2/2 ["tea", "total"]
       WITH_COLUMNS:
       [(col("packs") * col("price")).alias("total")] 
        simple π 3/3 ["tea", "packs", "price"]
          Parquet SCAN [sales.parquet]
          PROJECT 4/4 COLUMNS
          SELECTION: col("city") == "Riga"
          ESTIMATED ROWS: 1000000
shape: (4, 2)
┌────────┬───────────┐
│ tea    ┆ total     │
│ ---    ┆ ---       │
│ str    ┆ i64       │
╞════════╪═══════════╡
│ assam  ┆ 495952771 │
│ matcha ┆ 501693013 │
│ oolong ┆ 500977509 │
│ sencha ┆ 503038268 │
└────────┴───────────┘
```

План читают снизу вверх:

- `SELECTION` перенёсся в чтение файла: строки других городов не загружаются.
- `PROJECT` перечисляет нужные столбцы; в большой таблице остальные не читались бы.
- Порядок в коде был другим: фильтр стоял после расчёта. Переставил его оптимизатор.

## Сравнение

```python
import time

import pandas as pd
import polars as pl


def with_pandas():
    sales = pd.read_parquet("sales.parquet")
    riga = sales[sales["city"] == "Riga"]
    return (riga["packs"] * riga["price"]).groupby(riga["tea"]).sum().sort_index().tolist()


def with_polars():
    return (
        pl.scan_parquet("sales.parquet").filter(pl.col("city") == "Riga")
        .group_by("tea").agg((pl.col("packs") * pl.col("price")).sum()).sort("tea")
        .collect()["packs"].to_list()
    )


for function in (with_pandas, with_polars):
    function()  # warm up
    started = time.perf_counter()
    for _ in range(5):
        result = function()
    print(f"{function.__name__}: {(time.perf_counter() - started) / 5 * 1000:.0f} ms", result[:2])
```

```bash
python race.py
```

```text
with_pandas: 237 ms [495952771, 501693013]
with_polars: 29 ms [495952771, 501693013]
```

Замер на одном компьютере. Выигрыш складывается из чтения без лишнего и работы на всех ядрах; на маленькой таблице разницы нет.

## Когда использовать

| Критерий | pandas | Polars | DuckDB |
|---|---|---|---|
| язык | методы и индекс | выражения | SQL |
| ядра | одно | все | все |
| план запроса | нет | ленивый режим | да |
| больше памяти | порциями | потоковый режим | да |
| экосистема | самая широкая | растёт | любая через Arrow |

## Попробуйте сами

<details>
<summary>Уберите `sort("tea")` из ленивого запроса и запустите несколько раз.</summary>


Порядок групп будет меняться: `group_by` его не обещает. Нужен порядок — сортируйте или `maintain_order=True`.


</details>

<details>
<summary>Замените `scan_parquet` на `read_parquet`.</summary>


Файл прочтётся целиком, `collect` станет не нужен, а `explain` пропадёт: запрос выполняется сразу.


</details>

## Ошибки новичка

- ❌ `df[df["packs"] > 2]` по привычке → ✅ `df.filter(pl.col("packs") > 2)`.
- ❌ `map_elements(lambda …)` → ✅ выражение: функция Python отключает и план, и ядра.
- ❌ `collect()` после каждого шага → ✅ один в конце.

## Итоги

- Выражения описывают расчёт, движок выбирает, как его сделать.
- Ленивый режим читает только нужное.
- Индекса нет, порядок групп не обещан.

**Дальше:** расчёт верен, пока верны данные. Как это проверять каждый день — [модуль 12](../12-reliable-pipelines/overview.ru.md).

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Производительность и память](../10-performance-and-memory/overview.ru.md)
- [Форматы файлов](../../../data-engineering/modules/02-file-formats/overview.ru.md)

## Источники

- [Polars: expressions](https://docs.pola.rs/user-guide/concepts/expressions-and-contexts/)
- [Polars: lazy API](https://docs.pola.rs/user-guide/concepts/lazy-api/)
- [Coming from pandas](https://docs.pola.rs/user-guide/migration/pandas/)
