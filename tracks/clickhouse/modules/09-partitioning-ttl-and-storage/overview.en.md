---
title: "Partitions, TTL and storage"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 09-partitioning-ttl-and-storage
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Partitions, TTL and storage

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Data in an analytical database lives long and piles up fast, so you manage it in large chunks rather than rows. A **partition** is a group of parts with a common value of an expression that can be dropped, detached or moved as a whole. **TTL** automatically deletes, rolls up, recompresses or moves old data. A **storage policy** spreads parts across disks: fresh ones on fast disks, old ones on cheap storage, including object storage.

## Key ideas

- Partitioning is a data management tool, not a query accelerator.
- The usual choice is by month; there should be few partitions.
- Merges never combine parts of different partitions.
- TTL is applied during merges, so not at an exact moment.
- Dropping a whole part by TTL is far cheaper than rewriting it.
- Volumes let old data live on cheap media.

## Minimal example

```sql
CREATE TABLE logs (ts DateTime('UTC'), level LowCardinality(String), msg String)
ENGINE = MergeTree
PARTITION BY toYYYYMM(ts)
ORDER BY (level, ts);

INSERT INTO logs VALUES
    ('2026-10-05 10:00:00', 'info', 'a'), ('2026-11-05 10:00:00', 'error', 'b'),
    ('2026-12-05 10:00:00', 'info', 'c');

SELECT partition, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active
GROUP BY partition
ORDER BY partition;

ALTER TABLE logs DROP PARTITION 202610;
SELECT count() AS rows FROM logs;
```

```text
┌─partition─┬─rows─┐
│ 202610    │    1 │
│ 202611    │    1 │
│ 202612    │    1 │
└───────────┴──────┘
┌─rows─┐
│    2 │
└──────┘
```

## When to use and when not

- ✅ Keeping logs for 90 days: monthly or daily partitions and TTL.
- ✅ Years of rarely read history: move to a cheap volume.
- ❌ A partition per customer or user.
- ❌ TTL as a deletion timer precise to the second.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | partitions, viewing and dropping them, delete TTL |
| [2. Advanced](advanced.en.md) | partition operations, TTL kinds, volumes and policies, object storage |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 09-partitioning-ttl-and-storage level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 09-partitioning-ttl-and-storage level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [MergeTree](../03-mergetree-and-primary-key/overview.en.md), [updates and deletes](../08-updates-deletes-and-engines/overview.en.md)
- Next: [10 · Query performance](../10-query-performance/overview.en.md)
- [Partitioning in PostgreSQL](../../../postgresql/modules/10-partitioning/overview.en.md)
- [Index lifecycle in OpenSearch](../../../opensearch/modules/08-index-lifecycle/overview.en.md): index rotation solves the same problem
- [Recipe: log analytics in ClickHouse](../../recipes/log-analytics/overview.en.md)
