---
title: "Other index structures"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 14-other-index-structures
part: 3
levels: [1, 2, 3, 4]
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Other index structures

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A B-tree does not answer every question. A hash index is equality only; a bitmap is a mask per value for columns with few values; GIN is an inverted index for arrays, `jsonb` and full-text search; GiST and the R-tree are for ranges, geometry and nearest neighbors; BRIN is a tiny index over the bounds of page ranges; bloom is equality over arbitrary subsets of columns. Everything is verified on Python models and in PostgreSQL 17.5.

## Key ideas

- A hash index is equality only; ranges are unavailable to it.
- Bitmap: a mask per value, AND/OR conditions are bitwise operations.
- GIN: an inverted index; writes are costlier (the `fastupdate` list), search is faster.
- Full-text search works with lexemes (`tsvector`), not words.
- GiST/R-tree: bounding regions; nearest neighbors and exclusion constraints.
- BRIN: min/max per page range; ~450 times smaller than a B-tree, but only with a physical order.
- Inexact indexes need a recheck (`Recheck Cond`).

## Minimal example

```sql
CREATE INDEX posts_tags_gin ON posts USING gin (tags);
SELECT count(*) FROM posts WHERE tags @> ARRAY['rust','tips'];
```

```text
CREATE INDEX
 count
-------
 16667
(1 row)
```

## When to use and when not to

- ✅ To choose an index for a query the B-tree does not serve.
- ✅ To understand how text search, geodata and logs work.
- ❌ As a reference for SP-GiST, RUM, Elasticsearch and other DBMSs' columnar indexes: they are mentioned from literature.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | hash index, bitmap, inverted index, GIN, full-text search |
| [2. Advanced](advanced.en.md) | the GIN list, trigrams, GiST, R-tree, exclusion constraints, BRIN, bloom |
| [3. Expert](expert.en.md) | hash index internals, SP-GiST, Bloom filters, posting list compression, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: distributed transactions](../13-distributed-transactions/overview.en.md)
- [Next module: the toy database](../15-toy-database/overview.en.md)
- [B-trees](../02-btree/overview.en.md)
- [LSM trees](../03-lsm/overview.en.md)
- [Columnar storage](../10-columnar-storage/overview.en.md)
- [Joins and the optimizer](../09-joins-and-optimizer/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [SQL](../../../sql/overview.en.md)
- [Track glossary](../../glossary.en.md)
