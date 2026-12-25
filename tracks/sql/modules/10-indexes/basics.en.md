---
title: "Indexes: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Indexes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DDL and constraints](../06-ddl-and-constraints/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 06](../06-ddl-and-constraints/basics.en.md) a primary key created an index implicitly and in [module 09](../09-set-operations-and-conditionals/basics.en.md) the queries became more complex. Now it matters how fast they run on large tables. By the end of the module the reader can:

- read a simple `EXPLAIN` plan and tell `Seq Scan` from `Index Scan`;
- create single, composite, partial and expression indexes;
- estimate the price of an index and understand when it is not needed.

## The model: a table of contents

An **index** is a separate structure that keeps the values of a column in sorted order with references to the table rows. The analogy is the table of contents or the alphabetical index of a book: to find a topic you do not turn all the pages. The price is space (the index takes pages) and write time (the index is updated on every change). The main type in PostgreSQL is the **B-tree**: a balanced tree where lookup, range and sorting work without reading the whole table. Without a suitable index only **`Seq Scan`** remains: a sequential read of the whole table.

```mermaid
flowchart LR
  Q["WHERE email = ..."] --> P{"planner"}
  P -->|"no index"| S["Seq Scan: read all pages"]
  P -->|"index"| I["B-tree lookup"]
  I --> H["fetch the row from the table"]
```

## Preparation

The module uses two tables: `users` (100,000 rows: `id`, `email`, `country` with five values, `age` 18–77, `created`, `active` true for 90%, `tags text[]`) and `logs` (200,000 rows with a monotonically growing `ts`). The data is deterministic and `VACUUM ANALYZE` was run after loading. Plans are built with `EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)`: cost estimates and timings are removed because they depend on the machine.

```sql
CREATE TABLE users AS
SELECT g AS id,
       'u' || g || '@x.com' AS email,
       (ARRAY['DE','FR','ES','IT','PL'])[1 + g % 5] AS country,
       18 + g % 60 AS age,
       DATE '2020-01-01' + g % 2000 AS created,
       g % 10 <> 0 AS active,
       ARRAY['t' || (g % 7), 't' || (g % 11)] AS tags
FROM generate_series(1, 100000) AS g;
ALTER TABLE users ADD PRIMARY KEY (id);
CREATE TABLE logs AS
SELECT g AS id, TIMESTAMP '2026-01-01' + g * interval '1 second' AS ts, 'event ' || g % 20 AS msg
FROM generate_series(1, 200000) AS g;
VACUUM ANALYZE users;
VACUUM ANALYZE logs;
```

## Without and with an index

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE email = 'u50000@x.com';
```

```text
                QUERY PLAN
-------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: (email = 'u50000@x.com'::text)
   Rows Removed by Filter: 99999
(3 rows)
```

`Seq Scan` reads the whole table sequentially: 99,999 rows were read and discarded for one. Create an index:

```sql
CREATE INDEX users_email_idx ON users (email);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE email = 'u50000@x.com';
```

```text
                            QUERY PLAN
-------------------------------------------------------------------
 Index Scan using users_email_idx on users (actual rows=1 loops=1)
   Index Cond: (email = 'u50000@x.com'::text)
(2 rows)
```

`Index Scan` walks the tree to the needed row. The primary key already has an index (`users_pkey`), so a lookup by `id` is indexed at once:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE id BETWEEN 10 AND 12 ORDER BY id;
```

```text
                          QUERY PLAN
--------------------------------------------------------------
 Index Scan using users_pkey on users (actual rows=3 loops=1)
   Index Cond: ((id >= 10) AND (id <= 12))
(2 rows)
```

## The cost of an index

An index takes space and is updated on every write:

```sql
SELECT pg_size_pretty(pg_relation_size('users')) AS table_size, pg_size_pretty(pg_relation_size('users_email_idx')) AS email_index, pg_size_pretty(pg_relation_size('users_pkey')) AS pkey_index;
```

```text
 table_size | email_index | pkey_index
------------+-------------+------------
 10 MB      | 3104 kB     | 2208 kB
(1 row)
```

The `email` index is 3 MB against a 10 MB table. Every `INSERT`, and any `UPDATE` of an indexed column, updates all indexes. So indexes are created for real queries, not "just in case".

## Composite index

An index over several columns stores rows sorted by the first column, then by the second. A query on two columns without a suitable index is a full scan:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE age = 33 AND country = 'DE';
```

```text
                    QUERY PLAN
---------------------------------------------------
 Seq Scan on users (actual rows=1667 loops=1)
   Filter: ((age = 33) AND (country = 'DE'::text))
   Rows Removed by Filter: 98333
(3 rows)
```

```sql
CREATE INDEX users_country_age_idx ON users (country, age);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE country = 'DE' AND age = 33;
```

```text
                                 QUERY PLAN
-----------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=1667 loops=1)
   Recheck Cond: ((country = 'DE'::text) AND (age = 33))
   Heap Blocks: exact=1235
   ->  Bitmap Index Scan on users_country_age_idx (actual rows=1667 loops=1)
         Index Cond: ((country = 'DE'::text) AND (age = 33))
(5 rows)
```

Column order matters: the "leftmost prefix" rule. A query on the first column uses the index efficiently:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE country = 'DE';
```

```text
                                  QUERY PLAN
------------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=20000 loops=1)
   Recheck Cond: (country = 'DE'::text)
   Heap Blocks: exact=1235
   ->  Bitmap Index Scan on users_country_age_idx (actual rows=20000 loops=1)
         Index Cond: (country = 'DE'::text)
(5 rows)
```

A query on `age` alone can also use this index, but per the PostgreSQL docs an index is most efficient with conditions on leading (leftmost) columns:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE age = 33;
```

```text
                                 QUERY PLAN
-----------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=1667 loops=1)
   Recheck Cond: (age = 33)
   Heap Blocks: exact=1235
   ->  Bitmap Index Scan on users_country_age_idx (actual rows=1667 loops=1)
         Index Cond: (age = 33)
(5 rows)
```

Note also `Heap Blocks: exact=1235` in several plans: matching rows (every 60th) are spread over all 1235 table pages, so the index did not reduce table reads. An index helps when the needed share of rows is small **and** they are not smeared over all pages.

## Sorting

An index stores data in key order, so `ORDER BY ... LIMIT` on an indexed column needs no sort:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id, email FROM users ORDER BY id LIMIT 3;
```

```text
                             QUERY PLAN
--------------------------------------------------------------------
 Limit (actual rows=3 loops=1)
   ->  Index Scan using users_pkey on users (actual rows=3 loops=1)
(2 rows)
```

Without a suitable index a sort is needed (`top-N heapsort` keeps only the 3 best rows):

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id, age FROM users ORDER BY age, id LIMIT 3;
```

```text
                         QUERY PLAN
------------------------------------------------------------
 Limit (actual rows=3 loops=1)
   ->  Sort (actual rows=3 loops=1)
         Sort Key: age, id
         Sort Method: top-N heapsort  Memory: 25kB
         ->  Seq Scan on users (actual rows=100000 loops=1)
(5 rows)
```

The composite index orders by `(country, age)`, but `Bitmap Heap Scan` reads the table by pages and loses the order, so a `Sort` is needed after it:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE country = 'DE' AND age > 70 ORDER BY age;
```

```text
                                    QUERY PLAN
-----------------------------------------------------------------------------------
 Sort (actual rows=1666 loops=1)
   Sort Key: age
   Sort Method: quicksort  Memory: 192kB
   ->  Bitmap Heap Scan on users (actual rows=1666 loops=1)
         Recheck Cond: ((country = 'DE'::text) AND (age > 70))
         Heap Blocks: exact=1234
         ->  Bitmap Index Scan on users_country_age_idx (actual rows=1666 loops=1)
               Index Cond: ((country = 'DE'::text) AND (age > 70))
(8 rows)
```

## A scenario: four ways to speed up a lookup

Four typical situations on the tables `users` and `logs`: a lookup by an expression, a query that needs only the index, a partial index for a rare selection and a range over a monotonic column. Parallel plans are switched off so that the plans are the same from run to run.

```sql
SET max_parallel_workers_per_gather = 0;
-- 1. A function on the column hides it from a plain index
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
CREATE INDEX users_email_idx ON users (email);
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
CREATE INDEX users_lower_email_idx ON users (lower(email));
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';

-- 2. A covering query: both columns are in the index, the table is not read
CREATE INDEX users_country_age_idx ON users (country, age);
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT country, age FROM users WHERE country = 'DE' AND age = 33;

-- 3. A partial index: only the rows the query needs
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND created < DATE '2020-03-01';
CREATE INDEX users_inactive_idx ON users (created) WHERE NOT active;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND created < DATE '2020-03-01';
SELECT pg_size_pretty(pg_relation_size('users_inactive_idx')) AS partial_size, pg_size_pretty(pg_relation_size('users_email_idx')) AS full_size;

-- 4. A range over a monotonic column
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00' AND ts < '2026-01-02 00:01';
CREATE INDEX logs_ts_idx ON logs (ts);
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00' AND ts < '2026-01-02 00:01';
```

```text
SET max_parallel_workers_per_gather = 0;
SET
-- 1. A function on the column hides it from a plain index
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
                 QUERY PLAN                  
---------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: (lower(email) = 'u7@x.com'::text)
   Rows Removed by Filter: 99999
(3 rows)

CREATE INDEX users_email_idx ON users (email);
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
                 QUERY PLAN                  
---------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: (lower(email) = 'u7@x.com'::text)
   Rows Removed by Filter: 99999
(3 rows)

CREATE INDEX users_lower_email_idx ON users (lower(email));
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
                                QUERY PLAN                                
--------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=1 loops=1)
   Recheck Cond: (lower(email) = 'u7@x.com'::text)
   Heap Blocks: exact=1
   ->  Bitmap Index Scan on users_lower_email_idx (actual rows=1 loops=1)
         Index Cond: (lower(email) = 'u7@x.com'::text)
(5 rows)

-- 2. A covering query: both columns are in the index, the table is not read
CREATE INDEX users_country_age_idx ON users (country, age);
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT country, age FROM users WHERE country = 'DE' AND age = 33;
                                   QUERY PLAN                                    
---------------------------------------------------------------------------------
 Index Only Scan using users_country_age_idx on users (actual rows=1667 loops=1)
   Index Cond: ((country = 'DE'::text) AND (age = 33))
   Heap Fetches: 0
(3 rows)

-- 3. A partial index: only the rows the query needs
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND created < DATE '2020-03-01';
                         QUERY PLAN                          
-------------------------------------------------------------
 Seq Scan on users (actual rows=300 loops=1)
   Filter: ((NOT active) AND (created < '2020-03-01'::date))
   Rows Removed by Filter: 99700
(3 rows)

CREATE INDEX users_inactive_idx ON users (created) WHERE NOT active;
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND created < DATE '2020-03-01';
                               QUERY PLAN                                
-------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=300 loops=1)
   Recheck Cond: ((created < '2020-03-01'::date) AND (NOT active))
   Heap Blocks: exact=81
   ->  Bitmap Index Scan on users_inactive_idx (actual rows=300 loops=1)
         Index Cond: (created < '2020-03-01'::date)
(5 rows)

SELECT pg_size_pretty(pg_relation_size('users_inactive_idx')) AS partial_size, pg_size_pretty(pg_relation_size('users_email_idx')) AS full_size;
 partial_size | full_size 
--------------+-----------
 88 kB        | 3104 kB
(1 row)

-- 4. A range over a monotonic column
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00' AND ts < '2026-01-02 00:01';
                                                                 QUERY PLAN                                                                 
--------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Seq Scan on logs (actual rows=60 loops=1)
         Filter: ((ts >= '2026-01-02 00:00:00'::timestamp without time zone) AND (ts < '2026-01-02 00:01:00'::timestamp without time zone))
         Rows Removed by Filter: 199940
(4 rows)

CREATE INDEX logs_ts_idx ON logs (ts);
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00' AND ts < '2026-01-02 00:01';
                                                                   QUERY PLAN                                                                   
------------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Index Only Scan using logs_ts_idx on logs (actual rows=60 loops=1)
         Index Cond: ((ts >= '2026-01-02 00:00:00'::timestamp without time zone) AND (ts < '2026-01-02 00:01:00'::timestamp without time zone))
         Heap Fetches: 0
(4 rows)
```

### Walkthrough

- Query 1: the index on `email` does not help a query on `lower(email)`: the plan still has a `Seq Scan` with 99,999 discarded rows. The expression index on `lower(email)` builds a structure for exactly this expression and the plan changes to an index lookup.
- Query 2: both columns of the query are in the index `(country, age)`, so `Index Only Scan` does not read the table; `Heap Fetches: 0` means that no table page was needed (the visibility map is filled after `VACUUM`).
- Query 3: 10% of the users are inactive and only 300 of them are needed. The partial index `WHERE NOT active` contains only such rows and takes 88 kB against 3104 kB of the full index on `email`.
- Query 4: a one-minute range selects 60 rows out of 200,000. Without an index the whole table is read and with an index on `ts` an `Index Only Scan` over 60 entries is enough.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| a point lookup by a unique value | a B-tree on the column | — |
| a filter on several columns together | a composite index, ordered from the most frequent equality | separate indexes on each column if queries always use both |
| a rare selection from a big table (inactive, unpaid) | a partial index `WHERE …` | a full index over all rows |
| a lookup by an expression (`lower(email)`) | an expression index | a function over a column without an index |
| a table of a few hundred rows | no index needed: `Seq Scan` is faster | any index |
| a selection of 30–50% of the table | `Seq Scan` | an index: reading the table through an index costs more |
| a table with many writes | as few indexes as possible | an index “just in case” |

Comparison with analogues: An index is the main tool for speeding up reads but not the only one: a query can be rewritten ([module 07](../07-subqueries-and-cte/basics.en.md)), a cache added or precomputed aggregates stored. Besides the B-tree there are GIN for arrays and full-text search, BRIN for huge monotonic tables and hash indexes, covered on the advanced level ([advanced](advanced.en.md)). In MySQL and SQL Server indexes work in a similar way but a clustered index stores the table itself ([dialects](../15-dialects/basics.en.md)); indexes on document fields in [MongoDB](../../../mongodb/overview.en.md) are built similarly.

## Try it yourself

1. What plan does `SELECT * FROM users WHERE id = 5` get on a table with a primary key and why?
2. Will the index `(country, age)` help the query `WHERE age = 33`?
3. Why is an expression index on `lower(email)` needed if there is already an index on `email`?

<details>
<summary>Answers</summary>

1. `Index Scan using users_pkey`: a primary key creates an index automatically (section “Without and with an index”).
2. It can be used but less efficiently: the index is sorted by `country` first, so a condition on the second column alone does not narrow the search as much (section “Composite index”).
3. The index stores the values of `email` and not of `lower(email)`; the planner cannot use it for a condition over an expression and a `Seq Scan` remains (query 1 of the scenario).

</details>

## Summary

- An index is a sorted copy of columns with references to rows; it speeds up lookups, ranges and sorting.
- The price of an index is space and slower writes: every `INSERT` and every change of an indexed column updates all indexes.
- The column order in a composite index matters: conditions on the leading columns work most efficiently.
- A partial index and an expression index fit the structure to a specific query.
- An index does not always help: for a large share of rows or on a small table `Seq Scan` is faster.

**Next:** the plans in this module were read superficially. How the planner chooses between variants and what the other lines of a plan mean is in [module 11](../11-query-plans/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Indexes](https://www.postgresql.org/docs/17/indexes.html)
- [PostgreSQL: Multicolumn Indexes](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
