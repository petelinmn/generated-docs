---
title: "Data lake and lakehouse: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Data lake and lakehouse: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-file-formats/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop puts Parquet files into cloud storage. While a job rewrites a day's folder, a report reads half of the files. A buyer asks to delete their data. Someone overwrote yesterday by mistake and there is nothing to restore it from.

By the end you can explain what a table format adds and see table versions with your own eyes.

## The model

A warehouse of boxes with an inventory. Boxes (files) are not remade: new ones are added and an entry in the inventory says they are now current. A reader looks at the inventory and sees a whole picture.

```mermaid
flowchart TB
  L["transaction log: version 0, 1, 2"] --> F1["part-1.parquet"]
  L --> F2["part-2.parquet"]
  L --> F3["part-3.parquet"]
```

## Key concepts

**Object storage** keeps files by keys (S3, Azure Blob): cheap and practically unlimited, but without changing a file in place.

**A data lake** is raw and processed files in such storage.

**A table format** is a metadata convention turning files into a table with transactions.

**A lakehouse** is a lake with tables one can work with like a warehouse.

**Time travel** is reading a past version.

**Compaction** is merging small files.

**Vacuum** is physically deleting files not needed by current versions.

## Versions with your own eyes

The `deltalake` library is used; no cluster is needed.

```python
import os, tempfile
import pyarrow as pa
from deltalake import DeltaTable, write_deltalake

path = tempfile.mkdtemp()
def rows(ids, status):
    return pa.table({"id": ids, "status": [status] * len(ids)})

write_deltalake(path, rows([1, 2], "new"))
write_deltalake(path, rows([3], "new"), mode="append")
write_deltalake(path, rows([4], "new"), mode="append")
dt = DeltaTable(path)
print("version", dt.version(), "| data files:", len(dt.file_uris()))
print("log:", sorted(os.listdir(os.path.join(path, "_delta_log")))[:3])

dt.update(updates={"status": "'paid'"}, predicate="id = 1")
print("version", dt.version(), "| now: ", sorted(zip(*dt.to_pyarrow_dataset().to_table().to_pydict().values()))[:2])
old = DeltaTable(path, version=0)
print("version 0 still reads:", sorted(zip(*old.to_pyarrow_dataset().to_table().to_pydict().values())))

dt.optimize.compact()
print("after compaction: data files:", len(dt.file_uris()), "| parquet files on disk:",
      sum(f.endswith(".parquet") for f in os.listdir(path)))

try:
    write_deltalake(path, pa.table({"id": [5], "status": ["new"], "coupon": ["SPRING"]}), mode="append")
except Exception as error:
    print("extra column:", type(error).__name__)
```

```text
version 2 | data files: 3
log: ['00000000000000000000.json', '00000000000000000001.json', '00000000000000000002.json']
version 3 | now:  [(1, 'paid'), (2, 'new')]
version 0 still reads: [(1, 'new'), (2, 'new')]
after compaction: data files: 1 | parquet files on disk: 5
extra column: SchemaMismatchError
```

Reading it:

- Three writes — three versions and three files; a file per version in `_delta_log`.
- Updating one row created version 3. Parquet is not modified: the file with the row was rewritten.
- Version 0 still reads: the old file was not deleted.
- Compaction replaced three current files with one, yet there are five on disk: the previous ones serve past versions.
- A write with an extra column was rejected: the table schema is checked.

The fourth point has an important consequence: after a `DELETE` a buyer's data physically remains in old files until cleanup runs.

## What it gives over a folder of files

| | A folder of Parquet | A table format |
|---|---|---|
| a reader during a write | sees half | sees one version |
| update and delete | rewrite by hand | an operation |
| rollback | from a copy | a past version |
| schema control | none | present |

## Delta, Iceberg, Hudi

The task is common; metadata structure, catalogs and engine support differ. The choice is usually set by what the tools already in use support.

> ⚠️ Check: Iceberg and Hudi were not run here.

## When not needed

If data fits into [PostgreSQL](../../../postgresql/overview.en.md) or a warehouse and is read by one engine, a lake adds work without benefit.

## Try it yourself

<details>
<summary>Read <code>DeltaTable(path, version=1)</code>.</summary>

Rows 1, 2 and 3: the state after the first append.

</details>

<details>
<summary>Run <code>dt.delete("id = 2")</code> and read version 0.</summary>

The row is absent in the current version and present in version 0.

</details>

<details>
<summary>Remove the compaction call.</summary>

As many current files remain as there were; reading a large table of thousands of small files would slow down.

</details>

## Beginner mistakes

- ❌ Reading table files directly, bypassing the log.
- ❌ Considering `DELETE` a removal from disk.
- ❌ `vacuum` with zero retention while readers work.
- ❌ Never compacting.
- ❌ Partitioning by an almost unique field.

## Summary

- A log makes a table out of files.
- Files are immutable, versions are different sets.
- Cleanup and compaction are regular work.

**Next:** transactions do not check that data is right — [module 10](../10-data-quality/overview.en.md). `MERGE` is in [advanced theory](advanced.en.md).

## Related materials

- [ClickHouse](../../../clickhouse/overview.en.md)

## Sources

- [delta-rs: Python usage](https://delta-io.github.io/delta-rs/)
- [Delta Lake: Documentation](https://docs.delta.io/latest/index.html)
- [Apache Iceberg: Docs](https://iceberg.apache.org/docs/latest/)
