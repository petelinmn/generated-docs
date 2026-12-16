---
title: "Partitioning and sharding"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 12-partitioning-and-sharding
part: 3
levels: [1, 2, 3, 4]
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Partitioning and sharding

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Data is divided into parts: partitioning — inside one database (partition pruning, fast removal of periods), sharding — across servers. Strategies: range (order, but hotspots), hash (even load), consistent hashing with virtual nodes (adding a node moves ~1/N of keys instead of ~80%). A query without the shard key goes by scatter–gather.

## Key ideas

- Partitioning: pruning reads one partition of four.
- A unique key of a partitioned table includes the partition columns.
- `DETACH PARTITION` — fast removal of a period instead of `DELETE`.
- Range sharding: a hotspot (10,000 writes on one shard); hash — evenly.
- `hash mod N` moves 79.7% of keys going 4→5 nodes; the ring — 19.4%.
- Virtual nodes even out the load: 4.40 → 1.05.
- A query by key — one shard, without a key — all (scatter–gather).

## Minimal example

```sql
CREATE TABLE events (id bigint, ts date NOT NULL) PARTITION BY RANGE (ts);
CREATE TABLE events_2024_01 PARTITION OF events FOR VALUES FROM ('2024-01-01') TO ('2024-02-01');
EXPLAIN (COSTS OFF) SELECT count(*) FROM events WHERE ts = '2024-01-10';
```

```text
                QUERY PLAN
-------------------------------------------
 Aggregate
   ->  Seq Scan on events_2024_01 events
         Filter: (ts = '2024-01-10'::date)
(3 rows)
```

## When to use and when not to

- ✅ To split a large table, quickly drop old periods and speed up queries by the key.
- ✅ When choosing a shard key and a data placement strategy.
- ❌ As a guide to Citus, Vitess or Cassandra: they come from documentation and are marked.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | PostgreSQL partitions (range, hash, default), pruning, `ATTACH`/`DETACH`, constraints |
| [2. Advanced](advanced.en.md) | sharding strategies, hotspots, consistent hashing, virtual nodes, `postgres_fdw`, scatter–gather |
| [3. Expert](expert.en.md) | partition-wise joins and aggregates, secondary indexes, rebalancing, system comparison, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: replication](../11-replication/overview.en.md)
- [Next module: distributed transactions](../13-distributed-transactions/overview.en.md)
- [B-tree](../02-btree/overview.en.md)
- [Columnar storage](../10-columnar-storage/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Kafka (topic partitions)](../../../kafka/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Partitioning and hashing](../../../distributed-systems/modules/12-partitioning-and-hashing/overview.en.md)
- [Oracle: partitioning](../../../oracle/modules/08-partitioning/overview.en.md)
