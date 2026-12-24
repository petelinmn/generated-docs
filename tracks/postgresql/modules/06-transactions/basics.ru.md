---
title: "Транзакции: базовая теория"
lang: ru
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

# Транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** `INSERT`, `UPDATE`, `SELECT` · **Время:** ~2 ч

## О чём этот модуль

В [модуле 03](../03-data-modeling-ddl/basics.ru.md) ограничения защищали отдельные строки, а в [модуле 05](../05-indexes/basics.ru.md) шла речь о скорости чтения. Перевод денег между счетами в магазине состоит из двух изменений: списать у одного и зачислить другому. Если выполнится только первое, деньги пропадут. К концу модуля читатель умеет:

- объединить несколько команд в транзакцию и откатить её;
- объяснить свойства ACID;
- использовать точки сохранения, чтобы отменить часть работы;
- понимать, что видит транзакция при уровне изоляции Read Committed.

## Модель: транзакция — всё или ничего

**Транзакция (transaction)** — группа команд, которая для остальных выглядит одной неделимой операцией. Блок открывает `BEGIN`, фиксирует `COMMIT`, отменяет `ROLLBACK`. Без `BEGIN` каждая команда — отдельная транзакция (автофиксация). Гарантии описывает аббревиатура **ACID**: атомарность (всё или ничего), согласованность (ограничения выполнены до и после), изолированность (параллельные транзакции не видят чужой незавершённой работы) и долговечность (зафиксированное переживает сбой). **Уровень изоляции** определяет, что видит транзакция из чужих зафиксированных изменений; по умолчанию — **Read Committed**: каждая команда видит снимок на момент её начала.

Аналогия: перевод денег — конверт с двумя записками «списать» и «зачислить». Конверт либо принимается целиком, либо возвращается отправителю; половину записок банк не исполняет.

```mermaid
flowchart TD
  B[BEGIN] --> U1[debit account 1]
  U1 --> U2[credit account 2]
  U2 --> D{all succeeded?}
  D -->|yes| C[COMMIT: visible to others, durable]
  D -->|error| R[ROLLBACK: nothing changed]
```

## Данные для примеров

Все результаты получены на PostgreSQL 17.11. Каждый пример начинается с этого состояния.

```sql
CREATE TABLE accounts (id int PRIMARY KEY, balance int NOT NULL CHECK (balance >= 0));
INSERT INTO accounts VALUES (1, 100), (2, 100);
```

## ACID

| Свойство | Смысл |
|---|---|
| Атомарность | все изменения транзакции или ни одного |
| Согласованность | ограничения соблюдаются до и после |
| Изоляция | параллельные транзакции не видят незавершённую работу друг друга |
| Долговечность | зафиксированные изменения переживают сбой |

## BEGIN, COMMIT, ROLLBACK

Без `BEGIN` каждый оператор — отдельная транзакция (autocommit). `BEGIN` открывает блок, который `COMMIT` делает постоянным, а `ROLLBACK` отбрасывает.

## Ошибка прерывает весь блок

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

Первое обновление тоже отменяется, хотя прошло успешно.

## Точки сохранения

Точка сохранения позволяет отменить только часть.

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

Уровень по умолчанию. Каждый оператор берёт новый снимок зафиксированных данных, поэтому два одинаковых запроса в одной транзакции могут различаться:

```sql
-- A                                         -- B
BEGIN;
SELECT balance FROM accounts WHERE id = 1;   -- 100
                                             UPDATE accounts SET balance = 150 WHERE id = 1;
SELECT balance FROM accounts WHERE id = 1;   -- 150
COMMIT;
```

Незафиксированные изменения других не видны никогда.

## Сценарий: переводы между счетами и два сеанса

Скрипт `tx.sh` создаёт таблицу `accounts` из раздела «Данные для примеров» в схеме `m06`, затем выполняет четыре эксперимента. Файлы SQL запускаются через `psql` в псевдотерминале, чтобы вывод шёл в порядке выполнения; для последнего опыта два сеанса работают параллельно. Результаты получены на PostgreSQL 17.12.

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

### Разбор

- Без `BEGIN` первая команда зафиксирована сразу. Вторая ничего не нашла (условие не выполнилось), и сумма на счетах стала 170 вместо 200: 30 пропали. Два изменения нужно выполнять в одной транзакции.
- В блоке `BEGIN … COMMIT` второй `UPDATE` нарушил `CHECK` (баланс стал бы отрицательным). Дальше любая команда отвечает `current transaction is aborted`, а `COMMIT` откатывает всё: первый `UPDATE` на счёт 1 тоже отменён, остатки 100 и 100.
- Точка сохранения `s` позволила отменить только неудачный `UPDATE` (`ROLLBACK TO SAVEPOINT`), после чего транзакция продолжилась и зафиксировала остальное: 90 и 110.
- Сеанс A дважды прочитал счёт 1: сначала 100, затем 150. Между чтениями сеанс B зафиксировал `UPDATE`, и при Read Committed каждая команда A видит свежий снимок. Незавершённые изменения других сеансов не видны никогда.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| несколько связанных изменений | одна транзакция | отдельные команды с автофиксацией |
| частичная отмена внутри транзакции | `SAVEPOINT` | отмена всей транзакции без необходимости |
| отчёт, который должен видеть единый снимок | повышенный уровень изоляции ([расширенный уровень](advanced.ru.md)) | Read Committed: чтения могут расходиться |
| долгие операции с внешними сервисами | короткие транзакции, а внешний вызов — вне | транзакция, открытая на время вызова |
| согласованность между разными сервисами | саги и другие шаблоны ([трек микросервисов](../../../microservices/overview.ru.md)) | одна распределённая транзакция |

Сравнение с аналогами: в Redis транзакции (`MULTI`/`EXEC`) группируют команды без отката ([Redis](../../../redis/overview.ru.md)); в распределённых системах согласованность между узлами требует протоколов вроде двухфазной фиксации ([трек распределённых систем](../../../distributed-systems/overview.ru.md)).

## Попробуйте сами

1. В сеансе A выполните `BEGIN; UPDATE accounts SET balance = 999 WHERE id = 1;` и не фиксируйте. Что прочитает сеанс B?
2. Что покажет состояние сеанса в `pg_stat_activity`, если оставить `BEGIN` без `COMMIT`?
3. Измените в `abort.sql` последнюю команду `COMMIT` на `ROLLBACK`. Изменится ли результат?

<details>
<summary>Ответы</summary>

1. Прежнее зафиксированное значение (проверено запуском: 150, а не 999). После `ROLLBACK` значение остаётся прежним.
2. `idle in transaction`: сеанс ждёт команд, держит снимок и блокировки и мешает очистке старых версий строк, поэтому открытые транзакции не оставляют.
3. Нет: после ошибки блок уже помечен прерванным, и `COMMIT` всё равно выполняет откат; результат тот же.

</details>

## Ошибки новичка

- ❌ Менять деньги двумя отдельными autocommit-операторами → ✅ одна транзакция.
- ❌ Игнорировать ошибку и продолжать → ✅ `ROLLBACK` или точка сохранения.
- ❌ Оставлять сессию «idle in transaction» → ✅ сразу фиксировать или откатывать.
- ❌ Ждать от повторного запроса того же результата → ✅ на Read Committed это не так.

## Итоги

- Транзакция объединяет команды в одну неделимую операцию: `BEGIN`, `COMMIT`, `ROLLBACK`.
- ACID: атомарность, согласованность, изолированность, долговечность.
- Ошибка в блоке прерывает всю транзакцию; `SAVEPOINT` позволяет отменить только часть.
- При Read Committed (по умолчанию) каждая команда видит снимок зафиксированных данных на момент своего начала; чужие незавершённые изменения не видны.
- Открытые без нужды транзакции (`idle in transaction`) держат ресурсы и мешают очистке.

**Дальше:** запросы магазина становятся длинными и повторяются. Как давать им имена и переносить логику в базу, — в [модуле 07 о представлениях и функциях](../07-views-functions/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [PostgreSQL 17: изоляция транзакций](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL 17: явные блокировки](https://www.postgresql.org/docs/17/explicit-locking.html)
