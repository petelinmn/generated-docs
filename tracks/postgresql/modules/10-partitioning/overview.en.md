---
title: "Partitioning"
lang: en
track: postgresql
kind: module
doc: overview
slug: 10-partitioning
part: 3
levels: [1, 2, 3, 4]
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Partitioning

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Partitioning splits one logical table into several physical ones on a single server. The application works with the parent, PostgreSQL routes rows into partitions and skips the ones a query does not need. The main benefit is for very large tables: partition pruning and cheap removal of old data.

## Key ideas

- Methods: `RANGE`, `LIST`, `HASH`; in a range `FROM` is inclusive and `TO` exclusive.
- Without a matching partition an insert fails, so create partitions ahead of time.
- Pruning works from conditions on the partition key itself.
- `PRIMARY KEY` and `UNIQUE` must include the partition key.
- Old data is removed as a whole partition: `DROP` or `DETACH`.
- Operations take different locks: `ATTACH` and `DETACH CONCURRENTLY` are gentler under load.
- Autovacuum does not `ANALYZE` the parent.

## Minimal example

```sql
CREATE TABLE logs (at date NOT NULL, msg text) PARTITION BY RANGE (at);
CREATE TABLE logs_2026 PARTITION OF logs FOR VALUES FROM ('2026-01-01') TO ('2027-01-01');
INSERT INTO logs VALUES ('2026-06-01', 'hello');
SELECT tableoid::regclass AS partition, msg FROM logs;
```

```text
 partition | msg
-----------+-------
 logs_2026 | hello
```

## When to use and when not

- ✅ A very large table, time-based data, removal in chunks.
- ✅ Queries almost always filter by the key.
- ❌ A small table for which an index is enough.
- ❌ You need uniqueness on columns without the partition key.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the first partitioned table, pruning, keys, removing data |
| [2. Advanced](advanced.en.md) | `LIST`, `HASH`, `DEFAULT`, `ATTACH`, `DETACH`, indexes, statistics |
| [3. Expert](expert.en.md) | reference, locks, inheritance, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql 10-partitioning level 5` |
| 6. Tests | not created yet — `/learn postgresql 10-partitioning level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [03 · DDL](../03-data-modeling-ddl/overview.en.md), [05 · Indexes](../05-indexes/overview.en.md), [09 · EXPLAIN](../09-performance-explain/overview.en.md)
- Next: the following module of the [PostgreSQL roadmap](../../overview.en.md)
- The same idea in other tracks: [replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md), [Kafka topics and retention](../../../kafka/modules/04-topics-and-retention/overview.en.md), [OpenSearch shards](../../../opensearch/modules/07-cluster-and-shards/overview.en.md)
- [MSSQL: partitioning](../../../mssql/modules/10-partitioning/overview.en.md)
- Partitions and TTL in ClickHouse: [Partitions, TTL and storage](../../../clickhouse/modules/09-partitioning-ttl-and-storage/overview.en.md)
- [Oracle: partitioning](../../../oracle/modules/08-partitioning/overview.en.md)
