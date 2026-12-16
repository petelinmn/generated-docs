---
title: "Storage and pages"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 01-storage-and-pages
part: 1
levels: [1, 2, 3, 4]
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Storage and pages

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A database reads and writes data in fixed-size pages (8 KB in PostgreSQL). A table is a file of pages, a row is addressed by a pair "page, slot", and the buffer pool keeps hot pages in memory. Page size, fill and the eviction policy determine speed and storage size.

## Key ideas

- A page is the unit of I/O, caching and recovery.
- Slotted page: slots at the start, rows from the end, free space between them.
- A row address is page and slot; on `UPDATE` in PostgreSQL it changes.
- `DELETE` does not free space at once: `VACUUM` returns it.
- The buffer pool caches pages; a miss is a disk read.
- A full scan evicts hot pages; clock-sweep and the ring buffer soften this.
- `fillfactor` and TOAST are trade-offs between size and update speed.

## Minimal example

```python
page_size = 8192
row = 100 + 4          # data plus a 4-byte slot
print((page_size - 8) // row)
```

```text
78
```

## When to use and when not to

- ✅ To understand why a table takes that much space and why `DELETE` does not shrink the file.
- ✅ When tuning `shared_buffers`, `fillfactor` and analyzing read counts in plans.
- ❌ As an instruction for editing database files directly: this is for study only.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | pages, heap file, slotted page, `ctid` |
| [2. Advanced](advanced.en.md) | `DELETE`, `VACUUM`, `UPDATE` at the page level |
| [3. Expert](expert.en.md) | buffer pool, LRU, clock-sweep, ring buffer, `fillfactor`, TOAST |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: B-trees](../02-btree/overview.en.md)
- [SQL: indexes](../../../sql/modules/10-indexes/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
- [Algorithms](../../../algorithms/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Oracle: architecture](../../../oracle/modules/01-architecture/overview.en.md)
