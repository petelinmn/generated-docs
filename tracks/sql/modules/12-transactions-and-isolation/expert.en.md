---
title: "Transactions and isolation: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Transactions and isolation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**MVCC.** PostgreSQL does not make readers wait for writers: each row is stored in several versions with the creating (`xmin`) and deleting (`xmax`) transaction ids. A snapshot determines which versions are visible. At `READ COMMITTED` a snapshot is taken for each statement, at `REPEATABLE READ` and `SERIALIZABLE` — once per transaction (at its first statement, not at `BEGIN`).

**Write conflicts.** If a statement tries to change a row already changed by an uncommitted transaction, it waits. If that one committed: at `READ COMMITTED` the statement re-reads the row and applies the change to the new version (EvalPlanQual); at `REPEATABLE READ` and above — the error `could not serialize access due to concurrent update`.

**SERIALIZABLE (SSI).** Serializable Snapshot Isolation tracks read-write dependencies (predicate locks `SIReadLock`) and cancels a transaction when it finds a dangerous structure (two consecutive "rw" edges). False positives are possible. The application must retry canceled transactions (SQLSTATE `40001`, also `40P01` for deadlock).

**Locks.** Row locks are stored in the row version itself (not in a shared table), so the number of locked rows is not limited by memory. Table locks (`ACCESS SHARE` … `ACCESS EXCLUSIVE`) are taken implicitly: a plain `SELECT` takes the weakest, `ALTER TABLE` the strongest; visible in `pg_locks`.

**Durability.** Changes are written to the write-ahead log (WAL) first and flushed to disk at `COMMIT` (`synchronous_commit`). Data pages are written later, at a checkpoint.

**Nested transactions.** `SAVEPOINT` creates a subtransaction with its own id; a large number of them slows visibility checks.

## Reference

| Command / parameter | Purpose |
|---|---|
| `BEGIN [ISOLATION LEVEL ...]` / `START TRANSACTION` | start a transaction |
| `COMMIT` / `ROLLBACK` | commit / roll back |
| `SAVEPOINT s`, `ROLLBACK TO s`, `RELEASE s` | partial rollback |
| `SET TRANSACTION ISOLATION LEVEL ...` | level of the current transaction |
| `default_transaction_isolation` | default level (`read committed`) |
| `SELECT ... FOR UPDATE/NO KEY UPDATE/SHARE/KEY SHARE` | row locking |
| `NOWAIT`, `SKIP LOCKED` | do not wait / skip busy rows |
| `LOCK TABLE ... IN ... MODE` | explicit table lock |
| `lock_timeout`, `statement_timeout`, `idle_in_transaction_session_timeout` | timeouts |
| `deadlock_timeout` | how long before checking for deadlock (1 s) |
| SQLSTATE `40001` / `40P01` | serialization failure / deadlock — retry |

## Gotchas

### Gotcha 1. An aborted transaction

After the first error the remaining commands give "current transaction is aborted" and `COMMIT` rolls back (verified: balance 100).

### Gotcha 2. `READ UNCOMMITTED` is not a dirty read

`SHOW transaction_isolation` shows `read uncommitted` but there is no dirty read (verified: 100).

### Gotcha 3. Lost update at `READ COMMITTED`

Computing `150` in the application overwrote another transaction's `+10`: the result is 150, not 160 (verified).

### Gotcha 4. `FOR UPDATE` and the new value

The waiting `FOR UPDATE` got the already updated value 150 (verified): the row is re-read after waiting.

### Gotcha 5. Write skew at `REPEATABLE READ`

Both transactions committed, no one is on call (verified); only `SERIALIZABLE` cancels one.

### Gotcha 6. Serialization errors and deadlocks are normal

These are expected failures (`40001`, `40P01`); code must retry the transaction, not crash.

### Gotcha 7. A "hanging" transaction

An open transaction holds locks and blocks `VACUUM`; limit it with `idle_in_transaction_session_timeout`.

## Code review checklist

- [ ] Related changes run in one transaction, transactions are short.
- [ ] There is no "read → compute in code → write" cycle without `FOR UPDATE` or an atomic `UPDATE`.
- [ ] Locks are taken in one order (e.g. by `id`).
- [ ] `REPEATABLE READ`/`SERIALIZABLE` code has a retry on `40001`/`40P01`.
- [ ] No network calls or user waiting inside a transaction.
- [ ] `lock_timeout`/`statement_timeout`/`idle_in_transaction_session_timeout` are set.
- [ ] Job queues use `FOR UPDATE SKIP LOCKED`.

## Interview questions

**1. What is ACID?**

<details><summary>Answer</summary>

Atomicity, consistency, isolation, durability — transaction guarantees.

</details>

**2. (Trick) (Trick) What happens to a transaction after an error in one statement?**

<details><summary>Answer</summary>

In PostgreSQL it is aborted: further statements are rejected, `COMMIT` equals `ROLLBACK`; `ROLLBACK TO savepoint` is needed for partial recovery.

</details>

**3. What is the default isolation level and what does it guarantee?**

<details><summary>Answer</summary>

`READ COMMITTED`: no dirty reads; each statement sees fresh committed data.

</details>

**4. (Trick) (Trick) Is a dirty read possible in PostgreSQL with `READ UNCOMMITTED`?**

<details><summary>Answer</summary>

No: this level behaves as `READ COMMITTED` (verified).

</details>

**5. How does PostgreSQL's `REPEATABLE READ` differ from the standard?**

<details><summary>Answer</summary>

It also protects from phantoms (snapshot) but allows write skew.

</details>

**6. What is a lost update and how to avoid it?**

<details><summary>Answer</summary>

Two transactions read then write, overwriting each other. Fix: `SET x = x + n`, `FOR UPDATE`, `REPEATABLE READ` with retry or versioning.

</details>

**7. (Trick) (Trick) What does a waiting `SELECT ... FOR UPDATE` show after the competitor commits?**

<details><summary>Answer</summary>

The new value: the row is re-read (verified: 150, not 100).

</details>

**8. What is write skew and how to catch it?**

<details><summary>Answer</summary>

Transactions read a common condition and change different rows, breaking an invariant. `SERIALIZABLE` (retry on `40001`) or explicit locking catches it.

</details>

**9. How does a deadlock arise and how to avoid it?**

<details><summary>Answer</summary>

Circular lock waiting; lock in a consistent order, keep transactions short.

</details>

**10. (Trick) (Trick) How does `SKIP LOCKED` differ from `NOWAIT`?**

<details><summary>Answer</summary>

`NOWAIT` — an error on a busy row; `SKIP LOCKED` silently skips busy rows (the basis of queues).

</details>

**11. Why don't readers block writers in PostgreSQL?**

<details><summary>Answer</summary>

MVCC: a row has several versions, a reader sees its version by snapshot.

</details>

## Cheat sheet

```text
BEGIN … COMMIT/ROLLBACK   error → transaction aborted
READ COMMITTED (default)   RR = snapshot   SERIALIZABLE = retry 40001
lost update: SET x=x+n / FOR UPDATE
NOWAIT / SKIP LOCKED   deadlock: one order, short tx
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Transactions (tutorial)](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL: SELECT — The Locking Clause](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
