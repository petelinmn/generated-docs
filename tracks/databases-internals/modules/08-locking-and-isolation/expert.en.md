---
title: "Locking and isolation: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Locking and isolation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Granularity and intentions.** One can lock a database, table, page or row. Fine granularity raises concurrency but costs memory and time. To coordinate locks at different levels **intention locks** (IS/IX) are used: a transaction about to lock a row first marks the table "locks will exist inside". A request to lock the whole table is then checked quickly against the table without scanning rows. In PostgreSQL the table locks (`ROW SHARE`, `ROW EXCLUSIVE`, …) play this role, and rows are locked in `xmax` (verified: `pg_locks` shows no rows, only `RowExclusiveLock` on the table and index).

**Table lock modes.** Eight modes from the weak `ACCESS SHARE` (`SELECT`) to `ACCESS EXCLUSIVE` (`ALTER TABLE`, `DROP`, `VACUUM FULL`, `TRUNCATE`). `ROW EXCLUSIVE` is taken by `INSERT`/`UPDATE`/`DELETE`; it is compatible with itself, so writers of different rows do not interfere. `SHARE` (index creation) is incompatible with `ROW EXCLUSIVE`: while an index is being built, writes wait. `ACCESS EXCLUSIVE` is incompatible with everything, including `SELECT` (verified: a waiting `ALTER` also queued a later `SELECT`).

**Row lock modes.** Four: `FOR UPDATE` (the strongest), `FOR NO KEY UPDATE` (taken by a plain `UPDATE` that does not change a key), `FOR SHARE`, `FOR KEY SHARE` (taken by foreign key checks). The last one allows updating non-key columns of the parent row while it is referenced.

**The lock queue.** Lock requests stand in a queue; a request incompatible with a waiting one ahead waits itself, even if compatible with the holder (verified by the `ALTER`/`SELECT` scenario). This provides fairness (a writer does not starve) but creates cascades of waits.

**Deadlocks: detection versus timeout.** PostgreSQL runs a wait-for graph check after `deadlock_timeout` (1 s, verified) and aborts the transaction that found the cycle. Other systems (often distributed ones) just use a wait timeout: simpler, but non-guilty transactions become victims too.

**SSI internals.** On top of snapshots PostgreSQL places `SIREAD` predicate locks: they block nothing and only remember what a transaction has read (per relation, page or tuple). When another transaction writes to what was read, a read-write dependency (rw-dependency) is created. A dangerous structure is two consecutive rw-dependencies `T1 → T2 → T3` where `T3` committed first; then one of the transactions is aborted (in the verified example — the "pivot", the central transaction of the structure). False positives are possible: SSI is conservative and sometimes aborts safe transactions. Hence `SERIALIZABLE` requires a retry.

**Phantoms and predicates.** Locking existing rows does not protect against inserts of new rows matching the condition. Classic solutions are predicate locks (SSI) or index range locks (**next-key locks** in InnoDB at `REPEATABLE READ`).

**Escalation.** Some DBMSs replace many fine locks with one coarse lock (lock escalation, SQL Server) to save memory; the cost is lost concurrency. In PostgreSQL row locks take no lock manager memory and there is no escalation.

> ⚠️ Verify: table and row lock modes, SIREAD locks, InnoDB next-key locks and SQL Server escalation are described from documentation and literature (PostgreSQL documentation; Cahill et al., 2008); the lock manager model, `pg_locks`, the `ALTER` queue, the deadlock, write skew at `REPEATABLE READ`/`SERIALIZABLE`, `FOR UPDATE`, `SKIP LOCKED`/`NOWAIT` and advisory locks were verified by running.

## Reference

| Table mode | Taken by | Incompatible with |
|---|---|---|
| `ACCESS SHARE` | `SELECT` | only `ACCESS EXCLUSIVE` (verified) |
| `ROW EXCLUSIVE` | `INSERT`/`UPDATE`/`DELETE` (verified in `pg_locks`) | `SHARE` and stronger |
| `SHARE` | `CREATE INDEX` | `ROW EXCLUSIVE` and up |
| `ACCESS EXCLUSIVE` | `ALTER TABLE`, `DROP`, `TRUNCATE`, `VACUUM FULL` | everything (verified: a waiting `ALTER` blocks `SELECT`) |

| Row lock | Taken by |
|---|---|
| `FOR UPDATE` | an explicit query, `DELETE`, `UPDATE` of a key |
| `FOR NO KEY UPDATE` | a plain `UPDATE` |
| `FOR SHARE` / `FOR KEY SHARE` | an explicit query / a foreign key check |
| `SKIP LOCKED` / `NOWAIT` | skip busy rows / an immediate error (verified) |

| Setting | Default (verified) |
|---|---|
| `deadlock_timeout` | 1s |
| `lock_timeout` | 0 (no limit) |
| `max_locks_per_transaction` | 64 |

| Problem | What protects |
|---|---|
| lost update | `FOR UPDATE`, `REPEATABLE READ` (an error), an optimistic version |
| write skew | `SERIALIZABLE` (verified), `FOR UPDATE` on the rows checked (verified), constraints |
| deadlock | a single lock order, short transactions, a retry |

## Gotchas

### Gotcha 1. A reader queues behind `ALTER`

A `SELECT`, compatible with the holder, waits for the `ALTER TABLE` ahead of it (verified).

### Gotcha 2. Row locks are not in `pg_locks`

After an `UPDATE` of three rows `pg_locks` shows only the table, the index and the transaction id (verified).

### Gotcha 3. `REPEATABLE READ` does not protect against write skew

The number on call became 0 (verified); `SERIALIZABLE` or a lock protects.

### Gotcha 4. `SERIALIZABLE` without a retry is a bug

The second transaction got `could not serialize access`; without a retry the user sees a failure.

### Gotcha 5. `FOR UPDATE` does not protect against new rows

Existing rows are locked; an insert of a new matching row passes (a phantom).

### Gotcha 6. Different lock order

Two transactions walking the rows in opposite order gave `deadlock detected` (verified).

## Code review checklist

- [ ] Locks are taken in a single order in all code paths.
- [ ] Queues use `FOR UPDATE SKIP LOCKED`, not polling with waiting.
- [ ] Schema migrations run with `lock_timeout` and a retry.
- [ ] `SERIALIZABLE` transactions are retried on `40001`, and on `40P01` for deadlocks.
- [ ] An invariant over several rows is protected by a constraint, a lock or `SERIALIZABLE`.
- [ ] There are no network calls or long operations inside a locking transaction.
- [ ] Optimistic locking checks the affected row count.

## Interview questions

**1. Which locks are compatible: S/S, S/X, X/X?**

<details><summary>Answer</summary>

Only S/S: readers share, a writer is exclusive.

</details>

**2. What is strict 2PL?**

<details><summary>Answer</summary>

A transaction only acquires locks and releases them all at the end; nobody sees uncommitted data, it gives serializability.

</details>

**3. (Trick) (Trick) How many entries in `pg_locks` does an `UPDATE` of three rows create?**

<details><summary>Answer</summary>

None for rows: the lock is written in the version's `xmax`; you see the table and index (`RowExclusiveLock`) and the transaction id.

</details>

**4. What is `SKIP LOCKED` for?**

<details><summary>Answer</summary>

To skip locked rows: queue workers take different jobs without waiting.

</details>

**5. (Trick) (Trick) Why does a `SELECT` wait although locks do not obstruct readers?**

<details><summary>Answer</summary>

It queued behind a waiting `ALTER TABLE` (`ACCESS EXCLUSIVE`), which waits for a reader in an open transaction.

</details>

**6. How does a deadlock arise and how is it found?**

<details><summary>Answer</summary>

A cycle in the wait-for graph: each waits for the other's lock. The DBMS checks the graph after `deadlock_timeout` and aborts one transaction.

</details>

**7. How to avoid deadlocks?**

<details><summary>Answer</summary>

A single lock order, short transactions, a retry after `40P01`.

</details>

**8. Why did `REPEATABLE READ` let write skew through?**

<details><summary>Answer</summary>

The transactions wrote different rows — no write conflict; snapshot isolation does not track read-write dependencies.

</details>

**9. (Trick) (Trick) What happened at `SERIALIZABLE` in the second example?**

<details><summary>Answer</summary>

The second commit was rejected (`40001`, pivot); one doctor stayed on call. The transaction must be retried.

</details>

**10. How does `FOR UPDATE` solve the on-call problem?**

<details><summary>Answer</summary>

The second transaction waits for the first, then re-checks the condition and sees only the remaining doctor.

</details>

**11. What are SIREAD locks?**

<details><summary>Answer</summary>

SSI's predicate "locks": they block nothing and remember what was read to find rw-dependencies.

</details>

**12. Optimistic or pessimistic locking with rare conflicts?**

<details><summary>Answer</summary>

Optimistic (`version`): no waits, a retry on a rare conflict.

</details>

**13. What are intention locks?**

<details><summary>Answer</summary>

Marks at a higher level (table) about locks at a lower one (rows) so conflicts can be checked quickly. ⚠️ from documentation.

</details>

## Cheat sheet

```text
S/X: only S+S compatible; strict 2PL — until the end of the transaction
FOR UPDATE / SKIP LOCKED / NOWAIT; rows — in xmax, not in pg_locks
ALTER TABLE waits for a reader and queues others → lock_timeout
deadlock = a wait cycle; a single order + retry (40P01)
write skew: SERIALIZABLE (40001, retry) or FOR UPDATE
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL 17: Transaction Isolation (Serializable Isolation Level)](https://www.postgresql.org/docs/17/transaction-iso.html#XACT-SERIALIZABLE)
- [PostgreSQL 17: The SELECT command (The Locking Clause)](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL 17: The pg_locks view](https://www.postgresql.org/docs/17/view-pg-locks.html)
- [PostgreSQL 17: Lock Management settings (deadlock_timeout)](https://www.postgresql.org/docs/17/runtime-config-locks.html)
- Cahill, Röhm, Fekete. Serializable Isolation for Snapshot Databases, SIGMOD 2008
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
