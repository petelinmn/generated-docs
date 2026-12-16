---
title: "Transactions in PL/SQL: advanced theory"
lang: en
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

# Transactions in PL/SQL: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `acc` table from the basics:

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER NOT NULL CHECK (balance >= 0), version NUMBER DEFAULT 0 NOT NULL);
INSERT INTO acc (id, balance) VALUES (1, 100);
INSERT INTO acc (id, balance) VALUES (2, 50);
COMMIT;
```

## A busy row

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

`NOWAIT` does not wait; `WAIT n` waits `n` seconds.

## Deadlock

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

Here an autonomous transaction waits for a row held by its caller, and the caller waits for it to return: a deadlock. Oracle detects it and undoes **one statement**, not the whole transaction.

## Skipping busy rows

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

`SKIP LOCKED` lets several workers drain a queue without blocking each other.

## Optimistic locking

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

A row version catches changes by others without long locks.

## Common mistakes

- `COMMIT` inside a procedure called from a bigger operation.
- `COMMIT` in a loop over a `FOR UPDATE` cursor (ORA-01002) or to "save undo" (risk of ORA-01555).

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Transaction Processing and Control](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
