---
title: "Aggregation: basics"
lang: en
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

# Aggregation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md), [joins](../03-joins/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, the output was copied from the run. The `sales` table: 8 sales in three regions (the `discount` field is non-`NULL` in three rows).

## Aggregate functions

```sql
SELECT count(*) AS rows, count(discount) AS with_discount, sum(qty) AS units, avg(qty) AS avg_qty, min(price), max(price) FROM sales;
```

```text
 rows | with_discount | units |      avg_qty       | min  |  max
------+---------------+-------+--------------------+------+-------
    8 |             3 |    47 | 5.8750000000000000 | 1.40 | 30.00
(1 row)
```

`count(*)` counts rows (8), `count(discount)` only non-empty ones (3). `avg(qty)` = 47 / 8.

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

Each combination of `GROUP BY` values forms a group.

## The select-list rule

A column that is not in `GROUP BY` cannot be selected without an aggregate:

```sql
SELECT region, product, sum(qty) FROM sales GROUP BY region;
```

```text
ERROR:  column "sales.product" must appear in the GROUP BY clause or be used in an aggregate function
LINE 1: SELECT region, product, sum(qty) FROM sales GROUP BY region;
                       ^
```

## WHERE and HAVING

`WHERE` selects rows before grouping:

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

`HAVING` selects groups by an aggregate's value:

```sql
SELECT region, sum(qty*price) AS revenue FROM sales GROUP BY region HAVING sum(qty*price) > 100 ORDER BY 1;
```

```text
 region | revenue
--------+---------
 south  |  104.00
(1 row)
```

## DISTINCT and grouping by an expression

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: GROUPING SETS, CUBE, and ROLLUP](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-GROUPING-SETS)
- [PostgreSQL: Aggregate Expressions](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-AGGREGATES)
