---
title: "Transactions and ACID: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 06-transactions-and-acid
part: 2
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Transactions and ACID: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL: transactions and isolation](../../../sql/modules/12-transactions-and-isolation/basics.en.md), [WAL and recovery](../04-wal-and-recovery/basics.en.md) · **Time:** ~2 h

A **transaction** is a group of operations that the database runs as a single unit. Its properties are summed up by **ACID**: Atomicity, Consistency, Isolation, Durability. The module takes each property through real PostgreSQL 17.5 and SQLite 3.50.4 examples and then builds a serializability check in Python 3.14. Output is copied from a run.

## Atomicity: all or nothing

A money transfer is two operations: debit and credit. If the second fails, the first must not stay. Here the second operation violates `CHECK (bal >= 0)`:

```sql
CREATE TABLE acc (id int PRIMARY KEY, bal int CHECK (bal >= 0));
INSERT INTO acc VALUES (1, 100), (2, 0);
BEGIN;
UPDATE acc SET bal = bal - 30 WHERE id = 1;
UPDATE acc SET bal = bal - 500 WHERE id = 1;
UPDATE acc SET bal = bal + 30 WHERE id = 2;
COMMIT;
SELECT * FROM acc ORDER BY id;
```

```text
ERROR:  new row for relation "acc" violates check constraint "acc_bal_check"
DETAIL:  Failing row contains (1, -430).
ERROR:  current transaction is aborted, commands ignored until end of transaction block
 id | bal
----+-----
  1 | 100
  2 |   0
(2 rows)
```

The first `UPDATE` ran, the second failed, and PostgreSQL put the transaction into the "aborted" state: every following command is rejected (`commands ignored until end of transaction block`), and `COMMIT` in that state acts as `ROLLBACK`. Balances stayed 100 and 0: neither the debit nor the credit. Rollback relies on the log and row versions: [module 04](../04-wal-and-recovery/basics.en.md) (undo/redo) and [module 07](../07-mvcc/basics.en.md).

### Savepoints

Part of a transaction can be rolled back too — to a **savepoint**:

```sql
BEGIN;
UPDATE acc SET bal = bal - 10 WHERE id = 1;
SAVEPOINT s1;
UPDATE acc SET bal = bal - 500 WHERE id = 1;
ROLLBACK TO s1;
UPDATE acc SET bal = bal + 10 WHERE id = 2;
COMMIT;
SELECT * FROM acc ORDER BY id;
```

```text
ERROR:  new row for relation "acc" violates check constraint "acc_bal_check"
DETAIL:  Failing row contains (1, -410).
 id | bal
----+-----
  1 |  90
  2 |  10
(2 rows)
```

The error in the third command rolled back only what happened after `SAVEPOINT s1`; the debit of 10 and the credit of 10 were committed together: 90 and 10. Savepoints are the basis of "try, and on error carry on" inside one transaction.

## Consistency: database invariants

**Consistency** means a transaction takes the database from one valid state to another where all declared constraints (`PRIMARY KEY`, `CHECK`, foreign keys) hold. Note that the *meaning* of an invariant is the application's responsibility; the database only checks what it was told. Sometimes a check is needed not after each command but at the end of the transaction — for that a constraint is made **deferrable**:

```sql
CREATE TABLE parent (id int PRIMARY KEY);
CREATE TABLE child (id int, pid int REFERENCES parent(id) DEFERRABLE INITIALLY DEFERRED);
BEGIN;
INSERT INTO child VALUES (1, 10);
INSERT INTO parent VALUES (10);
COMMIT;
BEGIN;
INSERT INTO child VALUES (2, 99);
COMMIT;
SELECT * FROM child;
```

```text
ERROR:  insert or update on table "child" violates foreign key constraint "child_pid_fkey"
DETAIL:  Key (pid)=(99) is not present in table "parent".
 id | pid
----+-----
  1 |  10
(1 row)
```

The child row `(1, 10)` was inserted before the parent `(10)`; the foreign key check ran at `COMMIT` and passed. The insert with `pid = 99` failed exactly at commit: `ERROR … Key (pid)=(99) is not present`. Only the correct row `(1, 10)` remained.

## Isolation: transactions do not see each other's mess

Until a transaction commits, others must not see its intermediate changes. How strictly is set by the **isolation level**. PostgreSQL names four levels per the standard, but only three actually differ:

```text
S1> BEGIN; UPDATE acc SET bal = 999 WHERE id = 2;
S2> BEGIN ISOLATION LEVEL READ UNCOMMITTED; SELECT bal FROM acc WHERE id = 2; SHOW transaction_isolation; COMMIT;
 bal
-----
  10
(1 row)

 transaction_isolation
-----------------------
 read uncommitted
(1 row)
S1> ROLLBACK;
S2> SHOW default_transaction_isolation;
 default_transaction_isolation
-------------------------------
 read committed
(1 row)
```

Transaction S2 asked for `READ UNCOMMITTED` but did not see the uncommitted value 999: it read 10. In PostgreSQL `READ UNCOMMITTED` behaves as `READ COMMITTED` (reading "dirty" data is impossible altogether), and the default is `read committed`. The differences between the other levels are in the [advanced level](advanced.en.md) and [module 08](../08-locking-and-isolation/basics.en.md).

## Durability

Committed data does not vanish on a crash: `COMMIT` returns only after the log is written to disk (`fsync`, [module 04](../04-wal-and-recovery/basics.en.md)). The price is latency on every `COMMIT`; it can be reduced by group commit or relaxed with settings (`synchronous_commit = off`: a crash may lose the latest commits but not corrupt the database).

## SQLite: the simplest case

SQLite stores the database in one file and allows **one writer** for the whole database. Let us check:

```python
import sqlite3, os, tempfile
p = os.path.join(tempfile.mkdtemp(), "t.db")
a = sqlite3.connect(p, timeout=0.2, isolation_level=None)
b = sqlite3.connect(p, timeout=0.2, isolation_level=None)
a.execute("CREATE TABLE t (id INTEGER PRIMARY KEY, v INT)")
a.execute("INSERT INTO t VALUES (1, 0)")
a.execute("BEGIN IMMEDIATE")                       # a takes the write lock for the whole database
a.execute("UPDATE t SET v = 1 WHERE id = 1")
try:
    b.execute("BEGIN IMMEDIATE")
except sqlite3.OperationalError as e:
    print("second writer:", e)
print("reader sees v =", b.execute("SELECT v FROM t WHERE id = 1").fetchone()[0], "(a has not committed)")
a.execute("COMMIT")
print("after commit, reader sees v =", b.execute("SELECT v FROM t WHERE id = 1").fetchone()[0])
print("journal_mode:", a.execute("PRAGMA journal_mode").fetchone()[0], " synchronous:", a.execute("PRAGMA synchronous").fetchone()[0])
```

```text
second writer: database is locked
reader sees v = 0 (a has not committed)
after commit, reader sees v = 1
journal_mode: delete  synchronous: 2
```

The second writer immediately got `database is locked` (timeout 0.2 s), and the reader saw the value before the commit: 0, and after the commit: 1. The default journal mode is `delete` (rollback journal), `synchronous = 2` (`FULL`): disk writes are durable. The simplicity is paid for in write concurrency.

## Key points

- ACID: atomicity (all or nothing), consistency (invariants), isolation (others' mess is invisible), durability (committed data survives).
- An error in PostgreSQL aborts the whole transaction; `SAVEPOINT` lets you roll back a part.
- A deferrable constraint is checked at `COMMIT`.
- `READ UNCOMMITTED` in PostgreSQL = `READ COMMITTED`; the default is `read committed`.
- SQLite: one writer for the whole database.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL 17: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
- [PostgreSQL 17: CREATE TABLE (DEFERRABLE constraints)](https://www.postgresql.org/docs/17/sql-createtable.html)
- [PostgreSQL 17: System Information Functions (pg_current_snapshot)](https://www.postgresql.org/docs/17/functions-info.html#FUNCTIONS-PG-SNAPSHOT)
- [SQLite: Transaction (BEGIN IMMEDIATE, locking)](https://www.sqlite.org/lang_transaction.html)
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Bernstein, Hadzilacos, Goodman. Concurrency Control and Recovery in Database Systems, 1987
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
