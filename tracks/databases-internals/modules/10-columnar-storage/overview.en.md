---
title: "Columnar storage"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 10-columnar-storage
part: 2
levels: [1, 2, 3, 4]
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Columnar storage

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Column storage keeps each column separately: an analytical query reads only the needed columns, and values of one type compress by encoding (RLE, dictionary, delta) by orders of magnitude better than a row. The price is assembling a whole row and changes: inserts go in batches into immutable blocks. Row storage (PostgreSQL) reads a whole page, so a query on one column reads the whole table.

## Key ideas

- Row storage suits OLTP, column storage suits OLAP.
- `SELECT sum(c3)` reads 3410 pages of the wide table against 1328 of the narrow one.
- A PostgreSQL row: a 24-byte header + data + alignment (88 bytes for 56 bytes of values).
- RLE on a sorted column: 48 bytes instead of 800,000; on an unsorted one — worse than raw.
- Dictionary and delta encoding give tens of times less than raw data.
- Late materialization reads 249,838 values instead of 600,000.
- The price: row assembly, batch inserts, an update rebuilds a block.

## Minimal example

```python
from array import array
rows = [(i, i * 2, i * 3) for i in range(5)]
cols = [array("q", (r[c] for r in rows)) for c in range(3)]
print(sum(r[1] for r in rows), sum(cols[1]))   # same result, different data touched
```

```text
20 20
```

## When to use and when not to

- ✅ To choose storage for an analytical or a transactional workload.
- ✅ To understand why `SELECT *` and wide tables are costly.
- ❌ As a description of the internals of specific systems: ClickHouse, Parquet and others come from documentation and are marked.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | row and column layouts, counting reads, PostgreSQL pages and row headers, a covering index |
| [2. Advanced](advanced.en.md) | RLE, dictionary and delta encoding, late materialization, vectorization, the price of the column layout, hybrids |
| [3. Expert](expert.en.md) | zone maps, sparse indexes, Parquet and ClickHouse, comparison, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: joins and the optimizer](../09-joins-and-optimizer/overview.en.md)
- [Next module: replication](../11-replication/overview.en.md)
- [Storage and pages](../01-storage-and-pages/overview.en.md)
- [Query execution (vectorization)](../05-query-execution/overview.en.md)
- [ClickHouse](../../../clickhouse/overview.en.md)
- [SQL: indexes](../../../sql/modules/10-indexes/overview.en.md)
- [Track glossary](../../glossary.en.md)
