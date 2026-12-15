---
title: "Window functions: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Window functions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Window frame

After `ORDER BY` a window has a **frame** — the set of rows the function sees for the current row. Modes: `ROWS` (by row count), `RANGE` (by sort-key value, including equal "peer" rows) and `GROUPS` (by groups of equal values).

The default frame when `ORDER BY` is present is `RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`. So with equal keys the running total "jumps" by the whole group of equal values, while `ROWS` counts strictly row by row:

```sql
SELECT id, amount, sum(amount) OVER (ORDER BY amount) AS running_default, sum(amount) OVER (ORDER BY amount ROWS UNBOUNDED PRECEDING) AS running_rows FROM sales WHERE region = 'EU' ORDER BY amount, id;
```

```text
 id | amount | running_default | running_rows
----+--------+-----------------+--------------
  4 |     50 |              50 |           50
  1 |    100 |             150 |          150
  2 |    200 |             550 |          350
  3 |    200 |             550 |          550
(4 rows)
```

The two rows with value 200 have the same `running_default` (550), while `running_rows` grows 350 → 550.

### last_value and the default frame

`last_value` with the default frame returns the current row, not the last in the window. To get the true last value, widen the frame:

```sql
SELECT day, amount, first_value(amount) OVER w AS first, last_value(amount) OVER w AS last_default, last_value(amount) OVER (ORDER BY day ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS last_full FROM sales WHERE region = 'EU' WINDOW w AS (ORDER BY day) ORDER BY day;
```

```text
    day     | amount | first | last_default | last_full
------------+--------+-------+--------------+-----------
 2026-01-01 |    100 |   100 |          100 |        50
 2026-01-02 |    200 |   100 |          200 |        50
 2026-01-03 |    200 |   100 |          200 |        50
 2026-01-04 |     50 |   100 |           50 |        50
(4 rows)
```

Column `last_default` repeats `amount`; `last_full` is 50. `WINDOW w AS (...)` defines a named window that can be reused.

### Moving average

```sql
SELECT day, amount, round(avg(amount) OVER (ORDER BY day ROWS BETWEEN 1 PRECEDING AND CURRENT ROW), 1) AS moving_avg FROM sales WHERE region = 'EU' ORDER BY day;
```

```text
    day     | amount | moving_avg
------------+--------+------------
 2026-01-01 |    100 |      100.0
 2026-01-02 |    200 |      150.0
 2026-01-03 |    200 |      200.0
 2026-01-04 |     50 |      125.0
(4 rows)
```

`ROWS BETWEEN 1 PRECEDING AND CURRENT ROW` — the current and previous rows.

### RANGE by value

`RANGE` can take an offset by sort-key value, e.g. "within the last 2 days" (over dates):

```sql
SELECT day, amount, count(*) OVER (ORDER BY day RANGE BETWEEN INTERVAL '1 day' PRECEDING AND CURRENT ROW) AS in_last_2_days FROM sales WHERE region = 'US' ORDER BY day;
```

```text
    day     | amount | in_last_2_days
------------+--------+----------------
 2026-01-01 |    300 |              1
 2026-01-02 |    300 |              2
 2026-01-03 |    120 |              2
 2026-01-05 |     80 |              1
(4 rows)
```

On January 5 the window holds only the row itself: there are no sales on the 4th, and the 3rd is already outside a 1-day frame.

### GROUPS

```sql
SELECT id, amount, sum(amount) OVER (ORDER BY amount GROUPS BETWEEN 1 PRECEDING AND CURRENT ROW) AS groups_sum FROM sales WHERE region = 'EU' ORDER BY amount, id;
```

```text
 id | amount | groups_sum
----+--------+------------
  4 |     50 |         50
  1 |    100 |        150
  2 |    200 |        500
  3 |    200 |        500
(4 rows)
```

## Other functions

`ntile(n)` splits into `n` buckets, `percent_rank()` and `cume_dist()` give relative position:

```sql
SELECT id, amount, ntile(3) OVER (ORDER BY amount DESC, id) AS bucket, percent_rank() OVER (ORDER BY amount) AS pct, cume_dist() OVER (ORDER BY amount) AS cume FROM sales ORDER BY amount DESC, id;
```

```text
 id | amount | bucket |         pct         | cume
----+--------+--------+---------------------+-------
  5 |    300 |      1 |  0.8571428571428571 |     1
  6 |    300 |      1 |  0.8571428571428571 |     1
  2 |    200 |      1 |  0.5714285714285714 |  0.75
  3 |    200 |      2 |  0.5714285714285714 |  0.75
  7 |    120 |      2 | 0.42857142857142855 |   0.5
  1 |    100 |      2 |  0.2857142857142857 | 0.375
  8 |     80 |      3 | 0.14285714285714285 |  0.25
  4 |     50 |      3 |                   0 | 0.125
(8 rows)
```

`nth_value(x, n)` is the n-th value of the frame (with a full frame):

```sql
SELECT id, amount, nth_value(amount, 2) OVER (ORDER BY id ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS second FROM sales WHERE region = 'EU' ORDER BY id;
```

```text
 id | amount | second
----+--------+--------
  1 |    100 |    200
  2 |    200 |    200
  3 |    200 |    200
  4 |     50 |    200
(4 rows)
```

## FILTER

`FILTER (WHERE ...)` restricts the rows of an aggregate; works with ordinary and window aggregates:

```sql
SELECT region, count(*) FILTER (WHERE amount >= 200) AS big, sum(amount) FILTER (WHERE rep = 'Ann') AS ann_total FROM sales GROUP BY region ORDER BY region;
```

```text
 region | big | ann_total
--------+-----+-----------
 EU     |   2 |       300
 US     |   2 |
(2 rows)
```

```sql
SELECT id, amount, sum(amount) FILTER (WHERE amount >= 200) OVER (ORDER BY id) AS running_big FROM sales WHERE region = 'EU' ORDER BY id;
```

```text
 id | amount | running_big
----+--------+-------------
  1 |    100 |
  2 |    200 |         200
  3 |    200 |         400
  4 |     50 |         400
(4 rows)
```

## Alternative: DISTINCT ON

For "one best row per group" PostgreSQL has `DISTINCT ON`:

```sql
SELECT DISTINCT ON (region) region, rep, amount FROM sales ORDER BY region, amount DESC, id;
```

```text
 region | rep | amount
--------+-----+--------
 EU     | Bob |    200
 US     | Dee |    300
(2 rows)
```

It is a nonstandard PostgreSQL extension; the portable variant is `row_number()` plus a filter.

## No QUALIFY

Some DBMSs (Snowflake, BigQuery) have `QUALIFY` to filter by a window function. PostgreSQL 17 does not:

```sql
SELECT id, region, rank() OVER w AS r, sum(amount) OVER w AS s FROM sales WINDOW w AS (PARTITION BY region ORDER BY amount DESC) QUALIFY r = 1;
```

```text
ERROR:  syntax error at or near "QUALIFY"
LINE 1: ...W w AS (PARTITION BY region ORDER BY amount DESC) QUALIFY r ...
                                                             ^
```

## Plan

A window over `PARTITION BY region ORDER BY amount DESC` needs a sort by those keys, then `WindowAgg`:

```sql
EXPLAIN (COSTS OFF) SELECT id, row_number() OVER (PARTITION BY region ORDER BY amount DESC) FROM sales;
```

```text
              QUERY PLAN
---------------------------------------
 WindowAgg
   ->  Sort
         Sort Key: region, amount DESC
         ->  Seq Scan on sales
(4 rows)
```

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Window Functions (tutorial)](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: Window Function Calls](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-WINDOW-FUNCTIONS)
- [PostgreSQL: Window Functions (reference)](https://www.postgresql.org/docs/17/functions-window.html)
