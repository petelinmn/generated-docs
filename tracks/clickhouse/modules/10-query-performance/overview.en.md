---
title: "Query performance"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 10-query-performance
part: 3
levels: [1, 2, 3, 4]
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Query performance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A fast query in ClickHouse is one that reads little: few granules, few columns, few bytes. So optimization starts with measurement, not settings. The module shows where to get facts (`system.query_log`, `EXPLAIN`), how to reduce reading with the sorting key, `PREWHERE` and **data skipping indexes**, and what to do when a query runs out of memory.

## Key ideas

- Measure first: how many rows and bytes were read and how much memory was used.
- The main lever is the sorting key, then pre-aggregation.
- `PREWHERE` reads the condition columns first and the rest only where needed.
- A skipping index does not find rows; it lets granules go unread.
- It helps only when the values are clustered in the data.
- Query limits protect the server from costly mistakes.

## Minimal example

```sql
CREATE TABLE logs
(
    ts         DateTime('UTC'),
    service    LowCardinality(String),
    status     UInt16,
    request_id UInt64
)
ENGINE = MergeTree ORDER BY (service, ts);

INSERT INTO logs
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number,
       ['api', 'web', 'job', 'db'][number % 4 + 1],
       if(number BETWEEN 500000 AND 500100, 500, 200),
       cityHash64(number)
FROM numbers(1000000);

SELECT sum(rows) AS rows_to_read
FROM (EXPLAIN ESTIMATE SELECT sum(status) FROM logs WHERE service = 'api');

SELECT sum(rows) AS rows_to_read
FROM (EXPLAIN ESTIMATE SELECT sum(status) FROM logs WHERE request_id = cityHash64(toUInt64(42)));
```

```text
┌─rows_to_read─┐
│       253952 │
└──────────────┘
┌─rows_to_read─┐
│      1000000 │
└──────────────┘
```

## When to use and when not

- ✅ A query became slow or costly: measure and compare variants.
- ✅ Rare values clustered in time (errors, incidents): a skipping index.
- ❌ Adding indexes "just in case" to every column.
- ❌ Tuning settings without looking at what the query reads.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `system.query_log`, `EXPLAIN`, the sorting key, needless columns |
| [2. Advanced](advanced.en.md) | `PREWHERE`, skipping indexes, memory, limits, caches |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 10-query-performance level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 10-query-performance level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [the primary key](../03-mergetree-and-primary-key/overview.en.md), [queries and aggregations](../04-queries-and-aggregations/overview.en.md)
- Next: [11 · Replication and sharding](../11-replication-and-sharding/overview.en.md)
- [EXPLAIN in PostgreSQL](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Probabilistic structures](../../../algorithms/modules/15-probabilistic-structures/overview.en.md): the Bloom filter
- [Recipe: log analytics in ClickHouse](../../recipes/log-analytics/overview.en.md)
