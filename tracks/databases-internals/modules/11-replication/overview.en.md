---
title: "Replication"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 11-replication
part: 3
levels: [1, 2, 3, 4]
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Replication

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Replication keeps copies of data on several servers: the leader accepts writes and sends its log to followers. Asynchronous replication is fast but has lag and can lose acknowledged writes on failure; synchronous protects against loss at the cost of latency. Physical replication copies log bytes, logical replication — row changes. A switchover needs a new timeline and protection against split brain.

## Key ideas

- Leader–follower: writes to the leader, reads from any copy.
- Asynchronous replication: lag, broken read-your-writes and monotonicity.
- A leader failure with asynchronous replication lost 2 of 10 acknowledged writes; synchronous — 0.
- `remote_apply` waits for apply on the replica and hung while apply was paused; `on` did not.
- Physical — log bytes; logical — row changes, individual tables, another version.
- A replication slot keeps log until received; a forgotten slot accumulates log endlessly.
- Promoting a replica creates a new timeline; the old leader must be fenced off.

## Minimal example

```sql
-- on the primary
SELECT application_name, state, sync_state FROM pg_stat_replication;
```

```text
 application_name |   state   | sync_state
------------------+-----------+------------
 replica1         | streaming | async
(1 row)
```

## When to use and when not to

- ✅ To design availability and read scaling and to understand lag and the risk of data loss.
- ✅ When configuring and monitoring replicas, slots and switchover.
- ❌ As an instruction for automatic failover in production: Patroni and its kind were not run.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a model of a leader and replicas with lag, PostgreSQL physical replication, lag, synchronous and asynchronous, promotion |
| [2. Advanced](advanced.en.md) | data loss on failure, logical replication and decoding, slots, read anomalies |
| [3. Expert](expert.en.md) | log shipping internals, recovery conflicts, cascading replication, DBMS comparison, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: columnar storage](../10-columnar-storage/overview.en.md)
- [Next module: partitioning and sharding](../12-partitioning-and-sharding/overview.en.md)
- [WAL and recovery](../04-wal-and-recovery/overview.en.md)
- [Distributed transactions](../13-distributed-transactions/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
