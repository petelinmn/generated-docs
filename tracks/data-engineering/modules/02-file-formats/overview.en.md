---
title: "File formats"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 02-file-formats
part: 1
levels: [1, 2, 3, 4]
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# File formats

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A file format decides how much space data takes, how fast it is read and whether it survives a change of structure. Text formats suit people, binary ones with a schema suit programs, columnar ones suit analytics.

## Key ideas

- CSV does not store types.
- Row formats are good for writing and transfer, columnar ones for analysis.
- A schema in the file protects against silent errors.
- Statistics in Parquet allow skipping what is not needed.

## Minimal example

```python
pq.write_table(table, "orders.parquet", compression="zstd")
```

## When you need it

- ✅ Exchange between systems, a raw layer, a data lake.
- ❌ Frequent point changes — that is a database's job.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | CSV, JSON, Avro, Parquet, compression and schemas |
| [2. Advanced](advanced.en.md) | schema evolution, partitioning, file sizes |
| [3. Expert](expert.en.md) | Parquet internals, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 02-file-formats level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 02-file-formats level 6` |

## Related materials

- Before: [01 · Data pipelines](../01-data-pipelines/overview.en.md)
- Next: [09 · Data lake and lakehouse](../09-data-lake-and-lakehouse/overview.en.md)
- [ClickHouse: columnar storage](../../../clickhouse/overview.en.md)
- [10 · Performance and memory (pandas)](../../../pandas/modules/10-performance-and-memory/overview.en.md)
