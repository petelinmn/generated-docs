---
title: "Other index structures: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Other index structures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [B-trees](../02-btree/basics.en.md) · **Time:** ~2 h

A B-tree answers "equal", "greater" and "between" over an ordered key well. But there are questions it answers badly: "does the array contain this value?", "which documents contain the word?", "which points lie in a rectangle?", "which rows lie close together in the file?". Other index structures were invented for them. This module shows the idea of each, a small model in Python 3.14 and a check in PostgreSQL 17.5. Output is copied from runs.

## The hash index

A hash index applies a function to the key and uses the result to find a **bucket** at once. This gives nearly constant-time lookup, but **only for equality**: hashes have no order, so ranges are unavailable.

```sql
CREATE TABLE kv (k text, v int);
INSERT INTO kv SELECT 'key-' || g, g FROM generate_series(1, 200000) g;
CREATE INDEX kv_btree ON kv USING btree (k);
CREATE INDEX kv_hash ON kv USING hash (k);
ANALYZE kv;
SELECT c.relname, am.amname, pg_size_pretty(pg_relation_size(c.oid)) AS size
FROM pg_class c JOIN pg_am am ON am.oid = c.relam
WHERE c.relnamespace = 'di14'::regnamespace AND c.relname IN ('kv_btree', 'kv_hash') ORDER BY c.relname;
```

```text
 relname  | amname |  size
----------+--------+---------
 kv_btree | btree  | 6168 kB
 kv_hash  | hash   | 6600 kB
(2 rows)
```

In PostgreSQL a hash index on 200,000 text keys took 6600 kB against 6168 kB for the B-tree: there is no size gain on such keys. The planner uses a hash index for equality and cannot use it for a range:

```sql
SET enable_indexscan = on;
EXPLAIN (COSTS OFF) SELECT v FROM kv WHERE k = 'key-777';
DROP INDEX kv_btree;
EXPLAIN (COSTS OFF) SELECT v FROM kv WHERE k = 'key-777';
EXPLAIN (COSTS OFF) SELECT v FROM kv WHERE k > 'key-9999' ORDER BY k;
```

```text
             QUERY PLAN
-------------------------------------
 Index Scan using kv_hash on kv
   Index Cond: (k = 'key-777'::text)
(2 rows)

             QUERY PLAN
-------------------------------------
 Index Scan using kv_hash on kv
   Index Cond: (k = 'key-777'::text)
(2 rows)

                  QUERY PLAN
----------------------------------------------
 Gather Merge
   Workers Planned: 1
   ->  Sort
         Sort Key: k
         ->  Parallel Seq Scan on kv
               Filter: (k > 'key-9999'::text)
(6 rows)
```

The query `k = 'key-777'` is solved by `Index Scan using kv_hash`; the `k > …` query falls back to a sequential read (a parallel one in this run). Inside the index there is a metapage with the number of buckets and entries:

```sql
SELECT version, ntuples, ffactor, bsize, maxbucket FROM hash_metapage_info(get_raw_page('di14.kv_hash', 0));
```

```text
 version | ntuples | ffactor | bsize | maxbucket
---------+---------+---------+-------+-----------
       4 |  200000 |     307 |  8152 |       767
(1 row)
```

## Bitmaps

For columns with **few distinct values** (status, region) you can store a bit mask per value: bit `i` is 1 if row `i` has this value. `AND`/`OR` conditions over several columns turn into bitwise operations on the masks:

```python
import random
random.seed(1)
N = 100_000
status = [random.choice(["new", "paid", "shipped", "returned"]) for _ in range(N)]
region = [random.choice(["eu", "us", "asia"]) for _ in range(N)]

def build_bitmaps(column):
    """One bitmap (a Python int used as a bit set) per distinct value: bit i is 1 if row i has the value."""
    bitmaps = {}
    for i, v in enumerate(column):
        bitmaps[v] = bitmaps.get(v, 0) | (1 << i)
    return bitmaps

b_status, b_region = build_bitmaps(status), build_bitmaps(region)
```

```python
# (build_bitmaps, b_status, b_region, status, region, N from above)
hits = b_status["paid"] & b_region["eu"]               # WHERE status = 'paid' AND region = 'eu': one AND of two bitmaps
print("rows matched via bitmap AND:", hits.bit_count())
print("rows matched via full scan :", sum(1 for s, r in zip(status, region) if s == "paid" and r == "eu"))
either = b_status["new"] | b_status["returned"]        # OR is a bitwise OR
print("status IN (new, returned)  :", either.bit_count())
print("bitmap size of one value   :", b_status["paid"].bit_length() // 8, "bytes  (N/8 =", N // 8, ")")
```

```text
rows matched via bitmap AND: 8467
rows matched via full scan : 8467
status IN (new, returned)  : 50222
bitmap size of one value   : 12499 bytes  (N/8 = 12500 )
```

`status = 'paid' AND region = 'eu'` is solved by one bitwise `AND` of two masks and gives the same result (8467 rows) as a full scan. A value's mask takes about N/8 bytes. Such **bitmap indexes** are used in analytic DBMSs (Oracle, and compressed bitmaps in columnar systems, see [module 10](../10-columnar-storage/basics.en.md)). PostgreSQL has no bitmap indexes, but builds bitmaps **at run time** (`Bitmap Index Scan` → `Bitmap Heap Scan`) to combine several indexes and to read table pages in order.

## The inverted index and GIN

Full-text search and arrays need an **inverted index**: for each **term** a sorted list of documents (a posting list) is stored.

```python
import re
docs = {
    1: "the quick brown fox jumps over the lazy dog",
    2: "a quick brown dog outpaces a quick fox",
    3: "the lazy cat sleeps all day",
    4: "foxes are quick and dogs are lazy",
}
def tokens(text):
    return re.findall(r"[a-z]+", text.lower())

index = {}                                              # term -> sorted list of document ids (a posting list)
for doc_id, text in docs.items():
    for term in set(tokens(text)):
        index.setdefault(term, []).append(doc_id)

def search_all(*terms):
    """AND query: intersect the posting lists, starting from the shortest one."""
    lists = sorted((index.get(t, []) for t in terms), key=len)
    result = set(lists[0])
    for lst in lists[1:]:
        result &= set(lst)
    return sorted(result)
```

```python
# (docs, index, search_all from above)
print("posting list of 'quick':", index["quick"])
print("posting list of 'lazy' :", index["lazy"])
print("quick AND lazy         :", search_all("quick", "lazy"))
print("quick AND fox          :", search_all("quick", "fox"))
print("number of distinct terms:", len(index))
```

```text
posting list of 'quick': [1, 2, 4]
posting list of 'lazy' : [1, 3, 4]
quick AND lazy         : [1, 4]
quick AND fox          : [1, 2]
number of distinct terms: 18
```

The query "`quick` and `lazy`" is the intersection of two short lists: documents 1 and 4. There is no need to scan all documents. PostgreSQL implements this idea as **GIN** (Generalized Inverted Index): an index over composite values — arrays, `jsonb`, `tsvector` — where a "term" is an element of the value.

```sql
CREATE TABLE posts (id serial PRIMARY KEY, tags text[], body text);
INSERT INTO posts (tags, body)
SELECT ARRAY[(ARRAY['db','sql','rust','go','cloud','ml'])[1 + g % 6], (ARRAY['intro','deep','tips'])[1 + g % 3]],
       'post number ' || g || ' about ' || (ARRAY['indexes','storage','locks','replication'])[1 + g % 4]
FROM generate_series(1, 100000) g;
ANALYZE posts;
EXPLAIN (COSTS OFF) SELECT count(*) FROM posts WHERE tags @> ARRAY['rust','tips'];
```

```text
                   QUERY PLAN
-------------------------------------------------
 Aggregate
   ->  Seq Scan on posts
         Filter: (tags @> '{rust,tips}'::text[])
(3 rows)
```

Without an index, searching `tags @> ARRAY['rust','tips']` reads the whole table (`Seq Scan`). With GIN:

```sql
CREATE INDEX posts_tags_gin ON posts USING gin (tags);
ANALYZE posts;
EXPLAIN (COSTS OFF) SELECT count(*) FROM posts WHERE tags @> ARRAY['rust','tips'];
SELECT count(*) FROM posts WHERE tags @> ARRAY['rust','tips'];
```

```text
                        QUERY PLAN
-----------------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on posts
         Recheck Cond: (tags @> '{rust,tips}'::text[])
         ->  Bitmap Index Scan on posts_tags_gin
               Index Cond: (tags @> '{rust,tips}'::text[])
(5 rows)

 count
-------
 16667
(1 row)
```

The plan uses `Bitmap Index Scan on posts_tags_gin`, and the answer is 16667 rows.

## Full-text search

Text is converted into a `tsvector`: normalized terms (**lexemes**) with positions; stop words (the, are) are dropped, words reduced to their stems (`queries` → `queri`, `running` → `run`).

```sql
CREATE TABLE articles (id serial PRIMARY KEY, title text, body text);
INSERT INTO articles (title, body) VALUES
 ('B-trees', 'A B-tree keeps keys sorted and supports range scans'),
 ('Hash indexes', 'A hash index supports only equality lookups'),
 ('Full-text search', 'Full-text search uses inverted indexes and lexemes'),
 ('Running queries', 'The planner runs queries and indexes are running faster');
SELECT to_tsvector('english', 'The planner runs queries and indexes are running faster') AS tsv;
SELECT to_tsquery('english', 'running & index') AS q;
SELECT id, title FROM articles WHERE to_tsvector('english', body) @@ to_tsquery('english', 'index & run');
```

```text
                         tsv
------------------------------------------------------
 'faster':9 'index':6 'planner':2 'queri':4 'run':3,8
(1 row)

        q
-----------------
 'run' & 'index'
(1 row)

 id |      title
----+-----------------
  4 | Running queries
(1 row)
```

The query `index & run` found "Running queries": the words `indexes` and `running` were reduced to the stems `index` and `run`. A GIN index on the `to_tsvector(...)` expression speeds up such a search:

```sql
CREATE INDEX articles_fts ON articles USING gin (to_tsvector('english', body));
SET enable_seqscan = off;
EXPLAIN (COSTS OFF) SELECT id FROM articles WHERE to_tsvector('english', body) @@ to_tsquery('english', 'index & run');
RESET enable_seqscan;
```

```text
                                           QUERY PLAN
-------------------------------------------------------------------------------------------------
 Bitmap Heap Scan on articles
   Recheck Cond: (to_tsvector('english'::regconfig, body) @@ '''index'' & ''run'''::tsquery)
   ->  Bitmap Index Scan on articles_fts
         Index Cond: (to_tsvector('english'::regconfig, body) @@ '''index'' & ''run'''::tsquery)
(4 rows)
```

Results can be ranked:

```sql
SELECT id, title, ts_rank(to_tsvector('english', body), to_tsquery('english', 'index | search')) AS rank
FROM articles WHERE to_tsvector('english', body) @@ to_tsquery('english', 'index | search') ORDER BY rank DESC, id;
```

```text
 id |      title       |    rank
----+------------------+-------------
  3 | Full-text search |  0.06079271
  2 | Hash indexes     | 0.030396355
  4 | Running queries  | 0.030396355
(3 rows)
```

## Key points

- A hash index is for equality only; a B-tree is for equality and ranges.
- Bitmap: a mask per value, conditions are bitwise operations; good for few distinct values.
- GIN is an inverted index: arrays, `jsonb`, full-text search.
- A `tsvector` stores lexemes, not words; the query and the document are normalized the same way.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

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
