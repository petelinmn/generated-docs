---
title: "MergeTree and the primary key: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-24
---

# MergeTree and the primary key: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ClickHouse basics](../01-clickhouse-basics/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 01](../01-clickhouse-basics/basics.en.md) a table was created with `MergeTree` and `ORDER BY` and in [module 02](../02-data-types-and-schema/basics.en.md) column types were chosen. Now it is explained what happens to data on disk and how the key speeds queries up. By the end of the module the reader can:

- explain what a part and a merge are;
- choose `ORDER BY` for the query conditions;
- check index usage with `EXPLAIN`.

## The model: immutable parts and a sparse index

A **part** is a directory with column files that is created by every insert and never changes; a background **merge** reads several parts and writes one new one. The analogy is stacks of sorted cards: new stacks are added and a librarian sometimes merges several into one. Inside a part the rows are sorted by the `ORDER BY` key and split into **granules** of 8192 rows. A **sparse index** stores the key value only for the first row of a granule, the **marks**: the index is small and lies in memory entirely. A query finds the needed granules by binary search over the marks and reads them whole.

```mermaid
flowchart LR
  I1["insert 1"] --> P1["part 1"]
  I2["insert 2"] --> P2["part 2"]
  P1 --> M["background merge"]
  P2 --> M
  M --> P3["part 3: sorted, split into granules of 8192 rows"]
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

## Parts

An inserted batch is written to disk as a separate **part**. A part is never modified: a background merge reads several parts and writes a new one. The list of parts is in `system.parts`.

To see it clearly we stop merges for a while:

```sql
CREATE TABLE hits (id UInt32, url String) ENGINE = MergeTree ORDER BY id;
SYSTEM STOP MERGES hits;

INSERT INTO hits VALUES (3, '/c'), (1, '/a');
INSERT INTO hits VALUES (2, '/b');

SELECT name, rows, level
FROM system.parts
WHERE database = currentDatabase() AND table = 'hits' AND active
ORDER BY name;
```

```text
┌─name──────┬─rows─┬─level─┐
│ all_1_1_0 │    2 │     0 │
│ all_2_2_0 │    1 │     0 │
└───────────┴──────┴───────┘
```

The name `all_1_1_0` reads as: partition `all` (no partitioning), the first and last insert block numbers, the merge level. After a merge there is a single part covering both blocks:

```sql
SYSTEM START MERGES hits;
OPTIMIZE TABLE hits FINAL;

SELECT name, rows, level
FROM system.parts
WHERE database = currentDatabase() AND table = 'hits' AND active
ORDER BY name;
```

```text
┌─name──────┬─rows─┬─level─┐
│ all_1_2_1 │    3 │     1 │
└───────────┴──────┴───────┘
```

## ORDER BY and the sparse index

`ORDER BY` defines the order of rows inside a part. Unless a separate `PRIMARY KEY` is given, it equals this key. Rows are split into **granules** of 8192; the index stores key values only for the start of each granule. The needed granules are found by binary search, and inside a granule everything is read.

```sql
CREATE TABLE numbers_table (k UInt32, v UInt32) ENGINE = MergeTree ORDER BY k;
INSERT INTO numbers_table SELECT number, 1 FROM numbers(1000000);
OPTIMIZE TABLE numbers_table FINAL;

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM numbers_table WHERE k = 500000);

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM numbers_table WHERE v = 1);
```

```text
┌─table─────────┬─parts─┬─rows─┬─marks─┐
│ numbers_table │     1 │ 8192 │     1 │
└───────────────┴───────┴──────┴───────┘
┌─table─────────┬─parts─┬────rows─┬─marks─┐
│ numbers_table │     1 │ 1000000 │   122 │
└───────────────┴───────┴─────────┴───────┘
```

`EXPLAIN ESTIMATE` shows how much will be read: by the key one granule (8192 rows) out of a million, by a column outside the key everything.

## The detailed plan

`EXPLAIN indexes = 1` shows which indexes were applied and how many parts and granules they left:

```sql
SELECT * FROM (EXPLAIN indexes = 1 SELECT sum(v) FROM numbers_table WHERE k = 500000)
FORMAT TSVRaw;
```

```text
Output: sum(v)

Aggregating
│  Keys:
│  Aggregates: sum(v)
│  Skip merging: 0
└──ReadFromMergeTree (learn.numbers_table)
      Read type: Default
      Parts: 1 | Granules: 1
      Output: v
      Prewhere filter
      Prewhere filter column:  k = 500000
      Indexes:
        PrimaryKey
          Keys:
            k
          Condition: (k in [500000, 500000])
          Parts: 1/1
          Granules: 1/122
          Search Algorithm: binary search
        Ranges: 1
```

## Beginner mistakes

- Treating the primary key as unique.
- Giving a large table no useful key (`ORDER BY tuple()`).
- Expecting a single row lookup to read one row: a whole granule is read.
- Leaving merges stopped after an experiment.

## A scenario: the order of columns in the key

Two tables with the same two million rows differ only in the order in `ORDER BY`: `(country, user_id)` and `(user_id, country)`. `EXPLAIN ESTIMATE` shows how many marks (one per granule) a query with a condition on each column reads.

```sql
CREATE TABLE ta (country LowCardinality(String), user_id UInt32, v UInt8) ENGINE = MergeTree ORDER BY (country, user_id);

CREATE TABLE tb (country LowCardinality(String), user_id UInt32, v UInt8) ENGINE = MergeTree ORDER BY (user_id, country);

INSERT INTO ta SELECT ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1], intDiv(number, 20), 1 FROM numbers(2000000);

INSERT INTO tb SELECT country, user_id, v FROM ta;

OPTIMIZE TABLE ta FINAL;

OPTIMIZE TABLE tb FINAL;

SELECT 'ta (country, user_id)' AS tbl, marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM ta WHERE country = 'PL')
UNION ALL
SELECT 'tb (user_id, country)', marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM tb WHERE country = 'PL');

SELECT 'ta (country, user_id)' AS tbl, marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM ta WHERE user_id = 777)
UNION ALL
SELECT 'tb (user_id, country)', marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM tb WHERE user_id = 777);

SELECT table, rows, marks, formatReadableSize(primary_key_bytes_in_memory) AS index_in_memory
FROM system.parts
WHERE database = 'learn03' AND active AND table IN ('ta', 'tb')
ORDER BY table;
```

```text
CREATE TABLE ta (country LowCardinality(String), user_id UInt32, v UInt8) ENGINE = MergeTree ORDER BY (country, user_id);

CREATE TABLE tb (country LowCardinality(String), user_id UInt32, v UInt8) ENGINE = MergeTree ORDER BY (user_id, country);

INSERT INTO ta SELECT ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1], intDiv(number, 20), 1 FROM numbers(2000000);

INSERT INTO tb SELECT country, user_id, v FROM ta;

OPTIMIZE TABLE ta FINAL;

OPTIMIZE TABLE tb FINAL;

SELECT 'ta (country, user_id)' AS tbl, marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM ta WHERE country = 'PL')
UNION ALL
SELECT 'tb (user_id, country)', marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM tb WHERE country = 'PL');
   ┌─tbl───────────────────┬─marks─┐
1. │ ta (country, user_id) │    50 │
2. │ tb (user_id, country) │   245 │
   └───────────────────────┴───────┘

SELECT 'ta (country, user_id)' AS tbl, marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM ta WHERE user_id = 777)
UNION ALL
SELECT 'tb (user_id, country)', marks FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM tb WHERE user_id = 777);
   ┌─tbl───────────────────┬─marks─┐
1. │ ta (country, user_id) │     7 │
2. │ tb (user_id, country) │     1 │
   └───────────────────────┴───────┘

SELECT table, rows, marks, formatReadableSize(primary_key_bytes_in_memory) AS index_in_memory
FROM system.parts
WHERE database = 'learn03' AND active AND table IN ('ta', 'tb')
ORDER BY table;
   ┌─table─┬────rows─┬─marks─┬─index_in_memory─┐
1. │ ta    │ 2000000 │   246 │ 1.26 KiB        │
2. │ tb    │ 2000000 │   246 │ 984.00 B        │
   └───────┴─────────┴───────┴─────────────────┘
```

### Walkthrough

- Two million rows are 246 marks in both tables and the index in memory takes about a kilobyte: it stores the key only at the granule boundary.
- The condition `country = 'PL'`: in `ta` (the key starts with `country`) 50 of 246 marks are read, a fifth, exactly the country PL. In `tb` (the key starts with `user_id`) all 245 marks are read: the country values are scattered over the whole order and nothing can be skipped.
- The condition `user_id = 777`: in `tb` one mark is read because `user_id` is the first column and binary search works. In `ta` 7 marks are read: `user_id` is second so the search has to check each of the five countries separately (a “generic exclusion” search) but still reads little because values are ordered within a country.
- Conclusion: columns with conditions go into the key so that queries use the start of the key; usually first a column with few values and then the rest.

## When to use what

| Task | Solution | Does not suit, better |
|---|---|---|
| reports by country or by interval | country or date at the start of `ORDER BY` | a key without the needed columns |
| finding one record by identifier | the identifier first in the key | a table without a key: everything is read |
| uniqueness of a record | `ReplacingMergeTree` (module 08) | treating the key as unique |
| inserting one row at a time | batches of thousands of rows | many small parts |
| conditions on different columns | a key for the most frequent query, the rest with skipping indexes | one key for all cases |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) a B-tree points to every row and supports uniqueness; the ClickHouse index points to granules and is not unique: it is smaller and faster to build but a point lookup reads a whole granule. For point queries on many different columns a relational database suits better; for scanning large ranges ClickHouse does. Other engines of the family (`ReplacingMergeTree` and so on) are covered in [module 08](../08-updates-deletes-and-engines/basics.en.md).

## Try it yourself

1. What will `EXPLAIN ESTIMATE` show for `WHERE country = 'PL'` if the key is `(user_id, country)`?
2. Why are there two parts in `system.parts` after two separate `INSERT`s?
3. How many rows does a query for a single `k` read in a table with the key `k`?

<details>
<summary>Answers</summary>

1. Almost all marks: the country is not the start of the key and nothing can be skipped (scenario: 245 of 246).
2. Every insert writes a separate immutable part; a merge will combine them later (section “Parts”).
3. A whole granule, up to 8192 rows (section “ORDER BY and the sparse index”).

</details>

## Summary

- Every insert creates an immutable part; a background merge combines parts.
- `ORDER BY` sets the order of rows in a part and the sparse index.
- The index stores the key at the boundary of a granule of 8192 rows and is read by whole granules.
- Columns with conditions go to the start of the key: the order decides how many granules are read.
- The ClickHouse primary key does not enforce uniqueness.

**Next:** how to write analytical queries on top of this structure is in [module 04](../04-queries-and-aggregations/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Data types and schema](../02-data-types-and-schema/basics.en.md)

## Sources

- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: Sparse primary indexes](https://clickhouse.com/docs/guides/best-practices/sparse-primary-indexes)
- [ClickHouse: system.parts](https://clickhouse.com/docs/operations/system-tables/parts)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
