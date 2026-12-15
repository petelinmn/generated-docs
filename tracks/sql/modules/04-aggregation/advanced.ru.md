---
title: "Агрегация: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Агрегация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## FILTER и сводные таблицы

`FILTER (WHERE ...)` применяет агрегат только к подходящим строкам: сводная таблица в одном запросе.

```sql
SELECT region, sum(qty) FILTER (WHERE product='pen') AS pens, sum(qty) FILTER (WHERE product='book') AS books, count(*) FILTER (WHERE discount IS NOT NULL) AS discounted FROM sales GROUP BY region ORDER BY 1;
```

```text
 region | pens | books | discounted
--------+------+-------+------------
 east   |      |     3 |          0
 north  |   15 |     2 |          1
 south  |   20 |     4 |          2
(3 rows)
```

У `east` нет продаж `pen`, поэтому `sum` пуст (`NULL`), а `count(*) FILTER` даёт 0.

## Сбор значений

```sql
SELECT region, string_agg(DISTINCT product, ', ' ORDER BY product) AS products, array_agg(qty ORDER BY id) AS qtys FROM sales GROUP BY region ORDER BY 1;
```

```text
 region |    products     |   qtys
--------+-----------------+----------
 east   | book, lamp      | {3,2}
 north  | book, pen       | {10,5,2}
 south  | book, lamp, pen | {20,4,1}
(3 rows)
```

`string_agg` склеивает строки, `array_agg` собирает массив; `ORDER BY` внутри агрегата задаёт порядок элементов.

## NULL и пустые наборы

```sql
SELECT avg(discount) AS avg_disc, sum(discount) AS sum_disc, avg(COALESCE(discount,0)) AS avg_zero FROM sales;
```

```text
        avg_disc        | sum_disc |        avg_zero
------------------------+----------+------------------------
 0.11666666666666666667 |     0.35 | 0.04375000000000000000
(1 row)
```

`avg(discount)` пропускает `NULL`: среднее по трём значениям (0.1166…). Если считать `NULL` как 0, получится 0.04375 — это другой вопрос, и выбирать нужно осознанно.

Без `GROUP BY` агрегат по пустому набору возвращает одну строку:

```sql
SELECT sum(qty) FROM sales WHERE region='west';
```

```text
 sum
-----

(1 row)
```

С `GROUP BY` пустой набор даёт ноль строк:

```sql
SELECT region, sum(qty) FROM sales WHERE region='west' GROUP BY region;
```

```text
 region | sum
--------+-----
(0 rows)
```

## ROLLUP, CUBE, GROUPING SETS

`ROLLUP (a, b)` — итоги по `(a, b)`, `(a)` и общий:

```sql
SELECT COALESCE(region,'ALL') AS region, COALESCE(product,'ALL') AS product, sum(qty) FROM sales GROUP BY ROLLUP (region, product) ORDER BY 1,2;
```

```text
 region | product | sum
--------+---------+-----
 ALL    | ALL     |  47
 east   | ALL     |   5
 east   | book    |   3
 east   | lamp    |   2
 north  | ALL     |  17
 north  | book    |   2
 north  | pen     |  15
 south  | ALL     |  25
 south  | book    |   4
 south  | lamp    |   1
 south  | pen     |  20
(11 rows)
```

`GROUPING SETS` перечисляет нужные наборы, а `GROUPING()` отличает «итоговый» `NULL` от настоящего:

```sql
SELECT region, product, sum(qty), GROUPING(region) AS g_region, GROUPING(product) AS g_product FROM sales GROUP BY GROUPING SETS ((region),(product),()) ORDER BY 4,5,1,2;
```

```text
 region | product | sum | g_region | g_product
--------+---------+-----+----------+-----------
 east   |         |   5 |        0 |         1
 north  |         |  17 |        0 |         1
 south  |         |  25 |        0 |         1
        | book    |   9 |        1 |         0
        | lamp    |   3 |        1 |         0
        | pen     |  35 |        1 |         0
        |         |  47 |        1 |         1
(7 rows)
```

`CUBE (a, b)` — все комбинации:

```sql
SELECT region, product, sum(qty) FROM sales GROUP BY CUBE (region, product) ORDER BY 1,2;
```

```text
 region | product | sum
--------+---------+-----
 east   | book    |   3
 east   | lamp    |   2
 east   |         |   5
 north  | book    |   2
 north  | pen     |  15
 north  |         |  17
 south  | book    |   4
 south  | lamp    |   1
 south  | pen     |  20
 south  |         |  25
        | book    |   9
        | lamp    |   3
        | pen     |  35
        |         |  47
(14 rows)
```

## Статистические агрегаты

```sql
SELECT bool_or(discount IS NOT NULL) AS any_disc, bool_and(qty > 0) AS all_pos, percentile_cont(0.5) WITHIN GROUP (ORDER BY qty) AS median_qty, mode() WITHIN GROUP (ORDER BY product) AS top_product FROM sales;
```

```text
 any_disc | all_pos | median_qty | top_product
----------+---------+------------+-------------
 t        | t       |        3.5 | book
(1 row)
```

`percentile_cont` (медиана) и `mode` — упорядоченные агрегаты с `WITHIN GROUP`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: GROUPING SETS, CUBE, and ROLLUP](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-GROUPING-SETS)
- [PostgreSQL: Aggregate Expressions](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-AGGREGATES)
