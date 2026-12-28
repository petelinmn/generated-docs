---
title: "Other index structures: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Other index structures: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [B-trees](../02-btree/basics.en.md) · **Time:** ~2 h

A B-tree answers "equal", "greater" and "between" over an ordered key well. But there are questions it answers badly: "does the array contain this value?", "which documents contain the word?", "which points lie in a rectangle?", "which rows lie close together in the file?". Other index structures were invented for them. This module shows the idea of each, a worked example and a check in PostgreSQL 17.5.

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

For columns with **few distinct values** (status, region) one can keep a bit mask per value: bit `i` is 1 if row `i` has the value. `AND`/`OR` conditions over several columns become bitwise operations on the masks. Eight rows:

| Row | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|---|
| `status` | paid | new | paid | returned | paid | new | shipped | paid |
| `region` | eu | eu | us | eu | eu | asia | eu | us |
| mask `status = paid` | 1 | 0 | 1 | 0 | 1 | 0 | 0 | 1 |
| mask `region = eu` | 1 | 1 | 0 | 1 | 1 | 0 | 1 | 0 |
| `AND` | 1 | 0 | 0 | 0 | 1 | 0 | 0 | 0 |

`status = 'paid' AND region = 'eu'` is one bitwise `AND` of two masks: rows 0 and 4 match. `status IN ('new', 'returned')` is a bitwise `OR` of the masks `new` and `returned`. The mask of a value takes about N/8 bytes: for 100,000 rows about 12,500 bytes, and the processor handles 64 rows in one operation.

```mermaid
flowchart LR
    A["mask status=paid"] --> AND["AND"]
    B["mask region=eu"] --> AND
    AND --> R["row numbers: 0, 4"]
    R --> H["read these table rows"]
```

Such **bitmap indexes** are used in analytical DBMSs (Oracle, and as compressed bitmaps in column systems, see [module 10](../10-columnar-storage/basics.en.md)). PostgreSQL does not store bitmap indexes, but it builds bitmaps **at execution time** (`Bitmap Index Scan` → `Bitmap Heap Scan`) to combine several indexes and to read table pages in order.


## The inverted index and GIN

Full-text search and arrays need an **inverted index**: for each **term** a sorted list of documents (a posting list) is stored.

| Document | Text |
|---|---|
| 1 | the quick brown fox jumps over the lazy dog |
| 2 | a quick brown dog outpaces a quick fox |
| 3 | the lazy cat sleeps all day |
| 4 | foxes are quick and dogs are lazy |

| Term | Posting list |
|---|---|
| `quick` | 1, 2, 4 |
| `lazy` | 1, 3, 4 |
| `fox` | 1, 2 |

```mermaid
flowchart LR
    Q["quick: 1, 2, 4"] --> I["intersection"]
    L["lazy: 1, 3, 4"] --> I
    I --> R["documents 1 and 4"]
```

The query "`quick` and `lazy`" is the intersection of two short lists: documents 1 and 4; it pays to start with the shortest. There is no need to walk all documents. `fox` and `foxes` are different terms here: reducing words to stems is the job of full-text search. PostgreSQL implements this idea as **GIN** (Generalized Inverted Index): an index over composite values — arrays, `jsonb`, `tsvector` — where a "term" is an element of the value.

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
