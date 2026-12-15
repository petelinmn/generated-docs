---
title: "Transactions and ACID: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 06-transactions-and-acid
part: 2
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Transactions and ACID: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The log provides atomicity and durability.** Rollback on error and crash recovery use the same mechanisms: the log (WAL) and row versions ([module 04](../04-wal-and-recovery/expert.en.md)). In PostgreSQL rollback is cheap: the row versions of an aborted transaction simply stay invisible and are later cleaned by `VACUUM`; in a DBMS with in-place updates rollback requires applying undo records.

**Isolation is a choice between locks and versions.** Two classic implementations: **two-phase locking** (2PL: a transaction first only acquires locks, then only releases them; gives serializability, but readers and writers wait for each other) and **multiversioning** (MVCC: readers look at a snapshot and do not wait, [module 07](../07-mvcc/expert.en.md)). Modern systems combine them: PostgreSQL uses snapshots plus row locks on writes; SSI adds dependency tracking.

**Snapshot isolation and write skew.** Two transactions, each reading both rows and updating different ones, do not conflict on writes — there are no write-write conflicts — yet together they break an invariant (the precedence graph has a cycle of two read-write edges, as in the "write skew" schedule above). So snapshot isolation is not serializability; SSI detects the dangerous structure "two consecutive read-write dependencies" and aborts one of the transactions.

**Kinds of serializability.** Conflict serializability (checked by the graph) is a sufficient condition, not a necessary one: there is view serializability, which allows more schedules but is checked in exponential time (an NP-complete problem). Databases use the conflict kind as the practical one.

**Autocommit and transaction boundaries.** A command outside `BEGIN` runs in its own transaction (autocommit). Client drivers often begin a transaction implicitly; long open transactions hold old row versions and hinder `VACUUM` ([module 07](../07-mvcc/advanced.en.md)).

**DDL inside a transaction.** PostgreSQL runs most DDL transactionally (a table creation can be rolled back); in many other DBMSs DDL commits implicitly.

> ⚠️ Verify: the internals of 2PL, SSI and the complexity of view serializability are described from documentation and literature (Bernstein, Hadzilacos, Goodman; Berenson et al.); the precedence graph models and the PostgreSQL/SQLite behavior from the examples were verified by running.

## Reference

| Property | What it guarantees | What provides it |
|---|---|---|
| Atomicity | all or nothing | log, row versions, rollback |
| Consistency | schema invariants | constraints, triggers, the application |
| Isolation | parallel transactions do not interfere | locks, snapshots, SSI |
| Durability | committed data survives a crash | WAL + `fsync` |

| Level (standard) | Dirty read | Non-repeatable read | Phantom |
|---|---|---|---|
| `READ UNCOMMITTED` | allowed by the standard | allowed | allowed |
| `READ COMMITTED` | no | allowed | allowed |
| `REPEATABLE READ` | no | no | allowed by the standard |
| `SERIALIZABLE` | no | no | no |

| DBMS | Default | Notes |
|---|---|---|
| PostgreSQL 17 | `READ COMMITTED` (verified) | `READ UNCOMMITTED` = `READ COMMITTED` (verified); `REPEATABLE READ` is snapshot isolation; `SERIALIZABLE` is SSI |
| SQLite | serializable (one writer) | `BEGIN IMMEDIATE` takes the write lock (verified) |
| MySQL (InnoDB) | `REPEATABLE READ` | ⚠️ Verify: not run |
| SQL Server | `READ COMMITTED` | ⚠️ Verify: lock-based by default; snapshots are enabled by settings; not run |
| Oracle | `READ COMMITTED` | ⚠️ Verify: no `REPEATABLE READ`; not run |

## Gotchas

### Gotcha 1. An error aborts the whole transaction

After an error in PostgreSQL the next commands return `current transaction is aborted`; `COMMIT` acts as `ROLLBACK` (verified). A `SAVEPOINT` is needed to carry on.

### Gotcha 2. `READ UNCOMMITTED` does not read dirty data

The value 999 from an uncommitted transaction was not visible (10 was read, verified).

### Gotcha 3. The snapshot is not refreshed

At `REPEATABLE READ` S1's row, committed after the snapshot, stays invisible until the transaction ends (verified).

### Gotcha 4. Write skew passes under snapshot isolation

Two transactions that read shared data and write different items do not conflict on writes; the precedence graph has a cycle (verified by the model).

### Gotcha 5. Consistency is more than constraints

The database checks only what is declared; an invariant like "the sum of accounts is unchanged" must be guaranteed by code.

### Gotcha 6. Retrying after 40001

The whole transaction must be retried, not the last command; external side effects inside are not allowed.

## Code review checklist

- [ ] Every logically related operation runs in one transaction with a clear `COMMIT`/`ROLLBACK`.
- [ ] The isolation level is chosen deliberately and checked against the relevant anomalies (write skew, lost update).
- [ ] The code retries the whole transaction on `40001` and `40P01`.
- [ ] There are no external side effects (mail, payments) or long waits inside a transaction.
- [ ] Transactions are short: a long one holds versions and locks.
- [ ] Invariants that constraints cannot express are protected by a lock or `SERIALIZABLE`.

## Interview questions

**1. Spell out ACID.**

<details><summary>Answer</summary>

Atomicity (all or nothing), Consistency (invariants), Isolation (transactions do not interfere), Durability (committed data survives a crash).

</details>

**2. (Trick) (Trick) What does `COMMIT` do in an aborted PostgreSQL transaction?**

<details><summary>Answer</summary>

Acts as `ROLLBACK`: after an error the transaction is already aborted and nothing is committed (balances stayed 100 and 0).

</details>

**3. What is `SAVEPOINT` for?**

<details><summary>Answer</summary>

To roll back a part of a transaction and carry on: after `ROLLBACK TO s1` the transaction stays usable.

</details>

**4. When is a deferrable constraint checked?**

<details><summary>Answer</summary>

At `COMMIT` (for `INITIALLY DEFERRED`): so a child row can be inserted before the parent.

</details>

**5. (Trick) (Trick) Does `READ UNCOMMITTED` in PostgreSQL see uncommitted data?**

<details><summary>Answer</summary>

No: it behaves as `READ COMMITTED` (10 was read, not 999).

</details>

**6. What is serializability?**

<details><summary>Answer</summary>

The result of a parallel schedule equals the result of running the transactions one at a time in some order.

</details>

**7. How do you check conflict serializability?**

<details><summary>Answer</summary>

Build a precedence graph; the schedule is serializable if it has no cycle. A topological sort gives the order.

</details>

**8. How many of the 20 interleavings of two three-operation transactions are conflict-serializable?**

<details><summary>Answer</summary>

6 (verified by enumeration).

</details>

**9. What does the snapshot `2379:2381:2379` mean?**

<details><summary>Answer</summary>

`xmin:xmax:xip`: transactions before 2379 are finished, from 2381 not started, 2379 is in progress — its changes are invisible.

</details>

**10. (Trick) (Trick) What is write skew and can PostgreSQL's `REPEATABLE READ` prevent it?**

<details><summary>Answer</summary>

Two transactions read shared data, write different items and together break an invariant; no — `SERIALIZABLE` (SSI) or an explicit lock is needed.

</details>

**11. What should an application do on error 40001?**

<details><summary>Answer</summary>

Retry the whole transaction, with no external side effects inside.

</details>

**12. How does 2PL differ from MVCC?**

<details><summary>Answer</summary>

2PL: locks, readers and writers wait for each other; MVCC: readers see a snapshot and do not wait.

</details>

**13. Why does SQLite return `database is locked` to a second writer?**

<details><summary>Answer</summary>

A writer locks the whole database: one writes at a time, the second waits until the timeout and gets an error.

</details>

**14. What does durability need?**

<details><summary>Answer</summary>

The log written to disk (`fsync`) before `COMMIT` is acknowledged.

</details>

## Cheat sheet

```text
ACID: A all-or-nothing, C invariants, I isolation, D log+fsync
precedence graph without a cycle = serializable (6 of 20)
PG: default read committed; RU = RC; RR = snapshot; SERIALIZABLE = SSI
snapshot xmin:xmax:xip; 40001 → retry the whole transaction
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL 17: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
- [PostgreSQL 17: CREATE TABLE (DEFERRABLE constraints)](https://www.postgresql.org/docs/17/sql-createtable.html)
- [PostgreSQL 17: System Information Functions (pg_current_snapshot)](https://www.postgresql.org/docs/17/functions-info.html#FUNCTIONS-PG-SNAPSHOT)
- [SQLite: Transaction (BEGIN IMMEDIATE, locking)](https://www.sqlite.org/lang_transaction.html)
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Bernstein, Hadzilacos, Goodman. Concurrency Control and Recovery in Database Systems, 1987
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
