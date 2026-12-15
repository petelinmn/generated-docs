---
title: "Транзакции и изоляция: базовая теория"
lang: ru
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

# Транзакции и изоляция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Изменение данных](../05-data-modification/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. Таблицы: `acc(id, owner, balance)` с проверкой `balance >= 0` — Ann (100) и Bob (50); `doctors(name, on_call)` — две дежурные Alice и Bob. Эксперименты с несколькими сессиями выполнены двумя одновременно открытыми `psql`: строки `S1>` и `S2>` — команды первой и второй сессии в порядке выполнения, под ними — реальный вывод. Номера процессов и транзакций в сообщениях о взаимоблокировке у вас будут другими.

**Транзакция** — группа команд, которая выполняется как одно целое. Свойства **ACID**:

| Свойство | Смысл |
|---|---|
| **A**tomicity (атомарность) | всё или ничего |
| **C**onsistency (согласованность) | транзакция переводит базу из корректного состояния в корректное (ограничения соблюдены) |
| **I**solation (изолированность) | параллельные транзакции не мешают друг другу «слишком сильно» |
| **D**urability (долговечность) | зафиксированное не пропадёт при сбое |

## BEGIN, COMMIT, ROLLBACK

Если одна из команд транзакции падает, транзакция в PostgreSQL переходит в состояние «прервана»: остальные команды отвергаются до `ROLLBACK`. Попытка списать 80 дважды с баланса 100 нарушает `CHECK`:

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

Обратите внимание: ошибка, затем «current transaction is aborted», и `COMMIT` откатил всё — баланс остался 100. Без явной транзакции каждая команда фиксируется сама (autocommit).

## SAVEPOINT

Точка сохранения позволяет откатить часть транзакции, не теряя остальное:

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

Неудачный `UPDATE ... - 999` откатили до `s1`, остальные изменения (минус 30 у Ann, плюс 30 у Bob) зафиксированы.

## Уровни изоляции

Стандарт SQL определяет четыре уровня по тому, каких аномалий они допускают. В PostgreSQL:

| Уровень | Dirty read | Non-repeatable read | Phantom | Serialization anomaly |
|---|---|---|---|---|
| `READ UNCOMMITTED` | нет (как `READ COMMITTED`) | возможен | возможен | возможна |
| `READ COMMITTED` (умолчание) | нет | возможен | возможен | возможна |
| `REPEATABLE READ` | нет | нет | нет | возможна |
| `SERIALIZABLE` | нет | нет | нет | нет |

Уровень по умолчанию:

```sql
SHOW transaction_isolation;
```

```text
 transaction_isolation
-----------------------
 read committed
(1 row)
```

### Грязное чтение невозможно

Сессия 1 изменила строку, но не зафиксировала; сессия 2 видит старое значение:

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

Даже явный `READ UNCOMMITTED` в PostgreSQL ведёт себя как `READ COMMITTED`:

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

### Read Committed: неповторяющееся чтение

Каждая команда видит данные, зафиксированные к её началу. Поэтому два одинаковых `SELECT` в одной транзакции могут дать разный результат:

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

### Repeatable Read: снимок

Транзакция работает с единым снимком данных на момент первой команды:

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

Второй `SELECT` по-прежнему показывает 100. А попытка изменить строку, которую другая транзакция уже изменила и зафиксировала, — ошибка сериализации: транзакцию нужно **повторить**. Фантомов на этом уровне в PostgreSQL тоже нет:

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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Transactions (tutorial)](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL: SELECT — The Locking Clause](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
