---
title: "Locking and isolation: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Locking and isolation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Deadlock

If transaction T1 waits for a lock held by T2 and T2 waits for a lock held by T1, neither will ever continue: this is a **deadlock**. The manager builds a **wait-for graph** and looks for a cycle in it:

```python
# (class LockManager from above)
lm = LockManager()
lm.request("T1", "a", "X")
lm.request("T2", "b", "X")
print("T1 X(b):", lm.request("T1", "b", "X"))      # T1 waits for T2
print("deadlock?", lm.find_deadlock())
print("T2 X(a):", lm.request("T2", "a", "X"))      # T2 waits for T1: a cycle
print("deadlock?", lm.find_deadlock())
lm.release_all("T2")                                # the victim is aborted, its locks are freed
print("T1 X(b) retry:", lm.request("T1", "b", "X"), " deadlock?", lm.find_deadlock())
```

```text
T1 X(b): False
deadlock? None
T2 X(a): False
deadlock? ['T1', 'T2']
T1 X(b) retry: True  deadlock? None
```

After the first request T1 waits for T2 but there is no cycle. When T2 requested T1's lock, the graph closed: the cycle `['T1', 'T2']`. One transaction (the victim) is aborted, its locks are released and the other continues. In PostgreSQL the same between two sessions:

```text
S1> BEGIN;
S2> BEGIN;
S1> UPDATE acc SET bal = bal - 10 WHERE id = 1;
S2> UPDATE acc SET bal = bal - 10 WHERE id = 2;
S1> UPDATE acc SET bal = bal + 10 WHERE id = 2;
    -- S1 is waiting ...
S2> UPDATE acc SET bal = bal + 10 WHERE id = 1;
    -- S1 resumed:
ERROR:  deadlock detected
DETAIL:  Process 22924 waits for ShareLock on transaction 2517; blocked by process 1912.
Process 1912 waits for ShareLock on transaction 2516; blocked by process 22924.
HINT:  See server log for query details.
CONTEXT:  while updating tuple (0,2) in relation "acc"
```

Each transaction took one row and then demanded its neighbor's row. PostgreSQL found the cycle and aborted one transaction (here it was S1): `ERROR: deadlock detected`, and `DETAIL` describes the wait chain. The other transaction continued at once (its `UPDATE` finished after S1's abort). Process numbers in the message change from run to run; which transaction becomes the victim is not known in advance.

Detection is not instant: it starts when a wait lasts longer than `deadlock_timeout`:

```sql
SHOW deadlock_timeout; SHOW lock_timeout; SHOW max_locks_per_transaction;
```

```text
 deadlock_timeout
------------------
 1s
(1 row)

 lock_timeout
--------------
 0
(1 row)

 max_locks_per_transaction
---------------------------
 64
(1 row)
```

The default is 1 second: so the cycle check does not waste time on short waits. `lock_timeout = 0` means "no limit".

**How to avoid it.** All transactions take locks in **one order** (for example, ascending `id`): then a cycle is impossible. Keep transactions short. The application must retry the transaction after `deadlock detected` (SQLSTATE `40P01`).

## Write skew and how to prevent it

From [module 06](../06-transactions-and-acid/advanced.en.md): two transactions read shared data, write different items and together break an invariant. The rule is "at least one doctor is on call". Both doctors are on call; each checks that two are on call and takes themselves off. First `REPEATABLE READ`:

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) AS on_call FROM doctors WHERE on_call;
 on_call
---------
       2
(1 row)
S2> SELECT count(*) AS on_call FROM doctors WHERE on_call;
 on_call
---------
       2
(1 row)
S1> UPDATE doctors SET on_call = false WHERE id = 1;
S2> UPDATE doctors SET on_call = false WHERE id = 2;
S1> COMMIT;
S2> COMMIT;
S1> SELECT count(*) AS on_call_after FROM doctors WHERE on_call;
 on_call_after
---------------
             0
(1 row)
```

Both transactions saw two doctors on call and committed updates of different rows — there is no write conflict — and in the end **nobody** is on call. The invariant is broken. The same scenario at `SERIALIZABLE`:

```text
S1> BEGIN ISOLATION LEVEL SERIALIZABLE;
S2> BEGIN ISOLATION LEVEL SERIALIZABLE;
S1> SELECT count(*) AS on_call FROM doctors WHERE on_call;
 on_call
---------
       2
(1 row)
S2> SELECT count(*) AS on_call FROM doctors WHERE on_call;
 on_call
---------
       2
(1 row)
S1> UPDATE doctors SET on_call = false WHERE id = 1;
S2> UPDATE doctors SET on_call = false WHERE id = 2;
S1> COMMIT;
S2> COMMIT;
ERROR:  could not serialize access due to read/write dependencies among transactions
DETAIL:  Reason code: Canceled on identification as a pivot, during commit attempt.
HINT:  The transaction might succeed if retried.
S1> SELECT count(*) AS on_call_after FROM doctors WHERE on_call;
 on_call_after
---------------
             1
(1 row)
```

The second commit was rejected: `could not serialize access due to read/write dependencies among transactions`, `Canceled on identification as a pivot`. One doctor is left on call, and the transaction can be retried (it will now see one doctor). PostgreSQL tracks read-write dependencies between transactions (**SSI**, serializable snapshot isolation) and aborts one of them when it finds a dangerous structure. The price is possible failures and tracking overhead; transactions must always be retried.

The second way is an **explicit lock**: read the rows with `FOR UPDATE` so that the second transaction waits for the first:

```text
S1> BEGIN;
S1> SELECT id FROM doctors WHERE on_call ORDER BY id FOR UPDATE;
 id
----
  1
  2
(2 rows)
S2> BEGIN;
S2> SELECT id FROM doctors WHERE on_call ORDER BY id FOR UPDATE;
    -- S2 is waiting ...
S1> UPDATE doctors SET on_call = false WHERE id = 1;
S1> COMMIT;
    -- S2 resumed:
 id
----
  2
(1 row)
S2> COMMIT;
```

S2 queued behind S1 on `FOR UPDATE`. When S1 went off call and committed, S2 continued and saw **only doctor 2**: the `WHERE on_call` condition was re-checked on the new row version. Now it knows only one doctor is left and can refuse to leave. This works at `READ COMMITTED` too, without `SERIALIZABLE`, but requires **all** competing transactions to lock the same set of rows.

## Which way to choose

| Way | Pros | Cons |
|---|---|---|
| `SERIALIZABLE` + retry | no need to guess what to lock; protects against all anomalies | failures possible; must retry |
| `FOR UPDATE` on the rows checked | predictable, no serialization failures | waits; easy to forget in one code path; does not protect against inserts of new rows |
| database constraints (`UNIQUE`, `EXCLUDE`, `CHECK`) | always checked by the database | do not express every invariant |
| an advisory lock on a key | protects an arbitrary invariant, including inserts | everyone must take it |

## Optimistic and pessimistic locking

**Pessimistic** — lock in advance (`FOR UPDATE`): reliable but waits. **Optimistic** — do not lock but check at write time that the row has not changed (a `version` column or `UPDATE … WHERE id = ? AND version = ?`): if 0 rows are affected, retry. Optimistic is better with rare conflicts, pessimistic with frequent ones.

## Operations checklist

- Locks are taken in a single order; transactions are short.
- Migrations run with `lock_timeout` and a retry.
- Job queue: `FOR UPDATE SKIP LOCKED`.
- Invariants over several rows are protected by `SERIALIZABLE` with a retry, an explicit lock or a constraint.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL 17: Transaction Isolation (Serializable Isolation Level)](https://www.postgresql.org/docs/17/transaction-iso.html#XACT-SERIALIZABLE)
- [PostgreSQL 17: The SELECT command (The Locking Clause)](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL 17: The pg_locks view](https://www.postgresql.org/docs/17/view-pg-locks.html)
- [PostgreSQL 17: Lock Management settings (deadlock_timeout)](https://www.postgresql.org/docs/17/runtime-config-locks.html)
- Cahill, Röhm, Fekete. Serializable Isolation for Snapshot Databases, SIGMOD 2008
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
