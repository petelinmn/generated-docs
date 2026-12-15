---
title: "B-trees: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 02-btree
part: 1
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# B-trees: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Lehman–Yao.** PostgreSQL implements the B-tree after the Lehman and Yao scheme: every page has a **right link** (`btpo_next`) and a **high key**. A reader that does not find a key on a page because of a concurrent split moves right along the right link and does not block the parent. A split goes in two steps: first the right page is created and the left one updated, then a link is inserted into the parent; between the steps the tree stays correct.

**Page structure.** The page header, the index items, and at the end the `special` area with node metadata: level, flags (root, leaf, deleted), the left and right neighbor pages. Page zero is the metapage with the root address and level (`bt_metap`).

**Suffix truncation.** Inner separator keys need not be full: a prefix that tells two pages apart is enough to split. PostgreSQL 12+ truncates trailing columns in separators, which increases fan-out.

**Deduplication.** Since version 13 repeated keys in a leaf are stored as one key with a TID list (a posting list). Deduplication is triggered when a page is about to overflow, and the `deduplicate_items` parameter disables it for an index.

**Maintenance.** Deleted rows leave dead items in the index; `VACUUM` removes them and returns fully emptied pages to the reuse pool. Version 14 added bottom-up deletion: when a page is about to split, PostgreSQL first tries to remove dead versions. Because of this an index can still bloat after mass updates; `REINDEX` (or `REINDEX CONCURRENTLY` without blocking writes) cures it.

**Comparison with InnoDB and SQL Server.** In InnoDB the table itself is stored as a B+-tree by primary key (a clustered index), and secondary indexes store primary key values, not TIDs. In SQL Server a clustered index also defines row order, and a table without one is a heap. In PostgreSQL all indexes are secondary: the table is a heap, leaves contain TIDs.

> ⚠️ Verify: the InnoDB and SQL Server details come from documentation; only PostgreSQL was run in this environment.

## Reference

| Parameter | Value | Where |
|---|---|---|
| Leaf fill (index) | 90% (`fillfactor`) | `CREATE INDEX … WITH (fillfactor)` |
| Maximum key | 2704 bytes (verified) | the error message on insert |
| Deduplication | on (`deduplicate_items`) | PostgreSQL 13+ |
| Metapage | page 0 | `bt_metap` |
| Page types | `r` (root), `i` (inner), `l` (leaf) — verified; there are also deleted and ignorable ones | `bt_page_stats` |
| Check | `bt_index_check`, `bt_index_parent_check` | `amcheck` |
| Statistics | `pgstatindex` | `pgstattuple` |
| Rebuild | `REINDEX [CONCURRENTLY]` | PostgreSQL 12+ for `CONCURRENTLY` |

## Gotchas

### Gotcha 1. A UUID v4 index bloats

Random inserts gave an index 40% bigger than the sequential one (29 MB against 21 MB) and fragmentation near 50% (verified).

### Gotcha 2. Splitting in half gives 50%

On the model an ascending key gave 50% fill against 71% for a random one; PostgreSQL avoids it with a special split of the rightmost leaf (verified: 90%).

### Gotcha 3. A key bigger than a third of a page

Inserting 4816 bytes of random text gives an error, while a compressible 100,000 characters pass (verified).

### Gotcha 4. Index Only Scan reads the heap

Without a filled visibility map `Heap Fetches` is nonzero; after `VACUUM` it is 0 (verified).

### Gotcha 5. `bt_index_check` is silent

No error and an empty result mean "no problems" (verified).

### Gotcha 6. Height hardly grows

A 1000-fold data growth adds 1–2 levels (verified by calculation), so "the index got slower" is more often about size and cache than height.

## Code review checklist

- [ ] A monotonic identifier is chosen for the primary key or the risk of random inserts is understood.
- [ ] Long text keys are replaced with a hash or prefix.
- [ ] Unneeded indexes are dropped: each slows inserts and updates.
- [ ] Index size and fill are monitored (`pgstatindex`), bloated indexes are rebuilt.
- [ ] The column order of a composite index matches the queries.
- [ ] For Index Only Scan the table is vacuumed regularly.

## Interview questions

**1. Why do databases use a B-tree and not a binary tree?**

<details><summary>Answer</summary>

A node equals a page and holds hundreds of keys: height 3–4 instead of 20, so fewer disk reads.

</details>

**2. How does a B+-tree differ from a B-tree?**

<details><summary>Answer</summary>

Values lie only in leaves, inner nodes hold separators, leaves are linked in a list for range traversal.

</details>

**3. What happens when a leaf overflows?**

<details><summary>Answer</summary>

The leaf splits in half, the middle key goes up to the parent; if the root overflows the tree grows a level.

</details>

**4. (Trick) (Trick) How does the height grow when data grows 1000-fold?**

<details><summary>Answer</summary>

By 1–2 levels: the height is logarithmic (3 levels for a million, 5 for a billion at fan-out 100).

</details>

**5. How many pages does a unique-key lookup read in a three-level index?**

<details><summary>Answer</summary>

Three index pages plus a table page (verified: four in all).

</details>

**6. (Trick) (Trick) Why is an index with an ascending key 50% full when split in half?**

<details><summary>Answer</summary>

Inserts go into the rightmost leaf, the left half is never filled again after a split; PostgreSQL splits the rightmost leaf unevenly and keeps 90%.

</details>

**7. Why is UUID v4 a poor primary key?**

<details><summary>Answer</summary>

Inserts land on random leaves: more splits, fragmentation, the whole index must be cached; the index is bigger (verified: 9264 kB against 6600 kB).

</details>

**8. What is deduplication in an index?**

<details><summary>Answer</summary>

A repeated key is stored once with a list of row addresses; the index in the example became three times smaller.

</details>

**9. (Trick) (Trick) Why can't any string be put into an index?**

<details><summary>Answer</summary>

An item must be at most a third of a page (2704 bytes); a poorly compressible string of 4816 bytes gives an error.

</details>

**10. How does the Lehman–Yao scheme work?**

<details><summary>Answer</summary>

A right link and a high key let a reader catch up with a concurrent split by moving right, without locking the parent.

</details>

**11. How do InnoDB indexes differ from PostgreSQL ones?**

<details><summary>Answer</summary>

In InnoDB the table is a B+-tree by primary key, secondary indexes hold PK values; in PostgreSQL the table is a heap and indexes hold TIDs.

</details>

**12. How to detect index corruption?**

<details><summary>Answer</summary>

`amcheck`: `bt_index_check` and `bt_index_parent_check`; `REINDEX` fixes it.

</details>

## Cheat sheet

```text
node = page; height = ceil(log_fanout(n)); 3–4 levels
B+: values in leaves, leaves linked
insert: split in half, grow from the root
PG: rightmost leaf 90%, deduplication, key ≤ 2704 bytes
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: B-Tree Indexes](https://www.postgresql.org/docs/17/btree.html)
- [PostgreSQL 17: B-Tree Implementation](https://www.postgresql.org/docs/17/btree-implementation.html)
- [PostgreSQL 17: pageinspect (B-tree functions)](https://www.postgresql.org/docs/17/pageinspect.html#PAGEINSPECT-B-TREE-FUNCS)
- [PostgreSQL 17: amcheck](https://www.postgresql.org/docs/17/amcheck.html)
- [PostgreSQL 17: pgstattuple (pgstatindex)](https://www.postgresql.org/docs/17/pgstattuple.html)
- Lehman, Yao. Efficient Locking for Concurrent Operations on B-Trees (1981)
- Alex Petrov. Database Internals, chapters 2–4 (O'Reilly)
