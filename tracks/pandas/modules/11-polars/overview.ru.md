---
title: "11 · Polars"
lang: ru
track: pandas
kind: module
doc: overview
slug: 11-polars
part: 3
levels: [1, 2, 3, 4]
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Polars

🌐 **Русский** · [English](overview.en.md)

> Polars — библиотека таблиц на Rust. Вы описываете, что получить, а она решает, в каком порядке и на скольких ядрах это считать.

## Коротко

Модуль решает знакомые задачи лавки выражениями Polars, смотрит на план ленивого запроса и сравнивает время с pandas.

## Ключевые идеи

- Выражение (`pl.col("packs").sum()`) — описание расчёта, а не результат.
- Нет индекса: строки ищут по столбцам.
- Ленивый запрос сначала оптимизируется, потом выполняется.
- `null` и `NaN` — разные вещи.
- `over` — оконный расчёт внутри группы.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| большие файлы, тяжёлые группировки | Polars |
| библиотеки ждут pandas (seaborn, statsmodels) | pandas или `to_pandas()` |
| небольшой анализ, команда знает pandas | pandas |
| запросы на SQL | DuckDB или `pl.SQLContext` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | выражения, ленивый запрос, сравнение с pandas |
| [2. Продвинутая теория](advanced.ru.md) | окна, условия, потоковый режим, перевод с pandas |
| [3. Экспертная теория](expert.ru.md) | отличия, оптимизатор, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 11-polars level 5` |
| 6. Тесты | пока не создан — `/learn pandas 11-polars level 6` |

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Производительность и память](../10-performance-and-memory/overview.ru.md)
- [Форматы файлов](../../../data-engineering/modules/02-file-formats/overview.ru.md)
- [12 · Связь с другими инструментами (NumPy)](../../../numpy/modules/12-interop/overview.ru.md)
