---
title: "Query plans: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Query plans: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../10-indexes/basics.en.md), [JOIN](../03-joins/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 10](../10-indexes/basics.en.md) plans were read superficially: it was enough to tell `Seq Scan` from `Index Scan`. Now a plan is analysed as a whole. By the end of the module the reader can:

- get a plan with `EXPLAIN`, `EXPLAIN ANALYZE` and `BUFFERS`;
- read the plan tree and compare the estimate `rows` with the real `actual rows`;
- explain why the planner chose exactly this method.

## The model: a navigator route

A **query plan** is a tree of operations by which the database will execute a query. SQL describes *what* to get and the plan describes *how*. The analogy is a navigator: several routes lead from point A to point B and the **planner** estimates each by **cost** in conventional units and chooses a cheap one. The estimate is built on **statistics**: information about the table sizes and the distribution of values in columns. Wrong statistics give a wrong estimate and a poor route, like a navigator with an outdated map.

```mermaid
flowchart LR
  S["SQL"] --> P["planner"]
  ST["statistics"] --> P
  P --> PL["plan tree"]
  PL --> E["executor"]
  E --> R["rows"]
```

The leaves of the tree are table accesses (`Seq Scan`, `Index Scan`) and the nodes above are joins, sorts and aggregates. The tree is read bottom to top: leaves give rows to parents.

## Preparation

The module uses the tables `customers` (10,000 rows: `id`, `name`, `country` with five values, `zip`, `city`) and `orders` (100,000 rows: `id`, `customer_id`, `amount`, `created`; an index on `customer_id`). The data is deterministic and `VACUUM ANALYZE` was run after loading. The `cost=` numbers are planner units and not milliseconds; the row estimates after `ANALYZE` depend on sampling and differ by fractions of a percent on another machine.

```sql
CREATE TABLE customers AS
SELECT g AS id, 'Customer ' || g AS name, (ARRAY['DE','FR','ES','IT','PL'])[1 + g % 5] AS country,
       lpad((g % 900 + 100)::text, 5, '0') AS zip, 'City ' || (g % 50) AS city
FROM generate_series(1, 10000) AS g;
ALTER TABLE customers ADD PRIMARY KEY (id);
CREATE TABLE orders AS
SELECT g AS id, 1 + (g * 7) % 10000 AS customer_id,
       CASE WHEN g % 1000 < 18 THEN 501 + g % 100
            WHEN g % 1000 < 218 THEN 401 + g % 100
            ELSE 1 + g % 400 END AS amount,
       DATE '2025-01-01' + g % 365 AS created
FROM generate_series(1, 100000) AS g;
ALTER TABLE orders ADD PRIMARY KEY (id);
CREATE INDEX orders_customer_idx ON orders (customer_id);
VACUUM ANALYZE customers;
VACUUM ANALYZE orders;
```

## EXPLAIN

`EXPLAIN` shows the plan **without executing** the query:

```sql
EXPLAIN SELECT * FROM orders WHERE id = 500;
```

```text
                                QUERY PLAN
---------------------------------------------------------------------------
 Index Scan using orders_pkey on orders  (cost=0.29..8.31 rows=1 width=16)
   Index Cond: (id = 500)
(2 rows)
```

How to read: `Index Scan using orders_pkey` is a node (a table access method); `cost=0.29..8.31` is the cost estimate "to first row .. to last row"; `rows=1` is the **estimated** row count; `width=16` is the average row size in bytes. The search condition is `Index Cond`.

For a query filtering on a column without an index:

```sql
EXPLAIN SELECT * FROM orders WHERE amount > 400;
```

```text
                          QUERY PLAN
--------------------------------------------------------------
 Seq Scan on orders  (cost=0.00..1826.00 rows=22109 width=16)
   Filter: (amount > 400)
(2 rows)
```

## EXPLAIN ANALYZE

`EXPLAIN ANALYZE` **executes** the query and adds actual data: `actual rows`, the number of passes (`loops`), rows discarded by the filter:

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT * FROM orders WHERE amount > 400;
```

```text
                                        QUERY PLAN
------------------------------------------------------------------------------------------
 Seq Scan on orders  (cost=0.00..1826.00 rows=22109 width=16) (actual rows=21800 loops=1)
   Filter: (amount > 400)
   Rows Removed by Filter: 78200
(3 rows)
```

Estimate 22,109 rows (yours may differ slightly: `ANALYZE` samples), actual 21,800 — a good estimate. The main diagnostic rule: **compare `rows` (estimate) with `actual rows`**. A big gap means the planner chose a plan on wrong data.

> `EXPLAIN ANALYZE` really executes the command. For `INSERT`/`UPDATE`/`DELETE` wrap it in a transaction with `ROLLBACK`:

```sql
BEGIN;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) DELETE FROM orders WHERE amount > 500;
ROLLBACK;
SELECT count(*) FROM orders;
```

```text
                     QUERY PLAN
-----------------------------------------------------
 Delete on orders (actual rows=0 loops=1)
   ->  Seq Scan on orders (actual rows=1800 loops=1)
         Filter: (amount > 500)
         Rows Removed by Filter: 98200
(4 rows)

 count
--------
 100000
(1 row)
```

1800 rows were found for deletion, but after the rollback the table again has 100,000.

## Reading the tree

A plan is read bottom to top and right to left: leaves (table scans) give rows to parents (join, sort, aggregate). Indentation shows nesting. A small primary-key join:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.name, o.amount FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.id < 20;
```

```text
                                  QUERY PLAN
-------------------------------------------------------------------------------
 Nested Loop (actual rows=19 loops=1)
   ->  Index Scan using orders_pkey on orders o (actual rows=19 loops=1)
         Index Cond: (id < 20)
   ->  Index Scan using customers_pkey on customers c (actual rows=1 loops=19)
         Index Cond: (id = o.customer_id)
(5 rows)
```

`Nested Loop` takes 19 rows from `orders` and for each does a lookup in `customers` (`loops=19`).

## BUFFERS

`BUFFERS` shows how many pages were read from cache (`shared hit`) and from disk (`read`):

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS) SELECT * FROM orders WHERE id = 500;
```

```text
                           QUERY PLAN
----------------------------------------------------------------
 Index Scan using orders_pkey on orders (actual rows=1 loops=1)
   Index Cond: (id = 500)
   Buffers: shared hit=3
(3 rows)
```

Three cache pages were needed: the index pages on the way to the row and the table page. The first run of a query on a cold cache shows `read` for pages loaded from disk; the output above is a repeated run.

## Why estimate differs from actual

The planner knows table sizes and column **statistics**. Table row and page counts:

```sql
SELECT relname, reltuples::bigint AS est_rows, relpages FROM pg_class WHERE relname IN ('orders','customers') ORDER BY relname;
```

```text
  relname  | est_rows | relpages
-----------+----------+----------
 customers |    10000 |       84
 orders    |   100000 |      576
(2 rows)
```

Without statistics estimates are rough: in the new table `fresh` before `ANALYZE` the estimate is 251 rows, after — about 5000 (actually 5000):

```sql
CREATE TABLE fresh (id int PRIMARY KEY, v int); INSERT INTO fresh SELECT g, g % 10 FROM generate_series(1, 50000) g;
```

```sql
EXPLAIN SELECT * FROM fresh WHERE v = 3;
```

```text
                       QUERY PLAN
---------------------------------------------------------
 Seq Scan on fresh  (cost=0.00..849.15 rows=251 width=8)
   Filter: (v = 3)
(2 rows)
```

```sql
ANALYZE fresh; EXPLAIN SELECT * FROM fresh WHERE v = 3;
```

```text
                        QUERY PLAN
----------------------------------------------------------
 Seq Scan on fresh  (cost=0.00..847.00 rows=5035 width=8)
   Filter: (v = 3)
(2 rows)
```

Autovacuum refreshes statistics automatically, but after big loads run `ANALYZE` manually.

## A scenario: how the planner chooses an execution method

Four experiments on the tables `orders` and `customers`: one indexed column with different selectivity, a join of two big tables, a sort with different `work_mem` and the row estimate before and after `ANALYZE`. Parallel plans are switched off so that the plans are the same from run to run.

```sql
SET max_parallel_workers_per_gather = 0;
-- 1. The same column: few rows use the index, many rows do not
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders WHERE customer_id = 42;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders WHERE customer_id < 9000;

-- 2. Many rows on both sides: a hash join instead of a nested loop
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*) AS n, sum(o.amount) AS total
FROM orders o JOIN customers c ON c.id = o.customer_id
GROUP BY c.country ORDER BY c.country;

-- 3. A sort in memory and a sort on disk
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders ORDER BY amount, id;
SET work_mem = '16MB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders ORDER BY amount, id;
RESET work_mem;

-- 4. Statistics: the estimate before and after ANALYZE
CREATE TABLE batch AS SELECT g AS id, g % 10 AS v FROM generate_series(1, 50000) g;
EXPLAIN SELECT * FROM batch WHERE v = 3;
ANALYZE batch;
EXPLAIN SELECT * FROM batch WHERE v = 3;
```

```text
SET max_parallel_workers_per_gather = 0;
SET
-- 1. The same column: few rows use the index, many rows do not
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders WHERE customer_id = 42;
                               QUERY PLAN                                
-------------------------------------------------------------------------
 Bitmap Heap Scan on orders (actual rows=10 loops=1)
   Recheck Cond: (customer_id = 42)
   Heap Blocks: exact=10
   ->  Bitmap Index Scan on orders_customer_idx (actual rows=10 loops=1)
         Index Cond: (customer_id = 42)
(5 rows)

EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders WHERE customer_id < 9000;
                   QUERY PLAN                   
------------------------------------------------
 Seq Scan on orders (actual rows=89990 loops=1)
   Filter: (customer_id < 9000)
   Rows Removed by Filter: 10010
(3 rows)

-- 2. Many rows on both sides: a hash join instead of a nested loop
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*) AS n, sum(o.amount) AS total
FROM orders o JOIN customers c ON c.id = o.customer_id
GROUP BY c.country ORDER BY c.country;
                                 QUERY PLAN                                  
-----------------------------------------------------------------------------
 Sort (actual rows=5 loops=1)
   Sort Key: c.country
   Sort Method: quicksort  Memory: 25kB
   ->  HashAggregate (actual rows=5 loops=1)
         Group Key: c.country
         Batches: 1  Memory Usage: 24kB
         ->  Hash Join (actual rows=100000 loops=1)
               Hash Cond: (o.customer_id = c.id)
               ->  Seq Scan on orders o (actual rows=100000 loops=1)
               ->  Hash (actual rows=10000 loops=1)
                     Buckets: 16384  Batches: 1  Memory Usage: 519kB
                     ->  Seq Scan on customers c (actual rows=10000 loops=1)
(12 rows)

-- 3. A sort in memory and a sort on disk
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders ORDER BY amount, id;
                      QUERY PLAN                       
-------------------------------------------------------
 Sort (actual rows=100000 loops=1)
   Sort Key: amount, id
   Sort Method: external merge  Disk: 1768kB
   ->  Seq Scan on orders (actual rows=100000 loops=1)
(4 rows)

SET work_mem = '16MB';
SET
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders ORDER BY amount, id;
                      QUERY PLAN                       
-------------------------------------------------------
 Sort (actual rows=100000 loops=1)
   Sort Key: amount, id
   Sort Method: quicksort  Memory: 5416kB
   ->  Seq Scan on orders (actual rows=100000 loops=1)
(4 rows)

RESET work_mem;
RESET
-- 4. Statistics: the estimate before and after ANALYZE
CREATE TABLE batch AS SELECT g AS id, g % 10 AS v FROM generate_series(1, 50000) g;
SELECT 50000
EXPLAIN SELECT * FROM batch WHERE v = 3;
                       QUERY PLAN                        
---------------------------------------------------------
 Seq Scan on batch  (cost=0.00..979.20 rows=289 width=8)
   Filter: (v = 3)
(2 rows)

ANALYZE batch;
ANALYZE
EXPLAIN SELECT * FROM batch WHERE v = 3;
                        QUERY PLAN                        
----------------------------------------------------------
 Seq Scan on batch  (cost=0.00..881.00 rows=4925 width=8)
   Filter: (v = 3)
(2 rows)
```

### Walkthrough

- Query 1: for `customer_id = 42` 10 rows are found and the planner uses the index (`Bitmap Index Scan`). For `customer_id < 9000` 89,990 rows out of 100,000 match and reading them through the index costs more than scanning the table: a `Seq Scan` is chosen. The same index is used or not depending on the share of selected rows.
- Query 2: all orders are needed, so `Hash Join` builds a hash table over the smaller table (`customers`, 10,000 rows, `Hash`) and passes over `orders` once. `Nested Loop` would need 100,000 lookups. The result is grouped (`HashAggregate`) and 5 rows are sorted.
- Query 3: sorting 100,000 rows does not fit into the default `work_mem` (4 MB) and goes through the disk: `external merge  Disk: 1768kB`. After `SET work_mem = '16MB'` the same sort runs in memory (`quicksort  Memory: 5416kB`).
- Query 4: a freshly created table has no statistics and the estimate `rows=289` is rough; after `ANALYZE` the estimate `rows=4925` is close to the real 5000 rows.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| find out how a query will run without running it | `EXPLAIN` | `EXPLAIN ANALYZE` on a heavy query in production |
| find real bottlenecks | `EXPLAIN (ANALYZE, BUFFERS)` | only `EXPLAIN`: estimates can be wrong |
| check an `UPDATE` or `DELETE` | `EXPLAIN ANALYZE` inside a transaction with `ROLLBACK` | without `ROLLBACK`: the command really runs |
| the estimate differs greatly from the fact | `ANALYZE` the table | trying indexes blindly |
| a sort goes to disk | raise `work_mem` for the session | a global increase: memory is multiplied by the number of connections |
| compare two variants of a query | compare plans and `actual rows` | compare only the time of one run |

Comparison with analogues: `EXPLAIN` exists in most DBMSs but the format differs: in MySQL it is `EXPLAIN`/`EXPLAIN ANALYZE`, in SQL Server a graphical plan and `SET SHOWPLAN`, in Oracle `EXPLAIN PLAN` ([dialects](../15-dialects/basics.en.md)). In [MongoDB](../../../mongodb/overview.en.md) the analogue is `explain()`. PostgreSQL has no planner hints: influence comes through indexes ([module 10](../10-indexes/basics.en.md)), statistics and the query itself. `ANALYZE` measures the execution time itself and application profilers give the whole picture.

## Try it yourself

1. Does `EXPLAIN` without `ANALYZE` run the query `DELETE FROM orders`?
2. What does a big gap between `rows` and `actual rows` mean?
3. Why was `Seq Scan` chosen for `customer_id < 9000` although an index exists?

<details>
<summary>Answers</summary>

1. No: `EXPLAIN` without `ANALYZE` only builds the plan. `EXPLAIN ANALYZE` executes the command, so for `DELETE` it is wrapped in a transaction with `ROLLBACK` (section “EXPLAIN ANALYZE”).
2. The planner chose the plan by a wrong estimate: the statistics are stale or ignore a dependency in the data. The first action is `ANALYZE` (section “Why estimate differs from actual”).
3. 89,990 rows out of 100,000 match the condition and reading through the index costs more than a sequential scan of the table (query 1 of the scenario).

</details>

## Summary

- `EXPLAIN` shows the plan without running, `EXPLAIN ANALYZE` runs the query and adds real numbers, `BUFFERS` adds page accesses.
- A plan is a tree: leaves read tables and nodes above join, sort and aggregate.
- The main diagnostic sign is the gap between `rows` and `actual rows`.
- The planner chooses by cost estimate: the same index is used for a small share of rows and ignored for a large one.
- `ANALYZE` refreshes statistics; after big loads it is worth running manually.

**Next:** queries read data but concurrent users also change it. How the database protects data under simultaneous work is in [module 12](../12-transactions-and-isolation/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL: Planner Method Configuration](https://www.postgresql.org/docs/17/runtime-config-query.html)
- [PostgreSQL: CREATE STATISTICS](https://www.postgresql.org/docs/17/sql-createstatistics.html)
