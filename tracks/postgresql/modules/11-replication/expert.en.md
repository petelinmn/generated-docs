---
title: "Replication: expert"
lang: en
track: postgresql
kind: module
doc: expert
slug: 11-replication
part: 3
tags: [replication,wal,logical-replication,failover]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Replication: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

```mermaid
flowchart LR
  B["backend"] --> W["WAL"]
  W --> S["walsender"]
  S --> R["walreceiver (standby)"]
  R --> P["startup process: replay"]
  W --> D["logical decoding"] --> A["apply worker (subscriber)"]
```

WAL is split into segments (16 MB by default). A file name encodes the timeline and the position:

```sql
SELECT pg_current_wal_lsn(), pg_walfile_name(pg_current_wal_lsn());
```

```text
 pg_current_wal_lsn |     pg_walfile_name
--------------------+--------------------------
 0/3031E98          | 000000010000000000000003
```

Your numbers will differ; the first eight digits of the name are the timeline number.

## Reference

### Settings

| Setting | Default | Where | Purpose |
|---|---|---|---|
| `wal_level` | `replica` | primary | `minimal`, `replica`, `logical`; changing it needs a restart |
| `max_wal_senders` | `10` | primary | WAL sending processes |
| `max_replication_slots` | `10` | primary | number of slots |
| `wal_keep_size` | `0` | primary | WAL reserve without slots |
| `max_slot_wal_keep_size` | `-1` | primary | cap on slot retention |
| `synchronous_standby_names` | empty | primary | synchronous standbys |
| `synchronous_commit` | `on` | session/transaction | what `COMMIT` waits for |
| `hot_standby` | `on` | standby | allow reads |
| `hot_standby_feedback` | `off` | standby | tell the primary which rows are needed |
| `max_standby_streaming_delay` | `30s` | standby | how long to wait before cancelling a conflicting query |
| `primary_conninfo`, `primary_slot_name` | — | standby | connection and slot |
| `recovery_target_timeline` | `latest` | standby | follow a new timeline |
| `wal_log_hints` | `off` | primary | needed by `pg_rewind` without data checksums |

### Objects and commands

| What | Command |
|---|---|
| physical slot | `pg_create_physical_replication_slot('name')`, `pg_basebackup -C -S` |
| drop a slot | `pg_drop_replication_slot('name')` |
| pause replay | `pg_wal_replay_pause()`, `pg_wal_replay_resume()` |
| promotion | `pg_promote()` |
| publication | `CREATE PUBLICATION p FOR TABLE t` / `FOR ALL TABLES` / `FOR TABLES IN SCHEMA s` |
| publication filters | `WHERE (...)`, column list, `publish = 'insert, update'` |
| partitioned table | `publish_via_partition_root` |
| subscription | `CREATE`, `ALTER ... ENABLE/DISABLE`, `ALTER ... REFRESH PUBLICATION`, `DROP SUBSCRIPTION` |
| replica identity | `ALTER TABLE t REPLICA IDENTITY DEFAULT \| USING INDEX i \| FULL \| NOTHING` |

A subscriber starts receiving a table newly added to a publication after `ALTER SUBSCRIPTION ... REFRESH PUBLICATION`.

### Other

- **Cascading replication:** a standby feeds further standbys. It is asynchronous only.
- **Failover slots:** a subscription with `failover = true` lets the logical slot be synchronized to a physical standby.
- **WAL archiving** (`archive_mode`, `archive_command`) complements streaming and is needed for point-in-time recovery.
- **`pg_rewind`** returns a former primary without a full copy. It needs `wal_log_hints` or data checksums, `full_page_writes`, and the WAL since the divergence.

## Conflicts on a standby

A long query on a standby may need row versions that the primary has already removed with `VACUUM`. After `max_standby_streaming_delay` the query is cancelled. Options: a longer delay (lag grows) or `hot_standby_feedback` (dead rows pile up on the primary).

## Publication filters

A publication can send only some rows and columns. For `UPDATE` and `DELETE` the filter and column list must agree with the replica identity: if the filter uses another column, the change is rejected on the publisher.

```sql
CREATE TABLE ev (id int PRIMARY KEY, region text, secret text);
CREATE PUBLICATION eu_only FOR TABLE ev (id, region) WHERE (region = 'eu');
INSERT INTO ev VALUES (1, 'eu', 's');
UPDATE ev SET region = 'us' WHERE id = 1;
```

```text
ERROR:  cannot update table "ev"
DETAIL:  Column used in the publication WHERE expression is not part of the replica identity.
```

## Gotchas

### A cancelled wait is not a rollback

`canceling wait for synchronous replication` means the row is already committed locally. An application that retries creates a duplicate.

### statement_timeout does not help

In our run `SET statement_timeout = '2s'` did not end the wait for a synchronous replica: only cancelling with `pg_cancel_backend` did.

### The old primary still accepts writes

After `pg_promote()` on the standby, an insert on the old primary still succeeds. Divergence has to be prevented from outside.

### A slot outlives its standby

A removed standby container leaves a slot with `active = f`, and WAL keeps piling up until the slot is dropped.

## Trade-offs and alternatives

| Option | Plus | Minus |
|---|---|---|
| Asynchronous | does not slow writes | the latest transactions can be lost |
| Synchronous | acknowledged data is on two nodes | latency; depends on the standby |
| Logical | selective, across versions | no DDL or sequences, conflicts |
| Disk or volume copies | independent of the database | infrastructure level |
| CDC from logical decoding | events into a broker | a separate system, slot monitoring |

## Interview questions

**1. What is WAL and why does replication need it?**

<details><summary>Answer</summary>

A change log written before the data files. Replaying it produces a copy.

</details>

**2. Physical versus logical replication?**

<details><summary>Answer</summary>

Physical copies the whole cluster byte by byte and the replica is read-only; logical sends row changes of selected tables and the subscriber is writable.

</details>

**3. Can asynchronous replication lose data?**

<details><summary>Answer</summary>

Yes: transactions acknowledged by the primary that did not reach the standby.

</details>

**4. What does `remote_apply` give?**

<details><summary>Answer</summary>

After `COMMIT` the change is visible on the synchronous standby.

</details>

**5. Trick: what if the only synchronous standby dies?**

<details><summary>Answer</summary>

Committing transactions wait. There is no automatic switch to asynchronous mode.

</details>

**6. Why use a slot and why is it dangerous?**

<details><summary>Answer</summary>

It retains WAL for a consumer; an abandoned slot fills the disk.

</details>

**7. Is DDL replicated logically?**

<details><summary>Answer</summary>

No.

</details>

**8. Why does `UPDATE` fail on a published table without a key?**

<details><summary>Answer</summary>

The subscriber cannot identify the row: there is no replica identity.

</details>

**9. What about sequences in a logical migration?**

<details><summary>Answer</summary>

They are not replicated; set the values by hand.

</details>

**10. What does `pg_promote()` do?**

<details><summary>Answer</summary>

Ends recovery; the standby starts accepting writes on a new timeline.

</details>

**11. What is split brain?**

<details><summary>Answer</summary>

Two nodes accept writes at once; fencing is required.

</details>

**12. Does PostgreSQL have automatic failover?**

<details><summary>Answer</summary>

Not in core; external tools provide it.

</details>

## Code review checklist

- The application does not read from a replica what it has just written without accounting for the lag.
- Every slot has an owner, monitoring and a `max_slot_wal_keep_size` limit.
- With logical replication a schema change goes to the subscriber first.
- Replicated tables have a replica identity.
- With synchronous replication there are at least two candidates.
- The failover plan says how the old primary is fenced off.

## Cheat sheet

- Copy: `pg_basebackup -R -X stream`.
- Monitoring: `pg_stat_replication`, `pg_replication_slots`.
- Logical: `wal_level=logical`, `PUBLICATION`, `SUBSCRIPTION`.
- Promotion: `pg_promote()`; fence the old primary.

## Related materials

- [Replication: system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Multi-region and recovery](../../../system-design/modules/16-multi-region-and-dr/overview.en.md)

## Sources

- [Replication settings](https://www.postgresql.org/docs/17/runtime-config-replication.html)
- [Hot Standby](https://www.postgresql.org/docs/17/hot-standby.html)
- [CREATE PUBLICATION](https://www.postgresql.org/docs/17/sql-createpublication.html)
- [Logical Replication Failover](https://www.postgresql.org/docs/17/logical-replication-failover.html)
- [pg_rewind](https://www.postgresql.org/docs/17/app-pgrewind.html)
