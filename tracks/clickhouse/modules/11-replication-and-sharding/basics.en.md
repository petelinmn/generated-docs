---
title: "Replication and sharding: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# Replication and sharding: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [MergeTree](../03-mergetree-and-primary-key/basics.en.md), Docker · **Time:** ~1 h

## What this module is about

One server from [module 01](../01-clickhouse-basics/basics.en.md) is limited by its disk and failure. The module explains how to make copies of data and spread data over servers. By the end of the module the reader can:

- tell a replica from a shard and know why Keeper is needed;
- create replicated tables with `ON CLUSTER`;
- build a `Distributed` table over shards.

## The model: two axes of scaling

A **replica** is a full copy of the data on another server: it gives fault tolerance and spreads reads. A **shard** is a part of the data: it gives capacity and speed. The analogy is a library: copies of one book in two buildings (replicas) and different volumes in different buildings (shards). Replicas agree on changes through **Keeper**, a coordination service (ClickHouse Keeper, compatible with ZooKeeper): it keeps a shared operation log and every replica applies it itself. A **cluster** in the configuration is a named list of nodes; `ON CLUSTER` runs DDL on all nodes of the list and a `Distributed` table assembles a query from shards.

```mermaid
flowchart LR
  subgraph S1[shard 1]
    A[replica 1] --- B[replica 2]
  end
  subgraph S2[shard 2]
    C[replica 1] --- D[replica 2]
  end
  K[(Keeper)] -.- S1
  K -.- S2
```

## Preparation

Docker and two ClickHouse 26.8 servers in a shared network are needed; the start commands and configuration files are in the section “The learning setup”. The `ON CLUSTER` queries in the examples run after `SET distributed_ddl_output_mode = 'none'`: the setting removes the per-node status table from the output. Stopping a server (`docker stop`) is safe only on a throwaway setup.

## The learning setup

Two servers in one Docker network. The first one also runs Keeper (embedded). Two "clusters" are described; they are just named node lists: `learn_shards` (two shards of one replica each) and `learn_replicas` (one shard of two replicas). That is enough for learning; in production Keeper is three separate nodes.

The `cluster.xml` file, on both nodes:

```xml
<clickhouse>
  <listen_host>0.0.0.0</listen_host>
  <zookeeper>
    <node><host>learn-ch</host><port>9181</port></node>
  </zookeeper>
  <distributed_ddl><path>/clickhouse/task_queue/ddl</path></distributed_ddl>
  <remote_servers>
    <learn_shards>
      <shard><replica><host>learn-ch</host><port>9000</port></replica></shard>
      <shard><replica><host>learn-ch2</host><port>9000</port></replica></shard>
    </learn_shards>
    <learn_replicas>
      <shard>
        <internal_replication>true</internal_replication>
        <replica><host>learn-ch</host><port>9000</port></replica>
        <replica><host>learn-ch2</host><port>9000</port></replica>
      </shard>
    </learn_replicas>
  </remote_servers>
</clickhouse>
```

`keeper.xml`, on the first node only:

```xml
<clickhouse>
  <keeper_server>
    <tcp_port>9181</tcp_port>
    <server_id>1</server_id>
    <log_storage_path>/var/lib/clickhouse/coordination/log</log_storage_path>
    <snapshot_storage_path>/var/lib/clickhouse/coordination/snapshots</snapshot_storage_path>
    <raft_configuration>
      <server><id>1</id><hostname>learn-ch</hostname><port>9234</port></server>
    </raft_configuration>
  </keeper_server>
</clickhouse>
```

`macros1.xml` and `macros2.xml` say who is who; they are substituted into replication paths:

```xml
<clickhouse><macros><shard>01</shard><replica>ch1</replica></macros></clickhouse>
```

```xml
<clickhouse><macros><shard>01</shard><replica>ch2</replica></macros></clickhouse>
```

```bash
docker network create learn-net
docker run -d --name learn-ch  --hostname learn-ch  --network learn-net \
  -p 127.0.0.1:8123:8123 -e CLICKHOUSE_SKIP_USER_SETUP=1 clickhouse:26.8
docker run -d --name learn-ch2 --hostname learn-ch2 --network learn-net \
  -e CLICKHOUSE_SKIP_USER_SETUP=1 clickhouse:26.8

docker cp cluster.xml learn-ch:/etc/clickhouse-server/config.d/
docker cp cluster.xml learn-ch2:/etc/clickhouse-server/config.d/
docker cp keeper.xml  learn-ch:/etc/clickhouse-server/config.d/
docker cp macros1.xml learn-ch:/etc/clickhouse-server/config.d/macros.xml
docker cp macros2.xml learn-ch2:/etc/clickhouse-server/config.d/macros.xml
docker restart learn-ch learn-ch2
```

An empty password and open access inside the network (`CLICKHOUSE_SKIP_USER_SETUP`) are acceptable only on a throwaway setup.

## A replicated table

`ON CLUSTER` runs DDL on every node of the list. `ReplicatedMergeTree` without arguments takes the Keeper path and replica name from the defaults. `SET distributed_ddl_output_mode = 'none'` only removes the per-node status table from the output.

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.events ON CLUSTER learn_replicas (id UInt32, v String)
ENGINE = ReplicatedMergeTree ORDER BY id;

INSERT INTO shop.events VALUES (1, 'a');
INSERT INTO shop.events VALUES (1, 'a');
SYSTEM SYNC REPLICA ON CLUSTER learn_replicas shop.events;

SELECT count() AS on_first FROM shop.events;
SELECT count() AS on_second FROM remote('learn-ch2', shop.events);

SELECT replica_name, total_replicas, active_replicas, queue_size
FROM system.replicas
WHERE database = 'shop' AND table = 'events';
```

```text
┌─on_first─┐
│        1 │
└──────────┘
┌─on_second─┐
│         1 │
└───────────┘
┌─replica_name─┬─total_replicas─┬─active_replicas─┬─queue_size─┐
│ ch1          │              2 │               2 │          0 │
└──────────────┴────────────────┴─────────────────┴────────────┘
```

Both replicas got the row, and the repeated identical insert was dropped: replicated tables deduplicate blocks. The `remote` function reads a table on another node.

## Shards and Distributed

Every shard gets an ordinary local table, with a `Distributed(cluster, database, table, sharding_key)` table on top.

```sql
SET distributed_ddl_output_mode = 'none';

CREATE TABLE shop.clicks ON CLUSTER learn_shards (user_id UInt32, n UInt32)
ENGINE = MergeTree ORDER BY user_id;

CREATE TABLE shop.clicks_all ON CLUSTER learn_shards AS shop.clicks
ENGINE = Distributed(learn_shards, shop, clicks, user_id);

INSERT INTO shop.clicks_all SELECT number, 1 FROM numbers(10)
SETTINGS distributed_foreground_insert = 1;

SELECT count() AS local_rows FROM shop.clicks;
SELECT count() AS all_rows FROM shop.clicks_all;

SELECT _shard_num AS shard, groupArraySorted(10)(user_id) AS users
FROM shop.clicks_all
GROUP BY shard
ORDER BY shard;
```

```text
┌─local_rows─┐
│          5 │
└────────────┘
┌─all_rows─┐
│       10 │
└──────────┘
┌─shard─┬─users───────┐
│     1 │ [0,2,4,6,8] │
│     2 │ [1,3,5,7,9] │
└───────┴─────────────┘
```

The rows are spread by the remainder of `user_id`: even ones on the first shard, odd ones on the second.

## Beginner mistakes

- Creating a table without `ON CLUSTER` and being surprised the second node lacks it.
- Confusing the local table with `Distributed`: the former sees only its shard.
- Using `MergeTree` instead of `ReplicatedMergeTree` and expecting copies.
- Running a single Keeper in production.

## A scenario: a replica failure and catching up

On the two-node cluster `learn_replicas` a replicated table is created, the second replica is stopped, three more rows are inserted into the first one and then the second one is started and catches up. The queries run on the node shown in the prompt (`ch1>` or `ch2>`), the Docker commands in an ordinary terminal (`$`).

```text
ch1> CREATE DATABASE shop ON CLUSTER learn_replicas;

ch1> CREATE TABLE shop.events ON CLUSTER learn_replicas (id UInt32, v String)
     ENGINE = ReplicatedMergeTree ORDER BY id;

ch1> INSERT INTO shop.events VALUES (1, 'a'), (2, 'b');

ch2> SYSTEM SYNC REPLICA shop.events;
ch2> SELECT hostName() AS node, count() AS rows FROM shop.events;
   ┌─node──────┬─rows─┐
1. │ learn-ch2 │    2 │
   └───────────┴──────┘

$ docker stop learn-chr2
learn-chr2

ch1> INSERT INTO shop.events VALUES (3, 'c'), (4, 'd'), (5, 'e');

ch1> SELECT replica_name, total_replicas, active_replicas, queue_size, inserts_in_queue
     FROM system.replicas WHERE database = 'shop' AND table = 'events';
   ┌─replica_name─┬─total_replicas─┬─active_replicas─┬─queue_size─┬─inserts_in_queue─┐
1. │ ch1          │              2 │               1 │          0 │                0 │
   └──────────────┴────────────────┴─────────────────┴────────────┴──────────────────┘

$ docker start learn-chr2
learn-chr2

ch2> SYSTEM SYNC REPLICA shop.events;
ch2> SELECT hostName() AS node, count() AS rows FROM shop.events;
   ┌─node──────┬─rows─┐
1. │ learn-ch2 │    5 │
   └───────────┴──────┘

ch1> SELECT replica_name, total_replicas, active_replicas, queue_size
     FROM system.replicas WHERE database = 'shop' AND table = 'events';
   ┌─replica_name─┬─total_replicas─┬─active_replicas─┬─queue_size─┐
1. │ ch1          │              2 │               2 │          0 │
   └──────────────┴────────────────┴─────────────────┴────────────┘
```

### Walkthrough

- The database and the table were created with one `ON CLUSTER` command on both nodes; the two rows inserted on `ch1` appeared on `ch2` after `SYSTEM SYNC REPLICA`.
- While `learn-chr2` is stopped the insert on `ch1` succeeds: the table is available while at least one replica is alive. `system.replicas` shows `total_replicas = 2` but `active_replicas = 1`: the server knows that the second replica does not answer.
- After `docker start` the second replica read the log from Keeper and downloaded the missing parts: `SYSTEM SYNC REPLICA` waited for it to finish and `ch2` has 5 rows. At the end `active_replicas = 2` and the queue is empty.
- Replicas do not copy data from each other on a schedule: the shared operation log lies in Keeper and every replica applies it itself. So Keeper is a critical dependency of the cluster.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| surviving a server failure | replicas (`ReplicatedMergeTree`) | one server |
| more data than fits on one server | shards and `Distributed` | vertical growth is not endless |
| a learning setup | one Keeper inside a server | one Keeper in production |
| cloud | a managed service | your own cluster without operating experience |
| small data | one server and backups | a cluster because it is fashionable |

Comparison with analogues: Replication in ClickHouse is asynchronous and multi-master: any replica accepts a write and the log in Keeper brings the others into line. In [PostgreSQL](../../../postgresql/overview.en.md) streaming replication has one primary for writes and read replicas. Data sharding in [MongoDB](../../../mongodb/overview.en.md) is built with `mongos` and a shard key; in ClickHouse it is a `Distributed` table and a distribution key. General notions of quorum and agreement are in the [distributed systems](../../../distributed-systems/overview.en.md) track.

## Try it yourself

1. What will `system.replicas` show if the second replica is stopped?
2. How does a replica differ from a shard?
3. What happens when the same block is inserted into a replicated table again?

<details>
<summary>Answers</summary>

1. `total_replicas = 2`, `active_replicas = 1` (scenario).
2. A replica is a copy of the same data, a shard is a part of the data (model).
3. The block is dropped: replicated tables deduplicate blocks (section “A replicated table”).

</details>

## Summary

- Replicas copy data for fault tolerance, shards split data for capacity.
- Keeper holds the shared operation log of replicas and is a critical dependency.
- `ON CLUSTER` runs DDL on all nodes of the cluster.
- A `Distributed` table assembles the data of shards and spreads inserts by a key.
- A returning replica catches up with the first one from the log.

**Next:** how to operate a server: users, privileges, backups and monitoring is in [module 12](../12-operations-and-security/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Docker networking](../../../docker/modules/05-networking/basics.en.md)

## Sources

- [ClickHouse: Data replication](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replication)
- [ClickHouse: Distributed table engine](https://clickhouse.com/docs/engines/table-engines/special/distributed)
- [ClickHouse: Distributed DDL (ON CLUSTER)](https://clickhouse.com/docs/sql-reference/distributed-ddl)
