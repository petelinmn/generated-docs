---
title: "Data lake and lakehouse: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Data lake and lakehouse: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Merge

```python
(dt.merge(source=updates, predicate="t.id = s.id", source_alias="s", target_alias="t")
   .when_matched_update_all()
   .when_not_matched_insert_all()
   .execute())
```

## Change on write and on read

Copy-on-write rewrites files; merge-on-read writes separate deletion marks and combines at reading.

## Cleanup

`vacuum` deletes files older than the retention; past versions using them are then unreadable.

## Data layout

Partitioning and clustering (Z-order) reduce the number of files read.

## Catalog

Keeps table names, locations and permissions; without it paths are scattered in code.

## Best practices

- Compaction on a schedule.
- Retention agreed with recovery and deletion requirements.

## Common mistakes

- ❌ Many parallel writers into the same partitions — conflicts.

## Related materials

- [Data governance](../11-governance-and-cost/overview.en.md)

## Sources

- [delta-rs: Merging tables](https://delta-io.github.io/delta-rs/usage/merging-tables/)
- [Delta Lake: VACUUM](https://docs.delta.io/latest/delta-utility.html)
