---
title: "Storage and pages: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, SQLite 3.50.4"
status: draft
updated: 2026-12-28
---

# Storage and pages: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Fillfactor: a reserve in the page

By default PostgreSQL fills table pages to 100%. The `fillfactor` parameter leaves a reserve on a page for future updates so that a new row version fits on the same page (this is the basis of HOT updates, more in the module on [MVCC](../07-mvcc/advanced.en.md)). Two tables with identical data:

```sql
CREATE TABLE ff100 (id int, pad text) WITH (fillfactor = 100);
CREATE TABLE ff50  (id int, pad text) WITH (fillfactor = 50);
INSERT INTO ff100 SELECT g, repeat('x', 100) FROM generate_series(1, 10000) g;
INSERT INTO ff50  SELECT g, repeat('x', 100) FROM generate_series(1, 10000) g;
ANALYZE ff100; ANALYZE ff50;
SELECT relname, relpages FROM pg_class WHERE relname IN ('ff100', 'ff50') ORDER BY relname;
```

```text
 relname | relpages
---------+----------
 ff100   |      173
 ff50    |      345
(2 rows)
```

```sql
SELECT relname, pg_relation_size(oid) / 8192 AS pages_real, reloptions FROM pg_class WHERE relname IN ('ff100', 'ff50') ORDER BY relname;
```

```text
 relname | pages_real |    reloptions
---------+------------+------------------
 ff100   |        173 | {fillfactor=100}
 ff50    |        345 | {fillfactor=50}
(2 rows)
```

The table with `fillfactor = 50` takes twice as many pages: each is half full. The price of the reserve is twice as many reads when scanning; the payoff is fast updates without moving versions. `relpages` is refreshed by `ANALYZE`, while the real size is always shown by `pg_relation_size`:

```sql
CREATE TABLE stale (id int, pad text);
INSERT INTO stale SELECT g, repeat('x', 100) FROM generate_series(1, 5000) g;
SELECT relpages AS relpages_before, pg_relation_size('stale') / 8192 AS real_pages FROM pg_class WHERE relname = 'stale';
ANALYZE stale;
SELECT relpages AS relpages_after, pg_relation_size('stale') / 8192 AS real_pages FROM pg_class WHERE relname = 'stale';
```

```text
 relpages_before | real_pages
-----------------+------------
               0 |         87
(1 row)

 relpages_after | real_pages
----------------+------------
             87 |         87
(1 row)
```

## Long values: TOAST

A row in PostgreSQL must fit into a page, so long values are stored separately — in a **TOAST table**. If a row is longer than a threshold (about 2 KB), PostgreSQL first tries to compress the value, then moves it to TOAST in chunks. A short pointer stays in the main table.

```sql
CREATE TABLE docs (id int, body text);
INSERT INTO docs SELECT g, (SELECT string_agg(md5(random()::text || s), '') FROM generate_series(1, 400) s) FROM generate_series(1, 200) g;
SELECT pg_relation_size('docs') AS heap_bytes, pg_relation_size(reltoastrelid) AS toast_bytes, avg(pg_column_size(body))::int AS avg_stored FROM pg_class, docs WHERE relname = 'docs' GROUP BY reltoastrelid;
```

```text
 heap_bytes | toast_bytes | avg_stored
------------+-------------+------------
      16384 |     2736128 |      12800
(1 row)
```

The values are random hex text of 12,800 characters: it does not compress (`stored_bytes` equals the character count), so it is moved to the TOAST table whole. The main table takes two pages of pointers, and the data sits in `toast_bytes`. A column's storage strategy is `attstorage`:

```sql
SELECT length(body) AS chars, pg_column_size(body) AS stored_bytes FROM docs WHERE id = 1;
SELECT attname, attstorage FROM pg_attribute WHERE attrelid = 'docs'::regclass AND attnum > 0 ORDER BY attnum;
```

```text
 chars | stored_bytes
-------+--------------
 12800 |        12800
(1 row)

 attname | attstorage
---------+------------
 id      | p
 body    | x
(2 rows)
```

`x` (extended) means "compress and move out", `p` (plain) — store only inline. Highly compressible data takes even less:

```sql
CREATE TABLE docs_c (id int, body text);
INSERT INTO docs_c SELECT g, repeat('abcdefghij', 4000) FROM generate_series(1, 200) g;
SELECT pg_relation_size('docs_c') AS heap_bytes, pg_relation_size(reltoastrelid) AS toast_bytes, avg(pg_column_size(body))::int AS avg_stored FROM pg_class, docs_c WHERE relname = 'docs_c' GROUP BY reltoastrelid;
```

```text
 heap_bytes | toast_bytes | avg_stored
------------+-------------+------------
     114688 |           0 |        479
(1 row)
```

Repeating text of 40,000 characters compressed to 479 bytes and fit right into the row: the TOAST table stayed empty (`toast_bytes = 0`). A practical conclusion: `SELECT *` on a table with long columns reads TOAST only when the column is really needed, so select the columns you need.

## Eviction in PostgreSQL: clock-sweep

Pure LRU needs a list reordering on every access, which is expensive with thousands of concurrent requests. PostgreSQL uses an approximation, **clock-sweep**: every frame has a usage counter (up to 5), a "hand" goes round, decrements the counters and evicts the first frame with zero.

```mermaid
flowchart TD
    M["miss: a frame is needed"] --> H["the frame under the hand"]
    H --> Z{"counter = 0?"}
    Z -->|no| D["decrement the counter, move the hand"]
    D --> H
    Z -->|yes| V["evict, load the page with counter 1, move the hand"]
```

On the same workload as in the basics (a pool of 200 frames, warm-up with hot pages, a scan of 300 pages, then 5000 hot reads):

| Policy | Disk reads after the scan |
|---|---|
| LRU | 100 |
| clock-sweep | 0 |

The hot pages with a high counter survived the scan. The scan pages arrive with counter 1 and leave first. Clock-sweep has a limit: if a scan is longer than several turns of the hand, the hot pages are evicted too.


## Scan protection: the ring buffer

PostgreSQL also defends separately: a large sequential scan reads the table through a small **ring buffer** instead of the whole pool. Check on a table bigger than `shared_buffers`:

                  ?column?
--------------------------------------------
 92 MB, 11765 pages, shared_buffers = 128MB
(1 row)

Restart the server (the pool is empty), read the whole table and count its pages in the buffer cache through `pg_buffercache`:

```sql
SELECT count(*) AS big_in_cache FROM pg_buffercache WHERE relfilenode = pg_relation_filenode('big');
SELECT count(*) FROM big;
SELECT count(*) AS big_in_cache FROM pg_buffercache WHERE relfilenode = pg_relation_filenode('big');
```

```text
 big_in_cache
--------------
            0
(1 row)

 count
--------
 400000
(1 row)

 big_in_cache
--------------
           32
(1 row)
```

The scan read 11,765 pages, yet only 32 buffers remain in the cache — 256 KB, the size of the ring: the other pages passed through it and were evicted at once.

## Checksums and sizes

A page is written to a file as a whole, and a disk can write it partially (a torn page). To detect corruption a page has a checksum if the cluster was created with it. In this cluster it is `off`, and the page and segment sizes are:

```sql
SHOW data_checksums;
SELECT (SELECT setting FROM pg_settings WHERE name='block_size') AS block_size, (SELECT setting FROM pg_settings WHERE name='wal_block_size') AS wal_block_size, (SELECT setting FROM pg_settings WHERE name='segment_size') AS segment_blocks;
```

```text
 data_checksums
----------------
 off
(1 row)

 block_size | wal_block_size | segment_blocks
------------+----------------+----------------
 8192       | 8192           | 131072
(1 row)
```

In PostgreSQL checksums are enabled at cluster initialization (`initdb --data-checksums`) or by the `pg_checksums` utility on a stopped cluster. Data page and WAL sizes are fixed when the server is built.

## Comparison: SQLite

SQLite keeps the whole database in one file, which also consists of pages, but their default size is 4 KB (SQLite 3.50.4):

```sql
CREATE TABLE t (id INTEGER PRIMARY KEY, s TEXT);
INSERT INTO t (s)
WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < 1000)
SELECT substr(replace(hex(zeroblob(100)), '00', 'x'), 1, 100) FROM n;   -- 1000 rows of 100 characters
PRAGMA page_size;
PRAGMA page_count;
```

```text
4096
30
```

30 pages of 4096 bytes ≈ 120 KB for a thousand rows: a smaller page holds fewer rows and there are more pages. The page size is a trade-off: a large page is better for sequential reading and compression, a small one for point updates and less write volume.


## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: TOAST](https://www.postgresql.org/docs/17/storage-toast.html)
- [PostgreSQL 17: pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
- [PostgreSQL 17: pg_buffercache](https://www.postgresql.org/docs/17/pgbuffercache.html)
- [PostgreSQL 17: Storage Parameters (fillfactor)](https://www.postgresql.org/docs/17/sql-createtable.html#RELOPTION-FILLFACTOR)
- [SQLite: PRAGMA page_size](https://www.sqlite.org/pragma.html#pragma_page_size)
- [SQLite: Database file format](https://www.sqlite.org/fileformat2.html)
- Alex Petrov. Database Internals, part I (O'Reilly)
