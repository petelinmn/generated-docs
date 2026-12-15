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
updated: 2026-12-15
---

# Indexes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DDL and constraints](../06-ddl-and-constraints/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. Table `users` with 100,000 rows (`id` primary key, `email`, `country` with 5 values, `age` 18–77, `created`, `active` true for 90%, `tags text[]`) and table `logs` with 200,000 rows and monotonic `ts`. The data is deterministic (no `random()`), `VACUUM ANALYZE` was run after loading. Plans come from `EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)`: cost estimates and timings are removed because they depend on the machine; rows and plan nodes are what you will see.

An **index** is a separate structure that speeds up lookups by columns at the cost of space and slower writes. Without an index the database reads the whole table.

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
 9096 kB    | 3104 kB     | 2208 kB
(1 row)
```

The `email` index is 3 MB against a 9 MB table. Every `INSERT`, and any `UPDATE` of an indexed column, updates all indexes. So indexes are created for real queries, not "just in case".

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
   Heap Blocks: exact=1137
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
   Heap Blocks: exact=1137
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
   Heap Blocks: exact=1137
   ->  Bitmap Index Scan on users_country_age_idx (actual rows=1667 loops=1)
         Index Cond: (age = 33)
(5 rows)
```

Note also `Heap Blocks: exact=1137` in several plans: matching rows (every 60th) are spread over all 1137 table pages, so the index did not reduce table reads. An index helps when the needed share of rows is small **and** they are not smeared over all pages.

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
   Sort Method: quicksort  Memory: 179kB
   ->  Bitmap Heap Scan on users (actual rows=1666 loops=1)
         Recheck Cond: ((country = 'DE'::text) AND (age > 70))
         Heap Blocks: exact=1136
         ->  Bitmap Index Scan on users_country_age_idx (actual rows=1666 loops=1)
               Index Cond: ((country = 'DE'::text) AND (age > 70))
(8 rows)
```

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Indexes](https://www.postgresql.org/docs/17/indexes.html)
- [PostgreSQL: Multicolumn Indexes](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
