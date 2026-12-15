---
title: "Other index structures: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Other index structures: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The hash index.** Buckets are addressed by bits of the hash; as the index grows, the number of buckets doubles gradually (splitting). The metapage stores `maxbucket` (767 in the experiment), the number of entries and `ffactor`. Hash indexes have been WAL-logged since PostgreSQL 10 (⚠️ from documentation).

**GIN.** The main structure is a B-tree over terms; for each term there is a posting list (or a posting tree if the list is long). Lists are stored compressed. For an `@>` query GIN finds the term lists and intersects them, then the rows are rechecked. The pending list (`fastupdate`) was verified by experiment: 50 entries before `VACUUM`, 0 after. ⚠️ Compression details are from documentation.

**GiST and the R-tree.** A node stores a bounding region; an insertion goes into the subtree that needs the smallest enlargement (a "penalty" estimate); on overflow the node is split. The regions of neighboring nodes may overlap, so a search sometimes enters several subtrees. Nearest-neighbor search is a traversal ordered by the distance to the region. ⚠️ From literature (Guttman, 1984).

**SP-GiST.** Trees with non-overlapping space partitioning (quadtrees, k-d trees, prefix trees). ⚠️ From documentation, not run.

**BRIN.** For each range of pages (`pages_per_range`, 32 in the experiment) a summary is stored: the minimum and maximum; the index over 500,000 rows is 24 kB. A query reads all pages of ranges whose summary intersects the condition (`Heap Blocks: lossy=32`). Effectiveness is determined by the correlation of values with the physical order (verified: on a shuffled table the index is not used).

**The Bloom filter.** A bit array and several hash functions; "maybe present"/"definitely absent"; false positives are possible, false negatives are not. The `bloom` extension stores such a signature for each row: the size is 3152 kB, the plan has `Recheck Cond`.

**Full-text search.** Dictionaries convert words to lexemes; the configuration (`english`) defines stop words and stemming. `to_tsvector` and `to_tsquery` must be called with the same configuration, otherwise the expression index is not used.

> ⚠️ Verify: the internals of the hash index, GIN (posting list compression), GiST (the insertion and split algorithm), SP-GiST, and the effect of the GIN pending list on search are described from documentation and literature; the bitmap, grid and inverted index models and the index behavior in PostgreSQL 17.5 given in the text were verified by running.

## Reference

| Method | Operators (examples) | Good for | Cost |
|---|---|---|---|
| btree | `=` `<` `>` `BETWEEN`, sorting | the general case | — |
| hash | `=` | equality | no ranges |
| gin | `@>`, `@@`, `?` | arrays, `jsonb`, text | costly insertion |
| gist | `&&`, `<@`, `<->` | ranges, geometry, nearest | inexact, recheck |
| spgist | `<<`, `~=` etc. | unbalanced partitioning | ⚠️ from documentation |
| brin | `=` `<` `>` on correlated | huge ordered tables | inexact |
| bloom (extension) | `=` over any columns | many columns | false positives |

| Indicator | Value (verified) |
|---|---|
| hash and B-tree size on 200,000 keys | 6600 kB and 6168 kB |
| bitmap AND | 8467 rows, as with a full scan |
| grid: points examined | 981 of 100,000 |
| BRIN and B-tree on 500,000 timestamps | 24 kB and 11 MB |
| GiST over 100,000 points and the table | 7224 kB and 5096 kB |
| GIN pending list after inserting 50 rows | 1 page, 50 entries |

## Gotchas

### Gotcha 1. A hash index does not help a range

`k > 'key-9999'` went to a sequential scan (verified).

### Gotcha 2. A hash index is not smaller than a B-tree

6600 kB against 6168 kB on 200,000 text keys (verified).

### Gotcha 3. GIN on `@>` rechecks

`Recheck Cond` above `Bitmap Index Scan` in the plan (verified).

### Gotcha 4. BRIN is useless on shuffled data

For the shuffled copy a parallel sequential scan was chosen (verified).

### Gotcha 5. A GiST index can be larger than the table

7224 kB against 5096 kB for 100,000 points (verified).

### Gotcha 6. `UNIQUE` does not forbid overlaps

For intervals you need an `EXCLUDE USING gist` constraint (verified).

## Code review checklist

- [ ] The index is created for a specific query and confirmed by `EXPLAIN`.
- [ ] An exclusion constraint is used for intervals and schedules, not an application check.
- [ ] BRIN is applied only to physically ordered data.
- [ ] One `tsvector`/`tsquery` configuration is chosen for text, the same in the index and the query.
- [ ] Trigrams are used for `LIKE '%…%'`.
- [ ] The GIN write cost and pending list size are accounted for in the workload.

## Interview questions

**1. How is a hash index limited compared with a B-tree?**

<details><summary>Answer</summary>

Equality only: hashes have no order, ranges and sorting are unavailable.

</details>

**2. What is an inverted index?**

<details><summary>Answer</summary>

A mapping "term → list of documents"; a query over several terms is an intersection of lists.

</details>

**3. (Trick) (Trick) Does PostgreSQL have bitmap indexes?**

<details><summary>Answer</summary>

Not as an index type; but it builds bitmaps at run time (`Bitmap Index Scan`).

</details>

**4. What makes GIN fast for search and slow for writes?**

<details><summary>Answer</summary>

One row produces many entries (per term); writes are deferred to the `fastupdate` list.

</details>

**5. What is a lexeme?**

<details><summary>Answer</summary>

The normalized form of a word in a `tsvector` (stemming, without stop words): `queries` → `queri`.

</details>

**6. Why does a B-tree not speed up `LIKE '%abc%'`?**

<details><summary>Answer</summary>

The pattern starts with a wildcard, there is no prefix to search by order; trigrams (`pg_trgm`) are needed.

</details>

**7. What does an R-tree store in a node?**

<details><summary>Answer</summary>

The bounding rectangles of child nodes; a query enters only the intersecting ones. ⚠️ From literature.

</details>

**8. (Trick) (Trick) Why can a GiST index be larger than the table?**

<details><summary>Answer</summary>

It stores bounding regions for each row plus internal nodes: 7224 kB against 5096 kB (verified).

</details>

**9. What is an exclusion constraint?**

<details><summary>Answer</summary>

A generalization of `UNIQUE`: no two rows may give "true" under the given operators, for example overlapping intervals in one room.

</details>

**10. When is BRIN useful?**

<details><summary>Answer</summary>

When values correlate with the physical order (logs by time): the index is ~450 times smaller than a B-tree.

</details>

**11. (Trick) (Trick) What does `Heap Blocks: lossy=32` mean?**

<details><summary>Answer</summary>

The bitmap keeps whole pages, without rows: a range of 32 pages was read, rows are rechecked.

</details>

**12. What is a Bloom filter?**

<details><summary>Answer</summary>

A bit array with several hashes: "maybe present" or "definitely absent"; false positives allowed, no false negatives.

</details>

## Cheat sheet

```text
hash: = only; bitmap: a mask per value; GIN: term→list (arrays, jsonb, tsvector)
GiST/R-tree: bounding regions, <->, EXCLUDE; BRIN: min/max per page range
pg_trgm: LIKE '%x%'; bloom: = over any columns; Recheck Cond is normal for inexact
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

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
