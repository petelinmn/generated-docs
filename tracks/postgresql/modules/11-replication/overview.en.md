---
title: "Replication"
lang: en
track: postgresql
kind: module
doc: overview
slug: 11-replication
part: 3
levels: [1, 2, 3, 4]
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Replication

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Replication keeps a copy of PostgreSQL data on other servers by shipping the WAL. Physical replication copies the whole cluster, logical replication copies selected tables.

## Key ideas

- WAL is written before data and can be replayed elsewhere.
- A physical standby is read-only.
- Replication is asynchronous by default; synchronous waits for confirmation and can stop writes.
- A slot retains WAL and can fill the disk.
- Logical replication carries no DDL or sequences.
- There is no automatic failover in core.
- A replica does not replace a backup.

## Minimal example

On the primary:

```sql
SELECT application_name, state, sync_state FROM pg_stat_replication;
```

## When to use and when not

- ✅ A hot standby, read offloading, low-downtime moves between versions.
- ❌ As a substitute for backups.
- ❌ To scale writes: all writes go to one primary.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | WAL, the lab, the first standby |
| [2. Advanced](advanced.en.md) | lag, synchronous mode, slots, logical replication, failover |
| [3. Expert](expert.en.md) | reference, conflicts, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql 11-replication level 5` |
| 6. Tests | not created yet — `/learn postgresql 11-replication level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [01 · Basics](../01-postgresql-basics/overview.en.md), [06 · Transactions](../06-transactions/overview.en.md)
- Next: the following module of the [PostgreSQL roadmap](../../overview.en.md)
- The same idea in other tracks: [system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md), [Kafka](../../../kafka/modules/07-replication-and-availability/overview.en.md), [RabbitMQ](../../../rabbitmq/modules/08-clustering/overview.en.md)
- [PostgreSQL backups](../12-backups-and-recovery/overview.en.md)
- [MSSQL: high availability](../../../mssql/modules/11-high-availability/overview.en.md)
- Replication and sharding in ClickHouse: [Replication and sharding](../../../clickhouse/modules/11-replication-and-sharding/overview.en.md)
- [Oracle: Data Guard](../../../oracle/modules/12-data-guard/overview.en.md)
