---
title: "B-trees: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 02-btree
part: 1
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# B-trees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [storage and pages](../01-storage-and-pages/basics.en.md), [SQL: indexes](../../../sql/modules/10-indexes/basics.en.md) · **Time:** ~2 h

A B-tree is the data structure under almost all indexes of relational databases. The module explains why the tree is wide and shallow, and how search, range traversal and insertion with page splits work. The structure is explained with diagrams, and real index pages are shown on PostgreSQL 17.5 (`pageinspect`, `pgstattuple`, `amcheck`).

## Why a tree

A sorted array searches in O(log n), but inserting in the middle shifts all the data. A binary tree inserts quickly, but for a million keys it has about 20 levels, and every level is a separate disk read. The disk is read in pages ([module 01](../01-storage-and-pages/basics.en.md)), so one page should hold as many keys as possible.

A **B-tree** makes a node the size of a page: it holds hundreds of keys and hundreds of links to child nodes. The tree comes out wide and low: a billion keys lie in 4–5 levels.

The height is `ceil(log_fanout(rows))`, where fan-out is the number of children of a node:

| Rows | Levels at fan-out 100 | Levels at fan-out 400 |
|---|---|---|
| 1,000 | 2 | 2 |
| 1,000,000 | 3 | 3 |
| 1,000,000,000 | 5 | 4 |

A 1000-fold growth of data adds one or two levels.


## The B+-tree

Databases use a variant, the **B+-tree**:

- **inner nodes** hold only separator keys and links to children: they choose the direction of the search;
- **leaves** hold keys and values (in an index, the addresses of table rows);
- leaves are **linked in a list** (`next`): a range is read by moving along the leaves, without going back up to the root.

```mermaid
flowchart TD
    R["root: 5 · 10 · 17 · 25"] --> L1["1 3"]
    R --> L2["5 6 7"]
    R --> L3["10 12"]
    R --> L4["17 20"]
    R --> L5["25 30 40"]
    L1 -.->|next| L2
    L2 -.->|next| L3
    L3 -.->|next| L4
    L4 -.->|next| L5
```

In this picture a node holds at most four keys (order `order = 4`). A key below 5 lies in the first leaf, from 5 to 9 in the second and so on: a separator equals the smallest key of the right subtree.


## Search and range

A search goes down from the root to a leaf, choosing the child by the separators: at every node the key is compared with one node, not with the whole data set. A range finds the first leaf and follows the `next` chain.

| Query to the tree of the picture above | Path | Result |
|---|---|---|
| find 12 | root → leaf `10 12` (10 ≤ 12 < 17) | found |
| find 99 | root → leaf `25 30 40` | no such key |
| range 6–20 | root → leaf `5 6 7`, then along `next`: `10 12`, `17 20` | 6, 7, 10, 12, 17, 20 |


## Insertion and splitting

A new key is inserted into the proper leaf. If the leaf overflows, it **splits in half** and the middle key goes up to the parent. If the parent overflows too, the splitting goes up; when the root splits, the tree **grows by one level**. The tree always grows from the root, so all leaves stay at the same depth.

Let us insert twelve keys into a tree with `order = 4`: 10, 20, 5, 6, 12, 30, 7, 17, 3, 25, 40, 1.

| Insertion | What overflowed | Root separators | Leaves after the split |
|---|---|---|---|
| 10, 20, 5, 6 | — | no root | `5 6 10 20` |
| 12 | the only leaf | `10` | `5 6` · `10 12 20` |
| 17 (after 30 and 7) | the right leaf | `10 17` | `5 6 7` · `10 12` · `17 20 30` |
| 40 (after 3 and 25) | the right leaf | `10 17 25` | `3 5 6 7` · `10 12` · `17 20` · `25 30 40` |
| 1 | the left leaf | `5 10 17 25` | `1 3` · `5 6 7` · `10 12` · `17 20` · `25 30 40` |

Four splits turned one leaf into five leaves and the root became an inner node; the height is 2. From left to right the keys are still sorted, so a walk over the leaves gives a sorted result.


## An index in PostgreSQL

PostgreSQL uses a variant of the B+-tree ([Lehman–Yao](https://www.postgresql.org/docs/17/btree-implementation.html)). Create an index on a million integers and look at the metadata:

```sql
CREATE TABLE seq_t (id int, v text);
INSERT INTO seq_t SELECT g, 'x' FROM generate_series(1, 1000000) g;
CREATE INDEX seq_idx ON seq_t (id);
ANALYZE seq_t;
SELECT level, root, fastroot FROM bt_metap('seq_idx');
SELECT pg_size_pretty(pg_relation_size('seq_idx')) AS index_size, pg_relation_size('seq_idx') / 8192 AS pages;
```

```text
 level | root | fastroot
-------+------+----------
     2 |  290 |      290
(1 row)

 index_size | pages
------------+-------
 21 MB      |  2745
(1 row)
```

`level = 2` — the root is on level 2: three levels, root page 290. The index takes 2745 pages, about 21 MB for 1,000,000 keys. The root:

```sql
SELECT blkno, type, live_items, dead_items, avg_item_size, free_size FROM bt_page_stats('seq_idx', (SELECT root FROM bt_metap('seq_idx')));
SELECT itemoffset, ctid, itemlen, data FROM bt_page_items('seq_idx', (SELECT root FROM bt_metap('seq_idx'))) LIMIT 5;
```

```text
 blkno | type | live_items | dead_items | avg_item_size | free_size
-------+------+------------+------------+---------------+-----------
   290 | r    |         10 |          0 |            15 |      7956
(1 row)

 itemoffset |   ctid   | itemlen |          data
------------+----------+---------+-------------------------
          1 | (3,0)    |       8 |
          2 | (289,1)  |      16 | 09 96 01 00 00 00 00 00
          3 | (575,1)  |      16 | 11 2c 03 00 00 00 00 00
          4 | (860,1)  |      16 | 19 c2 04 00 00 00 00 00
          5 | (1145,1) |      16 | 21 58 06 00 00 00 00 00
(5 rows)
```

The root has ten items. For inner items the `ctid` holds the child page number (the first part), and `data` holds the minimal key of that subtree (`09 96 01 00` — 0x00019609 = 103,945 in little-endian). The first item stores no key: it means "everything less than the second".

How many pages of each type and how full they are:

```sql
SELECT type, count(*) AS pages, round(avg(live_items)) AS avg_items, round(avg(100.0 * (8192 - free_size) / 8192)) AS avg_full_pct
FROM generate_series(1, (pg_relation_size('seq_idx') / 8192 - 1)::int) AS blk, LATERAL bt_page_stats('seq_idx', blk) GROUP BY type ORDER BY type;
```

```text
 type | pages | avg_items | avg_full_pct
------+-------+-----------+--------------
 i    |    10 |       274 |           67
 l    |  2733 |       367 |           90
 r    |     1 |        10 |            3
(3 rows)
```

Pages are `r` (root), `i` (inner) and `l` (leaf). Leaves are 90% full: 367 items per page, 2733 leaves out of 2745 pages. There are only ten inner pages against 2733 leaves: the fan-out is about 270–370 (on average 274 items on an inner page and 367 in a leaf).

Looking up one value reads one page per level plus a table page:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS)
SELECT * FROM seq_t WHERE id = 424242;
```

```text
                        QUERY PLAN
-----------------------------------------------------------
 Index Scan using seq_idx on seq_t (actual rows=1 loops=1)
   Index Cond: (id = 424242)
   Buffers: shared read=4
 Planning:
   Buffers: shared hit=65 read=3 dirtied=1
(5 rows)
```

The index read three pages (root, inner, leaf) and the heap one: four in all, and this does not depend on whether the key is 424,242 or 1. For a range it is enough to find the first leaf and go right:

```sql
VACUUM seq_t;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS)
SELECT id FROM seq_t WHERE id BETWEEN 1000 AND 1999;
```

```text
                            QUERY PLAN
-------------------------------------------------------------------
 Index Only Scan using seq_idx on seq_t (actual rows=1000 loops=1)
   Index Cond: ((id >= 1000) AND (id <= 1999))
   Heap Fetches: 0
   Buffers: shared hit=3 read=4
 Planning:
   Buffers: shared hit=49 read=2
(6 rows)
```

A thousand keys were read from leaves, and no table access was needed (`Heap Fetches: 0`, because `VACUUM` marked the pages "all rows visible").

## Takeaways

- A B-tree node equals a page: hundreds of keys, height 3–4 even for billions of rows.
- A search costs one page per level, a range is a walk over linked leaves.
- Insertion splits an overflowing leaf in half and grows upward when needed: the tree is always balanced.
- In a B+-tree inner nodes direct the search, values lie only in leaves.
- Index size is mostly leaves: 90% fill for sequential keys.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: B-Tree Indexes](https://www.postgresql.org/docs/17/btree.html)
- [PostgreSQL 17: B-Tree Implementation](https://www.postgresql.org/docs/17/btree-implementation.html)
- [PostgreSQL 17: pageinspect (B-tree functions)](https://www.postgresql.org/docs/17/pageinspect.html#PAGEINSPECT-B-TREE-FUNCS)
- [PostgreSQL 17: amcheck](https://www.postgresql.org/docs/17/amcheck.html)
- [PostgreSQL 17: pgstattuple (pgstatindex)](https://www.postgresql.org/docs/17/pgstattuple.html)
- Lehman, Yao. Efficient Locking for Concurrent Operations on B-Trees (1981)
- Alex Petrov. Database Internals, chapters 2–4 (O'Reilly)
