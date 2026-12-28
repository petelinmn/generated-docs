---
title: "Replication and Sentinel"
lang: en
track: redis
kind: module
doc: overview
slug: 09-replication-and-sentinel
part: 2
levels: [1, 2, 3, 4]
tags: [redis, replication, sentinel, failover, high-availability, psync, wait, replica]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Replication and Sentinel

🌐 [Русский](overview.ru.md) · **English**

## In brief

A single Redis instance is a single point of failure: if the server dies, the in-memory data and the service are gone. **Replication** keeps copies of the data on other servers: a **replica** connects to a **master**, receives its data and then the stream of all its writes. The copy serves reliability and read offloading. Redis replication is **asynchronous**: the master does not wait for replicas, and in a crash the latest writes may be lost. **Sentinel** is a set of separate processes that watch the master, pick a new one when it fails (**failover**) and tell clients where the master is now.

## Key ideas

- `REPLICAOF host port` turns a server into a replica; `REPLICAOF NO ONE` makes it a master again. `ROLE` and `INFO replication` show the state.
- A replica is **read-only** by default (`replica-read-only yes`): a write returns a `READONLY` error.
- The first connection is a **full synchronization** (an RDB snapshot plus the stream after it); a short disconnect is repaired by a **partial** one — from the master's **replication backlog**.
- Replication is **asynchronous**: `WAIT` and `min-replicas-to-write` shrink the data-loss window but do not remove it.
- Replicas can form a chain (a replica of a replica), and when a replica is promoted to master the others continue without a full resync (PSYNC2).
- **Sentinel** detects failure (SDOWN → ODOWN by quorum), elects a leader, promotes the best replica and reconfigures the rest; clients ask Sentinel for the master's address.
- Sentinel is not sharding: the data still has to fit one node (scaling writes is [Cluster, module 10](../10-cluster/overview.en.md)).

## Minimal example

```text
> REPLICAOF 10.77.0.10 6379          (on the replica)
OK
> ROLE
1) "slave"
2) "10.77.0.10"
3) (integer) 6379
4) "connected"
5) (integer) 151
> SET x 1
(error) READONLY You can't write against a read only replica.
```

## When to use it and when not to

- ✅ Replication — a copy for fast recovery, reads from replicas, backups without load on the master.
- ✅ Sentinel — automatic master switchover for a single dataset without manual intervention.
- ❌ Reading from replicas where freshness matters: a replica lags, and what you read may be stale.
- ❌ Replication instead of backup or persistence ([module 06](../06-persistence/overview.en.md)): an accidental `FLUSHALL` replicates instantly.
- ❌ A single Sentinel process: if it dies nobody can run a failover; you need at least three on different hosts.
- ❌ Expecting "zero data loss" from asynchronous replication.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | `REPLICAOF`, `ROLE`, `INFO replication`, read-only, asynchrony, full and partial synchronization, why Sentinel |
| [2. Advanced](advanced.en.md) | synchronization steps, backlog and disk or diskless transfer, `WAIT`, `min-replicas`, chains, promotion, Sentinel setup, the redis-py client |
| [3. Expert](expert.en.md) | command and parameter reference, PSYNC and Sentinel internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn redis 09 level 5` |
| 6. Tests | not created yet — `/learn redis 09 level 6` |

## Related materials

- Prerequisites: [06 · Persistence](../06-persistence/overview.en.md) (RDB is used during synchronization); [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md) (`PUBLISH` is replicated).
- Next: [10 · Cluster](../10-cluster/overview.en.md) (sharding with replicas); [14 · Security and operations](../14-security-and-operations/overview.en.md).
- Elsewhere: [Kubernetes StatefulSet](../../../kubernetes/overview.en.md) for running replicas; [PostgreSQL](../../../postgresql/overview.en.md) — replication in a relational database.
- [CRDT and conflict resolution](../../../distributed-systems/modules/11-crdt/overview.en.md)
