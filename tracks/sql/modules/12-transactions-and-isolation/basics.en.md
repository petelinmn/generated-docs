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
updated: 2026-12-24
---

# Transactions and isolation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Data modification](../05-data-modification/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 05](../05-data-modification/basics.en.md) each modifying command ran on its own and in [module 11](../11-query-plans/basics.en.md) queries read data that nobody changed. In a real system dozens of users work at the same time. By the end of the module the reader can:

- group commands into a transaction and roll it back entirely or partly (`SAVEPOINT`);
- choose an isolation level and know which anomalies it allows;
- protect against a lost update and write skew.

## The model: a bank operation

A **transaction** is a group of commands executed as one whole: a money transfer is a debit of one account and a credit of another and one half must not remain alone. The **ACID** properties describe what the database guarantees. **Isolation** is the degree to which concurrent transactions “do not see” each other. Ideal isolation (serial execution) is expensive, so the SQL standard defines **isolation levels**: the higher it is, the fewer anomalies and the more cases when a transaction has to be retried. The analogy is a queue in a bank branch: customers can be served one at a time (strict but slow) or in parallel at several windows (fast but rules are needed so that two clerks do not change one account blindly).

```mermaid
sequenceDiagram
  participant S1 as session 1
  participant DB as database
  participant S2 as session 2
  S1->>DB: BEGIN, read balance
  S2->>DB: BEGIN, read balance
  S1->>DB: write, COMMIT
  S2->>DB: write, COMMIT
  Note over DB: isolation level decides what S2 sees and whether it fails
```

## Preparation

The module uses two tables. `acc(id, owner, balance)` with the constraint `balance >= 0` holds the accounts of Ann (100) and Bob (50); `doctors(name, on_call)` holds two doctors on call, Alice and Bob. The experiments with two sessions run in two simultaneously open `psql` windows connected to one database: lines `S1>` and `S2>` are commands of the first and second window in execution order and the real output is under them. Process and transaction numbers in a deadlock message differ on another machine.

```sql
CREATE TABLE acc (id int PRIMARY KEY, owner text, balance int CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 'Ann', 100), (2, 'Bob', 50);
CREATE TABLE doctors (name text PRIMARY KEY, on_call boolean NOT NULL);
INSERT INTO doctors VALUES ('Alice', true), ('Bob', true);
```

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

## A scenario: a lost update and write skew

Two sessions work with one database: `S1>` is the first `psql` window, `S2>` the second and the commands are in execution order. Four experiments: a lost update with “read, compute, write”, its fix with `SELECT ... FOR UPDATE`, write skew on `REPEATABLE READ` and the same scenario on `SERIALIZABLE`.

```text
S1> BEGIN;
S1> SELECT balance FROM acc WHERE id = 1;
 balance 
---------
     130
(1 row)
S2> BEGIN;
S2> SELECT balance FROM acc WHERE id = 1;
 balance 
---------
     130
(1 row)
S1> UPDATE acc SET balance = 100 + 10 WHERE id = 1;
S1> COMMIT;
S2> UPDATE acc SET balance = 100 + 20 WHERE id = 1;
S2> COMMIT;
S1> SELECT balance FROM acc WHERE id = 1;
 balance 
---------
     120
(1 row)
S1> UPDATE acc SET balance = 100 WHERE id = 1;
S1> BEGIN;
S1> SELECT balance FROM acc WHERE id = 1 FOR UPDATE;
 balance 
---------
     100
(1 row)
S2> BEGIN;
S2> SELECT balance FROM acc WHERE id = 1 FOR UPDATE;
-- waits for S1 ...
S1> UPDATE acc SET balance = 100 + 10 WHERE id = 1;
S1> COMMIT;
-- S2: the waiting command now returns
 balance 
---------
     110
(1 row)
S2> UPDATE acc SET balance = 110 + 20 WHERE id = 1;
S2> COMMIT;
S1> SELECT balance FROM acc WHERE id = 1;
 balance 
---------
     130
(1 row)
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     1
(1 row)
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     1
(1 row)
S1> UPDATE doctors SET on_call = false WHERE name = 'Alice';
S2> UPDATE doctors SET on_call = false WHERE name = 'Bob';
S1> COMMIT;
S2> COMMIT;
S1> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     0
(1 row)
S1> UPDATE doctors SET on_call = true;
S1> BEGIN ISOLATION LEVEL SERIALIZABLE;
S1> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     2
(1 row)
S2> BEGIN ISOLATION LEVEL SERIALIZABLE;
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
S1> SELECT count(*) FROM doctors WHERE on_call;
 count 
-------
     1
(1 row)
```

### Walkthrough

- Experiment 1: both sessions read 100, the first wrote 110 and committed and the second wrote 120. The result is 120: the increment of the first session (+10) is lost. On `READ COMMITTED` the `UPDATE` does not notice that the value changed after the read.
- Experiment 2: `FOR UPDATE` locks the row. The second session waits (`waits for S1`) until the first does `COMMIT` and then reads the new value 110. The result is 130 = 100 + 10 + 20: both increments are counted.
- Experiment 3: both doctors checked that two are on call and each went off call. The sessions changed different rows, so there is no write conflict and on `REPEATABLE READ` both transactions are committed and 0 doctors are on call: the invariant “somebody is on call” is broken.
- Experiment 4: on `SERIALIZABLE` the second commit is rejected: `could not serialize access due to read/write dependencies among transactions`. The transaction must be retried; on the retry it will see that only one doctor is left. The result is 1 doctor on call.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a transfer between accounts, an order with several lines | a transaction `BEGIN … COMMIT` | separate commands with autocommit |
| a partial rollback in a loop or on an error of one row | `SAVEPOINT` | rolling back the whole transaction |
| a counter, a balance, an increment | an atomic `UPDATE … SET x = x + 1` | “read, compute, write” in the application |
| read a row and then change it | `SELECT … FOR UPDATE` | a plain `SELECT` on `READ COMMITTED` |
| consistent reports for one moment | `REPEATABLE READ` | `READ COMMITTED`: two queries see different data |
| an invariant over several rows (doctors on call) | `SERIALIZABLE` with a retry | `REPEATABLE READ`: write skew |
| a very long transaction | avoid: it holds locks and hinders cleanup | a transaction for a whole user session |

Comparison with analogues: Isolation levels are organised differently in different DBMSs: the default in PostgreSQL and Oracle is `READ COMMITTED`, in MySQL (InnoDB) `REPEATABLE READ` and in SQL Server `READ COMMITTED` with locks unless versioning mode is on ([dialects](../15-dialects/basics.en.md)). In PostgreSQL a read does not block a write thanks to row versions (MVCC, [details](../../../databases-internals/modules/07-mvcc/basics.en.md)). Locks and isolation from the inside are covered by [the database internals track](../../../databases-internals/modules/08-locking-and-isolation/basics.en.md); distributed transactions are in [distributed systems](../../../distributed-systems/overview.en.md). [MongoDB](../../../mongodb/overview.en.md) has multi-document transactions but an operation on one document is usually atomic without them.

## Try it yourself

1. What happens to commands after an error inside a transaction and how does `COMMIT` end?
2. Why can two identical `SELECT`s in one transaction return different results on `READ COMMITTED`?
3. How does `SERIALIZABLE` differ from `REPEATABLE READ` in the scenario with doctors on call?

<details>
<summary>Answers</summary>

1. The transaction becomes “aborted”: commands are rejected until `ROLLBACK` and `COMMIT` rolls everything back (section “BEGIN, COMMIT, ROLLBACK”).
2. Each command sees the data committed by its start; between the two `SELECT`s another session could `COMMIT` (section “Read Committed: non-repeatable read”).
3. `REPEATABLE READ` lets write skew through: both transactions are committed and 0 doctors are on call. `SERIALIZABLE` rejects one of them and it must be retried (experiments 3 and 4 of the scenario).

</details>

## Summary

- A transaction groups commands: all run or none; an error puts it into the aborted state and `SAVEPOINT` allows rolling back a part.
- ACID: atomicity, consistency, isolation, durability.
- `READ COMMITTED` (default) sees the data as of the start of each command; `REPEATABLE READ` as of the start of the transaction; `SERIALIZABLE` removes all anomalies at the price of retries.
- A lost update is prevented with an atomic `UPDATE` or `SELECT … FOR UPDATE`.
- Transactions rejected with a serialization error must be retried.

**Next:** transactions protect data under simultaneous work but do not define how tables are organised. How to design a schema is in [module 13](../13-schema-design/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Transactions (tutorial)](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL: SELECT — The Locking Clause](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
