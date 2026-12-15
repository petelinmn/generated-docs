---
title: "Columnar storage: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Columnar storage: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Blocks and zone maps.** A column is split into blocks (for example, ten thousand values each); for each block the minimum and maximum are stored (a zone map). A condition `WHERE ts BETWEEN …` skips blocks whose range does not intersect it: on sorted data only a few blocks are read. It is an analogue of an index without a tree: a sparse index.

**A sparse index and the sort key.** Column tables are ordered by a sort key, and the index stores one entry per group of rows (in ClickHouse a granule, 8192 rows by default), not per row. For point lookups it is coarser than a B-tree but takes negligible memory and suits ranges well.

**Encodings.** Besides the verified RLE, dictionary and delta, bit-packing with SIMD, delta-of-delta and XOR for floating-point values (time series) are used, and on top a general block compression algorithm (LZ4, ZSTD). Encoding versus general compression: an encoding uses the structure of values, general compression catches the rest; together they give the best result.

**Working with compressed data.** A filter by a dictionary value compares codes without decoding; aggregates over an RLE run are computed from the repeat count (the sum of a run = value × length). The later data is decompressed, the less work there is.

**Writes.** An insert into a column system normally creates a new immutable block (a part), and a background merge combines parts (like compaction in an [LSM](../03-lsm/expert.en.md)). Updates and deletes are done by rewriting a part or by keeping a "mask of deleted" rows and applying it on read.

**Parquet and ORC.** File formats for analytics: a file is divided into row groups, inside a group there are column pages with encodings and statistics (minimum/maximum). Not a server store but a format that various engines read.

**HTAP.** Systems that combine transactions and analytics keep row and column representations of the same data and synchronize them; the price is complexity and the freshness lag of columns.

> ⚠️ Verify: zone maps, ClickHouse granules, Parquet/ORC encodings and formats, handling deletes and HTAP are described from documentation and literature (Parquet, ClickHouse, Stonebraker et al.); the layout models, RLE, dictionary, delta, late materialization and PostgreSQL pages were verified by running.

## Reference

| Encoding | Best for | Bad for |
|---|---|---|
| RLE | sorted low-cardinality columns (verified: 4 runs for 100,000 values) | unsorted ones (verified: 87,506 runs, more than raw data) |
| Dictionary | few distinct values (3 bits per value at 8 values) | almost all values unique |
| Delta | monotonic series: time, identifiers (3 bits instead of 64) | random values |
| Bit-packing | small integers | large values |

| Indicator | Value (verified) |
|---|---|
| pages of `wide` / `narrow` (300,000 rows) | 3410 / 1328 |
| pages at `Index Only Scan` on `c3` | 253 |
| row size of `wide` | 88 bytes (24 header + 64 data) |
| model: 8 columns, `sum(c3)` | 8 MB versus 64 MB |
| late versus early materialization | 249,838 versus 600,000 values |

| System | Layout | Notes |
|---|---|---|
| PostgreSQL (heap) | row | verified |
| ClickHouse | column, parts + merge | ⚠️ Verify: from documentation |
| Parquet / ORC | a column file, row groups | ⚠️ Verify: from documentation |
| SQL Server (columnstore) | column indexes | ⚠️ Verify: from documentation |

## Gotchas

### Gotcha 1. RLE on an unsorted column

Gave 87,506 runs and 1,050,072 bytes against 800,000 raw: the runs are short and the encoding lost (verified).

### Gotcha 2. `SELECT *` in a column database

Reads all columns and cancels the advantage; the model showed 8 MB versus 64 MB only when one column is chosen.

### Gotcha 3. A narrow row still has a 24-byte header

A row of 56 bytes of values took 88 bytes: the header and alignment (verified).

### Gotcha 4. A covering index is not free

The index on `c3` took 2032 kB and slows writes; `Index Only Scan` needs `VACUUM` for the visibility map (`Heap Fetches: 0`).

### Gotcha 5. Point queries are costlier

A whole row is assembled from N arrays (model: 8 places against one tuple).

### Gotcha 6. Time depends on the machine

The 4× gain on the Python model does not transfer to a database: the volume of data read matters more (8 MB versus 64 MB).

## Code review checklist

- [ ] Analytical queries select only the needed columns (no `SELECT *`).
- [ ] The column table's sort key is chosen by frequent filters and low-cardinality columns.
- [ ] Loading goes in large batches, not row by row.
- [ ] There are no frequent single-row updates in a column system.
- [ ] For analytics on PostgreSQL covering indexes and partitioning were considered.
- [ ] Row size and table width were estimated (header, alignment, unneeded columns).

## Interview questions

**1. How does row storage differ from column storage?**

<details><summary>Answer</summary>

Row storage keeps a row's values together, column storage keeps a column's values together; the first suits OLTP, the second analytics.

</details>

**2. Why does `sum(c3)` read more on a wide table?**

<details><summary>Answer</summary>

A page is read whole: 3410 pages of the wide one against 1328 of the narrow.

</details>

**3. (Trick) (Trick) How many bytes does a row of an `int` and seven `bigint`s take?**

<details><summary>Answer</summary>

88: a 24-byte header + 4 `int` + 4 alignment + 56 values (verified), not 60.

</details>

**4. What is RLE?**

<details><summary>Answer</summary>

Replacing a run of equal values with a pair "value, length".

</details>

**5. (Trick) (Trick) Does RLE always compress?**

<details><summary>Answer</summary>

No: on the unsorted `country` it gave 1,050,072 bytes against 800,000 raw.

</details>

**6. When is dictionary encoding appropriate?**

<details><summary>Answer</summary>

When distinct values are few: 8 values — 3 bits per value (37,550 bytes).

</details>

**7. What is delta encoding and where does it work?**

<details><summary>Answer</summary>

Storing differences between neighbors; for increasing series (time): 3 bits instead of 64.

</details>

**8. What is late materialization?**

<details><summary>Answer</summary>

A filter on one column gives a selection vector; other columns are read only for matching positions: 249,838 values against 600,000.

</details>

**9. Why does row order affect compression?**

<details><summary>Answer</summary>

Sorting gathers equal values into runs: RLE on the sorted `status` is 4 runs.

</details>

**10. Why do column databases accept data in batches?**

<details><summary>Answer</summary>

Inserting a row is a write into every column; blocks are immutable and compressed, so writing them in bulk is more efficient. ⚠️ From documentation.

</details>

**11. How is `Index Only Scan` like a column read?**

<details><summary>Answer</summary>

A narrow copy of one column is read: 253 pages against 3410.

</details>

**12. What is a zone map?**

<details><summary>Answer</summary>

The minimum and maximum of a block: blocks outside the condition's range are skipped. ⚠️ From documentation.

</details>

## Cheat sheet

```text
row: a row together (OLTP); column: a column together (OLAP)
PG: sum(c3) reads the whole table (3410 pages), Index Only Scan — 253
RLE: sorted yes (48 B), unsorted no; dictionary: few values; delta: series
late materialization: a selection vector; batch writes
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [ClickHouse: MergeTree table engine](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [Apache Parquet: File Format (documentation)](https://parquet.apache.org/docs/file-format/)
- [Apache Parquet: Encodings](https://parquet.apache.org/docs/file-format/data-pages/encodings/)
- Abadi, Madden, Hachem. Column-Stores vs. Row-Stores: How Different Are They Really?, SIGMOD 2008
- Stonebraker et al. C-Store: A Column-oriented DBMS, VLDB 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
