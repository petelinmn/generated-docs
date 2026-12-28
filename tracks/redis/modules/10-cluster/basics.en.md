---
title: "Redis Cluster: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 10-cluster
part: 2
tags: [redis, cluster, sharding, hash-slots, hash-tags, moved, crossslot]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Redis Cluster: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md) · **Time:** ~2 h

Addresses in the outputs will differ for the reader: six nodes (three masters and three replicas) run as containers in a separate Docker network.

## What this module is about

The replication from [module 09](../09-replication-and-sentinel/basics.en.md) stores a full copy of the data on every node, so the volume and the write rate are limited by one server. Redis Cluster splits data among several masters. The module explains how keys are distributed over slots, how a client finds the right node and what limitations appear. By the end of the module the reader can:

- compute the slot of a key with `CLUSTER KEYSLOT` and say whose it is;
- read `CLUSTER INFO` and `CLUSTER NODES`;
- understand the `MOVED` and `CROSSSLOT` replies;
- group keys with hash tags and describe the behavior of the cluster on a node failure.

## The model: a card catalog of 16384 drawers

**Sharding** is splitting data between servers where each stores its own part. In Redis Cluster the key space is divided into **16384 slots**; the slot of a key is `CRC16(key) mod 16384`. An analogy: a library with 16384 catalog drawers distributed among three librarians; to find a card one computes the drawer number from the title and goes to whoever holds it. Each master owns a range of slots and has replicas from [module 09](../09-replication-and-sentinel/basics.en.md). Nodes exchange state over the **cluster bus** on a separate port.

```mermaid
flowchart LR
  C[client] -->|"foo -> slot 12182"| M3
  subgraph cluster
    M1[master 1: slots 0-5460] --- R1[replica]
    M2[master 2: slots 5461-10922] --- R2[replica]
    M3[master 3: slots 10923-16383] --- R3[replica]
  end
  C -.->|"wrong node: MOVED 12182 host:port"| M1
```

## Why this matters

Replication copies all the data to every node, so volume is limited by one server's memory and writes go to a single master. When that is not enough, the data must be **divided** (sharded): each master stores its part. Redis Cluster does this built in: it spreads keys over masters, knows who owns what, switches replicas on failure by itself and tells clients where to go.

## Slots and keys

The keyspace is divided into **16384 slots**. A key's slot is `CRC16(key) mod 16384`; the `CLUSTER KEYSLOT` command shows it:

```text
> CLUSTER KEYSLOT foo
(integer) 12182
> CLUSTER KEYSLOT bar
(integer) 5061
> CLUSTER KEYSLOT user:1
(integer) 10778
```

Each slot belongs to exactly one master. With three masters the slots split roughly evenly: `0–5460`, `5461–10922`, `10923–16383`. A key goes to the master that owns its slot. A slot is the unit of moving data between nodes and the unit of fault tolerance: replication and failover work on whole masters.

## How to create a cluster

Nodes are started with `cluster-enabled yes`, then joined with `redis-cli --cluster create`, giving the addresses of all nodes and the number of replicas per master:

```text
$ redis-server --port 6379 --cluster-enabled yes --cluster-node-timeout 3000 ...
$ redis-cli --cluster create 10.77.0.21:6379 10.77.0.22:6379 10.77.0.23:6379 \
    10.77.0.24:6379 10.77.0.25:6379 10.77.0.26:6379 --cluster-replicas 1 --cluster-yes
...
M: 0d885be6... 10.77.0.21:6379
   slots:[0-5460] (5461 slots) master
M: d0466727... 10.77.0.22:6379
   slots:[5461-10922] (5462 slots) master
M: 1abc0c09... 10.77.0.23:6379
   slots:[10923-16383] (5461 slots) master
S: 2d473ebb... 10.77.0.24:6379
   replicates 1abc0c09...
...
[OK] All nodes agree about slots configuration.
[OK] All 16384 slots covered.
```

From six nodes `redis-cli` made three masters and three replicas and divided the slots. The minimal cluster is three masters; fewer will not do, because a master's failure is decided by a vote of masters (details in the [expert level](expert.en.md#internals)).

> **Important.** In Redis 8.12 a node with `cluster-enabled yes` does not start until `cluster-bus-port-protected-mode no` is set (or `tls-cluster yes` is enabled): otherwise the cluster bus port would remain unauthenticated. In a closed network (for example, the lab's Docker network) use `--cluster-bus-port-protected-mode no`; details are in the [gotchas](expert.en.md#1-a-node-does-not-start-because-of-the-cluster-bus-port).

## What the cluster shows

`CLUSTER INFO` is the cluster's state:

```text
> CLUSTER INFO
cluster_state:ok
cluster_slots_assigned:16384
cluster_slots_ok:16384
cluster_slots_pfail:0
cluster_slots_fail:0
cluster_known_nodes:6
cluster_size:3
cluster_current_epoch:6
cluster_my_epoch:1
```

`cluster_state:ok` means all slots are covered by working masters; `cluster_size` is the number of masters with slots. `CLUSTER NODES` is the node list:

```text
10.77.0.26:6379@16379 slave d04667270bbde02b... 0 1796795097524 2 connected
10.77.0.21:6379@16379 myself,master - 0 0 1 connected 0-5460
10.77.0.23:6379@16379 master - 0 1796795097524 3 connected 10923-16383
10.77.0.24:6379@16379 slave 1abc0c0929d9de65... 0 1796795097022 3 connected
```

For each node: the address (`@16379` is the cluster bus port, 10000 higher), the role, for a replica the ID of its master, the link state and a master's slots. `CLUSTER SHARDS` shows the same grouped by shard (a master and its replicas).

## The `MOVED` redirect

If you send a command to the wrong node, it does not proxy it but tells you where to go:

```text
> SET foo 1
(error) MOVED 12182 10.77.0.23:6379
```

The reply means: slot 12182 belongs to the node `10.77.0.23:6379`; **remember this** and go there. `redis-cli -c` (cluster mode) follows redirects by itself:

```text
$ redis-cli -c SET foo 1
OK
```

Cluster client libraries keep a "slot → node" map and go to the right node at once, updating the map on `MOVED`; cluster clients are covered at the [advanced level](advanced.en.md#the-redis-py-client).

## Several keys and hash tags

A command over several keys works only if they are all in **one slot**. Otherwise the node replies `CROSSSLOT`:

```text
> MSET a 1 b 2
(error) CROSSSLOT Keys in request don't hash to the same slot
```

The same holds for transactions, `WATCH` and scripts. To put related keys in one slot you use a **hash tag**: if a key name has curly braces, only what is inside the first `{}` is used for the slot.

```text
> CLUSTER KEYSLOT {user:1}.name
(integer) 10778
> CLUSTER KEYSLOT {user:1}.email
(integer) 10778
> MSET {u}.a 1 {u}.b 2
OK
> MGET {u}.a {u}.b
1) "1"
2) "2"
```

The keys `{user:1}.name` and `{user:1}.email` give the same slot as `user:1`. The more groups of keys share a tag, the more uneven the load: a tag that is too broad (for example `{all}`) puts everything into one slot and defeats the point of the cluster.

Only database `0` is available in Cluster:

```text
> SELECT 1
(error) ERR SELECT is not allowed in cluster mode
```

## Fault tolerance

The cluster watches the masters itself. In a check, the master owning slots `5461–10922` was stopped (`cluster-node-timeout 3000`); its replica took the master's place after about five seconds:

```text
t=3s: ... master,fail?
t=4s: ... master,fail
t=5s: 10.77.0.26:6379 master ...
```

The `fail?` mark (suspicion) turned into `fail` (confirmed failure), and the replica became master. Clients with an updated node map carried on working.

If a **whole shard** disappears (a master and all its replicas), its slots are left without an owner. By default (`cluster-require-full-coverage yes`) the cluster goes into the `fail` state and answers every request with an error:

```text
> CLUSTER INFO
cluster_state:fail
cluster_slots_ok:10923
cluster_slots_fail:5461
> SET foo 1
(error) CLUSTERDOWN The cluster is down
```

So every master should have at least one replica, preferably on another host.

## Which to choose

| You need | Use |
|---|---|
| The data fits one node, you need fault tolerance | replication + [Sentinel](../09-replication-and-sentinel/overview.en.md) |
| The data or writes do not fit one node | Redis Cluster |
| Many multi-key operations, one database | replication + Sentinel |
| Splitting into shards in the application without Cluster | client-side sharding (harder, no automatic failover) |

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| data or writes do not fit in one node | Cluster | replicas and Sentinel |
| data fits in one node, fault tolerance is needed | replicas + Sentinel | Cluster (extra limitations) |
| many operations at once over unrelated keys | one node | Cluster (`CROSSSLOT`) |
| several databases (`SELECT`) are needed | one node | Cluster (database 0 only) |
| related keys must change together | a shared hash tag `{user:1}` | keys without a tag |

Comparison with analogues: Sharding in [MongoDB](../../../mongodb/overview.en.md) and [Kafka](../../../kafka/overview.en.md) (partitions) solves the same task; Redis distribution is rigid (slots by hash) and the client itself goes to the right node. Sharding in the application is simpler in design but moving data falls on the developer. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What is the slot of the key `foo` and which of three masters with an equal split owns it?
2. Run `MSET order:1 x order:2 y` in a cluster. What happens and how to fix it?
3. Are the slots of `user:1` and `{user:1}.name` the same? What does it give?

<details>
<summary>Answers</summary>

1. Slot 12182 (the calculation `CRC16(foo) mod 16384`, confirmed by `CLUSTER KEYSLOT foo`). With an equal split (0–5460, 5461–10922, 10923–16383) it belongs to the third master; the same answer is given by `MOVED 12182 10.77.0.23:6379`.
2. The key slots differ (14374 and 2117) so the reply is `CROSSSLOT Keys in request don't hash to the same slot`. The fix: a shared hash tag such as `{order}:1` and `{order}:2`, or two separate commands.
3. Yes, both slots are 10778: only the part inside the curly braces is hashed. So keys with one tag can be changed by one command, transaction or script.

</details>

## Common beginner mistakes

- ❌ A cluster of two masters or without replicas → ✅ at least three masters and a replica for each.
- ❌ `MSET`/`MGET` over unrelated keys → ✅ a shared hash tag or separate commands.
- ❌ A hash tag that is too broad (`{app}`) → ✅ a tag per entity (`{user:1}`) so the load spreads.
- ❌ `SELECT 1` and working with several databases → ✅ one database, prefixes in keys.
- ❌ A client without cluster support → ✅ a cluster client or `-c` in `redis-cli`.
- ❌ Assuming `KEYS *` or `DBSIZE` sees the whole cluster → ✅ they work on one node.

## Summary

- Cluster divides the key space into 16384 slots; a key slot is `CRC16(key) mod 16384` and slots belong to masters.
- A node does not proxy a foreign slot: it replies `MOVED` with an address and the client remembers the slot map.
- Multi-key commands, transactions and scripts work only for keys of one slot; hash tags `{tag}` group keys.
- Only database `0` is available; `KEYS` and `DBSIZE` see one node.
- A master failure is healed by promoting a replica; losing a whole shard stops the cluster (`CLUSTERDOWN`) by default.

**Next:** data structures for approximate counting, geodata and bitmaps — in [module 11](../11-probabilistic-and-special-types/basics.en.md).

## Related materials

- Back: [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md). Next: [advanced theory](advanced.en.md).
- [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md) (keys in one slot); [replication and partitioning in system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md).

## Sources

- [Scale with Redis Cluster](https://redis.io/docs/latest/operate/oss_and_stack/management/scaling/)
- [Redis cluster specification](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/)
- [`CLUSTER KEYSLOT`](https://redis.io/docs/latest/commands/cluster-keyslot/), [`CLUSTER NODES`](https://redis.io/docs/latest/commands/cluster-nodes/), [`CLUSTER INFO`](https://redis.io/docs/latest/commands/cluster-info/)
