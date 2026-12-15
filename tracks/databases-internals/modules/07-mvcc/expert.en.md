---
title: "MVCC: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 07-mvcc
part: 2
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# MVCC: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The PostgreSQL visibility rule.** A tuple version is visible to a snapshot if its creator (`xmin`) committed before the snapshot (or is the current transaction with an earlier command) and (`xmax` is unset, or the deleting transaction did not commit before the snapshot, or aborted). The transaction status comes from the status log (`pg_xact`: two bits per transaction: in progress, committed, aborted); the result is remembered in the tuple header's hint bits so as not to consult the log again (verified: `xmin_committed`/`xmax_committed` were set after a read). A snapshot is `xmin:xmax:xip` ([module 06](../06-transactions-and-acid/advanced.en.md)).

**Version chains.** A new version is written on the same page if there is room, otherwise on another one; the old version's `t_ctid` points to the new one. Indexes lead to a version by `ctid`; in a normal update the new version gets entries in all indexes. In a HOT chain the indexes point to the first version and the rest are found inside the page along the chain.

**Pruning.** Dead HOT versions can be removed right when the page is accessed (page pruning), without a full `VACUUM`. Redirect pointers remain and space on the page is freed.

**VACUUM.** It scans the table (using the visibility map it skips pages where everything is visible to all), removes dead versions and index entries, updates the free space map and visibility map and freezes old versions. The cleanup horizon is set by the oldest snapshot among all transactions, so a single long transaction stops cleanup throughout the database (verified: 20,000 versions stayed).

**Concurrent update and READ COMMITTED.** If the row a transaction is about to update has already been updated by another, the first one waits for it to finish; after the commit PostgreSQL re-checks the `WHERE` condition on the new row version and applies the change to it (hence 85, not 90). At `REPEATABLE READ` the re-check is impossible: the fixed snapshot does not see the new version and the transaction is aborted.

**Alternative implementations.** In InnoDB (MySQL) and Oracle the table holds the **latest** version and old ones are reconstructed from the undo log: a reader applies undo records to return to its snapshot. Cleanup there is the removal of unneeded undo records (purge); table bloat is weaker, but a long transaction bloats undo and reading old data is costlier. In SQL Server, with snapshot modes enabled, row versions are kept in a version store in `tempdb`.

> ⚠️ Verify: the internals of `pg_xact`, pruning and the visibility map, and the implementations of InnoDB, Oracle and SQL Server are described from documentation and literature (Wu et al., 2017; PostgreSQL documentation); the model, tuple header fields, hint bits, the cleanup horizon, HOT counters and the concurrent update behavior were verified by running.

## Reference

| Tuple header field | Meaning |
|---|---|
| `t_xmin` | the transaction that created the version |
| `t_xmax` | the transaction that deleted or locked the version (0 — none) |
| `t_ctid` | pointer to the next version (to itself if it is the last) |
| `t_infomask` bit 256 / 1024 | hint bits: `xmin` / `xmax` committed (verified) |

| Scenario | `READ COMMITTED` | `REPEATABLE READ` |
|---|---|---|
| A read while another transaction has an uncommitted update | the old value, no waiting | the old value, no waiting |
| Updating a row changed by an unfinished transaction | waits, then applies to the new version (85) | waits, then a serialization error |

| Setting | Default (verified) |
|---|---|
| `autovacuum_freeze_max_age` | 200000000 |
| `vacuum_freeze_min_age` | 50000000 |
| `vacuum_freeze_table_age` | 150000000 |

| DBMS | Where old versions live | Cleanup |
|---|---|---|
| PostgreSQL | in the table (verified) | `VACUUM`, autovacuum |
| InnoDB | the undo log | ⚠️ Verify: purge, not run |
| Oracle | the undo tablespace | ⚠️ Verify: automatic, not run |
| SQL Server (snapshot modes) | the version store in `tempdb` | ⚠️ Verify: background cleanup, not run |
| SQLite WAL | the WAL log (verified by behavior) | checkpoint |

## Gotchas

### Gotcha 1. `VACUUM` does not shrink the file

After `VACUUM` the size stayed 5520 kB: the space is reused but not returned to the OS; returning it needs `VACUUM FULL` (with a lock).

### Gotcha 2. One update doubles the table

Updating all 20,000 rows gave 20,000 dead versions and a size of 5520 kB instead of 2760.

### Gotcha 3. One long transaction blocks cleanup of the whole database

An open `REPEATABLE READ` left all 20,000 dead versions after `VACUUM` (verified).

### Gotcha 4. An indexed column disables HOT

40 updates of an unindexed column were all HOT; of an indexed one — none (verified).

### Gotcha 5. `SELECT` does not block but does not see the latest either

The reader got 90 while another transaction held an uncommitted update (verified).

### Gotcha 6. A serialization error is not a failure

At `REPEATABLE READ` `could not serialize access due to concurrent update` is expected: the transaction must be retried.

## Code review checklist

- [ ] No transactions stay open longer than needed (`idle in transaction`).
- [ ] For frequently updated tables `fillfactor` and autovacuum thresholds are set.
- [ ] A mass update is split into batches so `VACUUM` can keep up.
- [ ] Expected serialization errors are handled by retrying the whole transaction.
- [ ] Frequently changing columns are not indexed needlessly (HOT is preserved).
- [ ] Transaction age (`age(datfrozenxid)`) and table bloat are monitored.

## Interview questions

**1. What is MVCC and what problem does it solve?**

<details><summary>Answer</summary>

Multiversioning: a row has several versions and a transaction sees versions by its snapshot. Readers do not wait for writers and vice versa.

</details>

**2. What does `UPDATE` physically do in PostgreSQL?**

<details><summary>Answer</summary>

Sets `t_xmax` on the old version and creates a new one; the old one's `t_ctid` points to the new.

</details>

**3. (Trick) (Trick) Does `DELETE` free space on the page?**

<details><summary>Answer</summary>

No: `t_xmax` is set and the version stays until `VACUUM`; visible rows 0 but the versions are physically on the page.

</details>

**4. What are hint bits for?**

<details><summary>Answer</summary>

To remember in the tuple header that the creator/deleter committed so as not to consult the status log (`pg_xact`) on every read.

</details>

**5. What happens on a concurrent row update at `READ COMMITTED`?**

<details><summary>Answer</summary>

The second waits, then re-checks the condition and applies the change to the new version: 100 − 10 − 5 = 85.

</details>

**6. (Trick) (Trick) And at `REPEATABLE READ`?**

<details><summary>Answer</summary>

Error `could not serialize access due to concurrent update`: the snapshot does not see the new version so the change cannot be applied. The transaction must be retried.

</details>

**7. What does `VACUUM` do?**

<details><summary>Answer</summary>

Removes dead versions and index entries, updates the free space and visibility maps, freezes old versions; it does not return space to the OS.

</details>

**8. Why does a table grow although the number of rows is the same?**

<details><summary>Answer</summary>

Dead versions: updating all 20,000 rows doubled the size; without `VACUUM` the space is not reused.

</details>

**9. (Trick) (Trick) Why did `VACUUM` remove nothing although the versions are dead?**

<details><summary>Answer</summary>

An old open transaction may still see them: the cleanup horizon is set by the oldest snapshot.

</details>

**10. When is an update HOT?**

<details><summary>Answer</summary>

If the changed columns are in no index and the same page has room; the indexes are untouched.

</details>

**11. What is freezing for?**

<details><summary>Answer</summary>

Transaction ids are 32-bit and compared in a circle; without freezing an old version would become "future" and vanish.

</details>

**12. How does the InnoDB MVCC implementation differ from PostgreSQL's?**

<details><summary>Answer</summary>

The table holds the latest version and old ones are reconstructed from the undo log; cleanup is purge. ⚠️ from documentation, not run.

</details>

**13. How does MVCC work in SQLite?**

<details><summary>Answer</summary>

In WAL mode a reader sees the database as of its start and does not block the writer; versions are kept in the log (verified). There is one writer.

</details>

## Cheat sheet

```text
version = (xmin, xmax, value); UPDATE = close the old + create a new one
the snapshot decides visibility; readers do not wait for writers
RC: waits and applies to the new version; RR: serialization error
VACUUM: remove dead, not return to the OS; VACUUM FULL: return, but locks
a long transaction holds the cleanup horizon; HOT = no index + room on the page
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Concurrency Control — Introduction (MVCC)](https://www.postgresql.org/docs/17/mvcc-intro.html)
- [PostgreSQL 17: Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [PostgreSQL 17: Heap-Only Tuples (HOT)](https://www.postgresql.org/docs/17/storage-hot.html)
- [PostgreSQL 17: Database Page Layout (tuple header)](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
- [PostgreSQL 17: pgstattuple](https://www.postgresql.org/docs/17/pgstattuple.html)
- [SQLite: Write-Ahead Logging](https://www.sqlite.org/wal.html)
- Wu et al. An Empirical Evaluation of In-Memory Multi-Version Concurrency Control, VLDB 2017
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
