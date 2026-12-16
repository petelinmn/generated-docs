---
title: "Exceptions: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Exceptions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL inside PL/SQL](../02-sql-in-plsql/basics.en.md) · **Time:** ~3 h

The module is about how errors arise, are caught and reach the caller. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER(10,2) NOT NULL CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 100);
INSERT INTO acc VALUES (2, 50);
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

Commit complete.
```

## Predefined exceptions

```sql
DECLARE
  v_balance acc.balance%TYPE;
BEGIN
  SELECT balance INTO v_balance FROM acc WHERE id = 99;
EXCEPTION
  WHEN NO_DATA_FOUND THEN DBMS_OUTPUT.PUT_LINE('no account');
  WHEN TOO_MANY_ROWS THEN DBMS_OUTPUT.PUT_LINE('duplicate account');
END;
/
```

```text
no account

PL/SQL procedure successfully completed.
```

## Your own exceptions and `RAISE_APPLICATION_ERROR`

```sql
DECLARE
  e_insufficient EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_insufficient, -20010);
BEGIN
  BEGIN
    RAISE_APPLICATION_ERROR(-20010, 'insufficient funds');
  EXCEPTION
    WHEN e_insufficient THEN
      DBMS_OUTPUT.PUT_LINE('code ' || SQLCODE || ': ' || SQLERRM);
  END;
END;
/
```

```text
code -20010: ORA-20010: insufficient funds

PL/SQL procedure successfully completed.
```

`RAISE_APPLICATION_ERROR` takes a number from −20999 to −20000 and a text: that is how the client learns about the error. `PRAGMA EXCEPTION_INIT` binds a name to a number so the error can be caught by name.

## Oracle errors by name

```sql
DECLARE
  e_check EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_check, -2290);
BEGIN
  UPDATE acc SET balance = balance - 500 WHERE id = 1;
EXCEPTION
  WHEN e_check THEN DBMS_OUTPUT.PUT_LINE('balance cannot be negative');
END;
/
```

```text
balance cannot be negative

PL/SQL procedure successfully completed.
```

## Propagation

```sql
DECLARE
  PROCEDURE inner_step IS
  BEGIN
    DBMS_OUTPUT.PUT_LINE('inner starts');
    RAISE VALUE_ERROR;
  END;
BEGIN
  BEGIN
    inner_step;
    DBMS_OUTPUT.PUT_LINE('not printed');
  END;
  DBMS_OUTPUT.PUT_LINE('not printed either');
EXCEPTION
  WHEN VALUE_ERROR THEN DBMS_OUTPUT.PUT_LINE('caught outside');
END;
/
```

```text
inner starts
caught outside

PL/SQL procedure successfully completed.
```

The remaining statements of a block are not executed: control goes outwards until a handler is found.

## What to remember

- An exception interrupts the block and goes up
- Application codes: −20999…−20000
- Catch specific exceptions
- `OTHERS` must re-raise
- A log uses an autonomous transaction
- A caught error does not roll back earlier statements

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Packages: DBMS_UTILITY](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_UTILITY.html)
