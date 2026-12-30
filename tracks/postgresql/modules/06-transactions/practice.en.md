---
title: "Practicum: Transactions"
lang: en
track: postgresql
kind: module
doc: practice
slug: 06-transactions
part: 2
tags: [transaction, isolation-level, mvcc, locks, deadlock]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Practicum: Transactions

🌐 [Русский](practice.ru.md) · **English**

Atomicity, savepoints and two concurrent sessions. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `pg-practice` container with no published ports, and `psql` inside it runs the commands. The `q` function passes SQL from the terminal to `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Part 1. A bank of two accounts

```bash
q -d learn -a <<'SQL'
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m06 CASCADE;
CREATE SCHEMA m06;
SET search_path = m06;
CREATE TABLE accounts (id int PRIMARY KEY, balance int NOT NULL CHECK (balance >= 0));
INSERT INTO accounts VALUES (1, 100), (2, 100);
SQL
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m06 CASCADE;
DROP SCHEMA
CREATE SCHEMA m06;
CREATE SCHEMA
SET search_path = m06;
SET
CREATE TABLE accounts (id int PRIMARY KEY, balance int NOT NULL CHECK (balance >= 0));
CREATE TABLE
INSERT INTO accounts VALUES (1, 100), (2, 100);
INSERT 0 2
```

**Check:** Two accounts with 100 each.

## Part 2. Without BEGIN every statement is its own transaction

```bash
q -d learn -a <<'SQL'
SET search_path = m06;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE accounts SET balance = balance + 30 WHERE id = 2 AND balance + 30 > 1000;
SELECT sum(balance) AS total_after_failed_transfer FROM accounts;
UPDATE accounts SET balance = 100;
SQL
```

```text
SET search_path = m06;
SET
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE 1
UPDATE accounts SET balance = balance + 30 WHERE id = 2 AND balance + 30 > 1000;
UPDATE 0
SELECT sum(balance) AS total_after_failed_transfer FROM accounts;
 total_after_failed_transfer
-----------------------------
                         170
(1 row)

UPDATE accounts SET balance = 100;
UPDATE 2
```

**Check:** The debit happened, the credit matched no row: money "vanished" (total 170).

## Part 3. An error aborts the whole block

```bash
q -d learn <<'SQL'
UPDATE m06.accounts SET balance = 100;
SQL
q -d learn -a <<'SQL'
SET search_path = m06;
BEGIN;
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE accounts SET balance = balance - 500 WHERE id = 2;
SELECT 1;
COMMIT;
SELECT id, balance FROM accounts ORDER BY id;
SQL
```

```text
UPDATE 2
SET search_path = m06;
SET
BEGIN;
BEGIN
UPDATE accounts SET balance = balance - 30 WHERE id = 1;
UPDATE 1
UPDATE accounts SET balance = balance - 500 WHERE id = 2;
ERROR:  new row for relation "accounts" violates check constraint "accounts_balance_check"
DETAIL:  Failing row contains (2, -400).
SELECT 1;
ERROR:  current transaction is aborted, commands ignored until end of transaction block
COMMIT;
ROLLBACK
SELECT id, balance FROM accounts ORDER BY id;
 id | balance
----+---------
  1 |     100
  2 |     100
(2 rows)
```

**Check:** After the error every statement is rejected and `COMMIT` rolls the block back: balances are unchanged.

## Part 4. Savepoint

```bash
q -d learn -a <<'SQL'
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
SQL
```

```text
SET search_path = m06;
SET
BEGIN;
BEGIN
UPDATE accounts SET balance = 90 WHERE id = 1;
UPDATE 1
SAVEPOINT s;
SAVEPOINT
UPDATE accounts SET balance = -1 WHERE id = 2;
ERROR:  new row for relation "accounts" violates check constraint "accounts_balance_check"
DETAIL:  Failing row contains (2, -1).
ROLLBACK TO SAVEPOINT s;
ROLLBACK
UPDATE accounts SET balance = 110 WHERE id = 2;
UPDATE 1
COMMIT;
COMMIT
SELECT id, balance FROM accounts ORDER BY id;
 id | balance
----+---------
  1 |      90
  2 |     110
…
```

**Check:** Rolling back to the savepoint undid only what came after it.

## Part 5. Two sessions: Read Committed

```bash
q -d learn <<'SQL'
UPDATE m06.accounts SET balance = 100;
SQL
# session A runs in the background, session B changes the row while A sleeps
q -d learn <<'SQL' > a.out &
SET search_path = m06;
BEGIN;
SELECT balance AS a_first_read FROM accounts WHERE id = 1;
SELECT pg_sleep(2);
SELECT balance AS a_second_read FROM accounts WHERE id = 1;
COMMIT;
SQL
sleep 1
q -d learn <<'SQL'
SET search_path = m06;
UPDATE accounts SET balance = 150 WHERE id = 1;
SQL
wait
cat a.out; rm a.out
```

```text
UPDATE 2
SET
UPDATE 1
SET
BEGIN
 a_first_read
--------------
          100
(1 row)

 pg_sleep
----------

(1 row)

 a_second_read
---------------
           150
(1 row)

COMMIT
```

**Check:** Within one transaction A read 100 first and then 150: B's commit is visible.

## Cleaning up

```bash
docker rm -f -v pg-practice
```

## Related materials

- [Transactions](overview.en.md)
