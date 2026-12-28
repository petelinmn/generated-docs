---
title: "Columnar storage: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Columnar storage: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Compression: the strength of the column layout

A column consists of values of one type, often similar to each other, and therefore compresses much better than a row. The classic encodings:

- **Run-length encoding** (RLE): consecutive equal values are replaced with a pair "value, number of repeats".
- **Dictionary encoding**: the distinct values are collected into a dictionary and the column stores short numbers.
- **Delta encoding**: the first value and the differences of neighbours are stored — they are small and packed into a few bits.

| Encoding | Source values | What is stored |
|---|---|---|
| RLE | `a a a b b c a a` | `(a,3) (b,2) (c,1) (a,2)` |
| Dictionary | `NL DE NL FR DE` | dictionary `DE, FR, NL`; codes `2 0 2 1 0`, 2 bits each |
| Delta | `100 102 103 103 107` | `100`, then the differences `2 1 0 4`, 4 bits each with a sign |

For 100,000 values (strings of a fixed width of 8 bytes, RLE at 12 bytes per run; the sizes of the encoded variants are estimates by these rules, not finished files; `zlib` is the actual compression of the raw column):

| Column | Raw | RLE | Dictionary or delta | `zlib` |
|---|---|---|---|---|
| `status`: 4 values, **sorted** | 800,000 | 48 (4 runs) | 25,040 | 4,323 |
| `country`: 8 values, **unsorted** | 800,000 | 1,050,072 (87,506 runs) | 37,550 | 65,637 |
| `ts`: increasing timestamps | 800,000 | — | 37,508 (delta, 3 bits per value) | 151,716 |

- **`status`**: RLE gave only 4 runs, ≈ 48 bytes against 800,000. A sorted column shrinks more than 16,000 times.
- **`country`**: RLE turned out **worse** than raw data: the runs are short. A dictionary with 3-bit codes gives 37,550 bytes — 21 times smaller than raw.
- **`ts`**: the differences take 3 bits against 64, ≈ 37,508 bytes instead of 800,000.

```mermaid
flowchart TD
    A{"Is the column sorted with few values?"} -->|yes| R["RLE"]
    A -->|no| B{"Few distinct values?"}
    B -->|yes| D["dictionary"]
    B -->|no| C{"Are neighbouring values close?"}
    C -->|yes| E["delta + bit-packing"]
    C -->|no| G["general block compression"]
```

The choice of encoding depends on the data, and the order of rows affects compression. That is why column databases let you choose a sort key: sorting by a low-cardinality column turns it into a few long runs. A nice property of encoded data: many operations work without decompression (for example, a filter by a dictionary code compares numbers, not strings).


## Late materialization

The query `SELECT sum(price * qty) WHERE country = 'NL'` touches three columns. One can assemble rows at once (early materialization) or filter one column and fetch the others only for the matching positions (late materialization):

| Position | `country` | `price` | `qty` |
|---|---|---|---|
| 0 | NL | 10 | 2 |
| 1 | DE | 40 | 1 |
| 2 | FR | 15 | 3 |
| 3 | NL | 25 | 4 |

```mermaid
flowchart LR
    F["filter by country"] --> S["selection vector: 0, 3"]
    S --> P["price[0], price[3]"]
    S --> Q["qty[0], qty[3]"]
    P --> A["sum = 10·2 + 25·4 = 120"]
    Q --> A
```

The early variant reads all 12 values, the late one 8: the whole `country` and two values for each of the two matching positions. For 200,000 rows with eight countries:

| Variant | Values read | Matching rows |
|---|---|---|
| early materialization | 600,000 (3 × 200,000) | 24,919 |
| late materialization | 249,838 (200,000 + 2 × 24,919) | 24,919 |

The result of the filter is kept as a **selection vector** — a list of row numbers; the following operators work with this list. The more selective the condition, the greater the saving.


## Vectorized execution

Columns are convenient to process in **batches**: an operator receives an array of a thousand values and applies a simple loop to it ([module 05](../05-query-execution/advanced.en.md)). This reduces function call overhead and lets the CPU use SIMD instructions and the cache. Together with compression and late materialization this explains why analytics on column systems is orders of magnitude faster.

## The price of the column layout

- **Writes**. Inserting one row is a write into every column. So column databases accept data in **batches** and write immutable blocks, while changes and deletions are handled later by merging blocks (as in an [LSM tree](../03-lsm/basics.en.md)).
- **Point queries**. Fetching a whole row is costlier than in a row database (the arithmetic is in the basics).
- **Updates**. Changing one value in a compressed block requires rebuilding the block.

> ⚠️ Verify: statements about how specific systems (ClickHouse, Parquet, Vertica and others) accept data, store blocks and handle changes are based on documentation and literature (Stonebraker et al., 2005; Abadi et al., 2008); in this module only the PostgreSQL pages and `zlib` compression were verified by running.

## Hybrids and choice

Systems on the border: rows are grouped into blocks and inside a block values are stored by column (the PAX format; Parquet — row groups with columns inside); "hot" data in row form, "cold" in column form; PostgreSQL extensions add column tables. The choice:

| Workload | Storage |
|---|---|
| many short reads and writes by key, transactions | row |
| aggregates over large volumes, few columns of many, batch loading | column |
| mixed | a hybrid or two systems with data replicated from one to the other |

## Operations checklist

- Do not use `SELECT *` in analytical queries: every extra column is an extra read.
- Choose the sort key by frequently filtered low-cardinality columns.
- Load data in large batches, not row by row.
- Do not keep in a column database what is often updated one row at a time.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [ClickHouse: MergeTree table engine](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [Apache Parquet: File Format (documentation)](https://parquet.apache.org/docs/file-format/)
- [Apache Parquet: Encodings](https://parquet.apache.org/docs/file-format/data-pages/encodings/)
- Abadi, Madden, Hachem. Column-Stores vs. Row-Stores: How Different Are They Really?, SIGMOD 2008
- Stonebraker et al. C-Store: A Column-oriented DBMS, VLDB 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
