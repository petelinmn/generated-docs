---
title: "B-trees"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 02-btree
part: 1
levels: [1, 2, 3, 4]
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# B-trees

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A B-tree is a wide, shallow tree where a node equals a page: hundreds of keys per node, three or four levels even for billions of rows. A search costs a page per level, a range is a walk over linked leaves, and an insert splits overflowing pages and grows from the root. PostgreSQL, SQL Server and InnoDB indexes are built on it.

## Key ideas

- Node = page: hundreds of keys, height 3–4 for billions of rows.
- B+-tree: values only in leaves, leaves linked in a list.
- A search costs a page per level; a range is a walk over leaves.
- An insert splits a leaf in half, the tree grows from the root and is always balanced.
- Sequential keys fill leaves to 90%, random ones about 67–71%.
- Deduplication packs repeated keys into address lists.
- A key is limited to a third of a page; `amcheck` verifies tree integrity.

## Minimal example

```python
import math
print(math.ceil(math.log(1_000_000_000, 400)))   # levels for a billion keys at fan-out 400
```

```text
4
```

## When to use and when not to

- ✅ For equality search, ranges, sorting and `ORDER BY ... LIMIT`.
- ✅ When you need to understand why a UUID index is bigger and slower.
- ❌ For substring search in the middle of text and multidimensional data: other indexes are needed ([module 14](../14-other-index-structures/overview.en.md)).

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | B+-tree structure, search, range, insertion and splitting |
| [2. Advanced](advanced.en.md) | a real index in PostgreSQL, levels, page fill |
| [3. Expert](expert.en.md) | insertion order, UUID, deduplication, `amcheck`, the key size limit |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: storage and pages](../01-storage-and-pages/overview.en.md)
- [Next module: LSM trees](../03-lsm/overview.en.md)
- [SQL: indexes](../../../sql/modules/10-indexes/overview.en.md)
- [Algorithms](../../../algorithms/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
