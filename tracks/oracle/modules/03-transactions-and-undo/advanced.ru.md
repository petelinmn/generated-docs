---
title: "Транзакции и undo: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Транзакции и undo: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Взаимная блокировка

```text
A> UPDATE acc SET balance = balance WHERE id = 1;
   -- 1 row(s)
B> UPDATE acc SET balance = balance WHERE id = 2;
   -- 1 row(s)
A> UPDATE acc SET balance = balance WHERE id = 2;
   -- waits
B> UPDATE acc SET balance = balance WHERE id = 1;
   -- waits
-- session A receives: ORA-00060: deadlock detected while waiting for resource
A> ROLLBACK;
   -- ok
-- session B continues: 1 row(s)
B> ROLLBACK;
   -- ok
```

Oracle обнаруживает цикл сам и отменяет **один оператор** одной из транзакций (ORA-00060). Транзакция остаётся открытой: приложение должно сделать `ROLLBACK` и повторить. Кому достанется ошибка, заранее неизвестно. Профилактика — брать строки всегда в одном порядке.

## SERIALIZABLE

```text
A> SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- 130
B> UPDATE acc SET balance = balance + 5 WHERE id = 2;
   -- 1 row(s)
B> INSERT INTO acc VALUES (3, 100);
   -- 1 row(s)
B> COMMIT;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- 130
A> UPDATE acc SET balance = balance + 1 WHERE id = 2;
   -- ORA-08177: can't serialize access for this transaction
A> ROLLBACK;
   -- ok
A> SELECT SUM(balance) FROM acc;
   -- 235
```

Транзакция видит данные на момент своего начала: чужая вставка и изменение не появились. Попытка изменить строку, которую после этого момента изменили и зафиксировали, даёт ORA-08177 — нужно повторить транзакцию.

## READ ONLY

```text
A> SET TRANSACTION READ ONLY;
   -- ok
A> UPDATE acc SET balance = 0;
   -- ORA-01456: may not perform insert, delete, update operation inside a READ ONLY transaction
A> ROLLBACK;
   -- ok
```

Удобно для отчёта из нескольких запросов: все видят один момент времени.

## Внешние ключи без индекса

```text
A> CREATE TABLE kids (id NUMBER PRIMARY KEY, parent_id NUMBER REFERENCES acc);
   -- ok
A> INSERT INTO kids VALUES (1, 1);
   -- 1 row(s)
B> DELETE FROM acc WHERE id = 2;
   -- waits
A> COMMIT;
   -- ok
-- session B continues: 1 row(s)
B> ROLLBACK;
   -- ok
```

Удаление строки `2`, на которую никто не ссылается, ждёт чужую вставку потомка: без индекса по внешнему ключу Oracle берёт блокировку таблицы потомка. С индексом ожидания нет:

```text
A> CREATE INDEX kids_parent_ix ON kids (parent_id);
   -- ok
A> INSERT INTO kids VALUES (2, 1);
   -- 1 row(s)
B> DELETE FROM acc WHERE id = 2;
   -- 1 row(s)
A> COMMIT;
   -- ok
B> ROLLBACK;
   -- ok
```

## Частые ошибки

- «Прочитал, посчитал в приложении, записал» без `FOR UPDATE` или проверки версии: потерянное обновление.
- Долгие транзакции: держат блокировки и undo.
- `COMMIT` в цикле по строке ради «экономии undo».

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
- [Database Concepts: Logical Storage Structures (undo segments)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
