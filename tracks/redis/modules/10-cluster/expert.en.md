---
title: "Redis Cluster: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 10-cluster
part: 2
tags: [redis, cluster, gossip, hash-slots, failover, epochs, atomic-slot-migration, crossslot, moved, ask]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Redis Cluster: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) unless stated otherwise.

## Reference

### `CLUSTER` and related commands

| Command | What it does |
|---|---|
| `CLUSTER INFO`, `NODES`, `SHARDS`, `SLOTS` | cluster and node state (`SLOTS` is a deprecated view, prefer `SHARDS`) |
| `CLUSTER MYID`, `MYSHARDID` | the node's ID and its shard's ID |
| `CLUSTER KEYSLOT key` | a key's slot |
| `CLUSTER COUNTKEYSINSLOT slot`, `GETKEYSINSLOT slot n` | the number of keys in a slot and the keys themselves |
| `CLUSTER MEET ip port` | invite a node into the cluster |
| `CLUSTER FORGET id` | remove a node from the table (on every node) |
| `CLUSTER REPLICATE id` | make the node a replica of another |
| `CLUSTER REPLICAS id` (`SLAVES`) | a master's replicas |
| `CLUSTER FAILOVER [FORCE\|TAKEOVER]` | manual failover, run on a replica |
| `CLUSTER ADDSLOTS`, `ADDSLOTSRANGE`, `DELSLOTS`, `DELSLOTSRANGE`, `FLUSHSLOTS` | assign and remove slots on this node |
| `CLUSTER SETSLOT slot IMPORTING\|MIGRATING\|NODE\|STABLE` | control a slot move |
| `CLUSTER MIGRATION IMPORT\|STATUS\|CANCEL` | atomic slot migration (since 8.4.0) |
| `CLUSTER SLOT-STATS` | per-slot statistics (since 8.2.0; memory accounting is enabled by the parameter `cluster-slot-stats-enabled` at startup) |
| `CLUSTER LINKS` | the cluster bus TCP links to other nodes |
| `CLUSTER RESET [HARD\|SOFT]`, `SAVECONFIG`, `SET-CONFIG-EPOCH`, `BUMPEPOCH`, `COUNT-FAILURE-REPORTS` | internal and debugging |
| `READONLY` / `READWRITE` | allow / forbid reads from a replica on the connection |
| `ASKING` | allow the next command for a slot in the `IMPORTING` state |

### Redirect replies and errors

| Reply | When |
|---|---|
| `MOVED slot address` | the slot belongs to another node; the map must be updated |
| `ASK slot address` | the slot is moving now and the key is no longer on this node; a one-off request with `ASKING` |
| `CROSSSLOT Keys in request don't hash to the same slot` | the command's keys are in different slots |
| `CLUSTERDOWN The cluster is down` | the cluster is in the `fail` state or the slot is not covered |
| `TRYAGAIN` | during a slot move some keys of a multi-key command are already moved and some not; retry later |
| `ERR SELECT is not allowed in cluster mode` | `SELECT` to a database other than 0 |

### Parameters (defaults from a run)

| Parameter | Default | Meaning |
|---|---|---|
| `cluster-enabled` | `no` | enable cluster mode |
| `cluster-config-file` | `nodes.conf` | the node's cluster state file |
| `cluster-node-timeout` | `15000` | milliseconds without contact after which a node is considered suspect |
| `cluster-port` | `0` | bus port (0 — server port + 10000) |
| `cluster-bus-port-protected-mode` | enabled | without `tls-cluster` the node will not start unless you turn it off |
| `cluster-require-full-coverage` | `yes` | when a slot is lost the whole cluster is unavailable |
| `cluster-allow-reads-when-down` | `no` | reads while the cluster is unavailable |
| `cluster-allow-pubsubshard-when-down` | `yes` | sharded Pub/Sub while the cluster is unavailable |
| `cluster-replica-validity-factor` | `10` | how long a replica may be detached and still take part in elections |
| `cluster-replica-no-failover` | `no` | the replica does not stand for master |
| `cluster-migration-barrier` | `1` | how many replicas must remain with a master for it to give a spare to another |
| `cluster-allow-replica-migration` | `yes` | automatic replica migration |
| `cluster-preferred-endpoint-type` | `ip` | how an address is announced in replies (`ip`, `hostname`, `unknown-endpoint`) |
| `cluster-announce-ip`, `-port`, `-bus-port`, `-hostname` | empty / `0` | addresses a node announces behind NAT |
| `cluster-slot-stats-enabled` | `no` | per-slot memory accounting; cannot be enabled at runtime (`CONFIG SET` replies `memory tracking cannot be enabled at runtime`) |
| `cluster-slot-migration-write-pause-timeout` | `10000` | milliseconds of write pause allowed during atomic migration |
| `cluster-slot-migration-handoff-max-lag-bytes` | `1048576` | tail of data allowed before handing a slot over |

### `redis-cli --cluster` subcommands

`create`, `check`, `fix`, `info`, `reshard`, `rebalance`, `add-node`, `del-node`, `call`, `set-timeout`, `import`, `backup`, `help`. `check` verifies slot consistency and coverage, `fix` repairs open slots after a failed move, `call` runs a command on all nodes.

## Internals

**Slots and tags.** A slot is `CRC16(key) mod 16384`. If a key has a `{` followed by a `}` with non-empty content between them, only that content is hashed (the first such occurrence). So `{user:1}.name` and `user:1` share a slot (10778), as the check showed.

**The cluster bus and gossip.** Every node listens on a second port (by default the server port + 10000, `@16379` in the `CLUSTER NODES` output) and constantly exchanges `PING`/`PONG` messages with others; they carry information about several randomly chosen nodes. This is how cluster state spreads without a central coordinator. From such messages nodes learn about new nodes, the slot configuration and failures.

**Failure detection.** A node that gets no reply to `PING` for longer than `cluster-node-timeout` marks another as `PFAIL` (suspicion, `fail?` in `CLUSTER NODES`). When a majority of **masters** report they consider the node unreachable, it gets `FAIL`, and that is broadcast to the whole cluster. This is why a cluster needs **at least three masters**: with two there is no majority when one fails.

**Replica election.** After a master's `FAIL`, its replicas ask the masters for votes. The replica with the largest replication offset has the shortest delay before asking. The one that collects votes from a majority of masters wins; it takes over the old master's slots and a new **configuration epoch**. Epochs resolve conflicts: when slot claims diverge, the node with the higher epoch wins. A replica detached from its master for longer than `cluster-node-timeout × cluster-replica-validity-factor` does not take part in elections.

**Replica migration.** If some master has no replicas while another has more than `cluster-migration-barrier`, a spare replica moves to the orphaned master (`cluster-allow-replica-migration`).

**The `nodes.conf` file.** A node saves the table of nodes, slots and epochs in `cluster-config-file` and rereads it on restart; that is why a returning node knows its role.

**Pub/Sub in a cluster.** An ordinary `PUBLISH` is broadcast over the bus to all nodes, while a sharded one (`SPUBLISH`, [module 08](../08-pubsub-and-streams/overview.en.md)) stays within the shard of the channel's slot.

**Atomic slot migration (8.4+).** The destination node starts a migration task with `CLUSTER MIGRATION IMPORT`; `CLUSTER MIGRATION STATUS ALL` shows its fields: `phase` (in the run: `incremental`), `snapshot_progress_perc` and `incremental_progress_perc` (progress of the slots snapshot transfer and of catching up on changes), `incremental_lag_bytes`, `write_pause_ms`, `state`, `retries`. The parameters `cluster-slot-migration-write-pause-timeout` and `cluster-slot-migration-handoff-max-lag-bytes` bound the write pause and the allowed tail when handing a slot over to the new owner.

> ⚠️ Verify: the exact sequence of atomic migration phases (snapshot, catch-up, write pause, switchover) and the meaning of the parameters `handoff-max-lag-bytes` and `write-pause-timeout` are described from the names of the `STATUS` fields and parameters, not from documentation; check the `CLUSTER MIGRATION` description before relying on it in operations.

## Gotchas

### 1. A node does not start because of the cluster bus port

In Redis 8.12 `cluster-bus-port-protected-mode` is enabled by default. A node with `cluster-enabled yes` and without `tls-cluster yes` does not start:

```text
*** FATAL CONFIG FILE ERROR (Redis 8.12.2) ***
cluster-bus-port-protected-mode is enabled but tls-cluster is disabled, which leaves the cluster bus port of this node unauthenticated: any host able to reach the port can join the cluster and speak the cluster protocol, and threaten the whole cluster. Either set 'tls-cluster yes', which makes every cluster bus peer present a certificate verified against your CA, or set 'cluster-bus-port-protected-mode no' to acknowledge that the cluster bus port is reachable by trusted hosts only, for instance because a firewall blocks it.
```

Enable TLS on the bus or, in a trusted network, explicitly confirm `cluster-bus-port-protected-mode no`.

### 2. All keys of a multi-key command must be in one slot

This applies not only to `MSET` but also to `WATCH`, `EVAL` and transactions:

```text
> MSET a 1 b 2
(error) CROSSSLOT Keys in request don't hash to the same slot
> WATCH a b
(error) CROSSSLOT Keys in request don't hash to the same slot
> EVAL "return 1" 2 a b
(error) CROSSSLOT Keys in request don't hash to the same slot
```

With a shared hash tag the same commands pass: `MSET {u}.a 1 {u}.b 2` — `OK`.

### 3. `MOVED` and `ASK` are different things

`MOVED` updates the slot map, `ASK` does not. A client that turned `ASK` into a permanent rule will send requests to the wrong node after the migration finishes, and a destination without `ASKING` answers `MOVED` back:

```text
> GET bar                    (destination without ASKING)
(error) MOVED 5061 10.77.0.21:6379
```

### 4. Losing a slot stops the whole cluster

With `cluster-require-full-coverage yes`, losing one shard turns the **whole** cluster into `cluster_state:fail`, and even keys of live slots answer `CLUSTERDOWN`:

```text
cluster_state:fail
cluster_slots_ok:10923
cluster_slots_fail:5461
> GET bar
(error) CLUSTERDOWN The cluster is down
```

### 5. Without full coverage clients are sent to a dead node

With `cluster-require-full-coverage no` live slots work, but a request for a key of the lost shard gets `MOVED` to an unreachable node, and the client hangs trying to connect.

### 6. `KEYS`, `DBSIZE`, `FLUSHALL` and `SCAN` act on one node

`DBSIZE` returns the key count of the node you are connected to. For all nodes use `redis-cli --cluster call` (in the run different nodes had 8, 9, 10 and 10 keys) or a client wrapper.

### 7. Reading from a replica without `READONLY` is redirected

```text
> GET foo                    (on a replica)
(error) MOVED 12182 10.77.0.23:6379
```

Only after `READONLY` does the replica answer reads of its own slots; it always redirects writes.

### 8. A hash tag is not free

A tag `{all}` for all keys gives one slot and one node under load. A slot divides only as a whole, so a "hot" slot cannot be fixed by adding nodes.

### 9. Only database 0

```text
> SELECT 1
(error) ERR SELECT is not allowed in cluster mode
```

Separate data with key prefixes, not databases.

## Trade-offs and alternatives

| | Replication + Sentinel | Cluster | Client-side sharding | A proxy over nodes |
|---|---|---|---|---|
| Scaling writes and volume | no | yes | yes | yes |
| Automatic failover | yes (Sentinel) | yes, built in | no | depends on the proxy |
| Multi-key operations | any | only within one slot | only on one node | depends on the proxy |
| Redistributing data | no | slots, online | manual, usually with downtime | depends on the proxy |
| Complexity | medium | high | high in the application | medium |

Cluster is the standard path for horizontally scaling Redis; it requires designing keys in advance. For data that fits one node, [replication with Sentinel](../09-replication-and-sentinel/overview.en.md) is simpler and more reliable.

## Interview questions

<details><summary>1. How does Redis Cluster distribute keys?</summary>

The keyspace is divided into 16384 slots; a key's slot is `CRC16(key) mod 16384`. Each slot belongs to exactly one master; hashing honors the hash tag `{...}`.

</details>

<details><summary>2. How does `MOVED` differ from `ASK`?</summary>

`MOVED` — the slot is permanently at another node, the client updates its map. `ASK` — the slot is moving now; the key is no longer here; one request must be sent to the destination with a preceding `ASKING`, and the map is not changed.

</details>

<details><summary>3. What are hash tags for?</summary>

To put related keys in one slot: that is the only way multi-key commands, transactions and scripts work. A tag per entity (`{user:1}`) keeps the load even; a shared tag (`{all}`) concentrates the load on one node.

</details>

<details><summary>4. What is `CROSSSLOT`?</summary>

An error of a multi-key command whose keys are in different slots.

</details>

<details><summary>5. How does the cluster detect a master's failure?</summary>

A node with no reply for longer than `cluster-node-timeout` is marked `PFAIL`; when a majority of masters agree it is unreachable, it gets `FAIL`, after which its replicas ask the masters for votes.

</details>

<details><summary>6. Why are at least three masters needed?</summary>

A failure is determined and a replica elected by a majority of masters. With two masters there is no majority after one fails.

</details>

<details><summary>7. What happens if a shard without replicas is lost?</summary>

With `cluster-require-full-coverage yes` the whole cluster is unavailable (`CLUSTERDOWN`). With `no` live slots work, while keys of the lost slots are unavailable.

</details>

<details><summary>8. How do you perform a planned master switchover?</summary>

`CLUSTER FAILOVER` on the replica: it and the master coordinate without losing writes and the roles swap. `FORCE` and `TAKEOVER` are for emergencies and carry risks.

</details>

<details><summary>9. How do you add a node and redistribute data?</summary>

`redis-cli --cluster add-node`, then `rebalance` or `reshard` move slots; in 8.4+ you can use the atomic `CLUSTER MIGRATION IMPORT`.

</details>

<details><summary>10. What is a configuration epoch?</summary>

A version number of the slot configuration. When claims diverge, the node with the higher epoch wins; a new epoch is issued on a replica election.

</details>

<details><summary>11. Can you read from replicas in Cluster?</summary>

Yes, after `READONLY` on the connection; the data may lag. A replica redirects writes to the master.

</details>

<details><summary>12. What limitations does Cluster have compared with a single node?</summary>

Multi-key operations, transactions and scripts only within one slot; one database; `KEYS` and `DBSIZE` act on one node; a cluster-aware client is required.

</details>

<details><summary>13. Why does a Redis 8.12 node refuse to start with `cluster-enabled yes`?</summary>

`cluster-bus-port-protected-mode` is enabled by default and requires `tls-cluster yes`; in a trusted network you turn it off explicitly.

</details>

## Cheat sheet

```text
redis-cli --cluster create host:port... --cluster-replicas 1 | check | fix | reshard | rebalance | add-node | del-node | call
CLUSTER INFO | NODES | SHARDS | KEYSLOT k | COUNTKEYSINSLOT s | GETKEYSINSLOT s n | MYID
CLUSTER FAILOVER [FORCE|TAKEOVER]   (on a replica)     READONLY / READWRITE     ASKING
CLUSTER SETSLOT s IMPORTING id | MIGRATING id | NODE id     MIGRATE host port key db timeout [KEYS k...]
CLUSTER MIGRATION IMPORT start end [...] | STATUS [ID id|ALL] | CANCEL ID id|ALL      (8.4+)
hash tag: {tag}.rest     slot = CRC16(key) mod 16384     MOVED = permanent, ASK = one-off
```

## Related materials

- Back: [advanced theory](advanced.en.md). Next: [11 · Probabilistic and special types](../11-probabilistic-and-special-types/overview.en.md).
- [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [15 · Internals](../15-internals/overview.en.md).
- [Replication and partitioning in system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md).

## Sources

- [Redis cluster specification](https://redis.io/docs/latest/operate/oss_and_stack/reference/cluster-spec/)
- [Scale with Redis Cluster](https://redis.io/docs/latest/operate/oss_and_stack/management/scaling/)
- [`CLUSTER MIGRATION`](https://redis.io/docs/latest/commands/cluster-migration/), [`CLUSTER FAILOVER`](https://redis.io/docs/latest/commands/cluster-failover/)
- `COMMAND DOCS` output, `CONFIG GET cluster-*` and runs on Redis 8.12.2
