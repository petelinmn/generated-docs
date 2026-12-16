---
title: "Транзакции в PL/SQL: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 11-transactions-in-plsql
part: 3
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Транзакции в PL/SQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблица `acc` из базовой теории:

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER NOT NULL CHECK (balance >= 0), version NUMBER DEFAULT 0 NOT NULL);
INSERT INTO acc (id, balance) VALUES (1, 100);
INSERT INTO acc (id, balance) VALUES (2, 50);
COMMIT;
```

## Занятая строка

```sql
UPDATE acc SET balance = balance WHERE id = 1;
DECLARE
  PROCEDURE other_session IS
    PRAGMA AUTONOMOUS_TRANSACTION;
    e_busy EXCEPTION;
    PRAGMA EXCEPTION_INIT(e_busy, -54);
    v NUMBER;
  BEGIN
    SELECT balance INTO v FROM acc WHERE id = 1 FOR UPDATE NOWAIT;
    COMMIT;
  EXCEPTION
    WHEN e_busy THEN
      DBMS_OUTPUT.PUT_LINE('row is locked: ORA-00054');
      ROLLBACK;
  END;
BEGIN
  other_session;
END;
/
ROLLBACK;
```

```text
1 row updated.

row is locked: ORA-00054

PL/SQL procedure successfully completed.

Rollback complete.
```

`NOWAIT` не ждёт; `WAIT n` ждёт `n` секунд.

## Взаимная блокировка

```sql
UPDATE acc SET balance = balance WHERE id = 1;
DECLARE
  PROCEDURE other_session IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    UPDATE acc SET balance = balance + 1 WHERE id = 1;
    COMMIT;
  END;
BEGIN
  other_session;
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 80));
END;
/
ROLLBACK;
```

```text
1 row updated.

ORA-00060: deadlock detected while waiting for resource

PL/SQL procedure successfully completed.

Rollback complete.
```

Здесь автономная транзакция ждёт строку, которую держит вызвавшая её, а та ждёт возврата: тупик. Oracle обнаруживает его и отменяет **один оператор**, не всю транзакцию.

## Пропуск занятых

```sql
UPDATE acc SET balance = balance WHERE id = 1;
DECLARE
  PROCEDURE worker IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    FOR r IN (SELECT id FROM acc ORDER BY id FOR UPDATE SKIP LOCKED) LOOP
      DBMS_OUTPUT.PUT_LINE('worker takes account ' || r.id);
    END LOOP;
    COMMIT;
  END;
BEGIN
  worker;
END;
/
ROLLBACK;
```

```text
1 row updated.

worker takes account 2

PL/SQL procedure successfully completed.

Rollback complete.
```

`SKIP LOCKED` позволяет нескольким обработчикам разбирать очередь, не мешая друг другу.

## Оптимистическая блокировка

```sql
DECLARE
  v_version acc.version%TYPE;
  PROCEDURE save(p_balance NUMBER, p_version NUMBER) IS
  BEGIN
    UPDATE acc SET balance = p_balance, version = version + 1
    WHERE id = 1 AND version = p_version;
    DBMS_OUTPUT.PUT_LINE(CASE SQL%ROWCOUNT WHEN 1 THEN 'saved' ELSE 'conflict: the row was changed' END);
  END;
BEGIN
  SELECT version INTO v_version FROM acc WHERE id = 1;
  save(150, v_version);
  save(200, v_version);
END;
/
ROLLBACK;
```

```text
saved
conflict: the row was changed

PL/SQL procedure successfully completed.

Rollback complete.
```

Версия строки ловит чужие изменения без долгих блокировок.

## Частые ошибки

- `COMMIT` внутри процедуры, вызываемой из большей операции.
- `COMMIT` в цикле по курсору с `FOR UPDATE` (ORA-01002) или ради «экономии undo» (риск ORA-01555).

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Transaction Processing and Control](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
