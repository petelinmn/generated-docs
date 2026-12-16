---
title: "Procedures and functions: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 05-procedures-and-functions
part: 1
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Procedures and functions: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `emp` table from the basics:

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
INSERT INTO emp VALUES (2, 'Bob', 90);
COMMIT;
```

## Parameter modes

```sql
CREATE OR REPLACE PROCEDURE demo(p_in IN NUMBER, p_out OUT NUMBER, p_io IN OUT NUMBER) IS
BEGIN
  DBMS_OUTPUT.PUT_LINE('out on entry: ' || NVL(TO_CHAR(p_out), 'NULL'));
  p_out := p_in;
  p_io := p_io + p_in;
END;
/
DECLARE
  a NUMBER := 111;
  b NUMBER := 1;
BEGIN
  demo(5, a, b);
  DBMS_OUTPUT.PUT_LINE('out=' || a || ' in out=' || b);
END;
/
```

```text
Procedure created.

out on entry: NULL
out=5 in out=6

PL/SQL procedure successfully completed.
```

| Mode | Inside | Passing |
|---|---|---|
| `IN` | read only | by reference |
| `OUT` | starts as `NULL` | copied out on successful exit |
| `IN OUT` | read and write | copied in and out |

```sql
CREATE OR REPLACE PROCEDURE set_then_fail(p_value OUT NUMBER) IS
BEGIN
  p_value := 42;
  RAISE VALUE_ERROR;
END;
/
DECLARE
  v NUMBER := 1;
BEGIN
  BEGIN
    set_then_fail(v);
  EXCEPTION WHEN VALUE_ERROR THEN NULL;
  END;
  DBMS_OUTPUT.PUT_LINE('v=' || v);
END;
/
```

```text
Procedure created.

v=1

PL/SQL procedure successfully completed.
```

With an unhandled exception an `OUT` value is not copied back. `NOCOPY` asks to pass by reference, but then partial changes are visible.

## A function without `RETURN`

```sql
CREATE OR REPLACE FUNCTION sign_name(p NUMBER) RETURN VARCHAR2 IS
BEGIN
  IF p > 0 THEN RETURN 'positive'; END IF;
END;
/
BEGIN
  DBMS_OUTPUT.PUT_LINE(sign_name(-1));
END;
/
```

```text
Function created.

BEGIN
*
ERROR at line 1:
ORA-06503: PL/SQL: function returned without value
ORA-06512: at "LEARN.SIGN_NAME", line 4
ORA-06512: at line 2
Help: https://docs.oracle.com/error-help/db/ora-06503/
```

The error arises only on the path without `RETURN`, which tests may not take.

## Calling from SQL

```sql
CREATE OR REPLACE FUNCTION touch(p_id NUMBER) RETURN NUMBER IS
BEGIN
  UPDATE emp SET salary = salary WHERE id = p_id;
  RETURN p_id;
END;
/
SELECT touch(1) FROM dual;
```

```text
Function created.

SELECT touch(1) FROM dual
       *
ERROR at line 1:
ORA-14551: cannot perform a DML operation inside a query
ORA-06512: at "LEARN.TOUCH", line 3
Help: https://docs.oracle.com/error-help/db/ora-14551/
```

A function called from a query cannot change data.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Subprograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-subprograms.html)
- [PL/SQL Language Reference: Invoker and Definer Rights](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-subprograms.html)
