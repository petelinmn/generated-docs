---
title: "Indexes: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Indexes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## When an index is not used

**A function over the column.** An index on `email` does not help to search by `lower(email)`:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE lower(email) = 'u50000@x.com';
```

```text
                   QUERY PLAN
-------------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: (lower(email) = 'u50000@x.com'::text)
   Rows Removed by Filter: 99999
(3 rows)
```

The fix is an expression index:

```sql
CREATE INDEX users_lower_email_idx ON users (lower(email));
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE lower(email) = 'u50000@x.com';
```

```text
                                QUERY PLAN
--------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=1 loops=1)
   Recheck Cond: (lower(email) = 'u50000@x.com'::text)
   Heap Blocks: exact=1
   ->  Bitmap Index Scan on users_lower_email_idx (actual rows=1 loops=1)
         Index Cond: (lower(email) = 'u50000@x.com'::text)
(5 rows)
```

The same with arithmetic over the column: `id + 1 = 50001` does not use the index on `id`, write `id = 50000`:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE id + 1 = 50001;
```

```text
                QUERY PLAN
-------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: ((id + 1) = 50001)
   Rows Removed by Filter: 99999
(3 rows)
```

**Low selectivity.** If almost the whole table matches, a sequential read is cheaper than an index (even when one exists):

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM users WHERE active;
```

```text
                     QUERY PLAN
-----------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Seq Scan on users (actual rows=90000 loops=1)
         Filter: active
         Rows Removed by Filter: 10000
(4 rows)
```

**`LIKE` prefix.** `LIKE 'abc%'` can use a B-tree, turning the condition into a range (`>= 'u5000' AND < 'u5001'`). Here the index is used and covers the query (Index Only Scan):

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM users WHERE email LIKE 'u5000%';
```

```text
                                  QUERY PLAN
-------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Index Only Scan using users_email_idx on users (actual rows=11 loops=1)
         Index Cond: ((email >= 'u5000'::text) AND (email < 'u5001'::text))
         Filter: (email ~~ 'u5000%'::text)
         Heap Fetches: 0
(5 rows)
```

This worked because the database uses the `C` locale. In other locales `LIKE 'abc%'` needs an index with the `text_pattern_ops` operator class (or `varchar_pattern_ops`).

> ⚠️ Verify: the behavior of a `LIKE` index in locales other than `C` comes from the PostgreSQL documentation and was not verified by running (the test database uses the `C` locale).

## Partial index

An index over part of the rows is small and fast. Only inactive users (10%):

```sql
CREATE INDEX users_inactive_idx ON users (id) WHERE NOT active;
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND id < 100;
```

```text
                                QUERY PLAN
---------------------------------------------------------------------------
 Index Only Scan using users_inactive_idx on users (actual rows=9 loops=1)
   Index Cond: (id < 100)
   Heap Fetches: 0
(3 rows)
```

```sql
SELECT pg_size_pretty(pg_relation_size('users_inactive_idx')) AS partial_index, pg_size_pretty(pg_relation_size('users_email_idx')) AS full_index;
```

```text
 partial_index | full_index
---------------+------------
 240 kB        | 3104 kB
(1 row)
```

The index is 240 kB versus 3 MB for the full one. The query must contain a condition implying the index predicate (`NOT active`).

## Covering index and Index Only Scan

If all needed columns are in the index, the table need not be read. `INCLUDE` adds columns to the index leaf without making them part of the key:

```sql
CREATE INDEX users_created_incl_idx ON users (created) INCLUDE (country);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT created, country FROM users WHERE created = DATE '2021-01-01';
```

```text
                                   QUERY PLAN
---------------------------------------------------------------------------------
 Index Only Scan using users_created_incl_idx on users (actual rows=100 loops=1)
   Index Cond: (created = '2021-01-01'::date)
   Heap Fetches: 0
(3 rows)
```

`Heap Fetches: 0` — the table was not visited. Column `email` is not in the index, so the second query goes to the table:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT created, email FROM users WHERE created = DATE '2021-01-01';
```

```text
                                 QUERY PLAN
-----------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=100 loops=1)
   Recheck Cond: (created = '2021-01-01'::date)
   Heap Blocks: exact=100
   ->  Bitmap Index Scan on users_created_incl_idx (actual rows=100 loops=1)
         Index Cond: (created = '2021-01-01'::date)
(5 rows)
```

`Index Only Scan` needs the visibility map: `VACUUM` fills it. On a freshly modified table `Heap Fetches` will be above zero.

## Other index types

| Type | For |
|---|---|
| B-tree (default) | `=`, `<`, `>`, `BETWEEN`, `ORDER BY`, `LIKE` prefix |
| Hash | `=` only |
| GIN | arrays, `jsonb`, full-text search: "contains" |
| GiST | geometry, ranges, nearest neighbors, exclusion |
| BRIN | very large tables with natural ordering (time) |

GIN for the tags array:

```sql
CREATE INDEX users_tags_gin ON users USING gin (tags);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM users WHERE tags @> ARRAY['vip'];
```

```text
                                 QUERY PLAN
----------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Bitmap Heap Scan on users (actual rows=1000 loops=1)
         Recheck Cond: (tags @> '{vip}'::text[])
         Heap Blocks: exact=1000
         ->  Bitmap Index Scan on users_tags_gin (actual rows=1000 loops=1)
               Index Cond: (tags @> '{vip}'::text[])
(6 rows)
```

BRIN stores min/max per block range, so it is tiny. Compare sizes on the monotonic `ts`:

```sql
CREATE INDEX logs_ts_btree ON logs (ts); CREATE INDEX logs_ts_brin ON logs USING brin (ts);
```

```sql
SELECT pg_size_pretty(pg_relation_size('logs_ts_btree')) AS btree, pg_size_pretty(pg_relation_size('logs_ts_brin')) AS brin;
```

```text
  btree  | brin
---------+-------
 4408 kB | 24 kB
(1 row)
```

BRIN is about 180 times smaller. It gives an approximate result: PostgreSQL reads blocks and then rechecks rows. Drop the B-tree and look at the BRIN plan:

```sql
DROP INDEX logs_ts_btree;
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00:00' AND ts < '2026-01-02 00:01:00';
```

```text
                                                                      QUERY PLAN
------------------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Bitmap Heap Scan on logs (actual rows=60 loops=1)
         Recheck Cond: ((ts >= '2026-01-02 00:00:00'::timestamp without time zone) AND (ts < '2026-01-02 00:01:00'::timestamp without time zone))
         Rows Removed by Index Recheck: 17348
         Heap Blocks: lossy=128
         ->  Bitmap Index Scan on logs_ts_brin (actual rows=1280 loops=1)
               Index Cond: ((ts >= '2026-01-02 00:00:00'::timestamp without time zone) AND (ts < '2026-01-02 00:01:00'::timestamp without time zone))
(7 rows)
```

`Rows Removed by Index Recheck: 17348` is the price of compactness. BRIN works only if the physical row order correlates with the value.

## Unique indexes and CONCURRENTLY

A unique index enforces a uniqueness constraint:

```sql
CREATE UNIQUE INDEX users_email_uq ON users (email);
```

```sql
INSERT INTO users VALUES (100001, 'u1@x.com', 'DE', 20, DATE '2020-01-01', true, ARRAY['std']);
```

```text
ERROR:  duplicate key value violates unique constraint "users_email_uq"
DETAIL:  Key (email)=(u1@x.com) already exists.
```

A plain `CREATE INDEX` blocks writes to the table while building. `CREATE INDEX CONCURRENTLY` builds without blocking writes, but slower, and cannot run inside a transaction:

```sql
CREATE INDEX CONCURRENTLY users_age_idx ON users (age);
```

All indexes of the table:

```sql
SELECT indexname FROM pg_indexes WHERE schemaname = 'm10' AND tablename = 'users' ORDER BY indexname;
```

```text
       indexname
------------------------
 users_age_idx
 users_country_age_idx
 users_created_incl_idx
 users_email_idx
 users_email_uq
 users_inactive_idx
 users_lower_email_idx
 users_pkey
 users_tags_gin
(9 rows)
```

Dropping:

```sql
DROP INDEX users_age_idx;
```

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Indexes](https://www.postgresql.org/docs/17/indexes.html)
- [PostgreSQL: Multicolumn Indexes](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
