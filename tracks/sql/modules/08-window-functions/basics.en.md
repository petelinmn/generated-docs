---
title: "Window functions: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Window functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [aggregation](../04-aggregation/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 04](../04-aggregation/basics.en.md) grouping collapsed rows into a total but the rows themselves disappeared. Sometimes the total is needed next to every row: a share of the overall sum, a place in a rating, a difference from the previous day. By the end of the module the reader can:

- write window functions with `OVER`, `PARTITION BY` and `ORDER BY`;
- number and rank rows with `row_number`, `rank`, `dense_rank` and choose top-N in a group;
- compute a running total, a moving average and compare with a row through `lag` and `lead`.

## The model: a window in a table

A **window function** computes a value for each row over a “window”, a set of rows related to it, but does not collapse rows into one as `GROUP BY` does. Imagine a table and a frame that is moved over the rows: for each row the neighbours in the frame are visible and a total is computed over them. The window is set by `OVER (...)`: `PARTITION BY` splits rows into independent groups, `ORDER BY` sets the order inside a group and the **frame** (`ROWS BETWEEN ...`) which neighbours are visible. Order of execution: first `WHERE`, `GROUP BY`, `HAVING`, then window functions, so they cannot be used in `WHERE`.

```mermaid
flowchart LR
  F["FROM / WHERE / GROUP BY / HAVING"] --> W["window functions: OVER (PARTITION BY ... ORDER BY ... frame)"]
  W --> S["SELECT list"]
  S --> O["ORDER BY / LIMIT"]
```

## Preparation

The examples of the module use the table `sales(id, region, rep, day, amount)`: eight sales in two regions, `EU` (550 in total) and `US` (800 in total), 1350 overall. The script creates the table and the data; the queries from the sections run in `psql` after it.

```sql
CREATE TABLE sales (id int PRIMARY KEY, region text NOT NULL, rep text NOT NULL, day date NOT NULL, amount int NOT NULL);
INSERT INTO sales VALUES
  (1, 'EU', 'Ann', '2026-01-01', 100), (2, 'EU', 'Bob', '2026-01-02', 200),
  (3, 'EU', 'Ann', '2026-01-03', 200), (4, 'EU', 'Bob', '2026-01-04',  50),
  (5, 'US', 'Cid', '2026-01-01', 300), (6, 'US', 'Dee', '2026-01-02', 300),
  (7, 'US', 'Cid', '2026-01-03', 120), (8, 'US', 'Dee', '2026-01-05',  80);
```

## OVER and PARTITION BY

`OVER ()` is a window of all rows; `PARTITION BY` splits into independent groups:

```sql
SELECT id, region, amount, sum(amount) OVER () AS total, sum(amount) OVER (PARTITION BY region) AS region_total FROM sales ORDER BY id;
```

```text
 id | region | amount | total | region_total
----+--------+--------+-------+--------------
  1 | EU     |    100 |  1350 |          550
  2 | EU     |    200 |  1350 |          550
  3 | EU     |    200 |  1350 |          550
  4 | EU     |     50 |  1350 |          550
  5 | US     |    300 |  1350 |          800
  6 | US     |    300 |  1350 |          800
  7 | US     |    120 |  1350 |          800
  8 | US     |     80 |  1350 |          800
(8 rows)
```

Compare with `GROUP BY`, which leaves one row per region:

```sql
SELECT region, sum(amount) AS region_total FROM sales GROUP BY region ORDER BY region;
```

```text
 region | region_total
--------+--------------
 EU     |          550
 US     |          800
(2 rows)
```

## Numbering and ranks

`row_number()` gives unique numbers, `rank()` — with gaps after a tie, `dense_rank()` — without gaps:

```sql
SELECT id, region, amount, row_number() OVER (PARTITION BY region ORDER BY amount DESC) AS rn, rank() OVER (PARTITION BY region ORDER BY amount DESC) AS rnk, dense_rank() OVER (PARTITION BY region ORDER BY amount DESC) AS drnk FROM sales ORDER BY region, rn;
```

```text
 id | region | amount | rn | rnk | drnk
----+--------+--------+----+-----+------
  2 | EU     |    200 |  1 |   1 |    1
  3 | EU     |    200 |  2 |   1 |    1
  1 | EU     |    100 |  3 |   3 |    2
  4 | EU     |     50 |  4 |   4 |    3
  5 | US     |    300 |  1 |   1 |    1
  6 | US     |    300 |  2 |   1 |    1
  7 | US     |    120 |  3 |   3 |    2
  8 | US     |     80 |  4 |   4 |    3
(8 rows)
```

Region EU has two sales of 200: they get `rank` 1 and 1, the next gets 3, while `dense_rank` gives 2. `row_number` tells equal rows apart arbitrarily, so add a tie-breaker to `ORDER BY`.

## Top-N per group

Window functions cannot be used in `WHERE` (verified):

```sql
SELECT id, rank() OVER (ORDER BY amount) FROM sales WHERE rank() OVER (ORDER BY amount) = 1;
```

```text
ERROR:  window functions are not allowed in WHERE
LINE 1: ...d, rank() OVER (ORDER BY amount) FROM sales WHERE rank() OVE...
                                                             ^
```

Use a subquery or CTE: number first, filter after:

```sql
SELECT * FROM (SELECT id, region, amount, row_number() OVER (PARTITION BY region ORDER BY amount DESC, id) AS rn FROM sales) s WHERE rn <= 2 ORDER BY region, rn;
```

```text
 id | region | amount | rn
----+--------+--------+----
  2 | EU     |    200 |  1
  3 | EU     |    200 |  2
  5 | US     |    300 |  1
  6 | US     |    300 |  2
(4 rows)
```

## Running total

`sum() OVER (ORDER BY ...)` is a cumulative sum:

```sql
SELECT day, amount, sum(amount) OVER (ORDER BY day) AS running FROM sales WHERE region = 'EU' ORDER BY day;
```

```text
    day     | amount | running
------------+--------+---------
 2026-01-01 |    100 |     100
 2026-01-02 |    200 |     300
 2026-01-03 |    200 |     500
 2026-01-04 |     50 |     550
(4 rows)
```

## LAG and LEAD

`lag` looks at the previous row, `lead` at the next; the third argument is the default value:

```sql
SELECT day, amount, lag(amount) OVER (ORDER BY day) AS prev, amount - lag(amount) OVER (ORDER BY day) AS diff, lead(amount, 1, 0) OVER (ORDER BY day) AS next FROM sales WHERE region = 'US' ORDER BY day;
```

```text
    day     | amount | prev | diff | next
------------+--------+------+------+------
 2026-01-01 |    300 |      |      |  300
 2026-01-02 |    300 |  300 |    0 |  120
 2026-01-03 |    120 |  300 | -180 |   80
 2026-01-05 |     80 |  120 |  -40 |    0
(4 rows)
```

## Share of total

```sql
SELECT id, amount, round(100.0 * amount / sum(amount) OVER (), 1) AS pct_of_total FROM sales ORDER BY id;
```

```text
 id | amount | pct_of_total
----+--------+--------------
  1 |    100 |          7.4
  2 |    200 |         14.8
  3 |    200 |         14.8
  4 |     50 |          3.7
  5 |    300 |         22.2
  6 |    300 |         22.2
  7 |    120 |          8.9
  8 |     80 |          5.9
(8 rows)
```

## A scenario: the dynamics of sales by region

The `sales` table contains the sales of two regions. Window functions build a running total and a moving average separately in each region, compute the change against the previous day, find the best sale of each rep and show the effect of `ORDER BY` inside the window.

```sql
-- 1. A running total that restarts in every region, and a moving average of the last 2 sales
SELECT region, day, amount,
       sum(amount) OVER (PARTITION BY region ORDER BY day)                                  AS running,
       round(avg(amount) OVER (PARTITION BY region ORDER BY day ROWS BETWEEN 1 PRECEDING AND CURRENT ROW), 1) AS avg_last_2
FROM sales ORDER BY region, day;

-- 2. The change against the previous day in percent
SELECT day, amount,
       round(100.0 * (amount - lag(amount) OVER (ORDER BY day)) / lag(amount) OVER (ORDER BY day), 1) AS change_pct
FROM sales WHERE region = 'EU' ORDER BY day;

-- 3. The best sale of every rep (ties broken by id), found with a window in a subquery
SELECT rep, region, amount FROM (
  SELECT rep, region, amount,
         row_number() OVER (PARTITION BY rep ORDER BY amount DESC, id) AS rn
  FROM sales) s
WHERE rn = 1 ORDER BY region, rep;

-- 4. Without ORDER BY inside the window the sum is the same for the whole group; with it, the sum is cumulative
SELECT id, amount,
       sum(amount) OVER (PARTITION BY region)                AS group_sum,
       sum(amount) OVER (PARTITION BY region ORDER BY id)    AS cumulative
FROM sales WHERE region = 'US' ORDER BY id;
```

```text
-- 1. A running total that restarts in every region, and a moving average of the last 2 sales
SELECT region, day, amount,
       sum(amount) OVER (PARTITION BY region ORDER BY day)                                  AS running,
       round(avg(amount) OVER (PARTITION BY region ORDER BY day ROWS BETWEEN 1 PRECEDING AND CURRENT ROW), 1) AS avg_last_2
FROM sales ORDER BY region, day;
 region |    day     | amount | running | avg_last_2 
--------+------------+--------+---------+------------
 EU     | 2026-01-01 |    100 |     100 |      100.0
 EU     | 2026-01-02 |    200 |     300 |      150.0
 EU     | 2026-01-03 |    200 |     500 |      200.0
 EU     | 2026-01-04 |     50 |     550 |      125.0
 US     | 2026-01-01 |    300 |     300 |      300.0
 US     | 2026-01-02 |    300 |     600 |      300.0
 US     | 2026-01-03 |    120 |     720 |      210.0
 US     | 2026-01-05 |     80 |     800 |      100.0
(8 rows)

-- 2. The change against the previous day in percent
SELECT day, amount,
       round(100.0 * (amount - lag(amount) OVER (ORDER BY day)) / lag(amount) OVER (ORDER BY day), 1) AS change_pct
FROM sales WHERE region = 'EU' ORDER BY day;
    day     | amount | change_pct 
------------+--------+------------
 2026-01-01 |    100 |           
 2026-01-02 |    200 |      100.0
 2026-01-03 |    200 |        0.0
 2026-01-04 |     50 |      -75.0
(4 rows)

-- 3. The best sale of every rep (ties broken by id), found with a window in a subquery
SELECT rep, region, amount FROM (
  SELECT rep, region, amount,
         row_number() OVER (PARTITION BY rep ORDER BY amount DESC, id) AS rn
  FROM sales) s
WHERE rn = 1 ORDER BY region, rep;
 rep | region | amount 
-----+--------+--------
 Ann | EU     |    200
 Bob | EU     |    200
 Cid | US     |    300
 Dee | US     |    300
(4 rows)

-- 4. Without ORDER BY inside the window the sum is the same for the whole group; with it, the sum is cumulative
SELECT id, amount,
       sum(amount) OVER (PARTITION BY region)                AS group_sum,
       sum(amount) OVER (PARTITION BY region ORDER BY id)    AS cumulative
FROM sales WHERE region = 'US' ORDER BY id;
 id | amount | group_sum | cumulative 
----+--------+-----------+------------
  5 |    300 |       800 |        300
  6 |    300 |       800 |        600
  7 |    120 |       800 |        720
  8 |     80 |       800 |        800
(4 rows)
```

### Walkthrough

- Query 1: `PARTITION BY region` restarts the count in each region; `ROWS BETWEEN 1 PRECEDING AND CURRENT ROW` sets a frame of the current and the previous row so the first average equals the amount itself.
- Query 2: `lag(amount)` takes the value of the previous row; the first day has none and the result is `NULL`. A drop from 200 to 50 gives `-75.0`.
- Query 3: a window cannot be used in `WHERE` so row numbering is done in a subquery and the condition `rn = 1` is applied outside. The added `id` in `ORDER BY` makes the choice unambiguous for equal amounts.
- Query 4: without `ORDER BY` in the window the sum is the same for the whole group (800) and with `ORDER BY` the default frame runs from the start of the group to the current row (and includes peer rows) so the sum grows.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a row's share of a total, a deviation from the average | `sum() OVER ()`, `avg() OVER (PARTITION BY ...)` | a subquery and a join |
| a rating, a row number, top-N in a group | `row_number`, `rank`, `dense_rank` in a subquery | a `LIMIT` per group in the application |
| a running total, a moving average | `sum() OVER (ORDER BY ...)`, a `ROWS` frame | a loop in the application |
| comparison with the previous or next row | `lag`, `lead` | a self join by number |
| a total by groups only, without detail rows | `GROUP BY` | a window function and `DISTINCT` |
| a filter by the value of a window function | a subquery or CTE | `WHERE` (this is an error) |

Comparison with analogues: A window function differs from `GROUP BY` in that it keeps all rows; the same task can often be solved with a subquery ([module 07](../07-subqueries-and-cte/basics.en.md)) but windows are shorter and usually faster because the table is read once. In [pandas](../../../python/overview.en.md) the analogues are `groupby().transform`, `rolling`, `shift`; MySQL supports windows since 8.0 and SQLite since 3.25 ([dialects](../15-dialects/basics.en.md)). For “top-N per group” and “gaps and islands” tasks windows are the main tool ([advanced queries](../14-advanced-queries/basics.en.md)).

## Try it yourself

1. What do `rank()` and `dense_rank()` show for the amounts 200, 200, 100 in one window?
2. Why is `sum(amount) OVER (PARTITION BY region)` 800 in every row in query 4 of the scenario while with `ORDER BY id` it grows?
3. How can the two largest sales of each region be chosen?

<details>
<summary>Answers</summary>

1. `rank`: 1, 1, 3 (a gap after a tie); `dense_rank`: 1, 1, 2 (no gap) (section “Numbering and ranks”).
2. Without `ORDER BY` the window is the whole group and the sum is the same. With `ORDER BY` the default frame runs from the start of the group to the current row so the sum grows.
3. Number the rows with `row_number() OVER (PARTITION BY region ORDER BY amount DESC, id)` in a subquery and select `rn <= 2` outside (section “Top-N per group”).

</details>

## Summary

- A window function computes over a window of rows and keeps all rows; the window is set by `OVER`.
- `PARTITION BY` splits into groups, `ORDER BY` sets the order and a `ROWS BETWEEN` frame limits the neighbours.
- `row_number`, `rank`, `dense_rank` number; for top-N the numbering is done in a subquery.
- A running total is `sum() OVER (ORDER BY ...)` and a moving average is a frame of several rows.
- `lag` and `lead` read neighbouring rows; `NULL` on the first or last is normal.

**Next:** query results can be combined, compared and branched by a condition. `UNION`, `CASE`, `COALESCE` and `LATERAL` are in [module 09](../09-set-operations-and-conditionals/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Window Functions (tutorial)](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: Window Function Calls](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-WINDOW-FUNCTIONS)
- [PostgreSQL: Window Functions (reference)](https://www.postgresql.org/docs/17/functions-window.html)
