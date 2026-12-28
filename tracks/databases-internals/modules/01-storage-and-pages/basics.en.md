---
title: "Storage and pages: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, SQLite 3.50.4"
status: draft
updated: 2026-12-28
---

# Storage and pages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL: the relational model](../../../sql/modules/01-relational-model/basics.en.md), [operating systems](../../../operating-systems/overview.en.md) · **Time:** ~2 h

A table in SQL is a set of rows, but on disk there are no "rows in a table": there are files made of fixed-size **pages**. This module shows how a page and a file are laid out, why a buffer pool exists, and what happens on `DELETE`. Real pages are shown on PostgreSQL 17.5 through the `pageinspect` extension.

## Why pages

A disk (an SSD and especially an HDD) reads and writes in blocks, not bytes; reading one byte still brings the whole block. So a database reads and writes data in **pages**: PostgreSQL uses 8 KB, SQL Server 8 KB, InnoDB (MySQL) 16 KB, SQLite 4 KB by default. One page is the unit of I/O, caching, locking and recovery.

A table file is a sequence of pages: page 0, page 1 and so on. Such a file is called a **heap file**: rows are in insertion order, not ordered by a key. A row address is a pair "page number, slot number"; in PostgreSQL it is called `ctid`.

## The slotted page

Rows of different length have to be packed into 8 KB so that they can be found, deleted and moved within the page. The standard solution is the **slotted page**:

- at the start of the page there are a header and an **array of slots** (line pointers), each holding the offset and length of a row;
- the rows themselves (tuples) are written **from the end** of the page towards the start;
- the free space is between the slot array and the rows.

The address of a row is the slot number, not the offset: a row can be moved within the page (compacted) and external references to it do not change.

```mermaid
flowchart LR
    H["header"] --- S0["slot 0"] --- S1["slot 1"] --- S2["slot 2"] --- F["free space"] --- T2["row 2"] --- T1["row 1"] --- T0["row 0"]
    S0 -.-> T0
    S1 -.-> T1
    S2 -.-> T2
```

An example on an 8 KB page with an 8-byte header and a 4-byte slot. The rows `alpha` (5 bytes), `bravo-bravo` (11) and `charlie` (7) are inserted, then the second is deleted and the page is compacted. A slot is written as "(offset, length)":

| Step | Free, bytes | Slots 0, 1, 2 |
|---|---|---|
| insert `alpha` | 8175 | (8187, 5) |
| insert `bravo-bravo` | 8160 | (8187, 5), (8176, 11) |
| insert `charlie` | 8149 | (8187, 5), (8176, 11), (8169, 7) |
| delete slot 1 | 8149 | (8187, 5), dead, (8169, 7) |
| compaction | 8160 | (8187, 5), dead, (8180, 7) |

The deletion added no free space: only the slot entry was removed and the bytes stayed. The space came back only with compaction, and the number of slot 2 was preserved: `charlie` is still found by it. Slot 1 stays "dead" and can be reused.

How many rows fit on a page depends on their length and the overhead. For 100-byte rows each takes 104 (row and slot): `(8192 − 8) / 104` gives 78 rows and 72 free bytes.


## A real PostgreSQL page

PostgreSQL uses the same scheme. Let us create a table of five rows and look at the header of page 0 through `pageinspect`:

```sql
CREATE TABLE t (id int, name text);
INSERT INTO t SELECT g, 'row'||g FROM generate_series(1,5) g;
SELECT lower, upper, special, pagesize FROM page_header(get_raw_page('t', 0));
```

```text
 lower | upper | special | pagesize
-------+-------+---------+----------
    44 |  7992 |    8192 |     8192
(1 row)
```

`lower` is the end of the slot array, `upper` is the start of the row area, `special` is the start of the special index area (for a table it equals the page size). The header takes 24 bytes and each row adds a 4-byte slot: after five rows `lower = 24 + 5 × 4 = 44`.

The rows themselves:

```sql
SELECT lp, lp_off, lp_len, t_xmin, t_ctid, t_hoff FROM heap_page_items(get_raw_page('t', 0));
```

```text
 lp | lp_off | lp_len | t_xmin | t_ctid | t_hoff
----+--------+--------+--------+--------+--------
  1 |   8152 |     33 |   2191 | (0,1)  |     24
  2 |   8112 |     33 |   2191 | (0,2)  |     24
  3 |   8072 |     33 |   2191 | (0,3)  |     24
  4 |   8032 |     33 |   2191 | (0,4)  |     24
  5 |   7992 |     33 |   2191 | (0,5)  |     24
(5 rows)
```

The `lp_off` addresses decrease: each next row is written before the previous one, closer to the start of the page. `lp_len` is 33 bytes: 24 bytes of row header (`t_hoff`) plus data. `t_ctid` is the address of this row version: page 0, slot 1–5.

## What DELETE does

Delete two rows and look at the page:

```sql
DELETE FROM t WHERE id IN (2, 4);
SELECT lp, lp_flags, lp_off, lp_len, t_xmax <> 0 AS has_xmax FROM heap_page_items(get_raw_page('t', 0));
```

```text
 lp | lp_flags | lp_off | lp_len | has_xmax
----+----------+--------+--------+----------
  1 |        1 |   8152 |     33 | f
  2 |        1 |   8112 |     33 | t
  3 |        1 |   8072 |     33 | f
  4 |        1 |   8032 |     33 | t
  5 |        1 |   7992 |     33 | f
(5 rows)
```

Slots 2 and 4 stayed in place (`lp_flags = 1`, a normal row), and `t_xmax` appeared — the id of the transaction that deleted the row. The bytes are untouched: other transactions may still see the old version (in detail in the module on [MVCC](../07-mvcc/basics.en.md)). Only `VACUUM` can free the space:

```sql
VACUUM t;
SELECT lp, lp_flags, lp_off, lp_len FROM heap_page_items(get_raw_page('t', 0));
SELECT lower, upper FROM page_header(get_raw_page('t', 0));
```

```text
 lp | lp_flags | lp_off | lp_len
----+----------+--------+--------
  1 |        1 |   8152 |     33
  2 |        0 |      0 |      0
  3 |        1 |   8112 |     33
  4 |        0 |      0 |      0
  5 |        1 |   8072 |     33
(5 rows)

 lower | upper
-------+-------
    44 |  8072
(1 row)
```

After `VACUUM` slots 2 and 4 are free (`lp_flags = 0`) and the remaining rows are shifted to the end of the page: `upper` grew from 7992 to 8072, rows 3 and 5 moved to new offsets, but their slot numbers stayed. `lower` did not change: the slot array does not shrink, freed slots wait for new rows. `DELETE` does not shrink the file itself: space returns inside the table, and the file size is reduced only by a rebuild (`VACUUM FULL`) or by truncating empty pages at the end of the file.

## A row address changes on UPDATE

`UPDATE` in PostgreSQL creates a **new version** of the row:

```sql
SELECT ctid, id FROM t WHERE id = 3;
UPDATE t SET name = 'moved' WHERE id = 3;
SELECT ctid, id FROM t WHERE id = 3;
```

```text
 ctid  | id
-------+----
 (0,3) |  3
(1 row)

 ctid  | id
-------+----
 (0,2) |  3
(1 row)
```

Before the update the row with `id = 3` lived in `(0,3)`, after it — in `(0,2)`: the new version took slot 2 freed by `VACUUM`. So `ctid` cannot be stored as a permanent identifier: the primary key serves for that.

## Many pages

A thousand rows of 100 bytes take more than a page:

```sql
CREATE TABLE t2 (id int, pad text);
INSERT INTO t2 SELECT g, repeat('x', 100) FROM generate_series(1, 1000) g;
SELECT pg_relation_size('t2') AS bytes, pg_relation_size('t2') / current_setting('block_size')::int AS pages, (SELECT count(*) FROM t2) AS rows;
```

```text
 bytes  | pages | rows
--------+-------+------
 147456 |    18 | 1000
(1 row)
```

18 pages of 8 KB — 147,456 bytes. A table's size is always a multiple of the page size, and rows are laid out in pages in insertion order:

```sql
SELECT (ctid::text::point)[0]::int AS page, count(*) AS rows FROM t2 GROUP BY 1 ORDER BY 1 LIMIT 3;
```

```text
 page | rows
------+------
    0 |   58
    1 |   58
    2 |   58
(3 rows)
```

58 rows fit into a page. This number directly determines the cost of a scan: to read a whole table you must read all its pages.

## The buffer pool

Reading a page from disk every time is slow. The **buffer pool** is a memory area of a fixed number of **frames**, each holding one page. The algorithm is simple: the requested page is already in the pool — a **hit**, otherwise a **miss**: the page is read from disk and, if there are no free frames, one of the present pages is evicted.

The classic eviction policy is LRU (least recently used): the page not accessed for the longest time goes out.

```mermaid
flowchart TD
    Q["page request"] --> I{"is it in the pool?"}
    I -->|yes| H["hit: move to the recent end"]
    I -->|no| F{"is there a free frame?"}
    F -->|no| E["evict the least recently used"]
    F -->|yes| R["read from disk into the frame"]
    E --> R
```

The workload: a pool of 200 frames, 50,000 reads, 100 "hot" pages get 90% of them, the other 9900 pages are read uniformly. The hit ratio is 89.8%: the pool keeps all the hot pages and almost every read of a cold page is a miss. That is the gain of a cache: a pool of 200 pages (1.6 MB) served 90% of the reads.


## A scan breaks the cache

A single full read of a big table (a seq scan) passes through the pool hundreds of pages that will not be needed again and evicts the hot ones.

```mermaid
sequenceDiagram
    participant Q as Queries
    participant P as LRU pool (200 frames)
    participant D as Disk
    Q->>P: 20,000 reads of hot pages
    Q->>P: a scan of 300 pages
    P->>D: 300 reads
    Note over P: all 100 hot pages evicted
    Q->>P: 5000 reads of hot pages
    P->>D: 100 reads again
```

| 5000 hot reads after warm-up | Disk accesses |
|---|---|
| without a scan | 0 |
| after a scan of 300 pages | 100 |

A scan of 300 pages evicted **all** 100 hot pages from a pool of 200 frames, and each had to be read again. Real database systems protect themselves against this (see the advanced level).


## Takeaways

- A page is the unit of I/O: 8 KB in PostgreSQL and SQL Server.
- Rows are laid out in a slotted page: a row address is a page plus a slot number.
- `DELETE` does not free space immediately: space returns later (`VACUUM`).
- A table's size is a multiple of the page size; the number of pages determines the cost of a full scan.
- The buffer pool keeps hot pages in memory; a full scan can evict them.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: TOAST](https://www.postgresql.org/docs/17/storage-toast.html)
- [PostgreSQL 17: pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
- [PostgreSQL 17: pg_buffercache](https://www.postgresql.org/docs/17/pgbuffercache.html)
- [PostgreSQL 17: Storage Parameters (fillfactor)](https://www.postgresql.org/docs/17/sql-createtable.html#RELOPTION-FILLFACTOR)
- [SQLite: PRAGMA page_size](https://www.sqlite.org/pragma.html#pragma_page_size)
- [SQLite: Database file format](https://www.sqlite.org/fileformat2.html)
- Alex Petrov. Database Internals, part I (O'Reilly)
