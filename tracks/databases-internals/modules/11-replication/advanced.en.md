---
title: "Replication: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Replication: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Data loss on failure: asynchronous versus synchronous

Two replicas with delays of 2 and 5 ticks, a write on every tick from `t = 0` to `t = 9`, the primary dies at `t = 9`. The replica that received more entries — the fast one here — becomes the new primary. How many writes **acknowledged to clients** are lost?

| Mode | When a write is acknowledged | Acknowledged before the crash | The new primary has | Acknowledged writes lost | Latency of a write |
|---|---|---|---|---|---|
| asynchronous | at once, at `t` | 10 (`t` = 0…9) | 8 (`t` = 0…7) | **2** (`t` = 8, 9) | 0 |
| synchronous, one replica | after the fast replica received it, at `t + 2` | 8 (`t` = 0…7) | 8 | 0 | 2 ticks |

```mermaid
sequenceDiagram
    participant C as Client
    participant P as Primary
    participant R as Fast replica (+2)
    C->>P: t=8: write
    P-->>C: asynchronous: "done" at once
    Note over P: t=9: the primary dies
    P--xR: the write has not arrived (needs t=10)
    Note over R: becomes the primary without this write
```

With asynchronous replication 10 writes were acknowledged to clients but the new primary has only 8: two acknowledged writes are lost. With synchronous replication a write is acknowledged 2 ticks later, but no acknowledged write is lost: the client never got the writes at `t` = 8 and 9 as done. The trade-off "speed against durability" is the basis for choosing the mode. A middle option is a **quorum**: wait for acknowledgements from several replicas out of several (in PostgreSQL, `ANY 1 (replica1, replica2)` or `FIRST 2 (...)` in `synchronous_standby_names`).

> ⚠️ Verify: the syntax of `ANY`/`FIRST` in `synchronous_standby_names` is given from the PostgreSQL 17 documentation ("Synchronous Replication"); one synchronous replica was tested in this environment.


## Logical replication

Physical replication copies the **bytes** of the log: the replica is an exact copy of the whole server (all databases and tables) of the same version. **Logical** replication sends **row changes** ("a row … was inserted into table X"): individual tables can be replicated, to another version and even to another system. In PostgreSQL the primary publishes tables (`PUBLICATION`) and the receiver subscribes (`SUBSCRIPTION`). For the experiment the subscriber is another database of the same server (the primary is configured with `wal_level = logical`):

```text
subscriber> SELECT * FROM di11.docs;
 id |     name
----+--------------
  1 | existing row
(1 row)
publisher> INSERT INTO docs VALUES (2, 'two'), (3, 'three');
publisher> UPDATE docs SET name = 'TWO' WHERE id = 2;
publisher> DELETE FROM docs WHERE id = 3;
subscriber> SELECT * FROM di11.docs ORDER BY id;
 id |     name
----+--------------
  1 | existing row
  2 | TWO
(2 rows)
subscriber> INSERT INTO di11.docs VALUES (10, 'local row on the subscriber');
subscriber> SELECT * FROM di11.docs ORDER BY id;
 id |            name
----+-----------------------------
  1 | existing row
  2 | TWO
 10 | local row on the subscriber
(3 rows)
```

The subscriber received the already existing row on subscribing (the **initial copy**), and then `INSERT`, `UPDATE` and `DELETE`: after the changes the subscriber has rows 1 and 2 (`TWO`), row 3 is deleted. The local row 10, added on the subscriber, stays: logical replication does not prevent writing into the receiver (but conflicts, for example on a key, stop the apply).

Underneath is **logical decoding**: the log (WAL) is parsed into a stream of row changes. The `test_decoding` plugin shows it in a readable form:

```text
publisher> INSERT INTO items VALUES (7, 'seven');
publisher> UPDATE items SET name = 'SEVEN' WHERE id = 7;
publisher> SELECT data FROM pg_logical_slot_get_changes('td_slot', NULL, NULL);
                            data
------------------------------------------------------------
 BEGIN 3336
 table di11.items: INSERT: id[integer]:7 name[text]:'seven'
 COMMIT 3336
 BEGIN 3337
 table di11.items: UPDATE: id[integer]:7 name[text]:'SEVEN'
 COMMIT 3337
(6 rows)
```

Each transaction is `BEGIN … COMMIT`, inside — `INSERT`/`UPDATE` with column names and values. Consumers of such a stream are not only replicas but also change data capture (CDC) systems delivering to [Kafka](../../../kafka/overview.en.md) and search indexes.

| | Physical | Logical |
|---|---|---|
| What is sent | log bytes | row changes |
| Replica | an exact copy of the server, read-only | a separate database, writable |
| Versions | the same major version | different versions, even different DBMSs |
| Part of the data | no (the whole cluster) | yes (selected tables) |
| Structure (DDL) | replicated (bytes) | not replicated |
| Load | small | higher (parsing and applying) |

## Replication slots and log accumulation

A **slot** guarantees that the primary does not delete log the replica has not yet received. The flip side: if the replica vanished and the slot stayed, the log **accumulates endlessly** and can fill the disk. Slot state is visible in `pg_replication_slots`; unneeded slots are dropped (`pg_drop_replication_slot`). A limit is `max_slot_wal_keep_size`.

## Read anomalies from replicas and how to live with them

| Anomaly | Solution |
|---|---|
| I do not see my own write | read one's own data from the primary (or from a replica that has caught up to the write's log position) |
| Time goes backwards (different replicas) | pin the user to one replica |
| Stale reports | accept in advance (limit lag), monitor the delay |
| Reading right after a write in another request | pass the log position (LSN) and wait for it on the replica |

## Operations checklist

- Monitor lag (`pg_stat_replication`, on the replica the difference of `pg_last_wal_receive_lsn` and `pg_last_wal_replay_lsn`) and replication slots.
- After a switchover fence off the old primary and check timelines.
- Read from a replica only what tolerates staleness; the rest from the primary.
- For critical data use synchronous replication with a quorum.
- Regularly check that replicas can be restored: backups and replicas are different things (an erroneous `DELETE` is replicated).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: High Availability, Load Balancing, and Replication](https://www.postgresql.org/docs/17/high-availability.html)
- [PostgreSQL 17: Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [PostgreSQL 17: pg_basebackup](https://www.postgresql.org/docs/17/app-pgbasebackup.html)
- [PostgreSQL 17: Logical Replication](https://www.postgresql.org/docs/17/logical-replication.html)
- [PostgreSQL 17: Logical Decoding](https://www.postgresql.org/docs/17/logicaldecoding.html)
- [PostgreSQL 17: Synchronous Commit (synchronous_commit)](https://www.postgresql.org/docs/17/runtime-config-wal.html#GUC-SYNCHRONOUS-COMMIT)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 5 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
