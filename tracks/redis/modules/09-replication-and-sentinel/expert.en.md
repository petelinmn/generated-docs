---
title: "Replication and Sentinel: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 09-replication-and-sentinel
part: 2
tags: [redis, replication, sentinel, psync2, failover, split-brain, tilt, quorum, backlog]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Replication and Sentinel: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) unless stated otherwise.

## Reference

### Replication commands

| Command | What it does |
|---|---|
| `REPLICAOF host port` / `REPLICAOF NO ONE` | make a server a replica / a master (`SLAVEOF` is a deprecated synonym) |
| `ROLE` | role and state: for a master the list of replicas with offsets, for a replica the master's address, link state and offset |
| `INFO replication` | detailed replication state |
| `WAIT n ms` | wait for `n` replicas to acknowledge the client's previous writes (since 3.0.0) |
| `WAITAOF local replicas ms` | the same for AOF writes (since 7.2.0); does not work on a replica or when the master's AOF is off |
| `FAILOVER [TO host port [FORCE]] [ABORT] [TIMEOUT ms]` | coordinated switchover without losing writes (since 6.2.0) |
| `PSYNC`, `REPLCONF`, `SYNC` | internal commands of the replication protocol |
| `CLIENT KILL TYPE replica` | close replica connections (to check partial synchronization) |

### `INFO replication` fields

| Field | Meaning |
|---|---|
| `role` | `master` or `slave` |
| `connected_slaves`, `slaveN` | number of replicas and the lines `ip`, `port`, `state` (`wait_bgsave`, `online`), `offset`, `lag` |
| `master_replid`, `master_replid2` | the current and the previous replication ID |
| `master_repl_offset`, `second_repl_offset` | the stream offset and the offset up to which `replid2` is valid |
| `repl_backlog_active`, `repl_backlog_size`, `repl_backlog_first_byte_offset`, `repl_backlog_histlen` | state of the replication backlog |
| `master_host`, `master_port`, `master_link_status` | on a replica: the master and the link (`up`/`down`) |
| `slave_read_repl_offset`, `slave_repl_offset` | on a replica: the received and applied offsets |
| `slave_read_only`, `slave_priority` | read-only and the priority when choosing a new master |
| `master_failover_state` | `no-failover` outside a coordinated switchover |

### Parameters (defaults from a run)

| Parameter | Default | Meaning |
|---|---|---|
| `replica-read-only` | `yes` | forbid writes on a replica |
| `replica-serve-stale-data` | `yes` | answer reads while there is no link to the master |
| `replica-priority` | `100` | priority when choosing a master; `0` — never choose |
| `replica-lazy-flush` | `no` | flush the replica's data asynchronously before synchronization |
| `replica-ignore-maxmemory` | `yes` | the replica does not evict keys itself, it waits for the master's commands |
| `repl-diskless-sync` | `yes` | transfer the snapshot directly over the socket |
| `repl-diskless-sync-delay` | `5` | seconds to wait for other replicas before transferring |
| `repl-diskless-load` | `disabled` | how the replica loads the snapshot |
| `repl-backlog-size` | `1048576` | size of the replication backlog |
| `repl-backlog-ttl` | `3600` | seconds without replicas before the backlog is freed |
| `repl-timeout` | `60` | transfer and link timeout |
| `repl-ping-replica-period` | `10` | how often the master pings replicas |
| `min-replicas-to-write` | `0` | minimum live replicas to accept a write |
| `min-replicas-max-lag` | `10` | maximum lag of such a replica, seconds |
| `masterauth` | empty | password for connecting to the master |

### `SENTINEL` commands

| Command | What it does |
|---|---|
| `SENTINEL MASTERS`, `MASTER name` | list and state of masters |
| `SENTINEL REPLICAS name`, `SENTINELS name` | a master's replicas and other Sentinels |
| `SENTINEL GET-MASTER-ADDR-BY-NAME name` | the current master's address |
| `SENTINEL CKQUORUM name` | whether the quorum and the majority for a failover can be reached |
| `SENTINEL FAILOVER name` | force a failover without the others' agreement |
| `SENTINEL MONITOR name ip port quorum`, `REMOVE name` | start and stop monitoring |
| `SENTINEL SET name parameter value...` | change a master's parameters |
| `SENTINEL CONFIG GET/SET` | global Sentinel parameters |
| `SENTINEL RESET pattern` | reset the state of masters matching the pattern |
| `SENTINEL FLUSHCONFIG` | write the configuration to disk |
| `SENTINEL INFO-CACHE name` | the last `INFO` of the master and replicas |
| `SENTINEL MYID`, `IS-MASTER-DOWN-BY-ADDR`, `PENDING-SCRIPTS`, `SIMULATE-FAILURE` | internal and debugging |

Global parameters in this build (`SENTINEL CONFIG GET *`): `resolve-hostnames` (`no`), `announce-hostnames` (`no`), `announce-ip`, `announce-port`, `sentinel-user`, `sentinel-pass`, `loglevel`, `tls-verify-hostnames`.

## Internals

**ID and offset.** The master keeps a **replication stream**: the sequence of all commands that change data. Each byte of the stream has a number, the offset (`master_repl_offset`). The stream has an identifier, `master_replid` (a random 40-character string). The pair "ID + offset" uniquely identifies a position in the history. A replica connecting sends `PSYNC replid offset`; if the master remembers that ID (current or `replid2`) and the needed stretch is in the backlog, it sends the tail.

**PSYNC2 and promotion.** When a replica is promoted to master, Redis creates a new `replid` and saves the old one in `master_replid2` together with `second_repl_offset` — the offset up to which the old history is shared. Thanks to this the other replicas that followed the old master present the old ID and continue with a partial synchronization. In the run, after `REPLICAOF NO ONE` on the middle node of a chain, the replica attached to it stayed `up`.

**What exactly is replicated.** The master forwards not the original commands but their **effects**: relative `EXPIRE` times become absolute `PEXPIREAT`, and scripts ([module 07](../07-transactions-and-scripting/overview.en.md)) are sent as the set of commands they executed. Nondeterministic logic therefore does not diverge between nodes.

**Key expiration.** A replica does not delete keys itself: it waits for `DEL` from the master (the parameter `replica-ignore-maxmemory` follows the same principle and stops a replica from evicting keys). On reads, a replica hides keys whose time has already passed by its clock, so a read from a replica does not return an expired key.

**Sentinel.** Each Sentinel pings the master, replicas and other Sentinels once a second, periodically reads `INFO` of the master and replicas, and publishes a greeting on the `__sentinel__:hello` channel, through which Sentinels find each other.

- **SDOWN** (subjectively down): a Sentinel gets no valid reply from a node for longer than `down-after-milliseconds`.
- **ODOWN** (objectively down): the number of Sentinels that consider the master unreachable has reached the **quorum**. This condition only declares the failure.
- For the failover itself a Sentinel must obtain the votes of the **majority** of all known Sentinels. A quorum of 1 with three Sentinels starts a failover, but it will not happen without a majority (two of three).
- **Epochs.** Each failover has a number, the epoch (`current-epoch`, `config-epoch`). A leader is elected by voting for an epoch (in spirit like Raft); the one with a majority wins; the new configuration spreads across Sentinels, and the higher epoch wins.
- **Replica choice:** replicas disconnected for long and those with `replica-priority 0` are dropped; among the rest, the one with the lowest nonzero priority is chosen, then the one with the greatest replication offset, then the one with the smaller run ID.
- **TILT.** If a Sentinel notices timing anomalies (the process "froze", the clock jumped), it enters TILT mode: it stops acting and only observes until things normalize.

## Gotchas

### 1. A hostname stalls Sentinel

By default Sentinel accepts only IP addresses. With `resolve-hostnames yes` it resolves names **synchronously**. When the master was stopped, Docker removed its name from DNS, and each resolution blocked Sentinel's event loop for ~10 seconds. The result from the log:

```text
# -failover-abort-no-good-slave master mymaster learn-redis-m 6379
# +tilt #tilt mode entered
# Failed to resolve hostname 'learn-redis-m'
# +tilt #tilt mode entered
```

The replicas were listed as unreachable, no suitable replica was found (`failover-abort-no-good-slave`), and the failover did not happen in two minutes of observation: Sentinel kept entering TILT. With IP addresses the failover took a second and a half. If names are necessary (Kubernetes), you need a name service that does not disappear with a node failure.

### 2. A master without persistence and auto-restart

A master with neither RDB nor AOF, restarted by a supervisor or orchestrator faster than Sentinel declares it unreachable, comes back **empty**, and the replicas obediently copy the emptiness:

```text
> SET important 1          (on the master; WAIT 1 returned 1, the replica had the key)
> docker restart master
master DBSIZE: 0
replica DBSIZE: 0
```

Enable persistence ([module 06](../06-persistence/overview.en.md)) on the master and replicas, or disable auto-restart of the master.

### 3. Replication copies mistakes too

```text
> FLUSHALL                 (on the master)
OK
replica after FLUSHALL: 0
```

A replica is not a backup: `FLUSHALL`, `DEL` and erroneous writes reach it at once.

### 4. A write to a replica does not reach the master

With `replica-read-only no` the write is accepted and stays only on the replica; the master does not see it (`GET x` on the master is `(nil)`), and the next full synchronization wipes it.

### 5. `WAIT` does not guarantee durability

`WAIT` counts replicas that received the write, not ones that wrote it to disk. With frozen replicas it returns 0, but the write on the master stays applied. A master that dies right after replying to the client loses writes the replicas did not reach.

### 6. A failover is not retried at once

After a failed attempt Sentinel waits twice the `failover-timeout`:

```text
# -failover-abort-no-good-slave ...
* Next failover delay: I will not start a failover before Wed Dec  9 05:32:05 2026
```

(with `failover-timeout 10000`: the attempt at 05:31:45, the next not before 05:32:05).

### 7. An isolated master and split brain

When the network splits, the old master stays reachable by some clients and keeps accepting writes, while on the other side Sentinels promote a replica. After the network heals, the old master becomes a replica and loses all writes accepted in isolation. Protection: `min-replicas-to-write` — an isolated master without replicas answers with an error:

```text
(error) NOREPLICAS Not enough good replicas to write.
```

### 8. Addresses behind NAT and in containers

Sentinels and replicas announce their addresses to the master and to each other. Behind NAT or in Docker those may be unreachable for the neighbors; set `replica-announce-ip`/`replica-announce-port` on replicas and `sentinel announce-ip`/`announce-port` on Sentinels.

## Trade-offs and alternatives

| | Replication without Sentinel | Replication + Sentinel | Cluster |
|---|---|---|---|
| Automatic failover | no | yes | yes |
| Scaling writes and volume | no | no | yes (shards) |
| The client must know | the master's address | the Sentinels' addresses | the slot map (a cluster client) |
| Operational complexity | low | medium | high |
| Transactions and scripts across several keys | yes | yes | only within one slot |

For data that fits one node, replication with Sentinel is enough. If it does not fit, or there are too many writes — [Cluster](../10-cluster/overview.en.md). Asynchronous replication does not give strong consistency: for that you need a different system.

## Interview questions

<details><summary>1. Is Redis replication synchronous?</summary>

No, it is asynchronous: the master answers the client before replicas have received the write. `WAIT` and `min-replicas-to-write` narrow the loss window but do not remove it.

</details>

<details><summary>2. How does a full synchronization differ from a partial one?</summary>

Full: the master takes an RDB snapshot and transfers the whole dataset, then the accumulated stream. Partial: the replica reports its ID and offset, and the master sends the missing stretch from the replication backlog. A partial one is possible if the needed stretch is still in the backlog.

</details>

<details><summary>3. What is PSYNC2?</summary>

A mechanism by which, after a replica is promoted, the other replicas do not need a full synchronization: the new master remembers the previous replication ID (`replid2`) and the offset up to which the history is shared.

</details>

<details><summary>4. What does `WAIT` return and what does it guarantee?</summary>

The number of replicas that acknowledged all the client's previous writes within the timeout. It does not roll back the write and does not guarantee a disk write; `WAITAOF` additionally accounts for AOF.

</details>

<details><summary>5. What is `min-replicas-to-write` for?</summary>

The master rejects writes (`NOREPLICAS`) if the number of live replicas lagging by no more than `min-replicas-max-lag` is below the given one. This stops an isolated master from accumulating writes that will be lost later.

</details>

<details><summary>6. What is the difference between quorum and majority in Sentinel?</summary>

The quorum is the number of Sentinels that must agree the master is unreachable (ODOWN). For the failover itself the leader needs the votes of the majority of all Sentinels, so the quorum does not replace the majority.

</details>

<details><summary>7. How does SDOWN differ from ODOWN?</summary>

SDOWN is one Sentinel's opinion (no reply for longer than `down-after-milliseconds`). ODOWN is the agreement of a quorum of Sentinels.

</details>

<details><summary>8. How does Sentinel choose the new master?</summary>

It filters out unfit replicas, then picks by the lowest nonzero `replica-priority`, the greatest replication offset and the smallest run ID.

</details>

<details><summary>9. How many Sentinels are needed and why?</summary>

At least three on different hosts: a failover needs a majority, and with one or two Sentinels the loss of one makes a failover impossible.

</details>

<details><summary>10. What is TILT?</summary>

A Sentinel's protective mode on timing anomalies (the process froze, the clock jumped): it does not act, only observes, so as not to make false decisions.

</details>

<details><summary>11. Can a replica return stale data?</summary>

Yes: replication is asynchronous, and a replica lags by the transfer time. With `replica-serve-stale-data yes` it answers even without a link to the master. Read data that must be fresh from the master.

</details>

<details><summary>12. How does Sentinel differ from Cluster?</summary>

Sentinel provides automatic failover of one dataset with one master. Cluster shards data across masters and switches replicas itself; it scales writes and volume.

</details>

<details><summary>13. What happens if a master without persistence is restarted faster than Sentinel notices the failure?</summary>

The master comes back empty, and the replicas copy the empty dataset: the data is lost.

</details>

## Cheat sheet

```text
REPLICAOF host port | NO ONE      ROLE      INFO replication      CLIENT KILL TYPE replica
WAIT n ms     WAITAOF local replicas ms     FAILOVER [TO host port [FORCE]] [ABORT]
min-replicas-to-write N     min-replicas-max-lag S     repl-backlog-size     replica-priority
sentinel monitor name ip port quorum     down-after-milliseconds     failover-timeout     parallel-syncs
SENTINEL GET-MASTER-ADDR-BY-NAME n | CKQUORUM n | FAILOVER n | REPLICAS n | SENTINELS n
```

## Related materials

- Back: [advanced theory](advanced.en.md). Next: [10 · Cluster](../10-cluster/overview.en.md).
- [06 · Persistence](../06-persistence/overview.en.md); [14 · Security and operations](../14-security-and-operations/overview.en.md); [15 · Internals](../15-internals/overview.en.md).
- [Kubernetes StatefulSet](../../../kubernetes/overview.en.md); [PostgreSQL](../../../postgresql/overview.en.md).

## Sources

- [Redis replication](https://redis.io/docs/latest/operate/oss_and_stack/management/replication/)
- [High availability with Redis Sentinel](https://redis.io/docs/latest/operate/oss_and_stack/management/sentinel/)
- [Sentinel: client side](https://redis.io/docs/latest/develop/reference/sentinel-clients/)
- `COMMAND DOCS` output and runs on Redis 8.12.2
