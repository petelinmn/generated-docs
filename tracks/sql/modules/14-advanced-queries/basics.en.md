---
title: "Advanced queries: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Advanced queries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [window functions](../08-window-functions/basics.en.md), [subqueries and CTEs](../07-subqueries-and-cte/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. Small tables for each task: `logins(user_id, day)`, `events(id, user_id, ts)`, `sales(region, quarter, amount)`, `products(id, category, name, price)`, `edges(src, dst, w)`, `dups(id, email, created)`, `temps(day, t)`. Each technique is a pattern found in real reports and interviews.

## Top-N per group

The two most expensive items in each category. The `row_number()` variant:

```sql
SELECT category, name, price FROM (SELECT *, row_number() OVER (PARTITION BY category ORDER BY price DESC) AS rn FROM products) p WHERE rn <= 2 ORDER BY category, rn;
```

```text
 category | name | price
----------+------+-------
 a        | A2   |    30
 a        | A3   |    20
 b        | B2   |    50
 b        | B1   |     5
 c        | C1   |     7
(5 rows)
```

The `LATERAL` variant (good when there is an index `(category, price DESC)` and few groups):

```sql
SELECT c.category, t.name, t.price FROM (SELECT DISTINCT category FROM products) c CROSS JOIN LATERAL (SELECT name, price FROM products p WHERE p.category = c.category ORDER BY price DESC LIMIT 2) t ORDER BY c.category, t.price DESC;
```

```text
 category | name | price
----------+------+-------
 a        | A2   |    30
 a        | A3   |    20
 b        | B2   |    50
 b        | B1   |     5
 c        | C1   |     7
(5 rows)
```

The result is the same. The choice: `row_number()` reads everything once, `LATERAL` runs a separate query per group.

## Group leader

```sql
SELECT category, (array_agg(name ORDER BY price DESC))[1] AS priciest, max(price) AS max_price FROM products GROUP BY category ORDER BY category;
```

```text
 category | priciest | max_price
----------+----------+-----------
 a        | A2       |        30
 b        | B2       |        50
 c        | C1       |         7
(3 rows)
```

`array_agg(... ORDER BY ...)[1]` takes the value "from the row with the maximum" — a short replacement for a window function when you need one column.

## Pivot tables

In PostgreSQL a pivot table is built with conditional aggregation: `FILTER` for each value. There is no `PIVOT` operator, so the set of columns must be known in advance:

```sql
SELECT region,
  sum(amount) FILTER (WHERE quarter = 1) AS q1,
  sum(amount) FILTER (WHERE quarter = 2) AS q2,
  sum(amount) FILTER (WHERE quarter = 3) AS q3,
  sum(amount) FILTER (WHERE quarter = 4) AS q4,
  sum(amount) AS total
FROM sales GROUP BY region ORDER BY region;
```

```text
 region | q1  | q2  | q3  | q4  | total
--------+-----+-----+-----+-----+-------
 EU     | 100 | 150 | 120 |     |   370
 US     | 200 | 180 |     | 300 |   680
(2 rows)
```

Missing combinations give `NULL`; replace with 0 using `coalesce`:

```sql
SELECT region, coalesce(sum(amount) FILTER (WHERE quarter = 3), 0) AS q3 FROM sales GROUP BY region ORDER BY region;
```

```text
 region | q3
--------+-----
 EU     | 120
 US     |   0
(2 rows)
```

The reverse (unpivot) is `LATERAL (VALUES ...)`:

```sql
SELECT s.region, v.quarter_name, v.amount FROM (SELECT 'EU' AS region, 100 AS q1, 150 AS q2) s CROSS JOIN LATERAL (VALUES ('q1', s.q1), ('q2', s.q2)) AS v(quarter_name, amount);
```

```text
 region | quarter_name | amount
--------+--------------+--------
 EU     | q1           |    100
 EU     | q2           |    150
(2 rows)
```

## Duplicates

Find duplicates and number the records for each email (newest first):

```sql
SELECT id, email, row_number() OVER (PARTITION BY email ORDER BY created DESC) AS rn FROM dups ORDER BY email, rn;
```

```text
 id |  email  | rn
----+---------+----
  4 | a@x.com |  1
  2 | a@x.com |  2
  1 | a@x.com |  3
  3 | b@x.com |  1
  5 | c@x.com |  1
(5 rows)
```

Delete all but the most recent:

```sql
DELETE FROM dups WHERE id IN (SELECT id FROM (SELECT id, row_number() OVER (PARTITION BY email ORDER BY created DESC) AS rn FROM dups) s WHERE rn > 1) RETURNING id, email;
```

```text
 id |  email
----+---------
  1 | a@x.com
  2 | a@x.com
(2 rows)
```

```sql
SELECT * FROM dups ORDER BY id;
```

```text
 id |  email  |  created
----+---------+------------
  3 | b@x.com | 2026-01-05
  4 | a@x.com | 2026-03-01
  5 | c@x.com | 2026-01-07
(3 rows)
```

## Shares and accumulations

```sql
SELECT name, price, round(100.0 * price / sum(price) OVER (PARTITION BY category), 1) AS pct_of_cat, sum(price) OVER (PARTITION BY category ORDER BY price) AS running FROM products ORDER BY category, price;
```

```text
 name | price | pct_of_cat | running
------+-------+------------+---------
 A1   |    10 |       16.7 |      10
 A3   |    20 |       33.3 |      30
 A2   |    30 |       50.0 |      60
 B1   |     5 |        9.1 |       5
 B2   |    50 |       90.9 |      55
 C1   |     7 |      100.0 |       7
(6 rows)
```

An item's share in its category and a running sum within the category.

## Median

`avg` is vulnerable to outliers. The median is `percentile_cont(0.5)` (interpolated) or `percentile_disc(0.5)` (an actual value):

```sql
SELECT percentile_cont(0.5) WITHIN GROUP (ORDER BY price) AS median, percentile_disc(0.5) WITHIN GROUP (ORDER BY price) AS median_disc, avg(price) AS mean FROM products;
```

```text
 median | median_disc |        mean
--------+-------------+---------------------
     15 |          10 | 20.3333333333333333
(1 row)
```

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Window Functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: WITH Queries](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: Set Returning Functions (generate_series)](https://www.postgresql.org/docs/17/functions-srf.html)
- [PostgreSQL: JSON Functions](https://www.postgresql.org/docs/17/functions-json.html)
