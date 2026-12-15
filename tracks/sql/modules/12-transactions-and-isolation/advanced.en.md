---
title: "Transactions and isolation: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Transactions and isolation: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Lost update

The classic "read in the application, compute, write" bug: S1 read 100, S2 added 10, S1 wrote `150` (100 + 50) and overwrote S2's addition. The result is 150 instead of 160:

```text
S1> BEGIN;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S2> UPDATE acc SET balance = balance + 10 WHERE id = 1;
S1> UPDATE acc SET balance = 150 WHERE id = 1;  -- 100 + 50, computed in the application
S1> COMMIT;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     150
(1 row)
```

**Fix 1: an atomic update.** Let the database compute: `SET balance = balance + 50`. The second transaction waits for the row lock and then applies its `+10` to the new value:

```text
S1> BEGIN;
S1> UPDATE acc SET balance = balance + 50 WHERE id = 1;
S2> UPDATE acc SET balance = balance + 10 WHERE id = 1;
    -- S2 is waiting ...
S1> COMMIT;
    -- S2 resumed
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     160
(1 row)
```

The result is 160.

**Fix 2: a locking read.** `SELECT ... FOR UPDATE` locks the row until the end of the transaction; a competitor waits:

```text
S1> BEGIN;
S1> SELECT balance FROM acc WHERE id = 1 FOR UPDATE;
 balance
---------
     100
(1 row)
S2> BEGIN;
S2> SELECT balance FROM acc WHERE id = 1 FOR UPDATE;
    -- S2 is waiting ...
S1> UPDATE acc SET balance = balance + 50 WHERE id = 1;
S1> COMMIT;
    -- S2 resumed:
 balance
---------
     150
(1 row)
S2> COMMIT;
```

S2 got the already updated value 150 (not 100). `FOR UPDATE NOWAIT` returns an error at once, `SKIP LOCKED` skips busy rows (the basis of job queues):

```text
S1> BEGIN;
S1> SELECT * FROM acc WHERE id = 1 FOR UPDATE;
 id | owner | balance
----+-------+---------
  1 | Ann   |     100
(1 row)
S2> SELECT * FROM acc WHERE id = 1 FOR UPDATE NOWAIT;
ERROR:  could not obtain lock on row in relation "acc"
S2> SELECT id FROM acc FOR UPDATE SKIP LOCKED;
 id
----
  2
(1 row)
S1> ROLLBACK;
```

## Write skew

Two transactions read the same condition and change **different** rows; each is correct alone, together they break the invariant "at least one on-call doctor". At `REPEATABLE READ` both commit successfully:

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) FROM doctors WHERE on_call;
 count
-------
     2
(1 row)
S2> SELECT count(*) FROM doctors WHERE on_call;
 count
-------
     2
(1 row)
S1> UPDATE doctors SET on_call = false WHERE name = 'Alice';
S2> UPDATE doctors SET on_call = false WHERE name = 'Bob';
S1> COMMIT;
S2> COMMIT;
S1> SELECT * FROM doctors ORDER BY name;
 name  | on_call
-------+---------
 Alice | f
 Bob   | f
(2 rows)
```

No one is on call. `SERIALIZABLE` detects such an anomaly and cancels one of the transactions:

```text
S1> BEGIN ISOLATION LEVEL SERIALIZABLE;
S2> BEGIN ISOLATION LEVEL SERIALIZABLE;
S1> SELECT count(*) FROM doctors WHERE on_call;
 count
-------
     2
(1 row)
S2> SELECT count(*) FROM doctors WHERE on_call;
 count
-------
     2
(1 row)
S1> UPDATE doctors SET on_call = false WHERE name = 'Alice';
S2> UPDATE doctors SET on_call = false WHERE name = 'Bob';
S1> COMMIT;
S2> COMMIT;
ERROR:  could not serialize access due to read/write dependencies among transactions
DETAIL:  Reason code: Canceled on identification as a pivot, during commit attempt.
HINT:  The transaction might succeed if retried.
S1> SELECT * FROM doctors ORDER BY name;
 name  | on_call
-------+---------
 Alice | f
 Bob   | t
(2 rows)
```

A transaction with a serialization error must be **retried** as a whole: the application must be ready for that.

## Deadlock

Two sessions lock rows in a different order and wait for each other. PostgreSQL detects the cycle (after `deadlock_timeout`, 1 second by default) and cancels one of the transactions:

```text
S1> BEGIN;
S2> BEGIN;
S1> UPDATE acc SET balance = balance - 1 WHERE id = 1;
S2> UPDATE acc SET balance = balance - 1 WHERE id = 2;
S1> UPDATE acc SET balance = balance - 1 WHERE id = 2;
    -- S1 is waiting ...
S2> UPDATE acc SET balance = balance - 1 WHERE id = 1;
    -- S1 resumed:
ERROR:  deadlock detected
DETAIL:  Process 21056 waits for ShareLock on transaction 1733; blocked by process 16160.
Process 16160 waits for ShareLock on transaction 1732; blocked by process 21056.
HINT:  See server log for query details.
CONTEXT:  while updating tuple (0,2) in relation "acc"
S1> ROLLBACK;
S2> ROLLBACK;
```

Which transaction is canceled is not guaranteed. Prevention: always lock rows in one order (e.g. ascending `id`) and keep transactions short.

## Lock timeout

`lock_timeout` limits lock waiting:

```text
S1> BEGIN;
S1> UPDATE acc SET balance = balance WHERE id = 1;
S2> SET lock_timeout = '300ms';
S2> UPDATE acc SET balance = 0 WHERE id = 1;
ERROR:  canceling statement due to lock timeout
CONTEXT:  while updating tuple (0,1) in relation "acc"
S1> ROLLBACK;
```

## Row lock modes

| Mode | Blocks | Conflicts with |
|---|---|---|
| `FOR UPDATE` | changes, deletes, other `FOR ...` | all modes |
| `FOR NO KEY UPDATE` | the same but allows `FOR KEY SHARE` | `FOR SHARE`, `FOR NO KEY UPDATE`, `FOR UPDATE` |
| `FOR SHARE` | changes and deletes (reading allowed to several) | `FOR UPDATE`, `FOR NO KEY UPDATE` |
| `FOR KEY SHARE` | deletion and key change | only `FOR UPDATE` |

Foreign keys take `FOR KEY SHARE` on the parent row, so inserting child rows does not interfere with updating the parent's non-key columns.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Transactions (tutorial)](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL: SELECT — The Locking Clause](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
