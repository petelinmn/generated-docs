---
title: "Data lake and lakehouse"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 09-data-lake-and-lakehouse
part: 3
levels: [1, 2, 3, 4]
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Data lake and lakehouse

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A data lake is files in cheap object storage. By itself it gives no transactions. Table formats (Delta Lake, Apache Iceberg, Apache Hudi) add a log thanks to which a set of files behaves like a table.

## Key ideas

- A table is files plus a log of which of them are current.
- Changing a row rewrites a file.
- Old versions can be read until files are deleted.
- Small files need merging.

## Minimal example

```python
write_deltalake(path, table, mode="append")
```

## When you need it

- ✅ Large volumes, several engines over the same data.
- ❌ Small data and frequent point changes — an ordinary database.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | a data lake, table formats, versions, compaction |
| [2. Advanced](advanced.en.md) | merge, cleanup, partitioning, catalogs |
| [3. Expert](expert.en.md) | the log protocol, conflicts, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 09-data-lake-and-lakehouse level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 09-data-lake-and-lakehouse level 6` |

## Related materials

- Before: [02 · File formats](../02-file-formats/overview.en.md)
- Next: [10 · Data quality](../10-data-quality/overview.en.md)
- [Clouds](../../../cloud/overview.en.md)
