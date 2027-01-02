---
title: "ClickHouse basics"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 01-clickhouse-basics
part: 1
levels: [1, 2, 3, 4]
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# ClickHouse basics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

ClickHouse is a columnar DBMS for analytics. A table is stored by columns rather than rows, so a report over two fields out of a hundred reads only those two, and similar values stored together compress well. Queries are written in SQL and run in parallel over blocks of tens of thousands of rows. The module covers running the server, clients, creating tables, inserting and first reports, plus the things that work differently from a transactional database.

## Key ideas

- Columnar storage: you pay for the columns you read.
- A table has an engine; the usual choice is `MergeTree` with an `ORDER BY` sorting key.
- Data is inserted in batches: by default the server combines small inserts itself.
- The primary key speeds up reads but does not forbid duplicates.
- Access is over the native protocol (port 9000) or HTTP (port 8123).

## Minimal example

```sql
CREATE TABLE events
(
    ts      DateTime('UTC'),
    user_id UInt32,
    action  LowCardinality(String),
    ms      UInt32
)
ENGINE = MergeTree
ORDER BY (action, ts);

INSERT INTO events
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number,
       number % 1000,
       ['view', 'click', 'buy'][if(number % 20 = 0, 3, if(number % 4 = 0, 2, 1))],
       number % 500
FROM numbers(1000000);

SELECT action, count() AS events, uniqExact(user_id) AS users, round(avg(ms), 1) AS avg_ms
FROM events
GROUP BY action
ORDER BY events DESC;
```

```text
┌─action─┬─events─┬─users─┬─avg_ms─┐
│ view   │ 750000 │   750 │    250 │
│ click  │ 200000 │   200 │    250 │
│ buy    │  50000 │    50 │    240 │
└────────┴────────┴───────┴────────┘
```

## When to use and when not

- ✅ Aggregations over large volumes of events, logs, metrics.
- ✅ Data is mostly appended and rarely changed.
- ❌ Transactions, frequent changes of single rows, uniqueness constraints and foreign keys.
- ❌ Fetching one record by key as the main workload.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | columns, running it, clients, tables, first reports |
| [2. Advanced](advanced.en.md) | parameters, formats, batched inserts, system tables |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 01-clickhouse-basics level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 01-clickhouse-basics level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: SQL, see [PostgreSQL basics](../../../postgresql/modules/01-postgresql-basics/overview.en.md)
- Next: [02 · Data types and schema](../02-data-types-and-schema/overview.en.md)
- [Data storage in system design](../../../system-design/modules/04-data-storage/overview.en.md)
- [Memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md): why reading a column sequentially is fast
- [clickhouse-client — the ClickHouse command-line client](../../tools/clickhouse-client/overview.en.md)
- [clickhouse-connect — the Python ClickHouse client](../../libraries/clickhouse-connect/overview.en.md)
- [ClickHouse.Driver — the .NET ClickHouse client](../../libraries/clickhouse-driver-dotnet/overview.en.md)
