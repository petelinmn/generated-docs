---
title: "Transactions: basics"
lang: en
track: postgresql
kind: module
doc: basics
slug: 06-transactions
part: 2
tags: [transaction, isolation-level, mvcc, locks, deadlock]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** `INSERT`, `UPDATE`, `SELECT` · **Time:** ~2 h

## What this module is about

In [module 03](../03-data-modeling-ddl/basics.en.md) constraints protected separate rows and [module 05](../05-indexes/basics.en.md) was about reading speed. A transfer of money between accounts in a shop consists of two changes: debit one and credit another. If only the first one is executed the money vanishes. By the end of the module the reader can:

- combine several commands into a transaction and roll it back;
- explain the ACID properties;
- use savepoints to undo a part of the work;
- understand what a transaction sees at the isolation level Read Committed.

## The model: a transaction is all or nothing

A **transaction** is a group of commands that looks like one indivisible operation to the others. A block is opened by `BEGIN`, committed by `COMMIT` and cancelled by `ROLLBACK`. Without `BEGIN` every command is its own transaction (autocommit). The guarantees are described by the abbreviation **ACID**: atomicity (all or nothing), consistency (constraints hold before and after), isolation (concurrent transactions do not see foreign unfinished work) and durability (what is committed survives a crash). An **isolation level** determines what a transaction sees of foreign committed changes; the default is **Read Committed**: each command sees a snapshot as of its start.

An analogy: a money transfer is an envelope with two notes "debit" and "credit". The envelope is either accepted entirely or returned to the sender; the bank does not execute half of the notes.

```mermaid
flowchart TD
  B[BEGIN] --> U1[debit account 1]
  U1 --> U2[credit account 2]
  U2 --> D{all succeeded?}
  D -->|yes| C[COMMIT: visible to others, durable]
  D -->|error| R[ROLLBACK: nothing changed]
```

## Data for the examples

All results were produced on PostgreSQL 17.11. Each example starts from this state.

```sql
CREATE TABLE accounts (id int PRIMARY KEY, balance int NOT NULL CHECK (balance >= 0));
INSERT INTO accounts VALUES (1, 100), (2, 100);
```

## ACID

| Property | Meaning |
|---|---|
| Atomicity | all changes of a transaction or none |
| Consistency | constraints hold before and after |
| Isolation | concurrent transactions do not see each other's unfinished work |
| Durability | committed changes survive a crash |

## BEGIN, COMMIT, ROLLBACK

Without `BEGIN` every statement is its own transaction (autocommit). `BEGIN` opens a block that `COMMIT` makes permanent and `ROLLBACK` discards.

## An error aborts the whole block

```sql
BEGIN;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE accounts SET balance = balance - 500 WHERE id = 2;
-- ERROR:  new row for relation "accounts" violates check constraint "accounts_balance_check"
SELECT 1;
-- ERROR:  current transaction is aborted, commands ignored until end of transaction block
COMMIT;   -- rolls back

SELECT id, balance FROM accounts ORDER BY id;   -- 1 100 | 2 100
```

The first update is undone too, although it succeeded.

## Savepoints

A savepoint lets you undo only a part.

```sql
BEGIN;
UPDATE accounts SET balance = 90 WHERE id = 1;
SAVEPOINT s;
UPDATE accounts SET balance = -1 WHERE id = 2;   -- ERROR: check constraint
ROLLBACK TO SAVEPOINT s;                         -- the transaction is usable again
COMMIT;
-- 1 90 | 2 100
```

## Read Committed

The default level. Every statement takes a new snapshot of committed data, so two identical queries in one transaction may differ:

```sql
-- A                                         -- B
BEGIN;
SELECT balance FROM accounts WHERE id = 1;   -- 100
                                             UPDATE accounts SET balance = 150 WHERE id = 1;
SELECT balance FROM accounts WHERE id = 1;   -- 150
COMMIT;
```

Uncommitted changes of others are never visible.

## A scenario: transfers between accounts and two sessions

The script `tx.sh` creates the table `accounts` from the section "Data for the examples" in the schema `m06` and then runs four experiments. The SQL files are run through `psql` in a pseudo-terminal so that the output follows the order of execution; for the last experiment two sessions work in parallel. The results were obtained on PostgreSQL 17.12.

`setup.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m06 CASCADE;
CREATE SCHEMA m06;
SET search_path = m06;
CREATE TABLE accounts (id int PRIMARY KEY, balance int NOT NULL CHECK (balance >= 0));
INSERT INTO accounts VALUES (1, 100), (2, 100);
```

`autocommit.sql`:

```sql
SET search_path = m06;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE accounts SET balance = balance + 30 WHERE id = 2 AND balance + 30 > 1000;
SELECT sum(balance) AS total_after_failed_transfer FROM accounts;
UPDATE accounts SET balance = 100;
```

`abort.sql`:

```sql
SET search_path = m06;
BEGIN;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE accounts SET balance = balance - 500 WHERE id = 2;
SELECT 1;
COMMIT;
SELECT id, balance FROM accounts ORDER BY id;
```

`savepoint.sql`:

```sql
SET search_path = m06;
BEGIN;
UPDATE accounts SET balance = 90 WHERE id = 1;
SAVEPOINT s;
UPDATE accounts SET balance = -1 WHERE id = 2;
ROLLBACK TO SAVEPOINT s;
UPDATE accounts SET balance = 110 WHERE id = 2;
COMMIT;
SELECT id, balance FROM accounts ORDER BY id;
UPDATE accounts SET balance = 100;
```

`sessionA.sql`:

```sql
SET search_path = m06;
BEGIN;
SELECT balance AS a_first_read FROM accounts WHERE id = 1;
SELECT pg_sleep(2);
SELECT balance AS a_second_read FROM accounts WHERE id = 1;
COMMIT;
```

`sessionB.sql`:

```sql
SET search_path = m06;
UPDATE accounts SET balance = 150 WHERE id = 1;
```

`tx.sh`:

```bash
#!/usr/bin/env bash
# Transactions on a toy bank: an error aborts the block, a savepoint saves part of the work,
# Read Committed shows a committed change of another session in the middle of a transaction.
set -u
export MSYS_NO_PATHCONV=1
sql() {  # run an SQL file through psql in a pseudo-terminal so output keeps its order
  docker cp "$1" learn-pgrw:/tmp/x_$1 >/dev/null
  docker exec -t learn-pgrw psql -U postgres -d learn -X -q -a -f "/tmp/x_$1" | tr -d '\r' | sed "s#psql:/tmp/x_$1:[0-9]*: ##"
}
sql setup.sql >/dev/null
echo "== without BEGIN every statement is its own transaction"
sql autocommit.sql
echo "== an error aborts the whole block"
sql abort.sql
echo "== a savepoint undoes only a part"
sql savepoint.sql
echo "== Read Committed: two sessions"
sql sessionA.sql > a.out &
sleep 1
sql sessionB.sql > b.out
wait
grep -A2 "a_first_read\|a_second_read" a.out | grep -E '^ +[0-9]+ *$' | tr -d ' ' | sed 's/^/A reads: /'
echo "B committed: $(grep -c UPDATE b.out) update (autocommit)"
```

```text
== without BEGIN every statement is its own transaction
SET search_path = m06;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE accounts SET balance = balance + 30 WHERE id = 2 AND balance + 30 > 1000;
SELECT sum(balance) AS total_after_failed_transfer FROM accounts;
 total_after_failed_transfer 
-----------------------------
                         170
(1 row)

UPDATE accounts SET balance = 100;
== an error aborts the whole block
SET search_path = m06;
BEGIN;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE accounts SET balance = balance - 500 WHERE id = 2;
ERROR:  new row for relation "accounts" violates check constraint "accounts_balance_check"
DETAIL:  Failing row contains (2, -400).
SELECT 1;
ERROR:  current transaction is aborted, commands ignored until end of transaction block
COMMIT;
SELECT id, balance FROM accounts ORDER BY id;
 id | balance 
----+---------
  1 |     100
  2 |     100
(2 rows)

== a savepoint undoes only a part
SET search_path = m06;
BEGIN;
UPDATE accounts SET balance = 90 WHERE id = 1;
SAVEPOINT s;
UPDATE accounts SET balance = -1 WHERE id = 2;
ERROR:  new row for relation "accounts" violates check constraint "accounts_balance_check"
DETAIL:  Failing row contains (2, -1).
ROLLBACK TO SAVEPOINT s;
UPDATE accounts SET balance = 110 WHERE id = 2;
COMMIT;
SELECT id, balance FROM accounts ORDER BY id;
 id | balance 
----+---------
  1 |      90
  2 |     110
(2 rows)

UPDATE accounts SET balance = 100;
== Read Committed: two sessions
A reads: 100
A reads: 150
B committed: 1 update (autocommit)
```

### Walkthrough

- Without `BEGIN` the first command was committed at once. The second found nothing (the condition did not hold) and the total on accounts became 170 instead of 200: 30 vanished. Two changes must be performed in one transaction.
- In the block `BEGIN … COMMIT` the second `UPDATE` violated `CHECK` (the balance would become negative). After that any command answers `current transaction is aborted` and `COMMIT` rolls everything back: the first `UPDATE` of account 1 is cancelled too, the balances are 100 and 100.
- The savepoint `s` allowed to cancel only the failed `UPDATE` (`ROLLBACK TO SAVEPOINT`) after which the transaction continued and committed the rest: 90 and 110.
- Session A read account 1 twice: first 100 and then 150. Between the reads session B committed an `UPDATE` and under Read Committed every command of A sees a fresh snapshot. Uncommitted changes of other sessions are never visible.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| several related changes | one transaction | separate commands with autocommit |
| partial cancellation inside a transaction | `SAVEPOINT` | cancelling the whole transaction without need |
| a report that must see a single snapshot | a higher isolation level ([advanced level](advanced.en.md)) | Read Committed: reads may diverge |
| long operations with external services | short transactions and the external call outside | a transaction held open during the call |
| consistency between different services | sagas and other patterns ([microservices track](../../../microservices/overview.en.md)) | one distributed transaction |

Comparison with analogues: in Redis transactions (`MULTI`/`EXEC`) group commands without a rollback ([Redis](../../../redis/overview.en.md)); in distributed systems consistency between nodes requires protocols like two-phase commit ([distributed systems track](../../../distributed-systems/overview.en.md)).

## Try it yourself

1. In session A run `BEGIN; UPDATE accounts SET balance = 999 WHERE id = 1;` and do not commit. What does session B read?
2. What does the state of a session show in `pg_stat_activity` if `BEGIN` is left without `COMMIT`?
3. Change the last command `COMMIT` in `abort.sql` to `ROLLBACK`. Does the result change?

<details>
<summary>Answers</summary>

1. The former committed value (checked by running: 150 and not 999). After `ROLLBACK` the value stays as it was.
2. `idle in transaction`: the session waits for commands, holds a snapshot and locks and hinders cleanup of old row versions so open transactions are not left.
3. No: after the error the block is already marked aborted and `COMMIT` performs a rollback anyway; the result is the same.

</details>

## Beginner mistakes

- ❌ Changing money in two separate autocommit statements → ✅ one transaction.
- ❌ Ignoring the error and continuing → ✅ `ROLLBACK`, or use a savepoint.
- ❌ Leaving a session "idle in transaction" → ✅ commit or roll back at once.
- ❌ Expecting a repeated query to return the same → ✅ not under Read Committed.

## Summary

- A transaction combines commands into one indivisible operation: `BEGIN`, `COMMIT`, `ROLLBACK`.
- ACID: atomicity, consistency, isolation, durability.
- An error in a block aborts the whole transaction; `SAVEPOINT` allows cancelling only a part.
- Under Read Committed (the default) each command sees a snapshot of committed data as of its start; foreign uncommitted changes are not visible.
- Transactions left open without need (`idle in transaction`) hold resources and hinder cleanup.

**Next:** the shop's queries become long and repeat. How to give them names and move logic into the database — in [module 07 on views and functions](../07-views-functions/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [PostgreSQL 17: transaction isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL 17: explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
