---
title: "Performance and EXPLAIN: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 09-performance-explain
part: 2
tags: [explain, query-plan, statistics, vacuum, performance]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Performance and EXPLAIN: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [indexes](../05-indexes/overview.en.md) · **Time:** ~2 h

## What this module is about

A query works correctly but slowly: what exactly does the server do and why? In [module 05](../05-indexes/basics.en.md) an index sped up the search but the planner decides itself whether to use it. The module teaches reading an execution plan: `EXPLAIN` and `EXPLAIN ANALYZE`, comparing estimates with reality, understanding the role of statistics and finding the bottleneck. By the end the reader can:

- read the plan tree and tell `Seq Scan` from `Bitmap Index Scan`;
- compare the estimate of rows (`rows`) with the actual ones;
- fix discrepancies with the commands `ANALYZE` and `CREATE STATISTICS`;
- run `EXPLAIN ANALYZE` safely for modifying statements;
- notice a sort that went to disk.

## The model: the planner as a navigator

A **query plan** is a tree of steps that PostgreSQL chooses for a query. As a navigator chooses a route from a map and traffic, the **planner** chooses a way to read by **statistics** — collected information about tables: the number of rows and the frequency of values. A wrong map gives a wrong route, so most "incomprehensible" slow queries come down to a discrepancy between an estimate and reality. **Cost** is conventional units by which the planner compares options; `EXPLAIN` shows a plan without executing it and `EXPLAIN ANALYZE` executes the query and adds actual values.

```mermaid
flowchart LR
  Q[SQL] --> P[Planner]
  S[(Statistics: ANALYZE)] --> P
  P -->|EXPLAIN| PL[Plan: tree of nodes with estimates]
  PL --> E[Executor]
  E -->|EXPLAIN ANALYZE| A[Plan + actual rows]
```

## Data for the examples

All results were produced on PostgreSQL 17.11. Plans and times depend on data and hardware.

```sql
CREATE TABLE orders (
    id int PRIMARY KEY, customer_id int NOT NULL, status text NOT NULL,
    city text NOT NULL, country text NOT NULL,
    amount numeric(10,2) NOT NULL, created_at timestamptz NOT NULL
);
INSERT INTO orders
SELECT i, i % 5000,
       CASE WHEN i % 50 = 0 THEN 'new' ELSE 'done' END,
       'city' || (i % 100), 'country' || (i % 100 / 10),
       (i % 1000) / 10.0,
       timestamptz '2026-01-01 00:00+00' + i * interval '30 seconds'
FROM generate_series(1, 200000) i;
CREATE INDEX orders_customer ON orders (customer_id);
VACUUM ANALYZE orders;
SET max_parallel_workers_per_gather = 0;   -- simpler plans for the examples
```

## Reading EXPLAIN

```sql
EXPLAIN SELECT * FROM orders WHERE customer_id = 42;
```

```text
Bitmap Heap Scan on orders  (cost=4.60..147.55 rows=40 width=41)
  Recheck Cond: (customer_id = 42)
  ->  Bitmap Index Scan on orders_customer  (cost=0.00..4.59 rows=40 width=0)
        Index Cond: (customer_id = 42)
```

| Field | Meaning |
|---|---|
| `cost=4.60..147.55` | startup cost (before the first row) and total cost |
| `rows=40` | estimated rows returned by the node |
| `width=41` | estimated average row size in bytes |

Costs are in arbitrary units: by convention reading one page sequentially costs 1 (`seq_page_cost`). They are useful only for comparing plans of the same query. A plan is a tree. Execution is driven from the top: each node asks its children for rows, so a `Limit` can stop its children early, and the inner side of a nested loop runs once per outer row.

## EXPLAIN ANALYZE

```sql
EXPLAIN (ANALYZE, BUFFERS, TIMING OFF) SELECT * FROM orders WHERE customer_id = 42;
```

```text
Bitmap Heap Scan on orders  (cost=4.60..147.55 rows=40 width=41) (actual rows=40 loops=1)
  Recheck Cond: (customer_id = 42)
  Heap Blocks: exact=40
  Buffers: shared hit=40 read=2
  ->  Bitmap Index Scan on orders_customer  (cost=0.00..4.59 rows=40 width=0) (actual rows=40 loops=1)
        Index Cond: (customer_id = 42)
        Buffers: shared read=2
Planning Time: 0.036 ms
Execution Time: 0.095 ms
```

`actual rows` is what the node really returned. Here the estimate and reality agree: 40 and 40. `TIMING OFF` hides per-node times, which cost something to measure and vary from run to run.

`BUFFERS` shows 8 kB pages: `shared hit` came from PostgreSQL's cache, `read` from the operating system or disk. In PostgreSQL 17 `BUFFERS` has to be requested explicitly; PostgreSQL 18 includes it in `EXPLAIN ANALYZE` automatically.

## ANALYZE really runs the statement

```sql
BEGIN;
EXPLAIN (ANALYZE, COSTS OFF) DELETE FROM orders WHERE id = 1;   -- the row is really deleted
ROLLBACK;                                                       -- and comes back
```

## What to look at first

1. The node with the largest share of time or buffers.
2. Estimated `rows` against actual rows.
3. `Rows Removed by Filter`: rows read only to be thrown away.
4. Sorts and hashes that went to disk.

## A scenario: an orders table of 200,000 rows

The script builds a table in the schema `m09` and shows in turn: a plan without an index and with one, the choice of a sequential read for a wide condition, an estimation error for related columns and its fix, stale statistics after a bulk insert, `EXPLAIN ANALYZE` for `DELETE` and a sort with small and large `work_mem`. For reproducibility `COSTS OFF`, `TIMING OFF`, `SUMMARY OFF` are used where time and cost are not needed. The results were obtained on PostgreSQL 17.12:

`plan.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m09 CASCADE;
CREATE SCHEMA m09;
SET search_path = m09;
SET max_parallel_workers_per_gather = 0;

CREATE TABLE orders (
    id int PRIMARY KEY, customer_id int NOT NULL, status text NOT NULL,
    city text NOT NULL, country text NOT NULL, amount numeric(10,2) NOT NULL
);
INSERT INTO orders
SELECT i, i % 5000,
       CASE WHEN i % 50 = 0 THEN 'new' ELSE 'done' END,
       'city' || (i % 100), 'country' || (i % 100 / 10),
       (i % 1000) / 10.0
FROM generate_series(1, 200000) i;
VACUUM ANALYZE orders;

-- 1. No index on customer_id: Seq Scan
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE customer_id = 42;

-- 2. Index: the plan changes
CREATE INDEX orders_customer ON orders (customer_id);
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE customer_id = 42;

-- 3. A wide condition: the planner prefers a sequential scan
EXPLAIN (COSTS OFF)
SELECT * FROM orders WHERE customer_id < 4000;

-- 4. Correlated columns: the estimate is far from the actual rows
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE city = 'city5' AND country = 'country0';

CREATE STATISTICS orders_city_country (dependencies) ON city, country FROM orders;
ANALYZE orders;

EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE city = 'city5' AND country = 'country0';

-- 5. Stale statistics after a bulk insert
CREATE TABLE fresh (id int, kind text);
INSERT INTO fresh SELECT i, 'a' FROM generate_series(1, 10) i;
ANALYZE fresh;
INSERT INTO fresh SELECT i, 'a' FROM generate_series(11, 100000) i;
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM fresh;
ANALYZE fresh;
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM fresh;

-- 6. ANALYZE really executes the statement
BEGIN;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) DELETE FROM orders WHERE id = 1;
SELECT count(*) AS visible_inside FROM orders WHERE id = 1;
ROLLBACK;
SELECT count(*) AS visible_after FROM orders WHERE id = 1;

-- 7. Sort that does not fit work_mem
SET work_mem = '64kB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders ORDER BY amount, id;
SET work_mem = '64MB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders ORDER BY amount, id;
RESET client_min_messages;
DROP SCHEMA m09 CASCADE;
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m09 CASCADE;
DROP SCHEMA
CREATE SCHEMA m09;
CREATE SCHEMA
SET search_path = m09;
SET
SET max_parallel_workers_per_gather = 0;
SET
CREATE TABLE orders (
    id int PRIMARY KEY, customer_id int NOT NULL, status text NOT NULL,
    city text NOT NULL, country text NOT NULL, amount numeric(10,2) NOT NULL
);
CREATE TABLE
INSERT INTO orders
SELECT i, i % 5000,
       CASE WHEN i % 50 = 0 THEN 'new' ELSE 'done' END,
       'city' || (i % 100), 'country' || (i % 100 / 10),
       (i % 1000) / 10.0
FROM generate_series(1, 200000) i;
INSERT 0 200000
VACUUM ANALYZE orders;
VACUUM
-- 1. No index on customer_id: Seq Scan
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE customer_id = 42;
                 QUERY PLAN                  
---------------------------------------------
 Seq Scan on orders (actual rows=40 loops=1)
   Filter: (customer_id = 42)
   Rows Removed by Filter: 199960
(3 rows)

-- 2. Index: the plan changes
CREATE INDEX orders_customer ON orders (customer_id);
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE customer_id = 42;
                             QUERY PLAN                              
---------------------------------------------------------------------
 Bitmap Heap Scan on orders (actual rows=40 loops=1)
   Recheck Cond: (customer_id = 42)
   Heap Blocks: exact=40
   ->  Bitmap Index Scan on orders_customer (actual rows=40 loops=1)
         Index Cond: (customer_id = 42)
(5 rows)

-- 3. A wide condition: the planner prefers a sequential scan
EXPLAIN (COSTS OFF)
SELECT * FROM orders WHERE customer_id < 4000;
           QUERY PLAN           
--------------------------------
 Seq Scan on orders
   Filter: (customer_id < 4000)
(2 rows)

-- 4. Correlated columns: the estimate is far from the actual rows
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE city = 'city5' AND country = 'country0';
                                      QUERY PLAN                                       
---------------------------------------------------------------------------------------
 Seq Scan on orders  (cost=0.00..4667.00 rows=182 width=33) (actual rows=2000 loops=1)
   Filter: ((city = 'city5'::text) AND (country = 'country0'::text))
   Rows Removed by Filter: 198000
(3 rows)

CREATE STATISTICS orders_city_country (dependencies) ON city, country FROM orders;
CREATE STATISTICS
ANALYZE orders;
ANALYZE
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE city = 'city5' AND country = 'country0';
                                       QUERY PLAN                                       
----------------------------------------------------------------------------------------
 Seq Scan on orders  (cost=0.00..4667.00 rows=2007 width=33) (actual rows=2000 loops=1)
   Filter: ((city = 'city5'::text) AND (country = 'country0'::text))
   Rows Removed by Filter: 198000
(3 rows)

-- 5. Stale statistics after a bulk insert
CREATE TABLE fresh (id int, kind text);
CREATE TABLE
INSERT INTO fresh SELECT i, 'a' FROM generate_series(1, 10) i;
INSERT 0 10
ANALYZE fresh;
ANALYZE
INSERT INTO fresh SELECT i, 'a' FROM generate_series(11, 100000) i;
INSERT 0 99990
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM fresh;
                                      QUERY PLAN                                       
---------------------------------------------------------------------------------------
 Seq Scan on fresh  (cost=0.00..487.30 rows=4430 width=6) (actual rows=100000 loops=1)
(1 row)

ANALYZE fresh;
ANALYZE
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM fresh;
                                        QUERY PLAN                                        
------------------------------------------------------------------------------------------
 Seq Scan on fresh  (cost=0.00..1443.00 rows=100000 width=6) (actual rows=100000 loops=1)
(1 row)

-- 6. ANALYZE really executes the statement
BEGIN;
BEGIN
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) DELETE FROM orders WHERE id = 1;
                              QUERY PLAN                              
----------------------------------------------------------------------
 Delete on orders (actual rows=0 loops=1)
   ->  Index Scan using orders_pkey on orders (actual rows=1 loops=1)
         Index Cond: (id = 1)
(3 rows)

SELECT count(*) AS visible_inside FROM orders WHERE id = 1;
 visible_inside 
----------------
              0
(1 row)

ROLLBACK;
ROLLBACK
SELECT count(*) AS visible_after FROM orders WHERE id = 1;
 visible_after 
---------------
             1
(1 row)

-- 7. Sort that does not fit work_mem
SET work_mem = '64kB';
SET
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders ORDER BY amount, id;
                      QUERY PLAN                       
-------------------------------------------------------
 Sort (actual rows=200000 loops=1)
   Sort Key: amount, id
   Sort Method: external merge  Disk: 9000kB
   ->  Seq Scan on orders (actual rows=200000 loops=1)
(4 rows)

SET work_mem = '64MB';
SET
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders ORDER BY amount, id;
                      QUERY PLAN                       
-------------------------------------------------------
 Sort (actual rows=200000 loops=1)
   Sort Key: amount, id
   Sort Method: quicksort  Memory: 17066kB
   ->  Seq Scan on orders (actual rows=200000 loops=1)
(4 rows)

RESET client_min_messages;
RESET
DROP SCHEMA m09 CASCADE;
NOTICE:  drop cascades to 2 other objects
DETAIL:  drop cascades to table orders
drop cascades to table fresh
DROP SCHEMA
```

### Walkthrough

- Without an index the query `customer_id = 42` is a `Seq Scan`: the server read all 200,000 rows and discarded 199,960 (`Rows Removed by Filter`). After `CREATE INDEX` the same query is a `Bitmap Index Scan` and a `Bitmap Heap Scan` with 40 pages.
- The condition `customer_id < 4000` selects 80% of the table and the planner returns to `Seq Scan`: reading almost everything sequentially is cheaper than jumping through an index. An index does not guarantee its use.
- For `city = 'city5' AND country = 'country0'` the estimate is `rows=226` against the actual `rows=2000`: the planner multiplied independent fractions (1/100 · 1/10) although a city determines the country uniquely. After `CREATE STATISTICS … (dependencies)` and `ANALYZE` the estimate became `rows=1973`. For this query the plan did not change but in complex queries the estimate determines the choice of a join.
- After inserting 99,990 rows without `ANALYZE` the estimate is `rows=4430` against the actual 100,000: the statistics are stale. `ANALYZE fresh` gave the exact estimate `rows=100000`. Usually this is done by autovacuum but not instantly.
- `EXPLAIN ANALYZE DELETE` really deleted the row (`visible_inside` is 0) and `ROLLBACK` returned it (`visible_after` is 1).
- With `work_mem = 64kB` the sort went to disk (`external merge  Disk: 9000kB`) and with `64MB` it ran in memory (`quicksort  Memory: 17066kB`).

## When to use what

| Situation | What to do | Does not suit, better |
|---|---|---|
| a query is slow, the cause is unknown | `EXPLAIN (ANALYZE, BUFFERS)` on realistic data | guessing and adding indexes at random |
| the estimate differs greatly from the fact | `ANALYZE`, then `CREATE STATISTICS` for related columns | changing the query without checking statistics |
| a plan is needed for `UPDATE`/`DELETE` | `BEGIN; EXPLAIN ANALYZE …; ROLLBACK;` | `EXPLAIN ANALYZE` without a transaction on a working database |
| only the shape of the plan | `EXPLAIN` without `ANALYZE` | `ANALYZE` if the query is heavy |
| a sort goes to disk | raise `work_mem` for the session or add an index for `ORDER BY` | a huge global `work_mem`: it is allocated for every operation |

Comparison with analogues: in [SQL Server](../../../sql/overview.en.md) and Oracle the same tasks are solved by execution plans and planner hints while PostgreSQL has no hints in the core: the plan is influenced by statistics, indexes and settings. Query metrics in production are collected by [observability](../../../observability/overview.en.md) systems.

## Try it yourself

1. Run the scenario with `SET enable_seqscan = off` before the query `customer_id < 4000`. What plan is obtained and does it mean it is faster?
2. Create an index on `(city, country)` and repeat the query with the estimate. Does the estimate `rows` change?
3. Why is `ROLLBACK` needed in `EXPLAIN ANALYZE DELETE`?

<details>
<summary>Answers</summary>

1. The planner will choose a `Bitmap Index Scan` on the index (checked by running; the setting only makes a sequential read extremely expensive in the estimate). It does not mean it is faster: choosing 80% of the table through an index the server reads more pages. Compare `EXPLAIN ANALYZE` of both variants.
2. The estimate `rows` comes from column statistics and not from an index, so it stays about 2000 (`rows=1933` in a check run, with `dependencies` taken into account); the index changes the way of reading: the planner switches from `Seq Scan` to `Bitmap Index Scan`.
3. `EXPLAIN ANALYZE` executes the statement for real: the row is deleted. `ROLLBACK` cancels the change as `visible_inside` and `visible_after` showed.

</details>

## Beginner mistakes

- ❌ Reading only the total cost → ✅ compare estimates and actual rows node by node.
- ❌ `EXPLAIN ANALYZE` of an `UPDATE` on production → ✅ inside `BEGIN ... ROLLBACK`, or on a copy.
- ❌ Measuring once, cold → ✅ several runs; know whether the cache was warm.
- ❌ Looking at a plan on ten rows → ✅ realistic data volumes.

## Summary

- `EXPLAIN` shows a plan without executing it and `EXPLAIN ANALYZE` executes the query and adds actual rows.
- The main things in a plan: the node with the greatest costs, the discrepancy of `rows` with the fact and `Rows Removed by Filter`.
- The planner relies on statistics: after bulk changes `ANALYZE` is needed and for related columns `CREATE STATISTICS`.
- An index does not guarantee use: for a wide condition a sequential read wins.
- `EXPLAIN ANALYZE` of a modifying statement executes it: wrap it in `BEGIN … ROLLBACK`.
- A sort that went to disk (`external merge`) is a sign of insufficient `work_mem`.

**Next:** when one table becomes too big even for a good plan, it is divided into parts. How this is done — in [module 10](../10-partitioning/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [PostgreSQL 17: using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL 17: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL 17: planner statistics](https://www.postgresql.org/docs/17/planner-stats.html)
