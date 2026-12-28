---
title: "Replication and Sentinel: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 09-replication-and-sentinel
part: 2
tags: [redis, replication, sentinel, psync, wait, min-replicas, failover, redis-py, backlog]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Replication and Sentinel: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) and redis-py 8.2.0 in a Docker network of three nodes and one Sentinel (your addresses will differ).

## How synchronization works

1. The replica connects to the master and negotiates capabilities.
2. The replica sends `PSYNC` with the replication ID and the offset it reached. If the master remembers the needed stretch in its backlog, a **partial** synchronization begins.
3. Otherwise a **full** one: the master takes an RDB snapshot, sends it, and buffers the writes that arrive meanwhile.
4. The replica loads the snapshot (old data is erased), then applies the buffered writes.
5. After that the master forwards every write of the stream to the replica, and the replica reports once a second the offset it has reached.

During the first synchronization the master's `INFO replication` lists the replica as `state=wait_bgsave`, then `online`:

```text
slave0:ip=172.20.0.3,port=6379,state=wait_bgsave,offset=0,lag=0,io-thread=0
slave0:ip=172.20.0.3,port=6379,state=online,offset=50,lag=1,io-thread=0
```

### Snapshot transfer: to disk or directly

The `repl-diskless-sync` parameter (default `yes`) says whether the master writes the snapshot to disk before sending it or streams it to the replica directly from memory. Diskless transfer helps with a slow disk. The master waits `repl-diskless-sync-delay` seconds (default 5) to gather several replicas into one transfer; so the first connection of a replica to an idle master takes a few seconds, as seen in the checks. By default the replica first saves what it receives to disk (`repl-diskless-load disabled`) and only then loads it.

## The replication backlog

The backlog keeps the latest writes of the stream so a returning replica can continue instead of resynchronizing entirely. Its size is `repl-backlog-size` (default 1 MB), and its retention without replicas is `repl-backlog-ttl` (3600 s). The master's write rate in bytes times the expected outage time is the size you need: if a replica was away longer and more writes accumulated, a full synchronization starts.

In a check the replica's connection was cut with `CLIENT KILL TYPE replica`, and it came back with a partial synchronization:

```text
# on the master, INFO stats
sync_full:1
sync_partial_ok:1
sync_partial_err:0
```

The fields `sync_full`, `sync_partial_ok` and `sync_partial_err` count full synchronizations and successful and failed partial attempts. If `sync_full` grows while replicas disconnect often, enlarge the backlog.

## `WAIT` and protection against lost writes

`WAIT` waits for replicas to acknowledge writes:

```text
> SET a 1
OK
> WAIT 2 500
(integer) 2
```

The first number is how many replicas you need, the second how many milliseconds to wait (0 — forever). The reply is the number of replicas that acknowledged **all previous writes of this client**. With frozen replicas:

```text
WAIT 2 500 with both replicas frozen: 0 after 0.6s
WAIT 1 500: 0
```

`WAIT` does not roll back the write and does not make replication synchronous: on the master the write is already applied, and `WAIT` only reports how many replicas received it. That lets the client decide whether to retry the write or report an error.

`WAITAOF numlocal numreplicas timeout` (7.2) additionally waits for writes to reach the AOF file ([module 06](../06-persistence/overview.en.md)) on the master and replicas. When the master's AOF is off, the command replies with an error:

```text
> WAITAOF 1 0 100
ERR WAITAOF cannot be used when numlocal is set but appendonly is disabled.
```

`WAITAOF` does not work on a replica: `ERR WAITAOF cannot be used with replica instances`.

### A master that refuses to write without replicas

The parameters `min-replicas-to-write` (default 0, off) and `min-replicas-max-lag` (10 s) make the master **reject writes** if the number of live replicas lagging by no more than `max-lag` is below the given number:

```text
> CONFIG SET min-replicas-to-write 2
OK
> SET z 1
(error) NOREPLICAS Not enough good replicas to write.
```

In the check there was one replica, so the write was rejected. This narrows the data-loss window: an isolated master stops accepting writes that nobody is going to receive.

## Chains and promoting a replica

A replica can have replicas of its own. This reduces the master's load when there are many copies.

```text
> REPLICAOF 10.77.0.11 6379       (on a third node; 10.77.0.11 is itself a replica)
> ROLE
1) "slave"
2) "learn-redis-r1"
3) (integer) 6379
4) "connected"
5) (integer) 260
```

To **promote** a replica, run `REPLICAOF NO ONE` on it. Redis then changes the replication ID but remembers the old one as `master_replid2` along with the offset of the switch (`second_repl_offset`). The other replicas attached to it continue without a full synchronization (PSYNC2):

```text
> REPLICAOF NO ONE
OK
> INFO replication
role:master
master_replid:61299593ec87403e170c824d48ccd9bb8f718b63
master_replid2:6e8f70269984eaf923a395bc94bd0d48d96b1df1
second_repl_offset:298
```

In the check the chain's third node stayed connected after the middle node was promoted.

### Planned switchover: `FAILOVER`

The command `FAILOVER [TO host port [FORCE]] [ABORT] [TIMEOUT ms]` (6.2) switches roles **without losing writes**: the master pauses clients, waits for the target replica to catch up and hands the role over.

```text
> FAILOVER TO 10.77.0.10 6379
OK
> INFO replication        (a second later)
role:slave
```

The former master became a replica. Errors: `ERR FAILOVER is not valid when server is a replica.` (the command is for a master only) and `ERR FAILOVER target replica is not online.` (the target replica is not in the `online` state). `FAILOVER ABORT` with no switchover in progress replies `ERR No failover in progress.`

## Configuring Sentinel

A minimal `sentinel.conf` (port 26379):

```text
port 26379
sentinel monitor mymaster 10.77.0.10 6379 1
sentinel down-after-milliseconds mymaster 3000
sentinel failover-timeout mymaster 10000
sentinel parallel-syncs mymaster 1
```

The line `sentinel monitor name address port quorum` sets the master and the **quorum** — the number of Sentinels that must agree the master is unreachable. The other parameters:

| Parameter | Meaning |
|---|---|
| `down-after-milliseconds` | how long the master stays silent before Sentinel deems it unreachable (default 30000) |
| `failover-timeout` | maximum time of one failover attempt and the interval before a retry |
| `parallel-syncs` | how many replicas switch to the new master at once |

Sentinel learns the master's address from the configuration and finds the replicas and other Sentinels by itself: through the master's `INFO` and the Pub/Sub channel ([module 08](../08-pubsub-and-streams/overview.en.md)) `__sentinel__:hello`. That is why only the master is listed in the configuration.

Checking the configuration:

```text
> SENTINEL CKQUORUM mymaster
OK 1 usable Sentinels. Quorum and failover authorization can be reached
> INFO sentinel
master0:name=mymaster,status=ok,address=10.77.0.10:6379,slaves=2,sentinels=1
```

### The failover sequence

In the check the master was stopped with `docker stop`; the Sentinel log (the time and order of events are real):

```text
05:34:44.001 # +sdown master mymaster 10.77.0.10 6379
05:34:44.001 # +odown master mymaster 10.77.0.10 6379 #quorum 1/1
05:34:44.001 # +try-failover master mymaster 10.77.0.10 6379
05:34:44.006 # +vote-for-leader 88daf431805e62a26a84f68677ad72418b02086f 1
05:34:44.006 # +elected-leader master mymaster 10.77.0.10 6379
05:34:44.072 # +selected-slave slave 10.77.0.12:6379 ...
05:34:44.429 # +promoted-slave slave 10.77.0.12:6379 ...
05:34:44.506 * +slave-reconf-sent slave 10.77.0.11:6379 ...
05:34:45.434 * +slave-reconf-done slave 10.77.0.11:6379 ...
05:34:45.505 # +failover-end master mymaster 10.77.0.10 6379
05:34:45.505 # +switch-master mymaster 10.77.0.10 6379 10.77.0.12 6379
```

The sequence: `+sdown` (subjective down: this Sentinel has received no replies for longer than `down-after-milliseconds`), `+odown` (objective: a quorum of Sentinels agrees), `+elected-leader` (a leader that will run the failover is chosen), `+selected-slave` and `+promoted-slave` (a replica is chosen and promoted), `+slave-reconf-*` (the others switch over), `+switch-master` (the new address is accepted). From `+sdown` to `+switch-master` took a second and a half, and `+sdown` came 3 seconds after the stop, as configured.

When the stopped master comes back, Sentinel turns it into a replica of the new one (`+convert-to-slave`), and Sentinel rewrites its own configuration, adding the known replicas and epochs:

```text
sentinel monitor mymaster 10.77.0.12 6379 1
...
sentinel known-replica mymaster 10.77.0.10 6379
sentinel known-replica mymaster 10.77.0.11 6379
```

The command `SENTINEL FAILOVER mymaster` starts a switchover manually without asking the other Sentinels for agreement.

## The redis-py client

redis-py can ask Sentinel on its own:

```python
from redis.sentinel import Sentinel

sentinel = Sentinel([("10.77.0.20", 26379)], socket_timeout=0.5)
print("master:", sentinel.discover_master("mymaster"))
print("replicas:", sentinel.discover_slaves("mymaster"))
master = sentinel.master_for("mymaster", socket_timeout=0.5, decode_responses=True)
replica = sentinel.slave_for("mymaster", socket_timeout=0.5, decode_responses=True)
master.set("k", "v1")
print("read from replica:", replica.get("k"))
try:
    replica.set("k", "x")
except redis.ReadOnlyError as e:
    print("write to replica:", type(e).__name__)
```

```text
master: ('10.77.0.10', 6379)
replicas: [('10.77.0.12', 6379), ('10.77.0.11', 6379)]
read from replica: v1
write to replica: ReadOnlyError
```

`master_for` returns a client that asks Sentinel who the master is on every new connection; `slave_for` picks a replica. After `SENTINEL FAILOVER mymaster`, writes through `master` continued, and `discover_master` changed the address to `('10.77.0.11', 6379)` after about six seconds:

```text
5 master: ('10.77.0.10', 6379) write: True
6 master: ('10.77.0.11', 6379) write: True
```

In production configurations pass **all** Sentinels; the client asks them in turn.

## Best practices

- Run at least **three** Sentinels on different hosts, quorum 2.
- Enable persistence on the master and replicas; without it a master that fell over and returned comes back empty and the replicas copy the emptiness ([the gotcha in the expert level](expert.en.md#2-a-master-without-persistence-and-auto-restart)).
- Use `min-replicas-to-write` and `WAIT` where losing the latest writes is unacceptable.
- Set `down-after-milliseconds` from real network and GC pauses: too small a value causes false switchovers.
- For planned work switch over with `FAILOVER` rather than killing the master.
- Give Sentinel **IP addresses** unless you have a reliable name service (details in the [gotchas](expert.en.md#1-a-hostname-stalls-sentinel)).

## Common mistakes

- ❌ One Sentinel, or two on one host → ✅ three on different hosts.
- ❌ A quorum equal to the number of Sentinels (3 of 3) → ✅ when one Sentinel dies a failover becomes impossible; take a majority (2 of 3).
- ❌ Setting `down-after-milliseconds` to 1 second on a busy network → ✅ a value above the typical pauses.
- ❌ Reading from a replica and expecting a write to be visible → ✅ read from the master or use `WAIT`.
- ❌ Storing the master's address in application configuration → ✅ ask Sentinel.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [06 · Persistence](../06-persistence/overview.en.md); [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md); [10 · Cluster](../10-cluster/overview.en.md).
- [Kubernetes StatefulSet](../../../kubernetes/overview.en.md); [PostgreSQL](../../../postgresql/overview.en.md).

## Sources

- [Redis replication](https://redis.io/docs/latest/operate/oss_and_stack/management/replication/)
- [High availability with Redis Sentinel](https://redis.io/docs/latest/operate/oss_and_stack/management/sentinel/)
- [`FAILOVER`](https://redis.io/docs/latest/commands/failover/), [`WAITAOF`](https://redis.io/docs/latest/commands/waitaof/), [`SENTINEL CKQUORUM`](https://redis.io/docs/latest/commands/sentinel-ckquorum/)
- [redis-py: Sentinel](https://redis.readthedocs.io/en/stable/)
