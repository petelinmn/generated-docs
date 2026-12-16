---
title: "Exceptions: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Exceptions: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `acc` table from the basics:

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER(10,2) NOT NULL CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 100);
INSERT INTO acc VALUES (2, 50);
COMMIT;
```

## Where you cannot catch

```sql
BEGIN
  DECLARE
    v_code VARCHAR2(2) := 'abc';
  BEGIN
    NULL;
  EXCEPTION
    WHEN VALUE_ERROR THEN DBMS_OUTPUT.PUT_LINE('caught inside');
  END;
EXCEPTION
  WHEN VALUE_ERROR THEN DBMS_OUTPUT.PUT_LINE('caught only by the outer block');
END;
/
```

```text
caught only by the outer block

PL/SQL procedure successfully completed.
```

An exception from the declaration section is not handled by the `EXCEPTION` of **the same** block, only by an outer one.

## Where the error came from

```sql
CREATE OR REPLACE PROCEDURE fail_deep IS
  v NUMBER;
BEGIN
  v := 1 / 0;
END;
/
BEGIN
  fail_deep;
EXCEPTION
  WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE(SQLERRM);
    DBMS_OUTPUT.PUT_LINE(RTRIM(DBMS_UTILITY.FORMAT_ERROR_BACKTRACE, CHR(10)));
END;
/
```

```text
Procedure created.

ORA-01476: divisor is equal to zero
ORA-06512: at "LEARN.FAIL_DEEP", line 4
ORA-06512: at line 2

PL/SQL procedure successfully completed.
```

`SQLERRM` says "what", `DBMS_UTILITY.FORMAT_ERROR_BACKTRACE` says "where": the object name and line. `RAISE;` without a name passes the same exception on:

```sql
CREATE OR REPLACE PROCEDURE fail_deep IS
  v NUMBER;
BEGIN
  v := 1 / 0;
END;
/
BEGIN
  fail_deep;
EXCEPTION
  WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE(SQLERRM);
    DBMS_OUTPUT.PUT_LINE(RTRIM(DBMS_UTILITY.FORMAT_ERROR_BACKTRACE, CHR(10)));
END;
/
```

```sql
BEGIN
  fail_deep;
EXCEPTION
  WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE('logging, then re-raising');
    RAISE;
END;
/
```

```text
logging, then re-raising
BEGIN
*
ERROR at line 1:
ORA-01476: divisor is equal to zero
ORA-06512: at line 6
ORA-06512: at "LEARN.FAIL_DEEP", line 4
ORA-06512: at line 2
Help: https://docs.oracle.com/error-help/db/ora-01476/
```

## An error log that survives rollback

```sql
CREATE TABLE error_log (created TIMESTAMP DEFAULT SYSTIMESTAMP, code NUMBER, message VARCHAR2(200));
CREATE OR REPLACE PROCEDURE log_error(p_code NUMBER, p_message VARCHAR2) IS
  PRAGMA AUTONOMOUS_TRANSACTION;
BEGIN
  INSERT INTO error_log (code, message) VALUES (p_code, SUBSTR(p_message, 1, 200));
  COMMIT;
END;
/
BEGIN
  UPDATE acc SET balance = balance - 10 WHERE id = 1;
  UPDATE acc SET balance = balance - 500 WHERE id = 2;
  COMMIT;
EXCEPTION
  WHEN OTHERS THEN
    ROLLBACK;
    log_error(SQLCODE, SQLERRM);
END;
/
SELECT code, SUBSTR(message, 1, 40) AS message FROM error_log;
SELECT id, balance FROM acc ORDER BY id;
```

```text
Table created.

Procedure created.

PL/SQL procedure successfully completed.

      CODE MESSAGE
---------- ------------------------------------------
     -2290 ORA-02290: check constraint (LEARN.SYS_C

        ID    BALANCE
---------- ----------
         1        100
         2         50
```

An autonomous transaction commits the log record independently of the main one, which was then rolled back.

## An error of one item does not stop the batch

```sql
DECLARE
  TYPE t_amounts IS TABLE OF NUMBER;
  v_amounts t_amounts := t_amounts(10, 500, 5);
BEGIN
  FOR i IN 1..v_amounts.COUNT LOOP
    BEGIN
      UPDATE acc SET balance = balance - v_amounts(i) WHERE id = 1;
      DBMS_OUTPUT.PUT_LINE('item ' || i || ' done');
    EXCEPTION
      WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE('item ' || i || ' failed: ' || SQLCODE);
    END;
  END LOOP;
  ROLLBACK;
END;
/
```

```text
item 1 done
item 2 failed: -2290
item 3 done

PL/SQL procedure successfully completed.
```

A nested block inside the loop limits an error to one iteration.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Packages: DBMS_UTILITY](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_UTILITY.html)
