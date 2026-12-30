---
title: "Практикум: Транзакции"
lang: ru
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

# Практикум: Транзакции

🌐 **Русский** · [English](practice.en.md)

Атомарность, savepoint и два одновременных сеанса. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер запускается в отдельном контейнере `pg-practice` без открытых портов, а команды выполняет `psql` внутри него. Функция `q` передаёт SQL из терминала в `psql`.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash на Windows: не переписывать пути внутри контейнеров
docker run -d --name pg-practice -e POSTGRES_PASSWORD=learn -e POSTGRES_DB=learn postgres:17-alpine > /dev/null
until docker exec pg-practice pg_isready -q -h 127.0.0.1 -U postgres -d learn; do sleep 1; done; echo "server is ready"
q() { docker exec -i pg-practice sh -c 'exec psql -U postgres -X "$@" 2>&1' psql "$@"; }
```

```text
server is ready
```

## Часть 1. Банк из двух счетов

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

**Проверка:** Два счёта по 100.

## Часть 2. Без BEGIN каждая команда — своя транзакция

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

**Проверка:** Списание прошло, зачисление не нашло строку: деньги «пропали» (сумма 170).

## Часть 3. Ошибка отменяет весь блок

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

**Проверка:** После ошибки все команды отклоняются, `COMMIT` откатывает блок: остатки не изменились.

## Часть 4. Точка сохранения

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

**Проверка:** Откат к savepoint отменил только часть после него.

## Часть 5. Два сеанса: Read Committed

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

**Проверка:** Внутри одной транзакции A прочитал сначала 100, потом 150: виден коммит B.

## Убрать за собой

```bash
docker rm -f -v pg-practice
```

## Связанные материалы

- [Транзакции](overview.ru.md)
