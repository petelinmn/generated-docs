---
title: "Запросы и агрегации"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 04-queries-and-aggregations
part: 1
levels: [1, 2, 3, 4]
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2027-01-02
---

# Запросы и агрегации

🌐 **Русский** · [English](overview.en.md)

## Коротко

Аналитический SQL ClickHouse — это обычные `SELECT` и `GROUP BY` плюс то, ради чего его выбирают: сотни агрегатных функций, суффиксы-комбинаторы (`If`, `Array`, `OrNull`, `State`), приближённые подсчёты с ограниченной памятью, функции над массивами и воронки. Модуль учит строить отчёты в один запрос и показывает, где поведение отличается от стандартного SQL.

## Ключевые идеи

- Комбинаторы приписываются к имени: `sumIf`, `uniqArray`, `avgOrNull`.
- `argMax(значение, ключ)` берёт значение из «лучшей» строки без подзапроса.
- Приближённые функции обменивают точность на память и скорость.
- Массивы позволяют обрабатывать последовательность событий внутри одной строки.
- `WITH FILL`, `LIMIT BY`, `WITH TOTALS` заменяют привычные обходные приёмы.

## Минимальный пример

```sql
CREATE TABLE sales
(
    day     Date,
    city    LowCardinality(String),
    product LowCardinality(String),
    qty     UInt16,
    price   Decimal(10, 2)
)
ENGINE = MergeTree
ORDER BY (city, day);

INSERT INTO sales VALUES
    ('2026-12-01', 'Oslo', 'mug', 2, 12.50),
    ('2026-12-01', 'Riga', 'mug', 1, 11.00),
    ('2026-12-02', 'Oslo', 'pen', 10, 1.20),
    ('2026-12-02', 'Oslo', 'mug', 1, 12.50),
    ('2026-12-04', 'Riga', 'bag', 1, 40.00),
    ('2026-12-04', 'Oslo', 'bag', 2, 42.00);

SELECT city,
       sum(qty * price) AS revenue,
       sumIf(qty, product = 'mug') AS mugs,
       argMax(product, qty * price) AS biggest_sale
FROM sales
GROUP BY city
ORDER BY revenue DESC;
```

```text
┌─city─┬─revenue─┬─mugs─┬─biggest_sale─┐
│ Oslo │   133.5 │    3 │ bag          │
│ Riga │      51 │    1 │ bag          │
└──────┴─────────┴──────┴──────────────┘
```

## Когда применять, а когда нет

- ✅ Отчёты, дашборды, воронки, удержание по событиям.
- ✅ Приближённый подсчёт, когда погрешность в процент не меняет решений.
- ❌ Приближённые функции в биллинге и сверках.
- ❌ Рассчитывать на порядок значений в `groupArray` без явной сортировки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | группировка, комбинаторы, `argMax`, итоги |
| [2. Продвинутая теория](advanced.ru.md) | окна, массивы, воронки, `WITH FILL`, приближённые функции |
| [3. Экспертная теория](expert.ru.md) | как выполняется агрегация, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 04-queries-and-aggregations level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 04-queries-and-aggregations level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [основы ClickHouse](../01-clickhouse-basics/overview.ru.md), [типы данных](../02-data-types-and-schema/overview.ru.md)
- Дальше: [05 · Загрузка данных](../05-inserting-data/overview.ru.md)
- [SQL-запросы в PostgreSQL](../../../postgresql/modules/02-sql-queries/overview.ru.md) — стандартная основа
- [Агрегации OpenSearch](../../../opensearch/modules/04-aggregations/overview.ru.md) — аналитика в поисковом движке
- [Рецепт: продуктовая аналитика в ClickHouse](../../recipes/product-analytics/overview.ru.md)
