---
title: "Replication: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Replication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [WAL and recovery](../04-wal-and-recovery/basics.en.md), [Transactions and ACID](../06-transactions-and-acid/basics.en.md) · **Time:** ~2 h

**Replication** is keeping copies of the same data on several servers. Why: to survive a server failure (availability), to spread reads over several machines (read scaling), to bring data closer to users (latency), to take load off the primary database (reports, backups). The price is that copies diverge while changes are on their way. The module builds a simple replication model in Python 3.14 and then runs real PostgreSQL 17.5 replication: a primary on port 55432 and a replica on 55433. Output is copied from a run.

## Leader and followers

The most common scheme is **leader–follower** (primary–replica): all writes go to the **leader** (primary), which appends them to the log ([WAL](../04-wal-and-recovery/basics.en.md)) and sends the log to the **followers** (replicas, standbys); followers apply the records in the same order. Reads can go to any copy, writes only to the leader.

## A model: lag

A model: a leader and several replicas, each with its own log delivery delay (in abstract ticks).

```python
class Cluster:
    """One primary and several replicas. Every write is appended to the primary log and shipped to each replica after its delay."""
    def __init__(self, delays, sync=0):
        self.delays, self.sync, self.log = delays, sync, []       # log: (time, key, value)

    def write(self, t, key, value):
        self.log.append((t, key, value))
        arrivals = sorted(t + dl for dl in self.delays)
        return t if self.sync == 0 else arrivals[self.sync - 1]   # time when the client gets the acknowledgement

    def read(self, i, t, key):
        """What replica i shows at time t: the last shipped value of the key."""
        shown = [v for (wt, k, v) in self.log if k == key and wt + self.delays[i] <= t]
        return shown[-1] if shown else None

    def survivors(self, crash_t):
        """Failover: the replica that received the most entries before the primary crashed becomes the new primary."""
        got = [sum(1 for (wt, _, _) in self.log if wt + dl <= crash_t) for dl in self.delays]
        best = max(range(len(got)), key=lambda i: got[i])
        return best, got[best]
```

```python
# (class Cluster from above)
c = Cluster(delays=[3, 6])                       # replica 0 lags by 3 ticks, replica 1 by 6
ack = c.write(0, "x", "v1")
print("write acknowledged at t =", ack)
print("read at t=1 (replica 0):", c.read(0, 1, "x"), " <- read-your-writes broken")
print("read at t=3 (replica 0):", c.read(0, 3, "x"))
c.write(10, "x", "v2")
print("t=13: replica 0 ->", c.read(0, 13, "x"), "| replica 1 ->", c.read(1, 13, "x"))
print("a client that asks replica 0 and then replica 1 sees:", c.read(0, 13, "x"), "then", c.read(1, 13, "x"), " <- time goes backwards")
```

```text
write acknowledged at t = 0
read at t=1 (replica 0): None  <- read-your-writes broken
read at t=3 (replica 0): v1
t=13: replica 0 -> v2 | replica 1 -> v1
a client that asks replica 0 and then replica 1 sees: v2 then v1  <- time goes backwards
```

The write is acknowledged to the client at `t = 0` (the leader does not wait for replicas), but a replica with a delay of 3 ticks shows `None` at `t = 1` and the value only at `t = 3`. This breaks **read-your-writes**: the client wrote and does not see its own write. The second problem is **monotonic reads**: if a client first asks the fast replica (`v2`) and then the slow one (`v1`), time goes backwards for it. Both anomalies are a consequence of **asynchronous** replication: data arrives late, with **replication lag**.

## PostgreSQL physical replication

A PostgreSQL replica is a copy of all files of the primary that continuously applies its log. It is created with `pg_basebackup`:

```bash
pg_basebackup -h 127.0.0.1 -p 55432 -D replica -R -X stream -C -S replica_slot
pg_ctl -D replica -o "-p 55433" start
```

`-R` writes the connection settings to the primary and the `standby.signal` file (it turns on replica mode), `-X stream` streams the log during the copy, `-C -S` creates a **replication slot** that stops the primary from deleting log the replica has not yet received. The replica's state and an attempt to write:

```text
P> SELECT application_name, state, sync_state FROM pg_stat_replication;
 application_name |   state   | sync_state
------------------+-----------+------------
 replica1         | streaming | async
(1 row)
R> SELECT pg_is_in_recovery();
 pg_is_in_recovery
-------------------
 t
(1 row)
P> CREATE TABLE items (id int PRIMARY KEY, name text);
P> INSERT INTO items VALUES (1, 'first');
R> SELECT * FROM items;
 id | name
----+-------
  1 | first
(1 row)
R> INSERT INTO items VALUES (2, 'from the replica');
ERROR:  cannot execute INSERT in a read-only transaction
```

On the primary `pg_stat_replication` shows the replica in the `streaming` state with `sync_state = async`. `pg_is_in_recovery()` on the replica returns `t`: it applies the log. The write made on the primary appeared on the replica, and an attempt to write on the replica was rejected: `cannot execute INSERT in a read-only transaction`.

## Lag on a real replica

Let us stop log replay on the replica (`pg_wal_replay_pause`) and write on the primary:

```text
R> SELECT pg_wal_replay_pause();
 pg_wal_replay_pause
---------------------

(1 row)
P> INSERT INTO items VALUES (3, 'written while replay is paused');
P> SELECT count(*) AS rows_on_primary FROM items;
 rows_on_primary
-----------------
               2
(1 row)
R> SELECT count(*) AS rows_on_replica FROM items;
 rows_on_replica
-----------------
               1
(1 row)
R> SELECT pg_wal_lsn_diff(pg_last_wal_receive_lsn(), pg_last_wal_replay_lsn()) > 0 AS replay_is_behind, pg_is_wal_replay_paused() AS paused;
 replay_is_behind | paused
------------------+--------
 t                | t
(1 row)
R> SELECT pg_wal_replay_resume();
 pg_wal_replay_resume
----------------------

(1 row)
R> SELECT count(*) AS rows_on_replica FROM items;
 rows_on_replica
-----------------
               2
(1 row)
```

The primary sees 2 rows, the replica 1: the log was already received (`pg_last_wal_receive_lsn`) but not applied (`replay_is_behind = t`), so a read from the replica is **stale**. After `pg_wal_replay_resume` the replica caught up: 2 rows. It is the same lag as in the model, only caused artificially; in life it is produced by long queries on the replica, load and the network.

## Asynchronous and synchronous

By default replication is **asynchronous**: the primary acknowledges `COMMIT` after writing its own log without waiting for the replica. To avoid losing acknowledged data, **synchronous** replication is enabled: the primary acknowledges a commit only after confirmation from a replica. The `synchronous_standby_names` setting names the replicas, and `synchronous_commit` — which moment to wait for (`on` — the log written to the replica's disk, `remote_apply` — applied).

```text
P> SELECT application_name, sync_state FROM pg_stat_replication;
 application_name | sync_state
------------------+------------
 replica1         | sync
(1 row)
R> SELECT pg_wal_replay_pause();
 pg_wal_replay_pause
---------------------

(1 row)
P> SET synchronous_commit = on;
P> INSERT INTO items VALUES (4, 'sync, wait for flush');
P> SET synchronous_commit = remote_apply;
P> INSERT INTO items VALUES (5, 'sync, wait for apply');
    -- P is waiting ...
R> SELECT pg_wal_replay_resume();
 pg_wal_replay_resume
----------------------

(1 row)
P> SELECT count(*) AS rows_on_primary FROM items;
 rows_on_primary
-----------------
               4
(1 row)
```

The replica is now `sync`. While log replay is paused, the `INSERT` with `synchronous_commit = on` returned at once: the log on the replica is written and there is no need to wait for apply. With `remote_apply` the primary **hung** (`P is waiting`) until the replica resumed replay: then the write was acknowledged and the table has 4 rows. The price of synchronous replication is the latency of every commit and a dependence on the replica: if it is unavailable, writes on the primary stall.

## Switchover

If the primary fails, a follower is **promoted** to leader:

```text
R> SELECT pg_is_in_recovery() AS in_recovery;
 in_recovery
-------------
 t
(1 row)
R> SELECT pg_promote(wait => true);
 pg_promote
------------
 t
(1 row)
R> SELECT pg_is_in_recovery() AS in_recovery, left(pg_walfile_name(pg_current_wal_lsn()), 8) AS timeline_in_wal_file_name;
 in_recovery | timeline_in_wal_file_name
-------------+---------------------------
 f           | 00000002
(1 row)
R> INSERT INTO items VALUES (100, 'written on the new primary');
R> SELECT count(*) AS rows FROM items;
 rows
------
    6
(1 row)
P> SELECT count(*) AS rows_on_old_primary FROM items;
P> SELECT left(pg_walfile_name(pg_current_wal_lsn()), 8) AS timeline_in_wal_file_name;
 rows_on_old_primary
---------------------
                   5
(1 row)

 timeline_in_wal_file_name
---------------------------
 00000001
(1 row)
```

The replica stopped being a replica (`in_recovery = f`) and accepted a write; the log file name now begins with `00000002` — **timeline** 2, while the old primary has `00000001`. The old primary kept its own history (5 rows against 6): if it comes back and continues accepting writes, a **split brain** arises — two servers consider themselves the primary. So after a switchover the old primary must be stopped or fenced off (fencing).

## Key points

- Replication: copies for availability and reads; the primary accepts writes, followers apply the log.
- Asynchronous replication gives lag: a read from a replica may be stale, and when the primary fails acknowledged writes may vanish.
- Synchronous replication protects against loss but increases commit latency and makes writes depend on the replica.
- Promoting a replica creates a new timeline; the old primary must be fenced off.
- A PostgreSQL replica is readable but not writable.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: High Availability, Load Balancing, and Replication](https://www.postgresql.org/docs/17/high-availability.html)
- [PostgreSQL 17: Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [PostgreSQL 17: pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
- [PostgreSQL 17: Logical Replication](https://www.postgresql.org/docs/17/logical-replication.html)
- [PostgreSQL 17: Logical Decoding](https://www.postgresql.org/docs/17/logicaldecoding.html)
- [PostgreSQL 17: Synchronous Commit (synchronous_commit)](https://www.postgresql.org/docs/17/runtime-config-wal.html#GUC-SYNCHRONOUS-COMMIT)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 5 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
