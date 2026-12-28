---
title: "Replication and Sentinel: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 09-replication-and-sentinel
part: 2
tags: [redis, replication, replica, sentinel, failover, wait]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Replication and Sentinel: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [06 · Persistence](../06-persistence/overview.en.md) · **Time:** ~2 h

Addresses, names and offsets in the outputs will differ for the reader: a master and two replicas run as containers in a separate Docker network.

## What this module is about

The persistence from [module 06](../06-persistence/basics.en.md) keeps data after a restart but while the server is down the application is left without data. Copies on other servers solve both problems: they survive a machine failure and offload reads. The module shows how Redis copies data, what it threatens and how to automate switching over. By the end of the module the reader can:

- bring up a replica with `REPLICAOF` and check the state through `ROLE` and `INFO replication`;
- explain why replication is asynchronous and what `WAIT` does;
- tell a full synchronization from a partial one;
- describe what Sentinel does when the master fails.

## The model: an original and copyists

A **master (primary)** is the server that accepts writes. A **replica** is a copy server: it connects to the master, gets its data and then every write command and only reads itself. An analogy: a scribe writes a book and copyists repeat each line after them with a small delay. **Failover** is a switchover: one of the replicas becomes the new master when the old one is unavailable. **Sentinel** is a separate process that watches the master and carries out this switchover.

```mermaid
flowchart LR
  APP[application] -->|"writes"| M[(master)]
  M -->|"stream of writes"| R1[(replica 1)]
  M -->|"stream of writes"| R2[(replica 2)]
  APP -.->|"reads"| R1
  SN[Sentinel x3] -.->|"watch / failover"| M
  SN -.-> R1
  SN -.-> R2
  APP -.->|"where is the master?"| SN
```

## Why this matters

A single Redis server keeps data in memory. If it dies, access to the data is gone, and without persistence the data itself. A single server is also limited for reads: every request goes to one process. Replication solves both: data is copied to other servers, which take over in a failure and serve part of the reads.

## How to enable replication

A server becomes a replica with the `REPLICAOF` command (or the startup option `--replicaof host port`, or a `replicaof` line in the configuration):

```text
> REPLICAOF 10.77.0.10 6379
OK
```

Right after the command the replica connects to the master, receives all its data and then every write it makes. Any previous data on the replica is erased: it becomes a copy of the master. You return it to the master role with `REPLICAOF NO ONE`: the data stays, and the replica stops receiving writes.

```text
> REPLICAOF NO ONE
OK
```

## What you see on the master and the replica

The `ROLE` command shows a server's role briefly. On a master it is the list of connected replicas with their offsets, on a replica the master's address and the link state:

```text
# on the master
> ROLE
1) "master"
2) (integer) 151
3) 1) 1) "172.20.0.3"
      2) "6379"
      3) (integer) 114

# on the replica
> ROLE
1) "slave"
2) "learn-redis-m"
3) (integer) 6379
4) "connected"
5) (integer) 151
```

The number 151 is the **replication offset**: how many bytes of the write stream the master has sent and the replica has received. If the replica's offset equals the master's, it has fully caught up.

`INFO replication` gives details. The main master fields:

```text
role:master
connected_slaves:1
slave0:ip=172.20.0.3,port=6379,state=online,offset=50,lag=1,io-thread=0
master_repl_offset:50
repl_backlog_size:1048576
```

A replica in the list has the state `wait_bgsave` during the first synchronization and `online` once it is done. The main replica fields:

```text
role:slave
master_host:learn-redis-m
master_link_status:up
slave_repl_offset:50
slave_read_only:1
```

`master_link_status:up` means the link to the master works. If it says `down`, the replica lags and serves stale data.

## A read-only replica

By default a replica does not accept writes:

```text
> SET x 1
(error) READONLY You can't write against a read only replica.
```

This is a safeguard: a write on a replica would not reach the master and would diverge from it. The parameter `replica-read-only no` allows writing, but such writes are **local**: the master will not see them, and they vanish on the next synchronization.

```text
> CONFIG SET replica-read-only no
> SET x 1
OK
# on the master
> GET x
(nil)
```

The working scheme: writes go only to the master, reads can be spread across replicas, remembering that a replica may lag slightly.

## Replication is asynchronous

The master answers a write to the client **immediately**, without waiting for replicas, and forwards it afterwards. The consequence: if the master dies right after acknowledging a write, it may not have reached the replicas and is lost on switchover.

You can find out whether a write arrived with `WAIT numreplicas timeoutms`: it blocks the client until the given number of replicas have acknowledged all previous writes, and returns how many acknowledged.

```text
> SET a 1
OK
> WAIT 2 500
(integer) 2
```

If replicas are unreachable, `WAIT` returns fewer. In a check with frozen replicas:

```text
> SET b 2
OK
> WAIT 2 500
(integer) 0
```

`WAIT` does not make replication synchronous and does not roll the write back; it only reports the number of acknowledgements. More in the [advanced level](advanced.en.md#wait-and-protection-against-lost-writes).

## Full and partial synchronization

When a replica connects for the first time, the master takes an **RDB snapshot** ([module 06](../06-persistence/overview.en.md)), sends it and then sends the writes accumulated meanwhile. This is a **full resync**: it is expensive — the master forks and transfers the whole dataset.

If the link broke only briefly, a full synchronization is not needed. The master keeps a **replication backlog** (1 MB by default) — the most recent part of the stream. A returning replica reports the offset it reached, and the master sends what is missing from the backlog. This is a **partial resync** (PSYNC). If the replica fell behind by more than the backlog holds, a full one remains.

In a check the replica's connection to the master was forcibly closed (`CLIENT KILL TYPE replica`); afterwards the master's statistics (`INFO stats`) showed:

```text
sync_full:1
sync_partial_ok:1
```

There is one full synchronization (the first); the recovery after the break was partial.

## Sentinel: automatic failover

If the master dies, someone must pick a new one and tell the clients. Doing it by hand is slow. **Sentinel** is a separate process (`redis-sentinel`) that:

- **watches** the master and its replicas;
- when the master fails, together with the other Sentinels **decides** it is unreachable, **picks** the best replica and **promotes** it to master;
- **reconfigures** the remaining replicas to follow the new master;
- **tells clients** the address of the current master.

A client does not store the master's address: it asks Sentinel.

```text
> SENTINEL GET-MASTER-ADDR-BY-NAME mymaster
1) "10.77.0.10"
2) "6379"
```

After the master fails, the same question returns the address of the new one. In a check, Sentinel with a 3-second unreachability threshold replaced the stopped master with the replica `10.77.0.12` and told the others the new address; the address change was visible 2–4 seconds after the stop (the log and details are in the [advanced level](advanced.en.md#configuring-sentinel)).

Sentinel does not scale storage: there is still one master with the whole dataset in its memory. To spread data across nodes you need [Cluster](../10-cluster/overview.en.md).

## Which to choose

| You need | Use |
|---|---|
| A copy for backups and read offloading, manual switchover | replication |
| Automatic master switchover for a single dataset | replication + Sentinel |
| Data does not fit one node or writes must go to several nodes | [Cluster](../10-cluster/overview.en.md) |
| Data must not be lost on failure | `WAIT` + `min-replicas-to-write` and [persistence](../06-persistence/overview.en.md) |

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a copy for backup and read offloading | a replica | reading from the master |
| automatic switchover on failure of one data set | replicas + Sentinel | manual `REPLICAOF NO ONE` |
| data does not fit in the memory of one node | [Cluster](../10-cluster/basics.en.md) | replicas (hold a full copy) |
| acknowledged writes must not be lost | `WAIT` + `min-replicas-to-write`, but without a full guarantee | treating replication as synchronous |
| a read must see a fresh write | reading from the master | reading from a replica (it lags) |

Comparison with analogues: [PostgreSQL](../../../postgresql/modules/11-replication/overview.en.md) replication is similar: streaming, asynchronous by default, the replica only reads. Redis is simpler: there is no synchronous replication with a guarantee and `WAIT` only reports how many replicas received a write. Only [Cluster](../10-cluster/basics.en.md) scales writes.

## Try it yourself

1. Run `SET x 1` on a replica. What does Redis answer and why is it done?
2. On the master run `SET rep 1` and `WAIT 1 500`, then on the replica `GET rep`. What does each command return?
3. On the replica run `REPLICAOF NO ONE` and then `SET x 1`. What changed?

<details>
<summary>Answers</summary>

1. The answer is `READONLY You can't write against a read only replica.`: a write on a replica would not reach the master and the data would diverge.
2. `WAIT` returns `1` (the number of replicas that acknowledged the write) and `GET rep` on the replica returns `1`.
3. The server stops being a replica (`ROLE` shows `master`) and accepts writes: `SET` returns `OK`. The link with the former master is broken and the data diverge further.

</details>

## Common beginner mistakes

- ❌ Writing to a replica with `replica-read-only no` → ✅ the writes are local and will vanish.
- ❌ Treating a replica as a backup → ✅ `FLUSHALL` replicates instantly; you need RDB and AOF.
- ❌ Expecting zero data loss → ✅ replication is asynchronous; look at `WAIT` and `min-replicas-to-write`.
- ❌ Reading from a replica what must be fresh → ✅ read from the master.
- ❌ A single Sentinel process → ✅ at least three, on different hosts.
- ❌ Hardcoding the master's address in the client → ✅ ask Sentinel.

## Summary

- A replica gets all data of the master and then the stream of writes; by default it is read-only.
- Replication is asynchronous: an acknowledged write may not reach a replica if the master fails; `WAIT` only reports the number of replicas that acknowledged.
- A short link break is repaired by a partial synchronization from the backlog and a long one needs a full one with a new RDB snapshot.
- Sentinel watches the master, picks a new replica on failure and tells clients the master's address.
- Replication does not scale storage: each node holds a full copy of the data.

**Next:** what to do when data does not fit in one server — in [module 10](../10-cluster/basics.en.md).

## Related materials

- Back: [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md). Next: [advanced theory](advanced.en.md).
- [Kubernetes StatefulSet](../../../kubernetes/overview.en.md) for running replicas; [PostgreSQL](../../../postgresql/overview.en.md) — replication in a relational database.

## Sources

- [Redis replication](https://redis.io/docs/latest/operate/oss_and_stack/management/replication/)
- [High availability with Redis Sentinel](https://redis.io/docs/latest/operate/oss_and_stack/management/sentinel/)
- [`REPLICAOF`](https://redis.io/docs/latest/commands/replicaof/), [`ROLE`](https://redis.io/docs/latest/commands/role/), [`WAIT`](https://redis.io/docs/latest/commands/wait/)
