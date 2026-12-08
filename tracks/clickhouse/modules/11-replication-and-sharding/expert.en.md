---
title: "Replication and sharding: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Replication and sharding: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

An insert into a replicated table: the replica writes the part to disk, then registers the part, the block hash and a log entry in Keeper in one transaction. The other replicas read the log, put a task into their queue and download the part. Merges are scheduled by a leader (every replica can be one) and executed by each replica on its own with a byte-identical result, or the finished part is downloaded.

A distributed query: the initiating node rewrites the query for the local tables, the shards filter and partially aggregate and return aggregate function **states**, and the initiator merges them. So `uniqExact` or `avg` over the cluster are correct, but `uniqExact` ships all values over the network.

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.clicks ON CLUSTER learn_shards (user_id UInt32, n UInt32)
ENGINE = MergeTree ORDER BY user_id;

CREATE TABLE shop.clicks_all ON CLUSTER learn_shards AS shop.clicks
ENGINE = Distributed(learn_shards, shop, clicks, user_id);

INSERT INTO shop.clicks_all SELECT number, 1 FROM numbers(10)
SETTINGS distributed_foreground_insert = 1;

SELECT * FROM (EXPLAIN SELECT count() FROM shop.clicks_all) FORMAT TSVRaw;
```

```text
Output: count()

MergingAggregated
│  Keys:
│  Aggregates: count()
│  Mode: memory-efficient
└──Union
   ├──MergingAggregated
   │  │  Keys:
   │  │  Aggregates: count()
   │  └──ReadFromPreparedSource (Optimized trivial count)
   └──ReadFromRemote (Read from remote replica)
```

`ON CLUSTER` puts a task into a queue in Keeper; every node executes it and reports its status. The client waits up to `distributed_ddl_task_timeout` (180 s); the task is not cancelled and will run on a late node afterwards.

## Reference

### Engines and objects

| Object | Meaning |
|---|---|
| `ReplicatedMergeTree('path', 'replica')` | a replicated table; the arguments may be omitted |
| `Replicated*MergeTree` | replicated variants of the whole family |
| `Distributed(cluster, db, table[, key[, policy]])` | an umbrella over shards |
| `CREATE DATABASE … ENGINE = Replicated(…)` | a database that replicates DDL itself |
| `remote()`, `cluster()`, `clusterAllReplicas()` | reaching nodes without a table |
| `{shard}`, `{replica}`, `{uuid}` | macros in paths |

### Settings

| Setting | Default | Meaning |
|---|---|---|
| `insert_quorum` | 0 | how many replicas must confirm |
| `insert_quorum_parallel` | 1 | allow parallel quorum inserts |
| `select_sequential_consistency` | 0 | read only quorum-confirmed data |
| `insert_deduplicate` | 1 | block deduplication |
| `replicated_deduplication_window` | 10000 | how many block hashes to remember |
| `distributed_foreground_insert` | 0 | synchronous insert into `Distributed` |
| `optimize_skip_unused_shards` | 0 | do not query needless shards |
| `skip_unavailable_shards` | 0 | do not fail on an unavailable shard |
| `distributed_product_mode` | `deny` | distributed subqueries |
| `prefer_localhost_replica` | 1 | prefer the local replica |
| `load_balancing` | `random` | replica choice |

`select_sequential_consistency` has no effect with parallel quorum: turn `insert_quorum_parallel` off first.

### Maintenance commands

| Command | Meaning |
|---|---|
| `SYSTEM SYNC REPLICA t` | wait for the queue to drain |
| `SYSTEM RESTART REPLICA t` | reread the state from Keeper |
| `SYSTEM RESTORE REPLICA t` | restore the metadata in Keeper |
| `SYSTEM DROP REPLICA 'name' FROM TABLE t` | remove the metadata of a dead replica |
| `SYSTEM STOP/START FETCHES, MERGES` | pause background actions |
| `SYSTEM FLUSH DISTRIBUTED t` | send the queue |

System tables: `system.replicas`, `system.replication_queue`, `system.clusters`, `system.macros`, `system.zookeeper`, `system.distributed_ddl_queue`, `system.distribution_queue`.

### Behavior when a node fails

Checked on the learning setup with the second container stopped (`docker stop learn-ch2`):

| Action on the first node | Result |
|---|---|
| an ordinary insert into a replicated table | succeeds, the copy appears when the node returns |
| an insert with `insert_quorum = 2` | `TOO_FEW_LIVE_REPLICAS` |
| a `SELECT` from `Distributed` over two shards | `ALL_CONNECTION_TRIES_FAILED` |
| the same with `skip_unavailable_shards = 1` | succeeds, but the result is incomplete |

## Gotchas

### A local subquery sees only its shard

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.clicks ON CLUSTER learn_shards (user_id UInt32, n UInt32)
ENGINE = MergeTree ORDER BY user_id;

CREATE TABLE shop.clicks_all ON CLUSTER learn_shards AS shop.clicks
ENGINE = Distributed(learn_shards, shop, clicks, user_id);

INSERT INTO shop.clicks_all SELECT number, 1 FROM numbers(10)
SETTINGS distributed_foreground_insert = 1;

CREATE TABLE shop.vip ON CLUSTER learn_shards (user_id UInt32) ENGINE = MergeTree ORDER BY user_id;
INSERT INTO shop.vip VALUES (1), (2), (3);

SELECT count() AS wrong FROM shop.clicks_all
WHERE user_id IN (SELECT user_id FROM shop.vip);

SELECT count() AS right FROM shop.clicks_all
WHERE user_id GLOBAL IN (SELECT user_id FROM shop.vip);
```

```text
┌─wrong─┐
│     1 │
└───────┘
┌─right─┐
│     3 │
└───────┘
```

The `vip` list was written to the first node only. A plain `IN` runs on every shard against its local table, and the second shard found nobody, with no error at all. A local subquery is right only when the data is co-located.

### A direct insert bypasses sharding

```sql
INSERT INTO shop.clicks VALUES (1, 1);

SELECT _shard_num AS shard, countIf(user_id = 1) AS copies_of_user_1
FROM shop.clicks_all
GROUP BY shard
ORDER BY shard;

SELECT count() AS found FROM shop.clicks_all WHERE user_id = 1
SETTINGS optimize_skip_unused_shards = 1;
```

```text
┌─shard─┬─copies_of_user_1─┐
│     1 │                1 │
│     2 │                1 │
└───────┴──────────────────┘
┌─found─┐
│     1 │
└───────┘
```

A row of user 1 landed on the first shard although the key puts that user on the second. A query that skips needless shards does not see it: the answer is 1 instead of 2.

### Mutations do not work through Distributed

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_local (x UInt8) ENGINE = MergeTree ORDER BY x")
client.command("CREATE OR REPLACE TABLE demo_dist AS demo_local "
               "ENGINE = Distributed(learn_shards, default, demo_local)")
try:
    client.command("ALTER TABLE demo_dist DELETE WHERE x = 1")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
NOT_IMPLEMENTED
```

Run the mutation on the local tables: `ALTER TABLE db.local ON CLUSTER … DELETE`.

### `ON CLUSTER` does not replicate data

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.plain ON CLUSTER learn_replicas (x UInt8) ENGINE = MergeTree ORDER BY x;
INSERT INTO shop.plain VALUES (1);

SELECT count() AS first FROM shop.plain;
SELECT count() AS second FROM remote('learn-ch2', shop.plain);
```

```text
┌─first─┐
│     1 │
└───────┘
┌─second─┐
│      0 │
└────────┘
```

Identical tables appeared on both nodes, but only a `Replicated…` engine copies rows.

## Trade-offs and alternatives

- A quorum write is safer, slower and fails more often during outages.
- `skip_unavailable_shards` keeps availability at the price of incomplete numbers.
- Every shard adds networking, operations and restrictions on joins.
- Managed cloud offerings separate storage from compute and remove manual sharding, but that is a different model and price.

## Interview questions

**1. How does a replica differ from a shard?**

<details><summary>Answer</summary>

A replica is a copy of the same data, a shard is a different portion.

</details>

**2. What is stored in Keeper?**

<details><summary>Answer</summary>

Replica metadata, action logs and queues, hashes of inserted blocks, DDL tasks. Not the data.

</details>

**3. Is replication synchronous?**

<details><summary>Answer</summary>

No; `insert_quorum` makes the insert wait for several replicas.

</details>

**4. What happens without Keeper?**

<details><summary>Answer</summary>

Reads work, inserts and changes of replicated tables do not: the tables are read-only.

</details>

**5. What do you do on `UNKNOWN_STATUS_OF_INSERT`?**

<details><summary>Answer</summary>

Retry the same block: deduplication protects against duplicates.

</details>

**6. What is `internal_replication` for?**

<details><summary>Answer</summary>

So that `Distributed` writes to one replica of a shard and does not conflict with replication.

</details>

**7. How do you choose a sharding key?**

<details><summary>Answer</summary>

Even distribution and co-location of the data that is joined and grouped.

</details>

**8. When is `GLOBAL` needed?**

<details><summary>Answer</summary>

When the right side of an `IN` or `JOIN` is not co-located with the left on the shards.

</details>

**9. What happens when you add a shard?**

<details><summary>Answer</summary>

New inserts go there too, old data stays where it is; redistributing is your job.

</details>

**10. Does replication replace a backup?**

<details><summary>Answer</summary>

No: a mistaken delete or corruption spreads to all replicas.

</details>

## Cheat sheet

| I want | How |
|---|---|
| Copies of a table | `ENGINE = ReplicatedMergeTree` + `ON CLUSTER` |
| Replica state | `system.replicas` |
| Catch a replica up | `SYSTEM SYNC REPLICA` |
| Two copies guaranteed | `insert_quorum = 2` |
| All shards as one table | `Distributed(cluster, db, table, key)` |
| A subquery over all data | `GLOBAL IN` / `GLOBAL JOIN` |
| The send queue | `system.distribution_queue` |

## Related materials

- [Quorums in Kafka](../../../kafka/modules/07-replication-and-availability/expert.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: Data replication](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replication)
- [ClickHouse: Distributed table engine](https://clickhouse.com/docs/engines/table-engines/special/distributed)
- [ClickHouse: ClickHouse Keeper](https://clickhouse.com/docs/guides/sre/keeper/clickhouse-keeper)
- [ClickHouse: Distributed DDL (ON CLUSTER)](https://clickhouse.com/docs/sql-reference/distributed-ddl)
- [ClickHouse: Replicated database engine](https://clickhouse.com/docs/engines/database-engines/replicated)
