---
title: "Replication and sharding"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 11-replication-and-sharding
part: 3
levels: [1, 2, 3, 4]
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Replication and sharding

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

One ClickHouse server can do a lot, but it does not survive its own failure and one day runs out of capacity. **Replication** (`ReplicatedMergeTree`) keeps copies of a table on several servers, coordinated through **ClickHouse Keeper**. **Sharding** splits rows between servers, and a table with the `Distributed` engine lets you address them as one. The module builds a two-node cluster in Docker and shows both mechanisms live.

## Key ideas

- Replicas hold the same data; shards hold different data.
- Replication is set per table and accepts inserts on any replica.
- Keeper stores metadata and an action log, not the data itself.
- Replication is asynchronous: an acknowledged insert does not mean the copy already exists.
- `Distributed` stores no rows; it spreads queries and inserts over shards.
- Shard only when one server really is not enough.

## Minimal example

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.events ON CLUSTER learn_replicas (id UInt32, v String)
ENGINE = ReplicatedMergeTree ORDER BY id;

INSERT INTO shop.events VALUES (1, 'hello');
SYSTEM SYNC REPLICA ON CLUSTER learn_replicas shop.events;

SELECT * FROM remote('learn-ch2', shop.events);
```

```text
┌─id─┬─v─────┐
│  1 │ hello │
└────┴───────┘
```

## When to use and when not

- ✅ Availability through a node failure: at least two replicas and three Keeper nodes.
- ✅ Data or load does not fit one server: shards.
- ❌ Sharding a hundred gigabytes "to grow into".
- ❌ Treating replication as a backup: `DROP PARTITION` and bad data are replicated.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | a two-node setup, a replicated table, `ON CLUSTER`, `Distributed` |
| [2. Advanced](advanced.en.md) | Keeper, lag and quorum, the sharding key, distributed joins |
| [3. Expert](expert.en.md) | internals, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 11-replication-and-sharding level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 11-replication-and-sharding level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [MergeTree](../03-mergetree-and-primary-key/overview.en.md), [loading data](../05-inserting-data/overview.en.md)
- Next: [12 · Operations and security](../12-operations-and-security/overview.en.md)
- [Replication in PostgreSQL](../../../postgresql/modules/11-replication/overview.en.md)
- [Replication and availability in Kafka](../../../kafka/modules/07-replication-and-availability/overview.en.md)
