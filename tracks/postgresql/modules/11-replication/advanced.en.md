---
title: "Replication: advanced"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Replication: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The lab is from [basics](basics.en.md).

## Lag

An LSN (log sequence number) is a position in the WAL. The difference between positions measures lag. Pause replay on the standby:

```sql
-- standby
SELECT pg_wal_replay_pause();
-- primary
INSERT INTO t VALUES (3, 'c');
-- standby
SELECT count(*) FROM t;
SELECT pg_last_wal_receive_lsn() > pg_last_wal_replay_lsn() AS lagging;
SELECT pg_wal_replay_resume();
```

```text
 count
-------
     1

 lagging
---------
 t
```

The WAL was received but not replayed, so row `3` is invisible. On the primary watch `pg_stat_replication` (`sent_lsn`, `replay_lsn`, `write_lag`, `flush_lag`, `replay_lag`); on the standby, `pg_stat_wal_receiver` and `pg_last_xact_replay_timestamp()`.

## Synchronous replication

`synchronous_standby_names` on the primary lists the standbys whose confirmation `COMMIT` waits for. The name comes from `application_name` (here `walreceiver`).

```sql
ALTER SYSTEM SET synchronous_standby_names = 'walreceiver';
SELECT pg_reload_conf();
SELECT application_name, sync_state FROM pg_stat_replication;
```

```text
 application_name | sync_state
------------------+------------
 walreceiver      | sync
```

Now stop the standby (`docker stop sby`) and run an `INSERT`: it hangs. Interrupting the wait (`Ctrl+C` or `pg_cancel_backend`) **does not undo the transaction**:

```text
INSERT 0 1
WARNING:  canceling wait for synchronous replication due to user request
DETAIL:  The transaction has already committed locally, but might not have been replicated to the standby.
```

Return to asynchronous mode:

```sql
ALTER SYSTEM RESET synchronous_standby_names;
SELECT pg_reload_conf();
```

The waiting level is set by `synchronous_commit`:

| Value | `COMMIT` waits until |
|---|---|
| `on` (default) | WAL is on the primary's disk and, with a synchronous standby, on its disk |
| `remote_write` | the standby has handed WAL to its operating system |
| `remote_apply` | the standby has replayed the transaction: queries already see it |
| `local` | the local disk only |
| `off` | no wait for the WAL flush |

With several standbys: `FIRST 2 (s1, s2, s3)` is priority-based, `ANY 2 (s1, s2, s3)` is a quorum. With a single synchronous standby its failure stops writes, so have at least two candidates.

## Replication slots

A slot makes the primary keep WAL until the consumer has received it. This prevents gaps, but an abandoned slot fills `pg_wal`. The cap is `max_slot_wal_keep_size` (default `-1`, unlimited).

```sql
SELECT slot_name, slot_type, active,
       pg_size_pretty(pg_wal_lsn_diff(pg_current_wal_lsn(), restart_lsn)) AS retained
FROM pg_replication_slots;
```

Remove an unused slot with `SELECT pg_drop_replication_slot('name')`.

## Logical replication

It needs `wal_level = logical`. The publisher declares a publication, the subscriber a subscription. A third container:

```bash
docker run -d --name sub --network pgnet -e POSTGRES_PASSWORD=learn postgres:17-alpine
```

```sql
-- publisher (pri)
CREATE PUBLICATION pub FOR TABLE t;
-- subscriber (sub): the table must already exist
CREATE TABLE t (id int PRIMARY KEY, v text);
CREATE SUBSCRIPTION s
    CONNECTION 'host=pri dbname=postgres user=postgres password=learn'
    PUBLICATION pub;
```

```text
NOTICE:  created replication slot "s" on publisher
```

The subscription first copies existing rows, then receives changes. In production use a dedicated role, not `postgres`.

**DDL is not replicated.** Add a column on the publisher and insert a row:

```sql
ALTER TABLE t ADD COLUMN extra int;     -- publisher only
INSERT INTO t VALUES (10, 'x', 1);
```

```text
ERROR:  logical replication target relation "public.t" is missing replicated column: "extra"
```

The error appears in the subscriber's log and replication keeps retrying. After `ALTER TABLE t ADD COLUMN extra int` on the subscriber the row arrives. For additive changes: subscriber first, publisher second.

A **conflict** also stops the subscription:

```sql
INSERT INTO t VALUES (11, 'local', 0);    -- subscriber
INSERT INTO t VALUES (11, 'remote', 0);   -- publisher
```

```text
ERROR:  duplicate key value violates unique constraint "t_pkey"
DETAIL:  Key (id)=(11) already exists.
```

Delete the local row on the subscriber and replication resumes. The error counter is in `pg_stat_subscription_stats`.

**`UPDATE` and `DELETE` require a replica identity** (normally the primary key):

```sql
CREATE TABLE nopk (a int);
ALTER PUBLICATION pub ADD TABLE nopk;
INSERT INTO nopk VALUES (1);
UPDATE nopk SET a = 2;
```

```text
ERROR:  cannot update table "nopk" because it does not have a replica identity and publishes updates
HINT:  To enable updating the table, set REPLICA IDENTITY using ALTER TABLE.
```

Sequences (set them on the subscriber before switching over), large objects and views are not replicated either. `TRUNCATE` is.

## Failover

PostgreSQL does not fail over by itself: a standby is promoted with `pg_promote()` (or `pg_ctl promote`), while failure detection and client redirection come from external tools (Patroni, Kubernetes operators, managed services).

```sql
-- standby
SELECT pg_promote();
SELECT pg_is_in_recovery();
INSERT INTO t VALUES (100, 'new primary');
CHECKPOINT;
SELECT timeline_id FROM pg_control_checkpoint();
```

```text
 pg_is_in_recovery
-------------------
 f

 timeline_id
-------------
           2
```

The old primary, if alive, still accepts writes: split brain. Fence it off, then rebuild it or bring it back with `pg_rewind`.

## Best practices

- Monitor lag in bytes and time, and inactive slots.
- Rehearse failover.
- Set `max_slot_wal_keep_size`.

## Common mistakes

- ❌ A single synchronous standby → ✅ a quorum of several.
- ❌ Changing the schema on the publisher only → ✅ update the subscriber first.
- ❌ Not setting sequences after a logical migration → ✅ `setval` before enabling writes.

## Comparison with other tracks

[Kafka](../../../kafka/modules/07-replication-and-availability/overview.en.md) elects leaders inside the cluster (ISR, `acks=all`), while PostgreSQL needs an external coordinator. [RabbitMQ](../../../rabbitmq/modules/08-clustering/overview.en.md) quorum queues use consensus.

## Related materials

- [Consensus and coordination](../../../system-design/modules/12-consensus-and-coordination/overview.en.md)
- [Consistency and CAP](../../../system-design/modules/07-consistency-and-cap/overview.en.md)

## Sources

- [Log-Shipping Standby Servers](https://www.postgresql.org/docs/17/warm-standby.html)
- [Logical Replication](https://www.postgresql.org/docs/17/logical-replication.html)
- [Logical Replication Restrictions](https://www.postgresql.org/docs/17/logical-replication-restrictions.html)
