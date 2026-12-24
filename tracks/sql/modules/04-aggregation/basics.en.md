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
updated: 2026-12-24
---

# Aggregation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md), [joins](../03-joins/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 03](../03-joins/basics.en.md) rows were joined and now they must be reduced to totals: sums, counts, averages. Totals are what reports need. By the end of the module the reader can:

- compute `count`, `sum`, `avg`, `min`, `max` and know how they treat `NULL`;
- group rows with `GROUP BY` and select groups with `HAVING`;
- build conditional aggregates with `FILTER` and group by an expression.

## The model: piles of cards and an abacus

An **aggregate function** reduces a set of rows to one value: “how many”, “for what sum”, “the most expensive”. Without grouping the reduction runs over the whole table and the result is one row. **Grouping** (`GROUP BY`) lays the cards in piles with the same value (the region) and computes the total for each pile separately. Rows are selected twice: **`WHERE`** picks cards before laying out and **`HAVING`** picks piles after counting. Aggregates skip `NULL` (except `count(*)`) so empty values do not distort a sum but affect an average.

```mermaid
flowchart LR
  T["sales: 8 rows"] --> W["WHERE: keep rows"]
  W --> G["GROUP BY region: piles"]
  G --> A["sum, count, avg per pile"]
  A --> H["HAVING: keep piles"]
  H --> R["result: one row per pile"]
```

## Preparation

The examples of the module use the `sales` table: eight sales in three regions (north, south, east) over three months. The `discount` field is filled in three rows and holds `NULL` in the others. The script creates the table and the data; the queries from the sections run in `psql` after it.

```sql
CREATE TABLE sales (id int PRIMARY KEY, region text NOT NULL, product text NOT NULL, qty int NOT NULL,
                    price numeric(8,2) NOT NULL, discount numeric(3,2), sold_on date NOT NULL);
INSERT INTO sales VALUES
  (1, 'north', 'pen',  10,  1.40, NULL, '2026-01-10'),
  (2, 'north', 'pen',   5,  1.50, NULL, '2026-01-15'),
  (3, 'south', 'pen',  20,  1.45, NULL, '2026-01-20'),
  (4, 'north', 'book',  2, 12.50, 0.10, '2026-02-05'),
  (5, 'south', 'book',  4, 11.25, 0.05, '2026-02-18'),
  (6, 'east',  'book',  3, 12.00, NULL, '2026-03-02'),
  (7, 'east',  'lamp',  2, 29.00, 0.10, '2026-03-09'),
  (8, 'south', 'lamp',  1, 30.00, NULL, '2026-03-20');
```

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

## A scenario: a sales report

The `sales` table stores eight sales in three regions. Four queries show `FILTER` for conditional aggregates, the behaviour of `avg` with `NULL`, selecting groups with `HAVING` and an aggregate over an empty set.

```sql
-- 1. One pass, several aggregates: FILTER counts a part of the rows
SELECT region,
       sum(qty * price)                                          AS revenue,
       sum(qty * price) FILTER (WHERE discount IS NOT NULL)      AS discounted_revenue,
       count(*) FILTER (WHERE discount IS NULL)                  AS full_price_sales
FROM sales GROUP BY region ORDER BY region;

-- 2. Average over NULL: avg skips empty values
SELECT avg(discount) AS avg_discount_all_rows, avg(coalesce(discount, 0)) AS avg_discount_with_zero FROM sales;

-- 3. Regions by revenue share, only those above 30 % (HAVING works on groups)
SELECT region, sum(qty * price) AS revenue,
       round(100 * sum(qty * price) / (SELECT sum(qty * price) FROM sales), 1) AS share_pct
FROM sales GROUP BY region
HAVING sum(qty * price) > 0.3 * (SELECT sum(qty * price) FROM sales)
ORDER BY revenue DESC;

-- 4. An aggregate over an empty set
SELECT count(*) AS n, sum(qty) AS total_qty FROM sales WHERE region = 'west';
```

```text
-- 1. One pass, several aggregates: FILTER counts a part of the rows
SELECT region,
       sum(qty * price)                                          AS revenue,
       sum(qty * price) FILTER (WHERE discount IS NOT NULL)      AS discounted_revenue,
       count(*) FILTER (WHERE discount IS NULL)                  AS full_price_sales
FROM sales GROUP BY region ORDER BY region;
 region | revenue | discounted_revenue | full_price_sales 
--------+---------+--------------------+------------------
 east   |   94.00 |              58.00 |                1
 north  |   46.50 |              25.00 |                2
 south  |  104.00 |              45.00 |                2
(3 rows)

-- 2. Average over NULL: avg skips empty values
SELECT avg(discount) AS avg_discount_all_rows, avg(coalesce(discount, 0)) AS avg_discount_with_zero FROM sales;
 avg_discount_all_rows  | avg_discount_with_zero 
------------------------+------------------------
 0.08333333333333333333 | 0.03125000000000000000
(1 row)

-- 3. Regions by revenue share, only those above 30 % (HAVING works on groups)
SELECT region, sum(qty * price) AS revenue,
       round(100 * sum(qty * price) / (SELECT sum(qty * price) FROM sales), 1) AS share_pct
FROM sales GROUP BY region
HAVING sum(qty * price) > 0.3 * (SELECT sum(qty * price) FROM sales)
ORDER BY revenue DESC;
 region | revenue | share_pct 
--------+---------+-----------
 south  |  104.00 |      42.5
 east   |   94.00 |      38.4
(2 rows)

-- 4. An aggregate over an empty set
SELECT count(*) AS n, sum(qty) AS total_qty FROM sales WHERE region = 'west';
 n | total_qty 
---+-----------
 0 |          
(1 row)
```

### Walkthrough

- Query 1: `FILTER (WHERE ...)` limits the rows that take part in one particular aggregate; one pass over the table gives the full revenue, the revenue of discounted sales and the number of sales without a discount.
- Query 2: `avg(discount)` averages only the three non-empty values while `avg(coalesce(discount, 0))` takes all eight rows so the second number is smaller. Which meaning is needed is decided by the task: “the average discount among discounted sales” or “the average discount over all sales”.
- Query 3: `HAVING` selects groups by an aggregate (`> 30 %` of the total revenue) and the share is computed by a subquery that returns one number. A condition in `WHERE` cannot refer to `sum(...)`: it runs before grouping.
- Query 4: without `GROUP BY` over an empty set `count(*)` is `0` and `sum(qty)` is `NULL`: the sum of an empty set is not zero but unknown.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| totals by groups (by region, month) | `GROUP BY` and aggregates | a loop over rows in the application |
| conditions on a group total (revenue above a threshold) | `HAVING` | `WHERE`: it runs before grouping |
| several conditional totals in one pass | `FILTER (WHERE ...)` | several queries or `CASE` inside an aggregate |
| the number of distinct values | `count(DISTINCT x)` | a subquery with `DISTINCT` |
| a total next to every row without collapsing | window functions ([module 08](../08-window-functions/basics.en.md)) | `GROUP BY` with a join back |
| totals by time | `date_trunc` and `GROUP BY` | `to_char` ignoring the order |

Comparison with analogues: `GROUP BY` corresponds to `groupby` in [pandas](../../../python/overview.en.md) and `reduce` by keys in [JavaScript](../../../javascript/overview.en.md) but runs inside the database and uses indexes and statistics ([query plans](../11-query-plans/basics.en.md)). Unlike window functions grouping reduces the number of rows. For data warehouses with reports over billions of rows columnar databases are used ([ClickHouse](../../../clickhouse/overview.en.md)).

## Try it yourself

1. What do `count(discount)` and `count(*)` show on the `sales` table?
2. Why does `WHERE sum(qty) > 10` cause an error while `HAVING sum(qty) > 10` does not?
3. What does `sum(qty)` return for a region without sales if the query has no `GROUP BY`?

<details>
<summary>Answers</summary>

1. `count(discount)` = 3 (only non-empty ones), `count(*)` = 8 (section “Aggregate functions”).
2. `WHERE` runs before grouping and the sums are not computed yet; `HAVING` checks the already computed aggregates of groups.
3. `NULL`: the sum over an empty set is unknown, not zero (query 4 of the scenario). A zero value is given by `coalesce(sum(qty), 0)`.

</details>

## Summary

- Aggregates (`count`, `sum`, `avg`, `min`, `max`) reduce a set of rows to one value and skip `NULL`.
- `GROUP BY` forms groups; only grouping columns and aggregates may go in the select list.
- `WHERE` picks rows before grouping and `HAVING` picks groups after.
- `FILTER (WHERE ...)` builds conditional aggregates in one pass; `count(DISTINCT x)` counts distinct values.
- The sum and average over an empty set are `NULL` and `count(*)` is zero.

**Next:** reports read data, but how does it get into tables and change? Insert, update and delete are in [module 05](../05-data-modification/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: GROUPING SETS, CUBE, and ROLLUP](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-GROUPING-SETS)
- [PostgreSQL: Aggregate Expressions](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-AGGREGATES)
