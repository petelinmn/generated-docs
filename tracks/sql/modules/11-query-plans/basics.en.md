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
updated: 2026-12-15
---

# Query plans: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../10-indexes/basics.en.md), [JOIN](../03-joins/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. Tables: `customers` (10,000 rows: `id`, `name`, `country` with 5 values, `zip`, `city`) and `orders` (100,000 rows: `id`, `customer_id`, `amount`, `created`; an index on `customer_id`). The data is deterministic, `VACUUM ANALYZE` was run. `cost=` numbers are planner units, not milliseconds; because `ANALYZE` samples, row estimates on your machine may differ by fractions of a percent.

A **query plan** is a tree of operations by which the database will execute a query. SQL describes *what* is needed, the plan — *how* to do it. Reading a plan is the main optimization skill.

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
 Seq Scan on orders  (cost=0.00..1791.00 rows=21991 width=16)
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
 Seq Scan on orders  (cost=0.00..1791.00 rows=21991 width=16) (actual rows=21800 loops=1)
   Filter: (amount > 400)
   Rows Removed by Filter: 78200
(3 rows)
```

Estimate 21,991 rows (yours may differ slightly: `ANALYZE` samples), actual 21,800 — a good estimate. The main diagnostic rule: **compare `rows` (estimate) with `actual rows`**. A big gap means the planner chose a plan on wrong data.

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
 Planning:
   Buffers: shared hit=87
(5 rows)
```

Three cache pages were needed: the index pages on the way to the row and the table page.

## Why estimate differs from actual

The planner knows table sizes and column **statistics**. Table row and page counts:

```sql
SELECT relname, reltuples::bigint AS est_rows, relpages FROM pg_class WHERE relname IN ('orders','customers') AND relnamespace = 'm11'::regnamespace ORDER BY relname;
```

```text
  relname  | est_rows | relpages
-----------+----------+----------
 customers |    10000 |       64
 orders    |   100000 |      541
(2 rows)
```

Without statistics estimates are rough: in the new table `fresh` before `ANALYZE` the estimate is 251 rows, after — 4988 (actually 5000):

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
 Seq Scan on fresh  (cost=0.00..847.00 rows=4988 width=8)
   Filter: (v = 3)
(2 rows)
```

Autovacuum refreshes statistics automatically, but after big loads run `ANALYZE` manually.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL: Planner Method Configuration](https://www.postgresql.org/docs/17/runtime-config-query.html)
- [PostgreSQL: CREATE STATISTICS](https://www.postgresql.org/docs/17/sql-createstatistics.html)
