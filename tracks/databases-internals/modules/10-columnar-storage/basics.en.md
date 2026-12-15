---
title: "Columnar storage: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Columnar storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Storage and pages](../01-storage-and-pages/basics.en.md), [Query execution](../05-query-execution/basics.en.md) · **Time:** ~2 h

Everything discussed so far was **row storage** (row store): the values of one row lie together, rows follow one another on pages ([module 01](../01-storage-and-pages/basics.en.md)). That suits transactional queries ("fetch a whole order", "update one row") but is inefficient for analytics ("sum one column over a billion rows"). **Column storage** (column store) keeps each column separately. The module shows the difference on a Python 3.14 model and on real PostgreSQL 17.5 pages. Output is copied from a run.

## Two layouts

| | Row | Column |
|---|---|---|
| Order | `(id₁, a₁, b₁), (id₂, a₂, b₂), …` | `id₁, id₂, …`, then `a₁, a₂, …`, then `b₁, b₂, …` |
| Read a whole row | one place | one value from each column |
| Sum one column | all columns are read | one column is read |
| Compression | values of different types in a row — worse | values of one type in a row — better |
| Insert a row | one write | a write into every column |

Let us compare on a model: 1,000,000 rows of 8 columns, the query `SELECT sum(c3)`:

```python
import time
from array import array

N, COLS = 1_000_000, 8
rows = [tuple(i * (c + 1) for c in range(COLS)) for i in range(N)]            # row store: one tuple per row
cols = [array("q", (i * (c + 1) for i in range(N))) for c in range(COLS)]     # column store: one array per column

def best_of(fn, n=3):
    t = []
    for _ in range(n):
        t0 = time.perf_counter(); r = fn(); t.append(time.perf_counter() - t0)
    return r, min(t)

r1, t_row = best_of(lambda: sum(r[3] for r in rows))        # SELECT sum(col3): walks every row
r2, t_col = best_of(lambda: sum(cols[3]))                   # reads one contiguous array
assert r1 == r2
print("bytes the query needs :", N * 8, " bytes the row layout drags through the cache:", N * COLS * 8)
print(f"row store    : {t_row * 1000:7.1f} ms")
print(f"column store : {t_col * 1000:7.1f} ms   ({t_row / t_col:.0f}x faster)")
```

```python
import time
from array import array

N, COLS = 1_000_000, 8
rows = [tuple(i * (c + 1) for c in range(COLS)) for i in range(N)]            # row store: one tuple per row
cols = [array("q", (i * (c + 1) for i in range(N))) for c in range(COLS)]     # column store: one array per column

def best_of(fn, n=3):
    t = []
    for _ in range(n):
        t0 = time.perf_counter(); r = fn(); t.append(time.perf_counter() - t0)
    return r, min(t)

r1, t_row = best_of(lambda: sum(r[3] for r in rows))        # SELECT sum(col3): walks every row
r2, t_col = best_of(lambda: sum(cols[3]))                   # reads one contiguous array
assert r1 == r2
print("bytes the query needs :", N * 8, " bytes the row layout drags through the cache:", N * COLS * 8)
print(f"row store    : {t_row * 1000:7.1f} ms")
print(f"column store : {t_col * 1000:7.1f} ms   ({t_row / t_col:.0f}x faster)")
```

```text
bytes the query needs : 8000000  bytes the row layout drags through the cache: 64000000
row store    :    29.5 ms
column store :     6.8 ms   (4x faster)
```

In the row layout the query walks all million tuples and takes one element from each; in the column layout it reads one contiguous array. Here the difference is about 4× in time (the number depends on the machine and language: in a database where values lie in compact blocks, the gain grows with the number of columns). The amount of data to read differs by 8×: 8 MB versus 64 MB.

The opposite situation is fetching a whole row by key:

```python
N, COLS = 1_000_000, 8
queries = {
    "SELECT sum(c3)             (1 column, all rows)": (N * 8,          N * COLS * 8),
    "SELECT * WHERE id = 42     (all columns, 1 row)": (COLS * 8,       COLS * 8),
}
for name, (col_bytes, row_bytes) in queries.items():
    print(f"{name}: column layout reads {col_bytes:>10,} B in {'8 places' if col_bytes == 64 else '1 array'}, row layout reads {row_bytes:>10,} B")
```

```text
SELECT sum(c3)             (1 column, all rows): column layout reads  8,000,000 B in 1 array, row layout reads 64,000,000 B
SELECT * WHERE id = 42     (all columns, 1 row): column layout reads         64 B in 8 places, row layout reads         64 B
```

In the column layout this needs eight different arrays, and that is costlier than one contiguous tuple. So OLTP systems store rows, and analytical (OLAP) ones — columns.

## Row storage reads extra

In PostgreSQL ([module 01](../01-storage-and-pages/basics.en.md)) the table `wide` has 8 columns and `narrow` only the `c3` we need (300,000 rows each):

```sql
SELECT relname, relpages, pg_size_pretty(pg_relation_size(oid)) AS size FROM pg_class WHERE relname IN ('wide', 'narrow') AND relnamespace = 'di10'::regnamespace ORDER BY relname;
```

```text
 relname | relpages | size
---------+----------+-------
 narrow  |     1328 | 10 MB
 wide    |     3410 | 27 MB
(2 rows)
```

The query `SELECT sum(c3)` against both tables:

```sql
SET max_parallel_workers_per_gather = 0;
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT sum(c3) FROM wide;
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT sum(c3) FROM narrow;
```

```text
                     QUERY PLAN
-----------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   Buffers: shared hit=3410
   ->  Seq Scan on wide (actual rows=300000 loops=1)
         Buffers: shared hit=3410
 Planning:
   Buffers: shared hit=30
(6 rows)

                      QUERY PLAN
-------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   Buffers: shared hit=1328
   ->  Seq Scan on narrow (actual rows=300000 loops=1)
         Buffers: shared hit=1328
 Planning:
   Buffers: shared hit=4
(6 rows)
```

From `wide` all 3410 pages of the table had to be read although one column is needed; from `narrow` — 1328. Row storage reads a whole page, and in it the columns lie side by side. The row size:

```sql
SELECT lp_len AS row_bytes, t_hoff AS header_bytes, lp_len - t_hoff AS data_bytes FROM heap_page_items(get_raw_page('wide', 0)) LIMIT 1;
SELECT 4 + 4 + 7 * 8 AS id_padding_and_seven_bigints;
```

```text
 row_bytes | header_bytes | data_bytes
-----------+--------------+------------
        88 |           24 |         64
(1 row)

 id_padding_and_seven_bigints
------------------------------
                           64
(1 row)
```

The row takes 88 bytes: a 24-byte header and 64 bytes of data (4 bytes of `id`, 4 bytes of alignment and 7 `bigint` values of 8 bytes each). The header and alignment are the overhead of the row layout: with narrow rows they are comparable to the data itself.

## An index as a "column"

If an index on `c3` is created, the query needs only the index without visiting the table (`Index Only Scan`):

```sql
CREATE INDEX wide_c3 ON wide (c3);
VACUUM wide;
SET max_parallel_workers_per_gather = 0;
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT sum(c3) FROM wide;
SELECT pg_size_pretty(pg_relation_size('wide_c3')) AS index_size, pg_size_pretty(pg_relation_size('wide')) AS table_size;
```

```text
                                QUERY PLAN
--------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   Buffers: shared hit=1 read=252
   ->  Index Only Scan using wide_c3 on wide (actual rows=300000 loops=1)
         Heap Fetches: 0
         Buffers: shared hit=1 read=252
 Planning:
   Buffers: shared hit=21
(7 rows)

 index_size | table_size
------------+------------
 2032 kB    | 27 MB
(1 row)
```

Now 253 pages were read (1 + 252) instead of 3410, and the index takes 2032 kB against a 27 MB table. An index is essentially a narrow copy of one column, ordered by value. A column store does the same for **every** column, but without the overhead of a tree.

## Key points

- Row storage: a row together — good for OLTP, but a query on one column reads the whole table (3410 pages against 1328 for the narrow one).
- Column storage: a column together — only what is needed is read, but assembling a row is costlier.
- A PostgreSQL row: a 24-byte header + data + alignment.
- A covering index (`Index Only Scan`) partly gives what a column layout gives.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [ClickHouse: MergeTree table engine](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [Apache Parquet: File Format (documentation)](https://parquet.apache.org/docs/file-format/)
- [Apache Parquet: Encodings](https://parquet.apache.org/docs/file-format/data-pages/encodings/)
- Abadi, Madden, Hachem. Column-Stores vs. Row-Stores: How Different Are They Really?, SIGMOD 2008
- Stonebraker et al. C-Store: A Column-oriented DBMS, VLDB 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
