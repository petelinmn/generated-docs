---
title: "Storage and pages: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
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

Pure LRU needs a list reshuffle on every access — expensive with thousands of concurrent queries. PostgreSQL uses an approximation — **clock-sweep**: each frame has an access counter (up to 5), a "hand" goes round, decrements the counters and evicts the first frame with zero. A model:

```python
class ClockPool:
    """Clock-sweep: a usage counter per frame; the hand decrements it until it finds 0."""
    def __init__(self, frames, max_usage=5):
        self.frames = frames
        self.max_usage = max_usage
        self.page = [None] * frames
        self.usage = [0] * frames
        self.where = {}
        self.hand = 0
        self.hits = self.misses = 0

    def get(self, page_id):
        i = self.where.get(page_id)
        if i is not None:
            self.usage[i] = min(self.usage[i] + 1, self.max_usage)
            self.hits += 1
            return
        self.misses += 1
        while self.page[self.hand] is not None and self.usage[self.hand] > 0:
            self.usage[self.hand] -= 1                  # give the frame another chance
            self.hand = (self.hand + 1) % self.frames
        victim = self.hand
        if self.page[victim] is not None:
            del self.where[self.page[victim]]
        self.page[victim], self.usage[victim], self.where[page_id] = page_id, 1, victim
        self.hand = (self.hand + 1) % self.frames

    def ratio(self):
        return self.hits / (self.hits + self.misses)
```

On the same workload (a 300-page scan):

```python
# (class ClockPool from above)
import random
random.seed(1)
hot = list(range(100))
pool = ClockPool(frames=200)
for _ in range(20_000):
    pool.get(random.choice(hot))
for p in range(100_000, 100_300):
    pool.get(p)
pool.hits = pool.misses = 0
for _ in range(5_000):
    pool.get(random.choice(hot))
print("disk reads for 5000 hot reads after a scan, clock-sweep:", pool.misses)
```

```text
disk reads for 5000 hot reads after a scan, clock-sweep: 0
```

Hot pages with a high counter survived the scan: no disk reads, whereas LRU with the same number of frames re-read all 100 pages. Scan pages arrive with counter 1 and leave first. Clock-sweep has a limit: if a scan is longer than several rounds of the hand, hot pages are evicted too.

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

SQLite stores the whole database in one file, which also consists of pages, but their default size is 4 KB:

```python
import sqlite3
c = sqlite3.connect(":memory:")
print("sqlite", sqlite3.sqlite_version, "page_size", c.execute("PRAGMA page_size").fetchone()[0])
c.execute("CREATE TABLE t (id INTEGER PRIMARY KEY, s TEXT)")
c.executemany("INSERT INTO t (s) VALUES (?)", [("x" * 100,) for _ in range(1000)])
print("pages", c.execute("PRAGMA page_count").fetchone()[0], "bytes", c.execute("PRAGMA page_count").fetchone()[0] * 4096)
```

```text
sqlite 3.50.4 page_size 4096
pages 30 bytes 122880
```

30 pages of 4096 bytes ≈ 120 KB for a thousand rows: the page is smaller, fewer rows fit, more pages. Page size is a trade-off: a large page is better for sequential reads and compression, a small one for point updates and less write volume.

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
