---
title: "Транзакции и ACID: базовая теория"
lang: ru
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

# Транзакции и ACID: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL: транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/basics.ru.md), [WAL и восстановление](../04-wal-and-recovery/basics.ru.md) · **Время:** ~2 ч

**Транзакция** (transaction) — группа операций, которую база выполняет как одно целое. Свойства транзакции описывает аббревиатура **ACID**: атомарность (Atomicity), согласованность (Consistency), изоляция (Isolation), долговечность (Durability). Модуль разбирает каждое свойство на реальных примерах PostgreSQL 17.5 и SQLite 3.50.4, а затем строит на Python 3.14 проверку сериализуемости. Вывод скопирован из запуска.

## Атомарность: всё или ничего

Перевод денег — две операции: списать и зачислить. Если вторая сорвалась, первая не должна остаться. Вторая операция здесь нарушает ограничение `CHECK (bal >= 0)`:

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

Первое `UPDATE` выполнилось, второе упало, и PostgreSQL перевёл транзакцию в состояние «прервана»: все следующие команды отклоняются (`commands ignored until end of transaction block`), а `COMMIT` в таком состоянии работает как `ROLLBACK`. Балансы остались 100 и 0: ни списания, ни зачисления. Откат опирается на журнал и версии строк: [модуль 04](../04-wal-and-recovery/basics.ru.md) (undo/redo) и [модуль 07](../07-mvcc/basics.ru.md).

### Точки сохранения

Откатить можно и часть транзакции — до **точки сохранения** (savepoint):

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

Ошибка в третьей команде откатила только то, что сделано после `SAVEPOINT s1`; списание 10 и зачисление 10 зафиксированы вместе: 90 и 10. Точки сохранения — основа «попробовать, а при ошибке продолжить» внутри одной транзакции.

## Согласованность: инварианты базы

**Согласованность** означает: транзакция переводит базу из одного допустимого состояния в другое, где соблюдены все объявленные ограничения (`PRIMARY KEY`, `CHECK`, внешние ключи). Важно: за *смысл* инварианта отвечает приложение, а база лишь проверяет то, что ей объявили. Бывает, что нужна проверка не после каждой команды, а в конце транзакции — для этого ограничение делают **откладываемым** (deferrable):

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

Дочерняя строка `(1, 10)` вставлена раньше родительской `(10)`; проверка внешнего ключа выполнилась на `COMMIT` и прошла. Вставка с `pid = 99` провалилась именно при фиксации: `ERROR … Key (pid)=(99) is not present`. Остался только корректный ряд `(1, 10)`.

## Изоляция: транзакции не видят чужой беспорядок

Пока транзакция не зафиксирована, другие не должны видеть её промежуточные изменения. Насколько строго — определяет **уровень изоляции**. В PostgreSQL четыре уровня названы по стандарту, но реально различаются три:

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

Транзакция S2 запросила `READ UNCOMMITTED`, но незафиксированное значение 999 не увидела: прочитала 10. В PostgreSQL `READ UNCOMMITTED` ведёт себя как `READ COMMITTED` (читать «грязные» данные нельзя вообще), а по умолчанию действует `read committed`. Различия остальных уровней разобраны в [расширенном уровне](advanced.ru.md) и в [модуле 08](../08-locking-and-isolation/basics.ru.md).

## Долговечность

Зафиксированное не пропадает при сбое: `COMMIT` возвращает управление только после записи журнала на диск (`fsync`, [модуль 04](../04-wal-and-recovery/basics.ru.md)). Цена — задержка на каждый `COMMIT`; её можно уменьшить группировкой коммитов или ослабить настройками (`synchronous_commit = off`: сбой может потерять последние коммиты, но не испортить базу).

## SQLite: самый простой вариант

SQLite хранит базу в одном файле и разрешает **одного писателя** на всю базу. Проверим:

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

Второй писатель сразу получил `database is locked` (таймаут 0,2 с), а читатель видел значение до коммита: 0, после коммита — 1. Режим журнала по умолчанию — `delete` (откатный журнал), `synchronous = 2` (`FULL`): запись на диск надёжна. Простота платится параллелизмом на запись.

## Что запомнить

- ACID: атомарность (всё или ничего), согласованность (инварианты), изоляция (чужой беспорядок не виден), долговечность (зафиксированное не теряется).
- Ошибка в PostgreSQL прерывает транзакцию целиком; `SAVEPOINT` позволяет откатить часть.
- Откладываемое ограничение проверяется при `COMMIT`.
- `READ UNCOMMITTED` в PostgreSQL = `READ COMMITTED`; по умолчанию `read committed`.
- SQLite: один писатель на всю базу.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL 17: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
- [PostgreSQL 17: CREATE TABLE (DEFERRABLE constraints)](https://www.postgresql.org/docs/17/sql-createtable.html)
- [PostgreSQL 17: System Information Functions (pg_current_snapshot)](https://www.postgresql.org/docs/17/functions-info.html#FUNCTIONS-PG-SNAPSHOT)
- [SQLite: Transaction (BEGIN IMMEDIATE, locking)](https://www.sqlite.org/lang_transaction.html)
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Bernstein, Hadzilacos, Goodman. Concurrency Control and Recovery in Database Systems, 1987
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
