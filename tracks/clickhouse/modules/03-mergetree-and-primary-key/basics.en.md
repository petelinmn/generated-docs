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
updated: 2026-12-08
---

# MergeTree and the primary key: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ClickHouse basics](../01-clickhouse-basics/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Data types and schema](../02-data-types-and-schema/basics.en.md)

## Sources

- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: Sparse primary indexes](https://clickhouse.com/docs/guides/best-practices/sparse-primary-indexes)
- [ClickHouse: system.parts](https://clickhouse.com/docs/operations/system-tables/parts)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
