---
title: "Агрегация: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Агрегация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md), [соединения](../03-joins/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. Таблица `sales`: 8 продаж в трёх регионах (поле `discount` — у трёх строк не `NULL`).

## Агрегатные функции

```sql
SELECT count(*) AS rows, count(discount) AS with_discount, sum(qty) AS units, avg(qty) AS avg_qty, min(price), max(price) FROM sales;
```

```text
 rows | with_discount | units |      avg_qty       | min  |  max
------+---------------+-------+--------------------+------+-------
    8 |             3 |    47 | 5.8750000000000000 | 1.40 | 30.00
(1 row)
```

`count(*)` считает строки (8), `count(discount)` — только непустые (3). `avg(qty)` = 47 / 8.

## GROUP BY

```sql
SELECT region, count(*) AS n, sum(qty * price) AS revenue FROM sales GROUP BY region ORDER BY region;
```

```text
 region | n | revenue
--------+---+---------
 east   | 2 |   94.00
 north  | 3 |   46.50
 south  | 3 |  104.00
(3 rows)
```

```sql
SELECT region, product, sum(qty) AS units FROM sales GROUP BY region, product ORDER BY 1, 2;
```

```text
 region | product | units
--------+---------+-------
 east   | book    |     3
 east   | lamp    |     2
 north  | book    |     2
 north  | pen     |    15
 south  | book    |     4
 south  | lamp    |     1
 south  | pen     |    20
(7 rows)
```

Каждая комбинация значений из `GROUP BY` образует группу.

## Правило списка выбора

Столбец, которого нет в `GROUP BY`, нельзя выбирать без агрегата:

```sql
SELECT region, product, sum(qty) FROM sales GROUP BY region;
```

```text
ERROR:  column "sales.product" must appear in the GROUP BY clause or be used in an aggregate function
LINE 1: SELECT region, product, sum(qty) FROM sales GROUP BY region;
                       ^
```

## WHERE и HAVING

`WHERE` отбирает строки до группировки:

```sql
SELECT region, sum(qty) FROM sales WHERE sold_on >= '2026-02-01' GROUP BY region ORDER BY 1;
```

```text
 region | sum
--------+-----
 east   |   5
 north  |   2
 south  |   5
(3 rows)
```

`HAVING` отбирает группы по значению агрегата:

```sql
SELECT region, sum(qty*price) AS revenue FROM sales GROUP BY region HAVING sum(qty*price) > 100 ORDER BY 1;
```

```text
 region | revenue
--------+---------
 south  |  104.00
(1 row)
```

## DISTINCT и группировка по выражению

```sql
SELECT count(DISTINCT product) AS products, count(DISTINCT region) AS regions FROM sales;
```

```text
 products | regions
----------+---------
        3 |       3
(1 row)
```

```sql
SELECT date_trunc('month', sold_on)::date AS month, count(*), sum(qty*price) AS revenue FROM sales GROUP BY 1 ORDER BY 1;
```

```text
   month    | count | revenue
------------+-------+---------
 2026-01-01 |     3 |   50.50
 2026-02-01 |     2 |   70.00
 2026-03-01 |     3 |  124.00
(3 rows)
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: GROUPING SETS, CUBE, and ROLLUP](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-GROUPING-SETS)
- [PostgreSQL: Aggregate Expressions](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-AGGREGATES)
