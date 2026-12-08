---
title: "Exercises: replication and sharding"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: replication and sharding

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Check replication both ways

**Task:** Create a replicated table, insert a row on each node and make sure both replicas see both rows.

**Expected result:**

```text
┌─first─┐
│ [1,2] │
└───────┘
┌─second─┐
│ [1,2]  │
└────────┘
```

<details><summary>Hint</summary>

`INSERT INTO FUNCTION remote(…)` and `SYSTEM SYNC REPLICA ON CLUSTER`.

</details>

<details><summary>Solution</summary>

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.both ON CLUSTER learn_replicas (id UInt8) ENGINE = ReplicatedMergeTree ORDER BY id;
INSERT INTO shop.both VALUES (1);
INSERT INTO FUNCTION remote('learn-ch2', shop.both) VALUES (2);
SYSTEM SYNC REPLICA ON CLUSTER learn_replicas shop.both;

SELECT groupArraySorted(10)(id) AS first FROM shop.both;
SELECT groupArraySorted(10)(id) AS second FROM remote('learn-ch2', shop.both);
```

```text
┌─first─┐
│ [1,2] │
└───────┘
┌─second─┐
│ [1,2]  │
└────────┘
```

There is no write leader: both replicas are equal.

</details>

## 2. 🟡 Evenness of a key

**Task:** Spread 10,000 events over two shards by a hash of the user and check that the skew is under 10%.

**Expected result:**

```text
┌─shards─┬─balanced─┐
│      2 │        1 │
└────────┴──────────┘
```

<details><summary>Hint</summary>

The key `cityHash64(user_id)`, counting by `_shard_num`.

</details>

<details><summary>Solution</summary>

```sql
SET distributed_ddl_output_mode = 'none';
CREATE TABLE shop.h ON CLUSTER learn_shards (user_id UInt32) ENGINE = MergeTree ORDER BY user_id;
CREATE TABLE shop.h_all ON CLUSTER learn_shards AS shop.h
ENGINE = Distributed(learn_shards, shop, h, cityHash64(user_id));

INSERT INTO shop.h_all SELECT number FROM numbers(10000) SETTINGS distributed_foreground_insert = 1;

SELECT count() AS shards, max(c) - min(c) < 1000 AS balanced
FROM (SELECT _shard_num, count() AS c FROM shop.h_all GROUP BY _shard_num);
```

```text
┌─shards─┬─balanced─┐
│      2 │        1 │
└────────┴──────────┘
```

Evenness by users does not guarantee evenness by volume: one big user still lands on one shard.

</details>

## 3. 🔴 Find a lagging replica

**Task:** Write a query showing the replica state of one table across the whole cluster.

**Expected result:**

```text
┌─replica_name─┬─is_readonly─┬─queue_size─┬─active_replicas─┐
│ ch1          │           0 │          0 │               2 │
│ ch2          │           0 │          0 │               2 │
└──────────────┴─────────────┴────────────┴─────────────────┘
```

<details><summary>Hint</summary>

`clusterAllReplicas('learn_replicas', system.replicas)`.

</details>

<details><summary>Solution</summary>

```sql
SET distributed_ddl_output_mode = 'none';
SYSTEM SYNC REPLICA ON CLUSTER learn_replicas shop.both;

SELECT replica_name, is_readonly, queue_size, active_replicas
FROM clusterAllReplicas('learn_replicas', system.replicas)
WHERE database = 'shop' AND table = 'both'
ORDER BY replica_name;
```

```text
┌─replica_name─┬─is_readonly─┬─queue_size─┬─active_replicas─┐
│ ch1          │           0 │          0 │               2 │
│ ch2          │           0 │          0 │               2 │
└──────────────┴─────────────┴────────────┴─────────────────┘
```

Monitoring should alert on `is_readonly = 1`, a growing queue and `active_replicas` below `total_replicas`.

</details>
