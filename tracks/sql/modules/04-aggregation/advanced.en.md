---
title: "Aggregation: advanced"
lang: en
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

# Aggregation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## FILTER and pivot tables

`FILTER (WHERE ...)` applies an aggregate only to suitable rows: a pivot table in one query.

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

`east` has no `pen` sales, so `sum` is empty (`NULL`) while `count(*) FILTER` gives 0.

## Collecting values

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

`string_agg` joins strings, `array_agg` builds an array; `ORDER BY` inside the aggregate sets element order.

## NULL and empty sets

```sql
SELECT avg(discount) AS avg_disc, sum(discount) AS sum_disc, avg(COALESCE(discount,0)) AS avg_zero FROM sales;
```

```text
        avg_disc        | sum_disc |        avg_zero
------------------------+----------+------------------------
 0.11666666666666666667 |     0.35 | 0.04375000000000000000
(1 row)
```

`avg(discount)` skips `NULL`: the average over three values (0.1166…). Counting `NULL` as 0 gives 0.04375 — a different question, and the choice must be deliberate.

Without `GROUP BY` an aggregate over an empty set returns one row:

```sql
SELECT sum(qty) FROM sales WHERE region='west';
```

```text
 sum
-----

(1 row)
```

With `GROUP BY` an empty set gives zero rows:

```sql
SELECT region, sum(qty) FROM sales WHERE region='west' GROUP BY region;
```

```text
 region | sum
--------+-----
(0 rows)
```

## ROLLUP, CUBE, GROUPING SETS

`ROLLUP (a, b)` — totals by `(a, b)`, `(a)` and grand total:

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

`GROUPING SETS` lists the needed sets, and `GROUPING()` tells a "total" `NULL` from a real one:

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

`CUBE (a, b)` — all combinations:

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

## Statistical aggregates

```sql
SELECT bool_or(discount IS NOT NULL) AS any_disc, bool_and(qty > 0) AS all_pos, percentile_cont(0.5) WITHIN GROUP (ORDER BY qty) AS median_qty, mode() WITHIN GROUP (ORDER BY product) AS top_product FROM sales;
```

```text
 any_disc | all_pos | median_qty | top_product
----------+---------+------------+-------------
 t        | t       |        3.5 | book
(1 row)
```

`percentile_cont` (the median) and `mode` are ordered-set aggregates with `WITHIN GROUP`.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: GROUPING SETS, CUBE, and ROLLUP](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-GROUPING-SETS)
- [PostgreSQL: Aggregate Expressions](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-AGGREGATES)
