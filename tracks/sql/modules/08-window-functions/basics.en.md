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
updated: 2026-12-15
---

# Window functions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [aggregation](../04-aggregation/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. Table `sales(id, region, rep, day, amount)`: 8 sales in two regions, `EU` (total 550) and `US` (total 800), 1350 overall.

A **window function** computes a value over a "window" of related rows but, unlike `GROUP BY`, **does not collapse rows**: every result row remains.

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Window Functions (tutorial)](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: Window Function Calls](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-WINDOW-FUNCTIONS)
- [PostgreSQL: Window Functions (reference)](https://www.postgresql.org/docs/17/functions-window.html)
