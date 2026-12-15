---
title: "Transactions and isolation: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Transactions and isolation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Data modification](../05-data-modification/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. Tables: `acc(id, owner, balance)` with a `balance >= 0` check — Ann (100) and Bob (50); `doctors(name, on_call)` — two on-call doctors, Alice and Bob. Multi-session experiments ran in two simultaneously open `psql` sessions: lines `S1>` and `S2>` are commands of the first and second session in execution order, with the real output below them. Process and transaction numbers in the deadlock message will differ for you.

A **transaction** is a group of statements executed as a whole. The **ACID** properties:

| Property | Meaning |
|---|---|
| **A**tomicity | all or nothing |
| **C**onsistency | a transaction takes the database from a valid state to a valid state (constraints hold) |
| **I**solation | concurrent transactions do not interfere "too much" |
| **D**urability | committed data survives a crash |

## BEGIN, COMMIT, ROLLBACK

If a statement in a transaction fails, the transaction in PostgreSQL becomes "aborted": the remaining statements are rejected until `ROLLBACK`. Withdrawing 80 twice from a balance of 100 violates the `CHECK`:

```sql
BEGIN;
UPDATE acc SET balance = balance - 80 WHERE id = 1;
UPDATE acc SET balance = balance - 80 WHERE id = 1;
SELECT balance FROM acc WHERE id = 1;
COMMIT;
SELECT balance FROM acc WHERE id = 1;
```

```text
ERROR:  new row for relation "acc" violates check constraint "acc_balance_check"
DETAIL:  Failing row contains (1, Ann, -60).
ERROR:  current transaction is aborted, commands ignored until end of transaction block
 balance
---------
     100
(1 row)
```

Note: an error, then "current transaction is aborted", and `COMMIT` rolled everything back — the balance stayed 100. Without an explicit transaction each statement commits itself (autocommit).

## SAVEPOINT

A savepoint lets you roll back part of a transaction without losing the rest:

```sql
BEGIN;
UPDATE acc SET balance = balance - 30 WHERE id = 1;
SAVEPOINT s1;
UPDATE acc SET balance = balance - 999 WHERE id = 2;
ROLLBACK TO s1;
UPDATE acc SET balance = balance + 30 WHERE id = 2;
COMMIT;
SELECT * FROM acc ORDER BY id;
```

```text
ERROR:  new row for relation "acc" violates check constraint "acc_balance_check"
DETAIL:  Failing row contains (2, Bob, -949).
 id | owner | balance
----+-------+---------
  1 | Ann   |      70
  2 | Bob   |      80
(2 rows)
```

The failed `UPDATE ... - 999` was rolled back to `s1`, other changes (minus 30 for Ann, plus 30 for Bob) were committed.

## Isolation levels

The SQL standard defines four levels by which anomalies they allow. In PostgreSQL:

| Level | Dirty read | Non-repeatable read | Phantom | Serialization anomaly |
|---|---|---|---|---|
| `READ UNCOMMITTED` | no (as `READ COMMITTED`) | possible | possible | possible |
| `READ COMMITTED` (default) | no | possible | possible | possible |
| `REPEATABLE READ` | no | no | no | possible |
| `SERIALIZABLE` | no | no | no | no |

The default level:

```sql
SHOW transaction_isolation;
```

```text
 transaction_isolation
-----------------------
 read committed
(1 row)
```

### Dirty reads are impossible

Session 1 changed a row but did not commit; session 2 sees the old value:

```text
S1> BEGIN;
S1> UPDATE acc SET balance = 0 WHERE id = 1;
S2> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S1> ROLLBACK;
```

Even an explicit `READ UNCOMMITTED` in PostgreSQL behaves as `READ COMMITTED`:

```text
S1> BEGIN;
S1> UPDATE acc SET balance = 0 WHERE id = 1;
S2> BEGIN ISOLATION LEVEL READ UNCOMMITTED;
S2> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S2> COMMIT;
S1> ROLLBACK;
```

### Read Committed: non-repeatable read

Each statement sees data committed by its start. So two identical `SELECT`s in one transaction can differ:

```text
S1> BEGIN;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S2> UPDATE acc SET balance = 200 WHERE id = 1;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     200
(1 row)
S1> COMMIT;
```

### Repeatable Read: a snapshot

The transaction works with a single data snapshot taken at its first statement:

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S2> UPDATE acc SET balance = 200 WHERE id = 1;
S1> SELECT balance FROM acc WHERE id = 1;
 balance
---------
     100
(1 row)
S1> UPDATE acc SET balance = balance + 1 WHERE id = 1;
ERROR:  could not serialize access due to concurrent update
S1> ROLLBACK;
```

The second `SELECT` still shows 100. And an attempt to change a row that another transaction already changed and committed is a serialization failure: the transaction must be **retried**. Phantoms are also absent at this level in PostgreSQL:

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) FROM acc;
 count
-------
     2
(1 row)
S2> INSERT INTO acc VALUES (3,'Cid',10);
S1> SELECT count(*) FROM acc;
 count
-------
     2
(1 row)
S1> COMMIT;
S1> SELECT count(*) FROM acc;
 count
-------
     3
(1 row)
```

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Transactions (tutorial)](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL: SELECT — The Locking Clause](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
