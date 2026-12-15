---
title: "Other index structures: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Other index structures: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## GIN: fast search at the price of slow insertion

One row may produce many index entries (one per term), so insertions into GIN are more expensive. PostgreSQL defers part of the work: new entries first land in a **pending list** and are moved to the main structure later — at `VACUUM` or when the list overflows (the `fastupdate` parameter, the `gin_pending_list_limit` limit).

```sql
SELECT n_pending_pages, n_pending_tuples FROM gin_metapage_info(get_raw_page('di14.posts_tags_gin', 0));
INSERT INTO posts (tags, body) SELECT ARRAY['new','tag'], 'x' FROM generate_series(1, 50);
SELECT n_pending_pages, n_pending_tuples FROM gin_metapage_info(get_raw_page('di14.posts_tags_gin', 0));
VACUUM posts;
SELECT n_pending_pages, n_pending_tuples FROM gin_metapage_info(get_raw_page('di14.posts_tags_gin', 0));
```

```text
 n_pending_pages | n_pending_tuples
-----------------+------------------
               0 |                0
(1 row)

 n_pending_pages | n_pending_tuples
-----------------+------------------
               1 |               50
(1 row)

 n_pending_pages | n_pending_tuples
-----------------+------------------
               0 |                0
(1 row)
```

Right after inserting 50 rows the pending list has 1 page and 50 entries; after `VACUUM` the list is empty. A search with a non-empty list also scans the list (⚠️ from documentation), so an overly long list slows queries down.

## Trigrams: `LIKE '%…%'` with an index

A B-tree does not help with `LIKE '%7alph%'`: the pattern starts with a wildcard. The `pg_trgm` extension splits a string into **trigrams** (sequences of three characters), and GIN over trigrams finds candidates:

```sql
CREATE TABLE words AS SELECT 'word' || g || (ARRAY['alpha','beta','gamma'])[1 + g % 3] AS w FROM generate_series(1, 50000) g;
SELECT show_trgm('cat');
EXPLAIN (COSTS OFF) SELECT count(*) FROM words WHERE w LIKE '%7alph%';
CREATE INDEX words_trgm ON words USING gin (w gin_trgm_ops);
ANALYZE words;
EXPLAIN (COSTS OFF) SELECT count(*) FROM words WHERE w LIKE '%7alph%';
SELECT count(*) FROM words WHERE w LIKE '%7alph%';
```

```text
        show_trgm
-------------------------
 {"  c"," ca","at ",cat}
(1 row)

               QUERY PLAN
----------------------------------------
 Aggregate
   ->  Seq Scan on words
         Filter: (w ~~ '%7alph%'::text)
(3 rows)

                    QUERY PLAN
--------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on words
         Recheck Cond: (w ~~ '%7alph%'::text)
         ->  Bitmap Index Scan on words_trgm
               Index Cond: (w ~~ '%7alph%'::text)
(5 rows)

 count
-------
  1666
(1 row)
```

Without an index — `Seq Scan`; with `gin_trgm_ops` — `Bitmap Index Scan on words_trgm`. `show_trgm('cat')` shows how the word `cat` is padded with spaces and split: `"  c"`, `" ca"`, `at `, `cat`. The condition is rechecked against the table (`Recheck Cond`) because a trigram match is a necessary but not sufficient condition.

## GiST: a tree for "generalized" queries

**GiST** (Generalized Search Tree) is a framework of a balanced tree in which the data type itself defines how to merge values into a node's "bounding region" and how to test for intersection. This is how ranges, geometry and nearest neighbors are indexed. The classic example is the **R-tree**: nodes store the bounding rectangles of child nodes, and a query enters only the subtrees whose rectangle intersects the query. A simplified model is a uniform grid:

```python
import random
random.seed(2)
points = [(random.uniform(0, 1000), random.uniform(0, 1000)) for _ in range(100_000)]

class Grid:
    """A uniform grid: a very simple spatial index. A query visits only the cells that overlap the rectangle."""
    def __init__(self, points, cell=50):
        self.cell, self.cells = cell, {}
        for p in points:
            self.cells.setdefault((int(p[0] // cell), int(p[1] // cell)), []).append(p)

    def query(self, x1, y1, x2, y2):
        c, found, visited = self.cell, [], 0
        for cx in range(int(x1 // c), int(x2 // c) + 1):
            for cy in range(int(y1 // c), int(y2 // c) + 1):
                for p in self.cells.get((cx, cy), []):
                    visited += 1
                    if x1 <= p[0] <= x2 and y1 <= p[1] <= y2:
                        found.append(p)
        return found, visited
```

```python
# (points, Grid from above)
grid = Grid(points)
found, visited = grid.query(100, 100, 150, 150)
scan = [p for p in points if 100 <= p[0] <= 150 and 100 <= p[1] <= 150]
print("grid : points returned =", len(found), " points examined =", visited)
print("scan : points returned =", len(scan), " points examined =", len(points))
print("same answer:", sorted(found) == sorted(scan))
```

```text
grid : points returned = 272  points examined = 981
scan : points returned = 272  points examined = 100000
same answer: True
```

A 50×50 area query examined 981 of 100,000 points and returned the same 272 as a full scan. An R-tree does the same with adaptive, nested rectangles, so it does not suffer from uneven data. In PostgreSQL:

```sql
CREATE TABLE places (id int, p point);
INSERT INTO places SELECT g, point((g::bigint * 7919) % 1000, (g::bigint * 104729) % 1000) FROM generate_series(1, 100000) g;
CREATE INDEX places_gist ON places USING gist (p);
ANALYZE places;
EXPLAIN (COSTS OFF) SELECT count(*) FROM places WHERE p <@ box '((100,100),(150,150))';
SELECT count(*) FROM places WHERE p <@ box '((100,100),(150,150))';
EXPLAIN (COSTS OFF) SELECT id FROM places ORDER BY p <-> point '(500,500)' LIMIT 3;
```

```text
                         QUERY PLAN
-------------------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on places
         Recheck Cond: (p <@ '(150,150),(100,100)'::box)
         ->  Bitmap Index Scan on places_gist
               Index Cond: (p <@ '(150,150),(100,100)'::box)
(5 rows)

 count
-------
   100
(1 row)

                  QUERY PLAN
----------------------------------------------
 Limit
   ->  Index Scan using places_gist on places
         Order By: (p <-> '(500,500)'::point)
(3 rows)
```

The area was found through `places_gist`; the nearest-neighbor query `ORDER BY p <-> point` also uses the index (`Order By` in the plan): a B-tree cannot do this. Sizes:

```sql
SELECT pg_size_pretty(pg_relation_size('di14.places_gist')) AS gist_size, pg_size_pretty(pg_relation_size('di14.places')) AS table_size;
```

```text
 gist_size | table_size
-----------+------------
 7224 kB   | 5096 kB
(1 row)
```

The GiST index on 100,000 points (7224 kB) is larger than the table itself (5096 kB).

### The exclusion constraint

GiST lets you declare the constraint "no two rows overlap" — something `UNIQUE` cannot express:

```sql
CREATE TABLE booking (room int, during tstzrange);
ALTER TABLE booking ADD CONSTRAINT no_overlap EXCLUDE USING gist (room WITH =, during WITH &&);
INSERT INTO booking VALUES (1, '[2025-01-01 10:00, 2025-01-01 12:00)');
INSERT INTO booking VALUES (1, '[2025-01-01 12:00, 2025-01-01 14:00)');
INSERT INTO booking VALUES (2, '[2025-01-01 11:00, 2025-01-01 13:00)');
INSERT INTO booking VALUES (1, '[2025-01-01 11:30, 2025-01-01 12:30)');
SELECT room, during FROM booking ORDER BY room, during;
```

```text
ERROR:  conflicting key value violates exclusion constraint "no_overlap"
DETAIL:  Key (room, during)=(1, ["2025-01-01 11:30:00+00","2025-01-01 12:30:00+00")) conflicts with existing key (room, during)=(1, ["2025-01-01 10:00:00+00","2025-01-01 12:00:00+00")).
 room |                       during
------+-----------------------------------------------------
    1 | ["2025-01-01 10:00:00+00","2025-01-01 12:00:00+00")
    1 | ["2025-01-01 12:00:00+00","2025-01-01 14:00:00+00")
    2 | ["2025-01-01 11:00:00+00","2025-01-01 13:00:00+00")
(3 rows)
```

The bookings of one room `[10:00, 12:00)` and `[12:00, 14:00)` do not overlap and were inserted; the booking `[11:30, 12:30)` overlaps the first and was rejected. A booking for another room was accepted.

## BRIN: a tiny index

**BRIN** (Block Range Index) stores for each range of table pages only the **minimum and maximum** of a column. It works if the values **correlate with the physical order** of rows (for example, the time of appending to a log):

```sql
CREATE TABLE logs (id bigserial, ts timestamptz, msg text);
INSERT INTO logs (ts, msg) SELECT TIMESTAMPTZ '2025-01-01' + g * interval '1 second', 'm' || g FROM generate_series(1, 500000) g;
CREATE INDEX logs_btree ON logs (ts);
CREATE INDEX logs_brin ON logs USING brin (ts) WITH (pages_per_range = 32);
ANALYZE logs;
SELECT c.relname, pg_size_pretty(pg_relation_size(c.oid)) AS size FROM pg_class c
WHERE c.relnamespace = 'di14'::regnamespace AND c.relname IN ('logs_btree', 'logs_brin', 'logs') ORDER BY c.relname;
```

```text
  relname   | size
------------+-------
 logs       | 25 MB
 logs_brin  | 24 kB
 logs_btree | 11 MB
(3 rows)
```

A B-tree over 500,000 timestamps takes 11 MB, BRIN — 24 kB (~450 times smaller). A narrow range query:

```sql
DROP INDEX logs_btree;
EXPLAIN (COSTS OFF) SELECT count(*) FROM logs WHERE ts >= '2025-01-03' AND ts < '2025-01-03 00:10';
SELECT count(*) FROM logs WHERE ts >= '2025-01-03' AND ts < '2025-01-03 00:10';
```

```text
                                                                      QUERY PLAN
------------------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on logs
         Recheck Cond: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
         ->  Bitmap Index Scan on logs_brin
               Index Cond: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
(5 rows)

 count
-------
   600
(1 row)
```

The plan is `Bitmap Index Scan on logs_brin` and `Bitmap Heap Scan`. The index is inexact: it names page ranges where the value **may** be. So in the plan with `ANALYZE`:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT count(*) FROM logs WHERE ts >= '2025-01-03' AND ts < '2025-01-03 00:10';
```

```text
                                                                      QUERY PLAN
------------------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Bitmap Heap Scan on logs (actual rows=600 loops=1)
         Recheck Cond: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
         Rows Removed by Index Recheck: 4424
         Heap Blocks: lossy=32
         ->  Bitmap Index Scan on logs_brin (actual rows=320 loops=1)
               Index Cond: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
(7 rows)
```

`Heap Blocks: lossy=32` — one range of 32 pages was read, and `Rows Removed by Index Recheck` are rows of this range that did not satisfy the condition. If the row order is shuffled, every range has wide minimum and maximum and the index is useless:

```sql
CREATE TABLE shuffled AS SELECT * FROM logs ORDER BY random();
CREATE INDEX shuffled_brin ON shuffled USING brin (ts) WITH (pages_per_range = 32);
ANALYZE shuffled;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT count(*) FROM shuffled WHERE ts >= '2025-01-03' AND ts < '2025-01-03 00:10';
```

```text
                                                                       QUERY PLAN
--------------------------------------------------------------------------------------------------------------------------------------------------------
 Finalize Aggregate (actual rows=1 loops=1)
   ->  Gather (actual rows=3 loops=1)
         Workers Planned: 2
         Workers Launched: 2
         ->  Partial Aggregate (actual rows=1 loops=3)
               ->  Parallel Seq Scan on shuffled (actual rows=200 loops=3)
                     Filter: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
                     Rows Removed by Filter: 166467
(8 rows)
```

For the shuffled copy of the table the planner chose a parallel sequential scan: BRIN excludes nothing here.

## Bloom: many columns in one index

The `bloom` extension builds an index on a **Bloom filter** for queries over arbitrary subsets of columns with equality checks:

```sql
CREATE TABLE wide (a int, b int, c int, d int, e int);
INSERT INTO wide SELECT (random()*1000)::int, (random()*1000)::int, (random()*1000)::int, (random()*1000)::int, (random()*1000)::int FROM generate_series(1, 200000);
CREATE INDEX wide_bloom ON wide USING bloom (a, b, c, d, e);
ANALYZE wide;
SET enable_seqscan = off;
EXPLAIN (COSTS OFF) SELECT count(*) FROM wide WHERE c = 5 AND e = 7;
RESET enable_seqscan;
SELECT pg_size_pretty(pg_relation_size('di14.wide_bloom')) AS bloom_size, pg_size_pretty(pg_relation_size('di14.wide')) AS table_size;
```

```text
                   QUERY PLAN
-------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on wide
         Recheck Cond: ((c = 5) AND (e = 7))
         ->  Bitmap Index Scan on wide_bloom
               Index Cond: ((c = 5) AND (e = 7))
(5 rows)

 bloom_size | table_size
------------+------------
 3152 kB    | 10192 kB
(1 row)
```

One index over five columns served a query over two (`c` and `e`), while a B-tree would need a separate index for each combination. The size is 3152 kB against 10192 kB for the table. A Bloom filter gives false positives, so the plan contains `Recheck Cond`.

## Which access methods exist

```sql
SELECT amname FROM pg_am WHERE amtype = 'i' ORDER BY amname;
```

```text
 amname
--------
 bloom
 brin
 btree
 gin
 gist
 hash
 spgist
(7 rows)
```

These are PostgreSQL 17.5 access methods without extensions: `btree`, `hash`, `gist`, `gin`, `spgist`, `brin` (bloom is added by an extension).

## How to choose

| Task | Method |
|---|---|
| equality and ranges, sorting | B-tree |
| equality only, long keys | hash (rarely better than a B-tree) |
| arrays, `jsonb`, full-text search | GIN |
| `LIKE '%…%'`, fuzzy search | GIN or GiST with `pg_trgm` |
| ranges, geometry, nearest neighbors, exclusion constraints | GiST |
| huge tables with a natural order (time) | BRIN |
| equality over arbitrary subsets of columns | bloom |

## Operations checklist

- An index is for specific queries, not "for everything": check with `EXPLAIN`.
- For GIN watch the write cost and the `fastupdate` list.
- Use BRIN only if the data is physically ordered; check the correlation.
- Use trigrams for `LIKE '%…%'`, not a B-tree.
- Recheck (`Recheck Cond`) is normal for inexact indexes, but a large `Rows Removed by Index Recheck` signals an unsuitable index.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL 17: GIN Indexes](https://www.postgresql.org/docs/17/gin.html)
- [PostgreSQL 17: GiST Indexes](https://www.postgresql.org/docs/17/gist.html)
- [PostgreSQL 17: BRIN Indexes](https://www.postgresql.org/docs/17/brin.html)
- [PostgreSQL 17: Hash Indexes](https://www.postgresql.org/docs/17/hash-index.html)
- [PostgreSQL 17: Full Text Search](https://www.postgresql.org/docs/17/textsearch.html)
- [PostgreSQL 17: pg_trgm](https://www.postgresql.org/docs/17/pgtrgm.html)
- [PostgreSQL 17: bloom](https://www.postgresql.org/docs/17/bloom.html)
- Guttman. R-Trees: A Dynamic Index Structure for Spatial Searching, SIGMOD 1984
- Petrov. Database Internals, part I
