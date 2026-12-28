---
title: "Redis Cluster"
lang: en
track: redis
kind: module
doc: overview
slug: 10-cluster
part: 2
levels: [1, 2, 3, 4]
tags: [redis, cluster, sharding, hash-slots, hash-tags, moved, ask, failover, resharding]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Redis Cluster

🌐 [Русский](overview.ru.md) · **English**

## In brief

Replication and Sentinel ([module 09](../09-replication-and-sentinel/overview.en.md)) protect against failure but scale neither volume nor writes: all data lives in one master. **Redis Cluster** divides the keyspace into **16384 hash slots** and hands them to several masters; each master can have replicas, and node failure is handled by the cluster itself without Sentinel. The client computes a key's slot and talks to the right node; if it guesses wrong, the node replies `MOVED` with the correct address. The price of scale is restrictions: multi-key commands work only if all keys are in one slot (**hash tags** help here), and there is only one database.

## Key ideas

- A key's slot is `CRC16(key) mod 16384`; each slot belongs to exactly one master. `CLUSTER KEYSLOT key` shows the slot.
- Nodes talk over the **cluster bus** (a port 10000 above the normal one) using a gossip protocol; there is no central coordinator.
- The redirect `MOVED slot address` says a slot has permanently moved; `ASK` says it is moving right now (for one request, after `ASKING`).
- Multi-key operations (`MSET`, transactions, scripts, `WATCH`) need one slot, otherwise `CROSSSLOT`. The hash tag in `{user:1}.name` and `{user:1}.email` puts the keys in one slot.
- A master that cannot see a majority of masters accepts no requests; losing slots without a replica puts the cluster into the `fail` state (by default).
- When a master fails, its replicas handle it: `PFAIL` → `FAIL` by the opinion of a majority of masters → replica election.
- Slots are moved between nodes (resharding): key by key via `ASK` or, since Redis 8.4, **atomically** with `CLUSTER MIGRATION IMPORT`.
- Only database `0` is available in Cluster; `SELECT 1` is an error.

## Minimal example

```text
$ redis-cli --cluster create 10.77.0.21:6379 10.77.0.22:6379 10.77.0.23:6379 \
    10.77.0.24:6379 10.77.0.25:6379 10.77.0.26:6379 --cluster-replicas 1 --cluster-yes
...
[OK] All 16384 slots covered.
> CLUSTER KEYSLOT foo
(integer) 12182
> SET foo 1
(error) MOVED 12182 10.77.0.23:6379
$ redis-cli -c SET foo 1        (-c: follow redirects)
OK
```

## When to use it and when not to

- ✅ The data does not fit one node's memory, or one node is not enough for writes.
- ✅ The load spreads by key, and operations usually touch one key or a group of keys sharing a hash tag.
- ✅ You need automatic failover without separate Sentinels.
- ❌ Many operations across different keys in one transaction or script: they need a common slot.
- ❌ You need several logical databases (`SELECT`): there is one in Cluster.
- ❌ The data is small: Cluster complicates operations; [replication with Sentinel](../09-replication-and-sentinel/overview.en.md) will do.
- ❌ One "hot" key: a slot is indivisible, and such a key loads a single node.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | slots, creating a cluster, `CLUSTER INFO`/`NODES`, `MOVED`, `-c`, `CROSSSLOT`, hash tags, fault tolerance |
| [2. Advanced](advanced.en.md) | the redis-py client, reads from replicas, adding a node and rebalancing, `ASK`, atomic slot migration, shard loss |
| [3. Expert](expert.en.md) | command and parameter reference, gossip and election internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn redis 10 level 5` |
| 6. Tests | not created yet — `/learn redis 10 level 6` |

## Related materials

- Prerequisites: [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md) (script keys in one slot).
- Next: [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [14 · Security and operations](../14-security-and-operations/overview.en.md).
- Elsewhere: [replication and partitioning in system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md); [Kafka partitions](../../../kafka/overview.en.md) as an analogue of data partitioning.
- [Partitioning and hashing](../../../distributed-systems/modules/12-partitioning-and-hashing/overview.en.md)
