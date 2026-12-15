---
title: "B-trees: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 02-btree
part: 1
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# B-trees: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Insertion order defines the fill

Splitting in half gives different leaf fill depending on key order. Compare on the model: 50,000 keys with `order = 100`, first ascending, then random:

```python
# (class BPlusTree from above)
import random
def fill(keys, order=100):
    t = BPlusTree(order)
    for k in keys:
        t.insert(k, None)
    leaves = list(t.leaves())
    used = sum(len(n.keys) for n in leaves) / (len(leaves) * order)
    return t, len(leaves), used

n = 50_000
t1, l1, u1 = fill(range(n))
keys = list(range(n)); random.seed(7); random.shuffle(keys)
t2, l2, u2 = fill(keys)
print(f"sequential inserts: {l1} leaves, {u1:.0%} full, height {t1.height()}")
print(f"random inserts:     {l2} leaves, {u2:.0%} full, height {t2.height()}")
```

```text
sequential inserts: 999 leaves, 50% full, height 3
random inserts:     704 leaves, 71% full, height 3
```

With ascending keys each new key lands in the rightmost leaf, and after a split the left half stays half empty forever: 50% fill. With random keys leaves fill unevenly, about 71% on average (theory gives ln 2 ≈ 69%). An ascending key is twice as "expensive" in size if split strictly in half.

PostgreSQL knows this: when inserting into the **rightmost leaf** it splits unevenly and leaves the left page filled according to `fillfactor` (90 for indexes by default). Indexes with a sequential key and with a random key, created **before** the data was inserted:

```sql
CREATE TABLE ins_seq (id int PRIMARY KEY);
INSERT INTO ins_seq SELECT g FROM generate_series(1, 1000000) g;
CREATE TABLE ins_rnd (id int PRIMARY KEY);
INSERT INTO ins_rnd SELECT g FROM generate_series(1, 1000000) g ORDER BY random();
SELECT relname, pg_size_pretty(pg_relation_size(oid)) AS size, pg_relation_size(oid) / 8192 AS pages FROM pg_class WHERE relname IN ('ins_seq_pkey', 'ins_rnd_pkey') ORDER BY relname;
```

```text
   relname    | size  | pages
--------------+-------+-------
 ins_rnd_pkey | 29 MB |  3714
 ins_seq_pkey | 21 MB |  2745
(2 rows)
```

Now the leaf fill:

```sql
SELECT 'ins_seq_pkey' AS idx, round(avg_leaf_density::numeric, 1) AS leaf_density, leaf_fragmentation FROM pgstatindex('ins_seq_pkey')
UNION ALL SELECT 'ins_rnd_pkey', round(avg_leaf_density::numeric, 1), leaf_fragmentation FROM pgstatindex('ins_rnd_pkey');
```

```text
     idx      | leaf_density | leaf_fragmentation
--------------+--------------+--------------------
 ins_seq_pkey |         90.1 |                  0
 ins_rnd_pkey |         66.6 |              49.77
(2 rows)
```

The sequential key — 90% fill and zero fragmentation, the random one — 66.6% and fragmentation around 50%: pages are not in order in the file, so a range read turns into a random one. The index on random keys came out 40% bigger (29 MB against 21 MB).

> An index built by `CREATE INDEX` on a ready table is built by sorting and is 90% full regardless of key order. The difference appears when an index grows by inserts.

## UUID against a sequential key

A random UUID v4 is the most common source of "random" insertion into a B-tree. 300,000 rows with `uuid` and with `bigint IDENTITY`:

```sql
CREATE TABLE uu (id uuid DEFAULT gen_random_uuid(), n int);
INSERT INTO uu (n) SELECT g FROM generate_series(1, 300000) g;
CREATE INDEX uu_idx ON uu (id);
CREATE TABLE bb (id bigint GENERATED ALWAYS AS IDENTITY, n int);
INSERT INTO bb (n) SELECT g FROM generate_series(1, 300000) g;
CREATE INDEX bb_idx ON bb (id);
SELECT relname, pg_size_pretty(pg_relation_size(oid)) AS size FROM pg_class WHERE relname IN ('uu_idx', 'bb_idx') ORDER BY relname;
```

```text
 relname |  size
---------+---------
 bb_idx  | 6600 kB
 uu_idx  | 9264 kB
(2 rows)
```

The `uuid` index is 40% bigger (16 bytes against 8 per key, and leaves are less full because of random inserts), and inserts into it land on arbitrary pages, so the whole tree must be kept in memory rather than just the right edge. Monotonic identifiers (bigint, UUID v7) are often chosen for a primary key.

## Duplicates: deduplication

If a key repeats many times, storing every copy is wasteful. Since PostgreSQL 13 index leaves **deduplicate** equal keys: one key and a list of row addresses (a posting list). 200,000 rows with 100 distinct values:

```sql
CREATE TABLE dup_t (k int);
INSERT INTO dup_t SELECT g % 100 FROM generate_series(1, 200000) g;
CREATE INDEX dup_idx ON dup_t (k);
CREATE INDEX dup_nodedup ON dup_t (k) WITH (deduplicate_items = off);
SELECT relname, pg_size_pretty(pg_relation_size(oid)) AS size FROM pg_class WHERE relname IN ('dup_idx', 'dup_nodedup') ORDER BY relname;
```

```text
   relname   |  size
-------------+---------
 dup_idx     | 1440 kB
 dup_nodedup | 4416 kB
(2 rows)
```

The deduplicated index is three times smaller. Inside a leaf you can see what such an item looks like:

```sql
SELECT itemoffset, ctid, itemlen, nulls, vars, left(data, 11) AS data, htid, left(tids::text, 40) AS tids FROM bt_page_items('dup_idx', 1) LIMIT 3;
```

```text
 itemoffset |   ctid    | itemlen | nulls | vars |    data     |   htid    |                   tids
------------+-----------+---------+-------+------+-------------+-----------+------------------------------------------
          1 | (16,4097) |      24 | f     | f    | 00 00 00 00 | (525,150) |
          2 | (16,8324) |     808 | f     | f    | 00 00 00 00 | (0,100)   | {"(0,100)","(0,200)","(1,74)","(1,174)",
          3 | (16,8324) |     808 | f     | f    | 00 00 00 00 | (58,192)  | {"(58,192)","(59,66)","(59,166)","(60,40
(3 rows)
```

The second item is one key `0` and a `tids` list of many addresses: `itemlen = 808` bytes instead of hundreds of separate items. For unique keys deduplication gives nothing: it is checked on the fly, and no work is wasted.

## Index only: Index Only Scan

If all needed columns are in an index leaf, the table row need not be read. But PostgreSQL must check row visibility, so it needs the **visibility map**, filled by `VACUUM`. In the example above `Heap Fetches: 0` shows exactly this. In detail — in the module on [MVCC](../07-mvcc/advanced.en.md).

## Integrity check: amcheck

The `amcheck` extension checks the tree's invariants: key order within a page and between pages, links between levels.

```sql
SELECT bt_index_check('seq_idx');
SELECT bt_index_parent_check('seq_idx', true);
```

```text
 bt_index_check
----------------

(1 row)

 bt_index_parent_check
-----------------------

(1 row)
```

The function returns an empty value when there are no problems; on corruption it raises an error. `bt_index_check` takes a light lock and does not interfere, `bt_index_parent_check` checks deeper and blocks writes.

## Limit on key size

A B-tree key must be small so that several items fit into a page. In PostgreSQL the maximum is about a third of a page:

```sql
CREATE TABLE big_key (s text);
CREATE INDEX big_key_idx ON big_key (s);
INSERT INTO big_key SELECT string_agg(md5(random()::text || n), '') FROM generate_series(1, 150) n;
```

```text
ERROR:  index row size 4816 exceeds btree version 4 maximum 2704 for index "big_key_idx"
DETAIL:  Index row references tuple (0,1) in relation "big_key".
HINT:  Values larger than 1/3 of a buffer page cannot be indexed.
Consider a function index of an MD5 hash of the value, or use full text indexing.
```

A random string of 4816 bytes did not enter the index (maximum 2704 bytes). But a well-compressible key passes, because the compressed value is indexed:

```sql
INSERT INTO big_key SELECT repeat('a', 100000);
SELECT length(s) FROM big_key;
```

```text
 length
--------
 100000
(1 row)
```

For long values use a hash (`md5(...)`), a prefix or full-text search.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: B-Tree Indexes](https://www.postgresql.org/docs/17/btree.html)
- [PostgreSQL 17: B-Tree Implementation](https://www.postgresql.org/docs/17/btree-implementation.html)
- [PostgreSQL 17: pageinspect (B-tree functions)](https://www.postgresql.org/docs/17/pageinspect.html#PAGEINSPECT-B-TREE-FUNCS)
- [PostgreSQL 17: amcheck](https://www.postgresql.org/docs/17/amcheck.html)
- [PostgreSQL 17: pgstattuple (pgstatindex)](https://www.postgresql.org/docs/17/pgstattuple.html)
- Lehman, Yao. Efficient Locking for Concurrent Operations on B-Trees (1981)
- Alex Petrov. Database Internals, chapters 2–4 (O'Reilly)
