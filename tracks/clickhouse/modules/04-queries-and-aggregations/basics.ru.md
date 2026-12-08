---
title: "Запросы и агрегации: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Запросы и агрегации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** SQL: `SELECT`, `GROUP BY`; [основы ClickHouse](../01-clickhouse-basics/basics.ru.md) · **Время:** ~1 ч

## Группировка

Данные модуля — маленькая таблица продаж:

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

SELECT city, count() AS sales, sum(qty) AS items, sum(qty * price) AS revenue
FROM sales
GROUP BY city
ORDER BY city;
```

```text
┌─city─┬─sales─┬─items─┬─revenue─┐
│ Oslo │     4 │    15 │   133.5 │
│ Riga │     2 │     2 │      51 │
└──────┴───────┴───────┴─────────┘
```

`GROUP BY ALL` группирует по всем неагрегированным колонкам — не нужно повторять список:

```sql
SELECT city, product, sum(qty) AS items
FROM sales
GROUP BY ALL
ORDER BY city, product;
```

```text
┌─city─┬─product─┬─items─┐
│ Oslo │ bag     │     2 │
│ Oslo │ mug     │     3 │
│ Oslo │ pen     │    10 │
│ Riga │ bag     │     1 │
│ Riga │ mug     │     1 │
└──────┴─────────┴───────┘
```

## Комбинаторы

Суффикс меняет поведение любой агрегатной функции:

| Суффикс | Что делает | Пример |
|---|---|---|
| `If` | учитывает строки по условию | `sumIf(qty, city = 'Oslo')` |
| `Distinct` | только различные значения | `sumDistinct(qty)` |
| `Array` | агрегирует элементы массивов | `sumArray(sizes)` |
| `OrNull` | `NULL` для пустого набора | `avgOrNull(qty)` |
| `State`, `Merge` | сохранить и досчитать промежуточное состояние | `uniqState`, `uniqMerge` |

```sql
SELECT sumIf(qty, city = 'Oslo') AS oslo_items,
       countIf(price > 10) AS expensive_sales,
       uniqExact(product) AS products,
       sumDistinct(qty) AS distinct_quantities,
       maxIfOrNull(qty, city = 'Bern') AS bern_max
FROM sales;
```

```text
┌─oslo_items─┬─expensive_sales─┬─products─┬─distinct_quantities─┬─bern_max─┐
│         15 │               5 │        3 │                  13 │     ᴺᵁᴸᴸ │
└────────────┴─────────────────┴──────────┴─────────────────────┴──────────┘
```

Комбинаторы сочетаются: `maxIfOrNull` — максимум по условию, а если подходящих строк нет, то `NULL`.

## Значение из лучшей строки

`argMax(a, b)` возвращает `a` из строки с наибольшим `b`, `argMin` — с наименьшим. Типичная задача «последнее состояние пользователя» решается без соединения:

```sql
SELECT city,
       argMax(product, day) AS last_product,
       max(day) AS last_day,
       argMin(price, price) AS cheapest
FROM sales
WHERE product != 'bag'
GROUP BY city
ORDER BY city;
```

```text
┌─city─┬─last_product─┬───last_day─┬─cheapest─┐
│ Oslo │ pen          │ 2026-12-02 │      1.2 │
│ Riga │ mug          │ 2026-12-01 │       11 │
└──────┴──────────────┴────────────┴──────────┘
```

## Итоги и топы

`WITH TOTALS` добавляет строку общих итогов, `ROLLUP` — промежуточные итоги по уровням, `LIMIT n BY` — первые `n` строк каждой группы.

```sql
SELECT city, sum(qty) AS items
FROM sales
GROUP BY city WITH TOTALS
ORDER BY city;

SELECT city, product, sum(qty) AS items
FROM sales
GROUP BY ROLLUP(city, product)
ORDER BY city, product;
```

```text
┌─city─┬─items─┐
│ Oslo │    15 │
│ Riga │     2 │
└──────┴───────┘

Totals:
┌─city─┬─items─┐
│      │    17 │
└──────┴───────┘
┌─city─┬─product─┬─items─┐
│      │         │    17 │
│ Oslo │         │    15 │
│ Oslo │ bag     │     2 │
│ Oslo │ mug     │     3 │
│ Oslo │ pen     │    10 │
│ Riga │         │     2 │
│ Riga │ bag     │     1 │
│ Riga │ mug     │     1 │
└──────┴─────────┴───────┘
```

В строках итогов ключи принимают значения по умолчанию (пустая строка), а не `NULL`; настройка `group_by_use_nulls = 1` меняет это.

## Ошибки новичка

- Писать `sum(CASE WHEN … THEN … ELSE 0 END)` вместо `sumIf`.
- Соединять таблицу с собой ради последней записи вместо `argMax`.
- Принять строку итогов за группу с пустым названием.
- Выбирать колонку, которой нет ни в `GROUP BY`, ни под агрегатом.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Основы ClickHouse](../01-clickhouse-basics/basics.ru.md)

## Источники

- [ClickHouse: Aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions)
- [ClickHouse: Aggregate function combinators](https://clickhouse.com/docs/sql-reference/aggregate-functions/combinators)
- [ClickHouse: GROUP BY](https://clickhouse.com/docs/sql-reference/statements/select/group-by)
