---
title: "Транзакции и изоляция: продвинутая теория"
lang: ru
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

# Транзакции и изоляция: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Потерянное обновление

Классическая ошибка «прочитал в приложении, посчитал, записал»: S1 прочитал 100, S2 прибавил 10, S1 записал `150` (100 + 50) и затёр прибавку S2. Итог 150 вместо 160:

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

**Решение 1: атомарное обновление.** Пусть база считает сама: `SET balance = balance + 50`. Вторая транзакция ждёт блокировку строки и затем применяет свой `+10` к новому значению:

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

Итог 160.

**Решение 2: блокирующее чтение.** `SELECT ... FOR UPDATE` блокирует строку до конца транзакции; конкурент ждёт:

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

S2 получил уже обновлённое значение 150 (не 100). `FOR UPDATE NOWAIT` сразу возвращает ошибку, `SKIP LOCKED` пропускает занятые строки (основа очередей задач):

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

Две транзакции читают одно и то же условие и меняют **разные** строки; по отдельности каждая корректна, вместе нарушают инвариант «хотя бы один дежурный». На `REPEATABLE READ` обе успешно фиксируются:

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

Дежурных не осталось. Уровень `SERIALIZABLE` обнаруживает такую аномалию и отменяет одну из транзакций:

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

Транзакцию с ошибкой сериализации нужно **повторить** целиком: приложение должно быть к этому готово.

## Взаимоблокировка (deadlock)

Два сеанса блокируют строки в разном порядке и ждут друг друга. PostgreSQL обнаруживает цикл (по истечении `deadlock_timeout`, 1 секунда по умолчанию) и отменяет одну из транзакций:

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

Какая именно транзакция будет отменена, не гарантируется. Профилактика: всегда блокировать строки в одном порядке (например, по возрастанию `id`) и держать транзакции короткими.

## Таймаут блокировки

`lock_timeout` ограничивает ожидание блокировки:

```text
S1> BEGIN;
S1> UPDATE acc SET balance = balance WHERE id = 1;
S2> SET lock_timeout = '300ms';
S2> UPDATE acc SET balance = 0 WHERE id = 1;
ERROR:  canceling statement due to lock timeout
CONTEXT:  while updating tuple (0,1) in relation "acc"
S1> ROLLBACK;
```

## Типы блокировок строк

| Режим | Блокирует | Конфликтует с |
|---|---|---|
| `FOR UPDATE` | изменение, удаление, другие `FOR ...` | все режимы |
| `FOR NO KEY UPDATE` | то же, но допускает `FOR KEY SHARE` | `FOR SHARE`, `FOR NO KEY UPDATE`, `FOR UPDATE` |
| `FOR SHARE` | изменение и удаление (чтение разрешено нескольким) | `FOR UPDATE`, `FOR NO KEY UPDATE` |
| `FOR KEY SHARE` | удаление и смену ключа | только `FOR UPDATE` |

Внешние ключи берут `FOR KEY SHARE` на родительскую строку, поэтому вставка дочерних строк не мешает обновлению неключевых столбцов родителя.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Transactions (tutorial)](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL: SELECT — The Locking Clause](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
