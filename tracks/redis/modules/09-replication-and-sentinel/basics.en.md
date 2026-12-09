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
updated: 2026-12-09
---

# Replication and Sentinel: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Persistence](../06-persistence/overview.en.md) · **Time:** ~2 h

All outputs were obtained on Redis 8.12.2 (`redis:8`): a master and two replicas as containers in a separate Docker network (the addresses and names in your outputs will differ).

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

## Common beginner mistakes

- ❌ Writing to a replica with `replica-read-only no` → ✅ the writes are local and will vanish.
- ❌ Treating a replica as a backup → ✅ `FLUSHALL` replicates instantly; you need RDB and AOF.
- ❌ Expecting zero data loss → ✅ replication is asynchronous; look at `WAIT` and `min-replicas-to-write`.
- ❌ Reading from a replica what must be fresh → ✅ read from the master.
- ❌ A single Sentinel process → ✅ at least three, on different hosts.
- ❌ Hardcoding the master's address in the client → ✅ ask Sentinel.

## Related materials

- Back: [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md). Next: [advanced theory](advanced.en.md).
- [Kubernetes StatefulSet](../../../kubernetes/overview.en.md) for running replicas; [PostgreSQL](../../../postgresql/overview.en.md) — replication in a relational database.

## Sources

- [Redis replication](https://redis.io/docs/latest/operate/oss_and_stack/management/replication/)
- [High availability with Redis Sentinel](https://redis.io/docs/latest/operate/oss_and_stack/management/sentinel/)
- [`REPLICAOF`](https://redis.io/docs/latest/commands/replicaof/), [`ROLE`](https://redis.io/docs/latest/commands/role/), [`WAIT`](https://redis.io/docs/latest/commands/wait/)
