---
title: "Replication: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Replication: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Log shipping.** On the primary a `walsender` process reads the log and sends it over a replication connection, on the replica a `walreceiver` process writes what it receives into its own log, and the recovery process applies the records (as in crash recovery, [module 04](../04-wal-and-recovery/expert.en.md)). Log positions are LSNs: `sent`, `write`, `flush`, `replay`; lag is measured between them (verified: the received and applied positions diverge when replay is paused).

**Timelines.** After a replica is promoted a new timeline begins (its number is part of the log file name: `00000002…`, verified). The old primary, if it keeps writing, diverges from the new history; to return it as a replica without a full copy, `pg_rewind` is used. ⚠️ From documentation.

**Synchrony.** `synchronous_commit` determines what a commit waits for: `off` (nothing, the latest commits may be lost on a crash), `local` (only its own disk), `remote_write` (written to the replica's OS memory), `on` (written to the replica's disk; verified — does not wait for apply), `remote_apply` (applied; verified — waits). The stricter, the greater the latency.

**Hot standby and conflicts.** A replica serving queries (`hot_standby = on`, verified) may meet log records that remove row versions a query needs; then the query is cancelled (a recovery conflict) or log apply is delayed (`max_standby_streaming_delay`). `hot_standby_feedback` tells the primary which versions the replica needs so that `VACUUM` does not remove them (at the price of bloat on the primary). ⚠️ From documentation.

**Cascading replication.** A replica can be a source for other replicas, offloading the primary. ⚠️ From documentation.

**Logical replication: limits.** `INSERT`, `UPDATE`, `DELETE`, `TRUNCATE` are sent; structure changes (DDL) are not — subscriber tables are created by hand; `UPDATE`/`DELETE` need a row identity (`REPLICA IDENTITY`, the primary key by default). Sequences and large objects are not replicated. ⚠️ From documentation. Apply conflicts (a duplicate key) stop the subscription until a manual fix.

**Other DBMSs.** MySQL replicates the binary change log (statement/row-based) with global transaction identifiers (GTID); SQL Server — availability groups (Always On) and the log; Redis and MongoDB have their own leader–follower schemes. Multi-leader and leaderless replication (Dynamo, Cassandra) allow writes to several nodes at the price of conflict resolution ([distributed systems](../../../distributed-systems/overview.en.md)).

> ⚠️ Verify: pg_rewind, recovery conflicts, cascading replication, logical replication limits, MySQL, SQL Server, Redis and MongoDB implementations are described from documentation and literature (Kleppmann, 2017; PostgreSQL documentation); the lag and loss models, physical replication, replay pause, `synchronous_commit` (`on` and `remote_apply`), logical replication, `test_decoding` and replica promotion were verified by running.

## Reference

| `synchronous_commit` | Waits for | Verified |
|---|---|---|
| `off` | nothing | no |
| `local` | its own disk | no |
| `remote_write` | the replica's write to OS memory | no |
| `on` | the log written to the replica's disk | yes: does not wait for apply |
| `remote_apply` | apply on the replica | yes: hung until resume |

| Setting | Value (verified) |
|---|---|
| `wal_level` (in this environment) | logical |
| `max_wal_senders` | 10 |
| `max_replication_slots` | 10 |
| `hot_standby` | on |
| `synchronous_commit` (default) | on |

| Function / view | What it shows |
|---|---|
| `pg_stat_replication` | replicas on the primary: state, `sync_state`, positions |
| `pg_is_in_recovery()` | whether the server is in replica mode |
| `pg_last_wal_receive_lsn()` / `pg_last_wal_replay_lsn()` | received / applied on the replica |
| `pg_wal_replay_pause()` / `resume()` | pause and resume of apply |
| `pg_replication_slots` | slots and retained log |
| `pg_promote()` | promote a replica |

## Gotchas

### Gotcha 1. An acknowledged write may vanish

With asynchronous replication in the model 2 of 10 acknowledged writes were lost (verified).

### Gotcha 2. `synchronous_commit = on` does not wait for apply

The commit returned while apply was paused; the write cannot be read on the replica at once. Only `remote_apply` waits for apply (verified).

### Gotcha 3. A replica does not protect against a mistake

A `DELETE` without `WHERE` is replicated like any write; backups and point-in-time recovery are needed.

### Gotcha 4. A forgotten slot accumulates log

A slot holds log until the replica receives it; without a replica — until the disk fills.

### Gotcha 5. Two "primaries"

After promotion the old primary kept its own history (5 rows against 6, verified); without fencing split brain arises.

### Gotcha 6. DDL is not replicated logically

Subscriber tables must be created by hand before subscribing (verified: `docs` was created in the subscriber database).

## Code review checklist

- [ ] It is known which reads tolerate staleness and they go to replicas.
- [ ] The synchrony mode is chosen deliberately (`off`/`on`/`remote_apply`, quorum).
- [ ] Replication lag and the log size retained by slots are monitored.
- [ ] The switchover and fencing procedure is rehearsed.
- [ ] Backups and point-in-time recovery exist independently of replicas.
- [ ] For logical replication subscriber tables are created in advance and row identity is checked.

## Interview questions

**1. What is replication for?**

<details><summary>Answer</summary>

Availability on failure, read scaling, proximity to users, offloading (reports, copies).

</details>

**2. How does asynchronous replication differ from synchronous?**

<details><summary>Answer</summary>

Asynchronous acknowledges the commit at once, synchronous after the replica's confirmation; the first is faster, the second does not lose acknowledged data.

</details>

**3. (Trick) (Trick) Does a client see its own write when reading from a replica?**

<details><summary>Answer</summary>

Not necessarily: with lag the replica shows the old value (in the model `None` at `t=1`); reading from the primary or waiting for the LSN is needed.

</details>

**4. What is monotonic reading and how is it ensured?**

<details><summary>Answer</summary>

Not seeing time go backwards when switching between replicas; pinning a user to one replica.

</details>

**5. (Trick) (Trick) How does `synchronous_commit = on` differ from `remote_apply`?**

<details><summary>Answer</summary>

`on` waits for the log written to the replica's disk, `remote_apply` for apply; with replay paused `on` returned and `remote_apply` hung.

</details>

**6. How does physical replication differ from logical?**

<details><summary>Answer</summary>

Physical sends the log bytes of the whole server, logical — row changes of selected tables and allows another version.

</details>

**7. What is a replication slot and why is it dangerous?**

<details><summary>Answer</summary>

Holds log until the replica receives it; a forgotten slot accumulates log until the disk fills.

</details>

**8. What is a timeline?**

<details><summary>Answer</summary>

The number of a history branch; promoting a replica starts a new one (`00000002` in the log file name).

</details>

**9. (Trick) (Trick) Does a replica protect against an accidental `DELETE`?**

<details><summary>Answer</summary>

No: the delete is replicated. Backups and point-in-time recovery are needed.

</details>

**10. What is split brain and how is it avoided?**

<details><summary>Answer</summary>

Two servers consider themselves the primary and accept writes; avoided by fencing the old primary and by quorum.

</details>

**11. What is logical decoding?**

<details><summary>Answer</summary>

Parsing WAL into a stream of row changes; the basis of logical replication and CDC (`test_decoding` showed `BEGIN … INSERT … COMMIT`).

</details>

**12. What does PostgreSQL logical replication not replicate?**

<details><summary>Answer</summary>

Structure (DDL), sequences, large objects. ⚠️ From documentation.

</details>

## Cheat sheet

```text
async: fast, lag, loss of acknowledged data; sync: latency + dependence on the replica
synchronous_commit: on waits for the replica's write, remote_apply — apply
physical = WAL bytes; logical = row changes (PUBLICATION/SUBSCRIPTION)
a slot accumulates WAL; promote → a new timeline; fence off the old leader
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: High Availability, Load Balancing, and Replication](https://www.postgresql.org/docs/17/high-availability.html)
- [PostgreSQL 17: Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [PostgreSQL 17: pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
- [PostgreSQL 17: Logical Replication](https://www.postgresql.org/docs/17/logical-replication.html)
- [PostgreSQL 17: Logical Decoding](https://www.postgresql.org/docs/17/logicaldecoding.html)
- [PostgreSQL 17: Synchronous Commit (synchronous_commit)](https://www.postgresql.org/docs/17/runtime-config-wal.html#GUC-SYNCHRONOUS-COMMIT)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 5 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
