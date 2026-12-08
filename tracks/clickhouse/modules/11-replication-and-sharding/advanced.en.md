---
title: "Replication and sharding: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Replication and sharding: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What Keeper does

**ClickHouse Keeper** is a coordination service based on the Raft algorithm and protocol-compatible with ZooKeeper. It holds the replica list, the log of "part inserted", "merge parts", "run mutation", block hashes for deduplication and the `ON CLUSTER` queue. The data itself replicas download from each other directly.

A quorum is required: two of three nodes must be up. Without Keeper replicated tables turn read-only.

## Replica lag

Replication is asynchronous. Here the first replica temporarily stops fetching parts while the insert goes to the second:

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.events ON CLUSTER learn_replicas (id UInt32, v String)
ENGINE = ReplicatedMergeTree ORDER BY id;

SYSTEM STOP FETCHES shop.events;
INSERT INTO FUNCTION remote('learn-ch2', shop.events) VALUES (4, 'd');
SELECT sleep(2) FORMAT Null;

SELECT count() AS visible_here FROM shop.events;
SELECT queue_size > 0 AS has_queue, absolute_delay > 0 AS is_late
FROM system.replicas
WHERE database = 'shop' AND table = 'events';

SYSTEM START FETCHES shop.events;
SYSTEM SYNC REPLICA shop.events;
SELECT count() AS visible_here FROM shop.events;
```

```text
┌─visible_here─┐
│            0 │
└──────────────┘
┌─has_queue─┬─is_late─┐
│         1 │       1 │
└───────────┴─────────┘
┌─visible_here─┐
│            1 │
└──────────────┘
```

Watch lag in `system.replicas` (`queue_size`, `absolute_delay`, `is_readonly`). By default `Distributed` does not send a query to a replica lagging more than `max_replica_delay_for_distributed_queries` (300 s) while a fresher one exists.

## Quorum inserts

`insert_quorum = 2` acknowledges an insert only when the part is on two replicas. If this is not confirmed within `insert_quorum_timeout`, the client gets "status unknown" although the rows are already on the first replica:

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP TABLE IF EXISTS default.demo_quorum ON CLUSTER learn_replicas SYNC")
client.command("CREATE TABLE default.demo_quorum ON CLUSTER learn_replicas (x UInt8) "
               "ENGINE = ReplicatedMergeTree ORDER BY x")
client.command("SYSTEM STOP FETCHES ON CLUSTER learn_replicas default.demo_quorum")
try:
    client.command("INSERT INTO default.demo_quorum VALUES (1)",
                   settings={"insert_quorum": 2, "insert_quorum_timeout": 2000})
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
print("rows on the first replica:", client.command("SELECT count() FROM default.demo_quorum"))
client.command("SYSTEM START FETCHES ON CLUSTER learn_replicas default.demo_quorum")
```

```text
UNKNOWN_STATUS_OF_INSERT
rows on the first replica: 1
```

The right reaction is to retry the same insert: deduplication prevents doubling the rows. If there are fewer live replicas than the quorum from the start, the insert is rejected at once with `TOO_FEW_LIVE_REPLICAS`.

## Inserting through Distributed

By default an insert into `Distributed` is asynchronous (`distributed_foreground_insert = 0`): the part for another shard is queued on the local disk and sent in the background.

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.visits ON CLUSTER learn_shards (id UInt32) ENGINE = MergeTree ORDER BY id;
CREATE TABLE shop.visits_all ON CLUSTER learn_shards AS shop.visits
ENGINE = Distributed(learn_shards, shop, visits, id);

SYSTEM STOP DISTRIBUTED SENDS shop.visits_all;
INSERT INTO shop.visits_all SELECT number FROM numbers(10);
SELECT count() AS visible FROM shop.visits_all;

SYSTEM START DISTRIBUTED SENDS shop.visits_all;
SYSTEM FLUSH DISTRIBUTED shop.visits_all;
SELECT count() AS visible FROM shop.visits_all;
```

```text
┌─visible─┐
│       5 │
└─────────┘
┌─visible─┐
│      10 │
└─────────┘
```

The client got a success while half of the rows sat in a queue. The queue is visible in `system.distribution_queue`. It is safer to insert straight into the local tables of the right shards or to enable `distributed_foreground_insert = 1`. For replicated shards set `internal_replication = true` in the cluster description: `Distributed` writes to one replica and replication does the copying.

## The sharding key

- Evenness: `rand()` or a hash of a high-cardinality column such as `cityHash64(user_id)`.
- Co-location: if joins and grouping are by `user_id`, shard both tables by it.
- Skew: one giant customer landing on one shard loads it alone.
- Changing the key later means moving the data: resharding does not happen by itself.

With `optimize_skip_unused_shards = 1` a query with a condition on the key goes only to the needed shard.

## Distributed subqueries and joins

A subquery on `Distributed` inside a distributed query would make every shard query all the others, so it is denied by default (`distributed_product_mode = deny`). `GLOBAL IN` and `GLOBAL JOIN` compute the right side once and send it to the shards.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
for name in ["demo_t", "demo_t_all"]:
    client.command(f"DROP TABLE IF EXISTS default.{name} ON CLUSTER learn_shards SYNC")
client.command("CREATE TABLE default.demo_t ON CLUSTER learn_shards (id UInt32) "
               "ENGINE = MergeTree ORDER BY id")
client.command("CREATE TABLE default.demo_t_all ON CLUSTER learn_shards AS default.demo_t "
               "ENGINE = Distributed(learn_shards, default, demo_t, id)")
client.command("INSERT INTO default.demo_t_all SELECT number FROM numbers(10)",
               settings={"distributed_foreground_insert": 1})

for word in ["IN", "GLOBAL IN"]:
    query = (f"SELECT count() FROM default.demo_t_all WHERE id {word} "
             "(SELECT id FROM default.demo_t_all WHERE id < 4)")
    try:
        print(word, client.query(query).result_rows[0][0])
    except Exception as error:
        print(word, re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
IN DISTRIBUTED_IN_JOIN_SUBQUERY_DENIED
GLOBAL IN 4
```

## Best practices

- Three Keeper nodes on separate machines with fast disks.
- At least two replicas of every shard in different failure zones.
- DDL always `ON CLUSTER` or through a `Replicated` database.
- Insert in big blocks and retry the same block on error.
- Watch `is_readonly`, `queue_size`, lag and the `Distributed` queue.
- Scale the server up first, shard later.

## Common mistakes

- One replica or no Keeper quorum in a "fault tolerant" cluster.
- Reading from another replica right after writing and expecting your row.
- `internal_replication = false` with replicated tables.
- Sharding by time: all writes go to one shard.

## Comparison with other tracks

| | Replicas | Shards |
|---|---|---|
| Data | identical | different |
| Gives | fault tolerance, reads | capacity, parallelism |
| Maintained by | `ReplicatedMergeTree` + Keeper | `Distributed` or the application |
| Adding a node | data is copied by itself | old rows do not move |

## Related materials

- Next: [expert theory](expert.en.md)
- [Replication and partitioning in system design](../../../system-design/modules/06-replication-and-partitioning/advanced.en.md)

## Sources

- [ClickHouse: Data replication](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replication)
- [ClickHouse: ClickHouse Keeper](https://clickhouse.com/docs/guides/sre/keeper/clickhouse-keeper)
- [ClickHouse: Distributed table engine](https://clickhouse.com/docs/engines/table-engines/special/distributed)
- [ClickHouse: IN operators, distributed subqueries](https://clickhouse.com/docs/sql-reference/operators/in)
- [ClickHouse: Replication and scaling examples](https://clickhouse.com/docs/architecture/introduction)
