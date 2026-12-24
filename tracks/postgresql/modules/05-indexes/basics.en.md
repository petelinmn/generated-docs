---
title: "Indexes: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 05-indexes
part: 2
tags: [index, b-tree, gin, brin, query-plan]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Indexes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** `SELECT`, `WHERE`, `ORDER BY` · **Time:** ~2 h

## What this module is about

In [module 04](../04-joins-and-subqueries/basics.en.md) queries worked on a few rows where speed is not noticeable. The table of shop events (views, payments, errors) quickly grows to millions of rows and the query "the last 10 events of a user" reads it entirely without preparation. By the end of the module the reader can:

- explain what an index is and what it costs;
- create a composite index for a query and check it through `EXPLAIN`;
- understand why the planner sometimes ignores an index;
- read the main plan nodes: `Seq Scan`, `Index Scan`, `Index Only Scan`, `Bitmap Scan`.

## The model: an index is an ordered pointer

An **index** is a separate structure in which the values of a column (or several) are stored in sorted order with references to table rows. The main type is **B-tree** (a balanced tree): finding a value, a range and sorted output take time that hardly depends on the size of the table. The price: an index takes space and is updated at every insert, change and delete of rows. The **planner** chooses an execution method by the estimate of cost and the statistics collected by the command `ANALYZE`; **`EXPLAIN`** shows the chosen plan.

An analogy: the subject index at the end of a book. Looking up a word by the index is faster than leafing through all pages but if almost all pages are needed leafing through the book is simpler; and at every change of the text the index must be updated.

```mermaid
flowchart TD
  Q[query: WHERE user_id = 42] --> P{planner}
  P -->|few rows match| I[Index Scan: walk the index, fetch rows]
  P -->|most rows match| S[Seq Scan: read the whole table]
  P -->|index covers the query| O[Index Only Scan]
  I --> R[result]
  S --> R
  O --> R
```

## Data for the examples

All plans in this module come from PostgreSQL 17.11 with this table. Plans depend on data and statistics, so on other data they may differ.

```sql
CREATE TABLE events (
    id int PRIMARY KEY, user_id int NOT NULL, status text NOT NULL,
    email text NOT NULL, created_at timestamptz NOT NULL, payload jsonb NOT NULL
);
INSERT INTO events
SELECT i, i % 1000,
       CASE WHEN i % 100 = 0 THEN 'failed' ELSE 'done' END,
       'User' || i || '@example.com',
       timestamptz '2026-01-01 00:00+00' + i * interval '1 minute',
       jsonb_build_object('kind', 'k' || (i % 50))
FROM generate_series(1, 100000) i;
VACUUM ANALYZE events;
SET max_parallel_workers_per_gather = 0;   -- simpler plans for the examples
```

## The first index

```sql
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE user_id = 42;
-- Seq Scan on events
--   Filter: (user_id = 42)

CREATE INDEX events_user_created ON events (user_id, created_at);

EXPLAIN (COSTS OFF) SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;
-- Limit
--   ->  Index Scan Backward using events_user_created on events
--         Index Cond: (user_id = 42)
```

`Seq Scan` reads the whole table and discards what does not match. `Index Scan` goes to the matching part of the index and fetches rows from the table. The index is ordered by `(user_id, created_at)`, so for one user the rows are already in time order and can be read backwards: there is no sort step.

## What gets an index automatically

`PRIMARY KEY` and `UNIQUE` constraints create unique B-tree indexes. A foreign key does **not** create an index on the referencing column.

## Composite indexes

`(user_id, created_at)` is ordered by the first column, then by the second within it. It serves:

| Query condition | How well |
|---|---|
| `user_id = ?` | well |
| `user_id = ? AND created_at > ?` | well |
| `user_id = ? ORDER BY created_at` | well, no sort |
| `created_at = ?` only | poorly: there is no leading column to narrow the search |

## Selectivity

```sql
CREATE INDEX events_status ON events (status);
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'done';    -- Seq Scan: 99% of rows
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'failed';  -- Index Scan: 1% of rows
```

Fetching almost every row through an index costs more than reading the table once, so the planner ignores the index.

## Reading a plan

| Node | Meaning |
|---|---|
| `Seq Scan` | the whole table is read |
| `Index Scan` | index, then the table for each match |
| `Index Only Scan` | the index alone answers, the table only when visibility is unknown |
| `Bitmap Index Scan` + `Bitmap Heap Scan` | collect matching places first, then read table pages in order |

`EXPLAIN` shows the plan, `EXPLAIN ANALYZE` also runs the query and shows actual rows. Be careful: `ANALYZE` really executes `UPDATE` and `DELETE`.

## A scenario: "the last 10 events of a user" over 100,000 rows

The script creates the table `events` from the section "Data for the examples" in the schema `m05` and shows the plan of the query before and after a composite index, the behavior of the planner on frequent and rare values, an expression index and the sizes of indexes. A plan without `COSTS` and timing is deterministic; the results were obtained on PostgreSQL 17.12:

`idx.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m05 CASCADE;
CREATE SCHEMA m05;
SET search_path = m05;
CREATE TABLE events (
    id int PRIMARY KEY, user_id int NOT NULL, status text NOT NULL,
    email text NOT NULL, created_at timestamptz NOT NULL, payload jsonb NOT NULL
);
INSERT INTO events
SELECT i, i % 1000,
       CASE WHEN i % 100 = 0 THEN 'failed' ELSE 'done' END,
       'User' || i || '@example.com',
       timestamptz '2026-01-01 00:00+00' + i * interval '1 minute',
       jsonb_build_object('kind', 'k' || (i % 50))
FROM generate_series(1, 100000) i;
VACUUM ANALYZE events;
SET max_parallel_workers_per_gather = 0;

-- no index on user_id: the whole table is read
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;

CREATE INDEX events_user_created ON events (user_id, created_at);
ANALYZE events;

EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;

-- selectivity: the planner ignores an index for 99% of rows
CREATE INDEX events_status ON events (status);
ANALYZE events;
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'done';
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'failed';

-- a function on the column hides the index; an expression index brings it back
CREATE INDEX events_email ON events (email);
ANALYZE events;
EXPLAIN (COSTS OFF) SELECT id FROM events WHERE lower(email) = 'user500@example.com';
CREATE INDEX events_email_lower ON events (lower(email));
ANALYZE events;
EXPLAIN (COSTS OFF) SELECT id FROM events WHERE lower(email) = 'user500@example.com';

SELECT indexname, pg_size_pretty(pg_relation_size(('m05.' || indexname)::regclass)) AS size
FROM pg_indexes WHERE schemaname = 'm05' AND tablename = 'events' ORDER BY indexname;
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m05 CASCADE;
DROP SCHEMA
CREATE SCHEMA m05;
CREATE SCHEMA
SET search_path = m05;
SET
CREATE TABLE events (
    id int PRIMARY KEY, user_id int NOT NULL, status text NOT NULL,
    email text NOT NULL, created_at timestamptz NOT NULL, payload jsonb NOT NULL
);
CREATE TABLE
INSERT INTO events
SELECT i, i % 1000,
       CASE WHEN i % 100 = 0 THEN 'failed' ELSE 'done' END,
       'User' || i || '@example.com',
       timestamptz '2026-01-01 00:00+00' + i * interval '1 minute',
       jsonb_build_object('kind', 'k' || (i % 50))
FROM generate_series(1, 100000) i;
INSERT 0 100000
VACUUM ANALYZE events;
VACUUM
SET max_parallel_workers_per_gather = 0;
SET
-- no index on user_id: the whole table is read
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;
                        QUERY PLAN                        
----------------------------------------------------------
 Limit (actual rows=10 loops=1)
   ->  Sort (actual rows=10 loops=1)
         Sort Key: created_at DESC
         Sort Method: top-N heapsort  Memory: 27kB
         ->  Seq Scan on events (actual rows=100 loops=1)
               Filter: (user_id = 42)
               Rows Removed by Filter: 99900
(7 rows)

CREATE INDEX events_user_created ON events (user_id, created_at);
CREATE INDEX
ANALYZE events;
ANALYZE
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;
                                       QUERY PLAN                                       
----------------------------------------------------------------------------------------
 Limit (actual rows=10 loops=1)
   ->  Index Scan Backward using events_user_created on events (actual rows=10 loops=1)
         Index Cond: (user_id = 42)
(3 rows)

-- selectivity: the planner ignores an index for 99% of rows
CREATE INDEX events_status ON events (status);
CREATE INDEX
ANALYZE events;
ANALYZE
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'done';
            QUERY PLAN             
-----------------------------------
 Seq Scan on events
   Filter: (status = 'done'::text)
(2 rows)

EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'failed';
                QUERY PLAN                
------------------------------------------
 Index Scan using events_status on events
   Index Cond: (status = 'failed'::text)
(2 rows)

-- a function on the column hides the index; an expression index brings it back
CREATE INDEX events_email ON events (email);
CREATE INDEX
ANALYZE events;
ANALYZE
EXPLAIN (COSTS OFF) SELECT id FROM events WHERE lower(email) = 'user500@example.com';
                       QUERY PLAN                       
--------------------------------------------------------
 Seq Scan on events
   Filter: (lower(email) = 'user500@example.com'::text)
(2 rows)

CREATE INDEX events_email_lower ON events (lower(email));
CREATE INDEX
ANALYZE events;
ANALYZE
EXPLAIN (COSTS OFF) SELECT id FROM events WHERE lower(email) = 'user500@example.com';
                         QUERY PLAN                         
------------------------------------------------------------
 Index Scan using events_email_lower on events
   Index Cond: (lower(email) = 'user500@example.com'::text)
(2 rows)

SELECT indexname, pg_size_pretty(pg_relation_size(('m05.' || indexname)::regclass)) AS size
FROM pg_indexes WHERE schemaname = 'm05' AND tablename = 'events' ORDER BY indexname;
      indexname      |  size   
---------------------+---------
 events_email        | 3992 kB
 events_email_lower  | 3992 kB
 events_pkey         | 2208 kB
 events_status       | 696 kB
 events_user_created | 3104 kB
(5 rows)
```

### Walkthrough

- Without an index the plan is a `Seq Scan`: everything was read and `Rows Removed by Filter: 99900` rows were dropped and then `Sort` picked the best 10.
- After `events_user_created (user_id, created_at)` the plan is `Index Scan Backward`: the index is sorted by user and time so the last 10 rows are read from the end without sorting and without walking the table.
- For `status = 'done'` (99% of rows) the planner chose `Seq Scan`: going to the table through an index for almost every row costs more than reading it in sequence. For `status = 'failed'` (1%) the index was chosen.
- `lower(email) = …` does not use the index on `email`: a function over a column hides it. An expression index `(lower(email))` brings back `Index Scan`.
- The sizes show the price: the index on `email` takes about 4 MB and the index on `status` with two values less than 1 MB; every index slows down writing.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| exact selection or a range on a column in frequent queries | a B-tree index | an index "just in case" |
| selection by several columns with sorting | a composite index in the order of the query | two single-column indexes |
| a condition over an expression (`lower(email)`) | an expression index | a function over a column without an index |
| a rare status in a big table | a partial index (`WHERE status = 'failed'`) | an index on the whole column with two values |
| JSON, full-text search | a GIN index ([module 08](../08-json-and-operators/basics.en.md)) | B-tree |
| a table with intensive writes | the minimum of indexes | an index on every column |

Comparison with analogues: in [Redis](../../../redis/overview.en.md) the key itself gives fast access but selections by range and conditions need their own structures; column databases ([ClickHouse](../../../clickhouse/overview.en.md)) rely on data sorting and sparse indexes instead of B-tree. The structure of B-tree is in the [databases internals track](../../../databases-internals/overview.en.md); analysis of slow queries continues in [module 09](../09-performance-explain/basics.en.md).

## Try it yourself

1. Drop `events_status` with `DROP INDEX` and look at the plan for `status = 'failed'`. What changes?
2. Create a partial index `events_failed ON events (created_at) WHERE status = 'failed'`. How big is it and for which queries is it used?
3. Why does the index `events_user_created` not help the query by `status = 'done' AND created_at > …`?

<details>
<summary>Answers</summary>

1. The plan becomes `Seq Scan`: selection by a rare value reads the whole table again (checked by running).
2. 40 kB against 696 kB of the full index on `status` (checked by running). It is used for queries with `status = 'failed'` and a condition on `created_at`; for `status = 'done'` it cannot be used.
3. The index starts with the column `user_id` and the query does not rely on it; the planner chose `Seq Scan` (checked by running).

</details>

## Beginner mistakes

- ❌ Assuming an index is always used → ✅ check with `EXPLAIN`.
- ❌ Two single-column indexes where the query needs one composite → ✅ shape the index like the query.
- ❌ Forgetting the foreign key column → ✅ index it if you join or delete by it.
- ❌ Testing on ten rows → ✅ plans on tiny tables say nothing.

## Summary

- An index is an ordered structure with references to rows: it speeds up selection and sorting but takes space and slows down writing.
- `PRIMARY KEY` and `UNIQUE` create an index themselves; a foreign key does not.
- A composite index works from left to right; its order must repeat the query.
- The planner chooses `Seq Scan` if a query touches almost the whole table and an index if there are few rows.
- A function over a column hides an index; an expression index is created for it; the plan is checked through `EXPLAIN`.

**Next:** indexes speed up reading while changes of several rows must be performed as one whole. How transactions provide this — in [module 06](../06-transactions/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [PostgreSQL 17: index types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL 17: multicolumn indexes](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL 17: index-only scans](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL 17: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
