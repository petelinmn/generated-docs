---
title: "Storage and pages: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Storage and pages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL: the relational model](../../../sql/modules/01-relational-model/basics.en.md), [operating systems](../../../operating-systems/overview.en.md) · **Time:** ~2 h

A table in SQL is a set of rows, but on disk there are no "rows in a table": there are files made of fixed-size **pages**. This module shows how a page and a file are laid out, why a buffer pool exists, and what happens on `DELETE`. Structure models are written in Python 3.14, real pages are shown on PostgreSQL 17.5 through the `pageinspect` extension. All output is copied from a run.

## Why pages

A disk (an SSD and especially an HDD) reads and writes in blocks, not bytes; reading one byte still brings the whole block. So a database reads and writes data in **pages**: PostgreSQL uses 8 KB, SQL Server 8 KB, InnoDB (MySQL) 16 KB, SQLite 4 KB by default. One page is the unit of I/O, caching, locking and recovery.

A table file is a sequence of pages: page 0, page 1 and so on. Such a file is called a **heap file**: rows are in insertion order, not ordered by a key. A row address is a pair "page number, slot number"; in PostgreSQL it is called `ctid`.

## The slotted page

Rows of different lengths must fit into 8 KB so that they can be found, deleted and moved inside the page. The standard solution is the **slotted page**:

- at the start of the page there is a header and a **slot array** (line pointers), each storing a row's offset and length;
- the rows themselves (tuples) are written **from the end** of the page toward the start;
- free space is between the slot array and the rows.

A row address is a slot number, not an offset: a row can be moved inside the page (compacted) and outside references to it do not change. A Python model:

```python
import struct

class SlottedPage:
    """A toy 8 KB page: slot array grows from the front, tuples grow from the end."""
    HEADER = 8          # lower (2 bytes), upper (2 bytes), slot count (2), flags (2)
    SLOT = 4            # offset (2 bytes) + length (2 bytes)

    def __init__(self, size=8192):
        self.size = size
        self.buf = bytearray(size)
        self.lower = self.HEADER
        self.upper = size
        self.slots = []                     # (offset, length) or None for a dead slot

    def free_space(self):
        return self.upper - self.lower

    def insert(self, data: bytes):
        need = len(data) + self.SLOT
        if need > self.free_space():
            return None                     # the caller must use another page
        self.upper -= len(data)
        self.buf[self.upper:self.upper + len(data)] = data
        self.slots.append((self.upper, len(data)))
        self.lower += self.SLOT
        return len(self.slots) - 1          # slot number: a stable address inside the page

    def read(self, slot):
        off, ln = self.slots[slot]
        return bytes(self.buf[off:off + ln])

    def delete(self, slot):
        self.slots[slot] = None             # the bytes stay: only the slot dies

    def compact(self):
        """Move live tuples to the end of the page; slot numbers do not change."""
        live = [(i, self.read(i)) for i, s in enumerate(self.slots) if s]
        self.upper = self.size
        for i, data in live:
            self.upper -= len(data)
            self.buf[self.upper:self.upper + len(data)] = data
            self.slots[i] = (self.upper, len(data))
```

Insert, delete and compaction:

```python
# (class SlottedPage from above)
page = SlottedPage()
for word in [b"alpha", b"bravo-bravo", b"charlie"]:
    print("slot", page.insert(word), "free", page.free_space())
page.delete(1)
print("after delete: free", page.free_space(), "slots", page.slots)
page.compact()
print("after compact: free", page.free_space(), "slots", page.slots)
print("slot 2 still reads:", page.read(2))
```

```text
slot 0 free 8175
slot 1 free 8160
slot 2 free 8149
after delete: free 8149 slots [(8187, 5), None, (8169, 7)]
after compact: free 8160 slots [(8187, 5), None, (8180, 7)]
slot 2 still reads: b'charlie'
```

After `delete` free space did not grow: only the slot entry was cleared, the bytes stayed. Space returned only at compaction (`compact`), and slot number 2 survived: a reader still finds `charlie`. Slot 1 stays "dead" and can be reused.

How many rows fit into a page depends on their length and overhead:

```python
# (class SlottedPage from above)
page = SlottedPage()
n = 0
while page.insert(b"x" * 100) is not None:
    n += 1
print("100-byte rows per 8 KB page:", n, "free bytes left:", page.free_space())
```

```text
100-byte rows per 8 KB page: 78 free bytes left: 72
```

78 rows of 100 bytes, because each row adds a 4-byte slot and the header takes 8 bytes.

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

Reading a page from disk every time is slow. The **buffer pool** is a memory area of a fixed number of **frames**, each holding one page. The algorithm is simple: the requested page is already in the pool — a **hit**, otherwise — a **miss**: the page is read from disk and, if there are no free frames, one of the existing pages is evicted.

The classic eviction policy is LRU (least recently used): the page not accessed for the longest time leaves. A model:

```python
from collections import OrderedDict

class LRUPool:
    def __init__(self, frames):
        self.frames, self.cache = frames, OrderedDict()
        self.hits = self.misses = 0

    def get(self, page_id):
        if page_id in self.cache:
            self.cache.move_to_end(page_id)         # most recently used goes to the end
            self.hits += 1
        else:
            self.misses += 1                        # a disk read
            if len(self.cache) >= self.frames:
                self.cache.popitem(last=False)      # evict the least recently used page
            self.cache[page_id] = True

    def ratio(self):
        return self.hits / (self.hits + self.misses)
```

A workload where 100 "hot" pages get 90% of reads and the other pages are scattered:

```python
# (class LRUPool from above)
import random
random.seed(1)
hot = list(range(100))                               # 100 hot pages get 90% of the reads
cold = list(range(100, 10_000))
pool = LRUPool(frames=200)
for _ in range(50_000):
    pool.get(random.choice(hot) if random.random() < 0.9 else random.choice(cold))
print(f"hit ratio with a hot set: {pool.ratio():.1%}")
```

```text
hit ratio with a hot set: 89.8%
```

About 90% hits: a 200-frame pool holds all hot pages, and each read of a cold page is a miss. This is the payoff of a cache: a pool of 200 pages (1.6 MB) served 90% of reads.

## A scan breaks the cache

One full read of a large table (a seq scan) passes hundreds of pages that will not be needed again through the pool and evicts the hot ones:

```python
# (class LRUPool from above)
import random
random.seed(1)
hot = list(range(100))
pool = LRUPool(frames=200)
def workload(scan):
    for _ in range(20_000):
        pool.get(random.choice(hot))
    if scan:
        for p in range(100_000, 100_000 + 300):    # one table scan of 300 pages
            pool.get(p)
    pool.hits = pool.misses = 0
    for _ in range(5_000):
        pool.get(random.choice(hot))
    return pool.misses
print("disk reads for 5000 hot reads, no scan:     ", workload(False))
pool = LRUPool(frames=200)
print("disk reads for 5000 hot reads, after a scan:", workload(True))
```

```text
disk reads for 5000 hot reads, no scan:      0
disk reads for 5000 hot reads, after a scan: 100
```

Before the scan, 5000 hot reads did not touch the disk once. After a scan of 300 pages the 200-frame pool evicted **all** 100 hot pages, and each had to be read again. Real DBMSs defend against this (see the advanced level).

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
