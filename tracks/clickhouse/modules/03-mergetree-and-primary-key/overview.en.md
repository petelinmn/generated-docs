---
title: "MergeTree and the primary key"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 03-mergetree-and-primary-key
part: 1
levels: [1, 2, 3, 4]
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2027-01-02
---

# MergeTree and the primary key

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`MergeTree` is the main engine of ClickHouse. Every insert creates an immutable part with rows sorted by the `ORDER BY` key; background merges combine parts. The primary index is sparse: it holds not every row but the start of every granule of 8192 rows, so it is small and lets the server skip ranges. The choice of key affects query speed more than almost anything else.

## Key ideas

- Data lives in parts; parts are immutable and merged in the background.
- The unit of reading is a granule, 8192 rows by default.
- A filter on a key prefix skips almost everything irrelevant.
- The key takes columns from frequent filters, ordered from fewer to more distinct values.
- Partitions are for data management, not for speeding up everything.

## Minimal example

```sql
CREATE TABLE by_site (site String, user_id UInt32, v UInt32)
ENGINE = MergeTree ORDER BY (site, user_id);

CREATE TABLE by_user (site String, user_id UInt32, v UInt32)
ENGINE = MergeTree ORDER BY (user_id, site);

INSERT INTO by_site
SELECT ['shop', 'blog', 'docs', 'news'][number % 4 + 1], intDiv(number, 4) % 50000, 1
FROM numbers(1000000);
INSERT INTO by_user SELECT * FROM by_site;

OPTIMIZE TABLE by_site FINAL;
OPTIMIZE TABLE by_user FINAL;

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_site WHERE site = 'shop' AND user_id = 7);
```

```text
┌─table───┬─parts─┬─rows─┬─marks─┐
│ by_site │     1 │ 8192 │     1 │
└─────────┴───────┴──────┴───────┘
```

## When to use and when not

- ✅ Design the key from the queries: what is filtered most often.
- ✅ Partition by month if data is dropped or archived by time.
- ❌ Put a unique identifier nobody searches by at the start of the key.
- ❌ Partition by user or by hour.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | parts, `ORDER BY`, granules, `EXPLAIN` |
| [2. Advanced](advanced.en.md) | column order in the key, partitions, merges, too many parts |
| [3. Expert](expert.en.md) | files and marks, settings, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 03-mergetree-and-primary-key level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 03-mergetree-and-primary-key level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [ClickHouse basics](../01-clickhouse-basics/overview.en.md), [data types](../02-data-types-and-schema/overview.en.md)
- Next: [04 · Queries and aggregations](../04-queries-and-aggregations/overview.en.md)
- [PostgreSQL indexes](../../../postgresql/modules/05-indexes/overview.en.md): a dense B-tree versus a sparse index
- [Binary search](../../../algorithms/modules/04-recursion-and-binary-search/overview.en.md), which is how marks are searched
- [Recipe: log analytics in ClickHouse](../../recipes/log-analytics/overview.en.md)
