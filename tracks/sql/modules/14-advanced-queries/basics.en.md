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
updated: 2026-12-24
---

# Advanced queries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [window functions](../08-window-functions/basics.en.md), [subqueries and CTEs](../07-subqueries-and-cte/basics.en.md) · **Time:** ~2 h

## What this module is about

[Module 07](../07-subqueries-and-cte/basics.en.md) introduced subqueries and CTEs, [module 08](../08-window-functions/basics.en.md) window functions and [module 09](../09-set-operations-and-conditionals/basics.en.md) `CASE` and `LATERAL`. Now these tools are put together into ready-made techniques. By the end of the module the reader can:

- pick the first N rows of a group and build pivot tables;
- remove duplicates and compute shares and accumulations;
- solve tasks about streaks, sessions and paths in a graph.

## The model: a set of patterns

Complex queries are rarely written from scratch: a task is reduced to one of the known patterns like an opening in chess is reduced to a known scheme. The main “parts” of the patterns are window functions (a row number in a group, the previous row, a running total), conditional aggregation (`FILTER`, `CASE`), `LATERAL` and recursive CTEs. A typical pattern: **first number or mark rows with a window, then filter or group the result with an outer query**.

```mermaid
flowchart LR
  T["table"] --> W["window: row_number, lag, running sum"]
  W --> F["outer query: WHERE or GROUP BY"]
  F --> R["result"]
```

## Preparation

The sections and the scenario need small tables: `products(id, category, name, price)`, `sales(region, quarter, amount)`, `dups(id, email, created)`, `logins(user_id, day)`, `events(id, user_id, ts)`, `edges(src, dst, w)`. Each technique is a pattern from real reports and interview questions. The section “Duplicates” deletes rows from `dups`, so it is convenient to run it on a fresh copy of the table.

```sql
CREATE TABLE products (id int PRIMARY KEY, category text, name text, price int);
INSERT INTO products VALUES (1,'a','A1',10),(2,'a','A2',30),(3,'a','A3',20),(4,'b','B1',5),(5,'b','B2',50),(6,'c','C1',7);
CREATE TABLE sales (region text, quarter int, amount int);
INSERT INTO sales VALUES ('EU',1,100),('EU',2,150),('EU',3,120),('US',1,200),('US',2,180),('US',4,300);
CREATE TABLE dups (id int PRIMARY KEY, email text, created date);
INSERT INTO dups VALUES (1,'a@x.com','2026-01-01'),(2,'a@x.com','2026-02-01'),(3,'b@x.com','2026-01-05'),(4,'a@x.com','2026-03-01'),(5,'c@x.com','2026-01-07');
CREATE TABLE logins (user_id int, day date);
INSERT INTO logins VALUES (1,'2026-03-01'),(1,'2026-03-02'),(1,'2026-03-03'),(1,'2026-03-05'),(1,'2026-03-06'),(1,'2026-03-09'),(2,'2026-03-01'),(2,'2026-03-03');
CREATE TABLE events (id int PRIMARY KEY, user_id int, ts timestamp);
INSERT INTO events VALUES (1,1,'2026-03-01 10:00'),(2,1,'2026-03-01 10:10'),(3,1,'2026-03-01 10:25'),(4,1,'2026-03-01 12:00'),(5,1,'2026-03-01 12:20'),(6,2,'2026-03-01 09:00');
CREATE TABLE edges (src text, dst text, w int);
INSERT INTO edges VALUES ('A','B',4),('A','C',1),('C','B',2),('B','D',1),('C','D',5);
```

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

## A scenario: streaks, sessions and paths

Three classic report and interview tasks on the small tables `logins`, `events` and `edges`: streaks of consecutive days (“islands”), splitting events into sessions by a pause and the cheapest path in a graph.

```sql
-- 1. Gaps and islands: streaks of consecutive login days
SELECT user_id, min(day) AS streak_start, max(day) AS streak_end, count(*) AS days
FROM (SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins) t
GROUP BY user_id, grp
ORDER BY user_id, streak_start;

-- 2. Sessionization: a new session starts after a 30-minute pause
SELECT user_id, session, min(ts) AS started, max(ts) AS ended, count(*) AS events
FROM (SELECT *, sum(new_session) OVER (PARTITION BY user_id ORDER BY ts) AS session
      FROM (SELECT *, CASE WHEN ts - lag(ts) OVER (PARTITION BY user_id ORDER BY ts) > interval '30 minutes' THEN 1 ELSE 0 END AS new_session FROM events) a) b
GROUP BY user_id, session
ORDER BY user_id, session;

-- 3. The cheapest path in a graph with a recursive CTE
WITH RECURSIVE paths AS (
  SELECT dst, w AS cost, 'A>' || dst AS path FROM edges WHERE src = 'A'
  UNION ALL
  SELECT e.dst, p.cost + e.w, p.path || '>' || e.dst FROM paths p JOIN edges e ON e.src = p.dst
)
SELECT DISTINCT ON (dst) dst, cost, path FROM paths ORDER BY dst, cost;
```

```text
-- 1. Gaps and islands: streaks of consecutive login days
SELECT user_id, min(day) AS streak_start, max(day) AS streak_end, count(*) AS days
FROM (SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins) t
GROUP BY user_id, grp
ORDER BY user_id, streak_start;
 user_id | streak_start | streak_end | days 
---------+--------------+------------+------
       1 | 2026-03-01   | 2026-03-03 |    3
       1 | 2026-03-05   | 2026-03-06 |    2
       1 | 2026-03-09   | 2026-03-09 |    1
       2 | 2026-03-01   | 2026-03-01 |    1
       2 | 2026-03-03   | 2026-03-03 |    1
(5 rows)

-- 2. Sessionization: a new session starts after a 30-minute pause
SELECT user_id, session, min(ts) AS started, max(ts) AS ended, count(*) AS events
FROM (SELECT *, sum(new_session) OVER (PARTITION BY user_id ORDER BY ts) AS session
      FROM (SELECT *, CASE WHEN ts - lag(ts) OVER (PARTITION BY user_id ORDER BY ts) > interval '30 minutes' THEN 1 ELSE 0 END AS new_session FROM events) a) b
GROUP BY user_id, session
ORDER BY user_id, session;
 user_id | session |       started       |        ended        | events 
---------+---------+---------------------+---------------------+--------
       1 |       0 | 2026-03-01 10:00:00 | 2026-03-01 10:25:00 |      3
       1 |       1 | 2026-03-01 12:00:00 | 2026-03-01 12:20:00 |      2
       2 |       0 | 2026-03-01 09:00:00 | 2026-03-01 09:00:00 |      1
(3 rows)

-- 3. The cheapest path in a graph with a recursive CTE
WITH RECURSIVE paths AS (
  SELECT dst, w AS cost, 'A>' || dst AS path FROM edges WHERE src = 'A'
  UNION ALL
  SELECT e.dst, p.cost + e.w, p.path || '>' || e.dst FROM paths p JOIN edges e ON e.src = p.dst
)
SELECT DISTINCT ON (dst) dst, cost, path FROM paths ORDER BY dst, cost;
 dst | cost |  path   
-----+------+---------
 B   |    3 | A>C>B
 C   |    1 | A>C
 D   |    4 | A>C>B>D
(3 rows)
```

### Walkthrough

- Query 1: the row number is subtracted from the date; consecutive days have the same difference and it becomes the group key. User 1 got the streaks March 1–3 (3 days), March 5–6 (2 days) and March 9 (1 day): a gap changes the difference and opens a new group.
- Query 2: `lag(ts)` gives the time of the previous event, `CASE` puts 1 if the pause is longer than 30 minutes and `sum(...) OVER` as a running total turns the ones into a session number. User 1: the events at 10:00, 10:10 and 10:25 form session 0 (the pauses between them are not longer than 30 minutes) and the event at 12:00 opens session 1. For the first event `lag` is `NULL`, the comparison gives `NULL` and `CASE` puts 0.
- Query 3: the recursive CTE enumerates all paths from `A` accumulating the cost and the route and `DISTINCT ON (dst)` keeps for every node the path with the lowest cost: to `B` it is cheaper through `C` (1 + 2 = 3) than directly (4). The technique works on a graph without cycles: with a cycle the recursion would not finish.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the first N in each group | `row_number()` in a nested query | `LATERAL ... LIMIT` if there is an index and few groups |
| one column “from the row with the maximum” | `array_agg(... ORDER BY ...)[1]` | a self-join on `max` |
| a pivot table | conditional aggregation `FILTER` | a dynamic number of columns: application code is needed |
| remove duplicates | `DELETE` by `row_number() > 1` | `DISTINCT` for reading but not for deleting |
| a median | `percentile_cont(0.5)` | `avg` with outliers |
| streaks of consecutive values | “islands”: value minus row number | a loop in the application |
| sessions by a pause | `lag` + a running sum | a self-join with a time condition |
| a path or a hierarchy | a recursive CTE | many queries from the application |

Comparison with analogues: In warehouses and [ClickHouse](../../../clickhouse/overview.en.md) such techniques run faster on columnar engines and analytical DBMSs sometimes have built-in `PIVOT`, `QUALIFY` (a filter on a window function) and session functions ([dialects](../15-dialects/basics.en.md)). The same can be written in the application but then all rows come to it; a query in the database passes only the result. Window functions are covered in [module 08](../08-window-functions/basics.en.md) and recursion in [module 07](../07-subqueries-and-cte/basics.en.md). For large graphs a graph database or algorithms outside SQL are better ([algorithms](../../../algorithms/overview.en.md)).

## Try it yourself

1. How does the `row_number()` variant of top-N differ from `LATERAL ... LIMIT`?
2. Why is the row number subtracted from the date in the “streaks of days” query?
3. What does `percentile_disc(0.5)` give for the values 5, 7, 10, 20, 30, 50 and how does it differ from `percentile_cont(0.5)`?

<details>
<summary>Answers</summary>

1. `row_number()` reads the table once and numbers all rows; `LATERAL` runs a separate query per group and wins when there are few groups and a suitable index (section “Top-N per group”).
2. For consecutive dates the difference “date − row number” is constant so it works as a grouping key; a gap changes it (query 1 of the scenario).
3. `percentile_disc(0.5)` returns an actual value from the set — 10 — and `percentile_cont(0.5)` the interpolated 15 (section “Median”; checked by a run for six values).

</details>

## Summary

- Complex queries are assembled from patterns: a window numbers or marks rows and an outer query filters or groups.
- Top-N in a group is `row_number()` or `LATERAL`, a pivot table is `FILTER`, duplicates are `row_number() > 1`.
- Streaks and sessions are solved by the difference with the row number and by `lag` with a running sum.
- A recursive CTE walks hierarchies and graphs without cycles.
- A median is robust against outliers unlike the mean.

**Next:** the techniques are written for PostgreSQL and in another DBMS the syntax differs. The differences between dialects are in [module 15](../15-dialects/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Window Functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: WITH Queries](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: Set Returning Functions (generate_series)](https://www.postgresql.org/docs/17/functions-srf.html)
- [PostgreSQL: JSON Functions](https://www.postgresql.org/docs/17/functions-json.html)
