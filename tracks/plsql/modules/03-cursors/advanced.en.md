---
title: "Cursors: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 03-cursors
part: 1
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Cursors: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `emp` table from the basics:

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

## `%NOTFOUND` after `FETCH`

```sql
DECLARE
  CURSOR c IS SELECT name FROM emp ORDER BY id;
  v_name emp.name%TYPE;
BEGIN
  OPEN c;
  FOR i IN 1..4 LOOP
    FETCH c INTO v_name;
    DBMS_OUTPUT.PUT_LINE('fetch ' || i || ': ' || v_name || CASE WHEN c%NOTFOUND THEN ' (not found)' END);
  END LOOP;
  CLOSE c;
END;
/
```

```text
fetch 1: Ann
fetch 2: Bob
fetch 3: Eve
fetch 4: Eve (not found)

PL/SQL procedure successfully completed.
```

A failed `FETCH` does not clear the variable: the previous row stays in it. So `EXIT WHEN` goes right after `FETCH`, before the processing.

## Cursor errors

```sql
DECLARE
  CURSOR c IS SELECT id FROM emp;
  v_id emp.id%TYPE;
BEGIN
  BEGIN
    FETCH c INTO v_id;
  EXCEPTION WHEN INVALID_CURSOR THEN DBMS_OUTPUT.PUT_LINE(SQLERRM);
  END;
  OPEN c;
  BEGIN
    OPEN c;
  EXCEPTION WHEN CURSOR_ALREADY_OPEN THEN DBMS_OUTPUT.PUT_LINE(SQLERRM);
  END;
  CLOSE c;
END;
/
```

```text
ORA-01001: cursor number is invalid or does not exist
ORA-06511: PL/SQL: cursor already open

PL/SQL procedure successfully completed.
```

## Changing the current row

```sql
DECLARE
  CURSOR c IS SELECT salary FROM emp WHERE dept = 'dev' FOR UPDATE;
BEGIN
  FOR r IN c LOOP
    UPDATE emp SET salary = r.salary * 2 WHERE CURRENT OF c;
  END LOOP;
  COMMIT;
END;
/
SELECT name, salary FROM emp ORDER BY id;
```

```text
PL/SQL procedure successfully completed.

NAME                           SALARY
-------------------------- ----------
Ann                               200
Bob                               180
Eve                                80
```

`FOR UPDATE` locks the rows on open, `WHERE CURRENT OF` changes exactly the row just read. No `COMMIT` inside such a loop: the locks are released and the next `FETCH` fails.

## Cursor variables

```sql
CREATE OR REPLACE FUNCTION open_dept(p_dept VARCHAR2) RETURN SYS_REFCURSOR IS
  v_rc SYS_REFCURSOR;
BEGIN
  OPEN v_rc FOR SELECT name FROM emp WHERE dept = p_dept ORDER BY name;
  RETURN v_rc;
END;
/
DECLARE
  v_rc SYS_REFCURSOR := open_dept('dev');
  v_name emp.name%TYPE;
BEGIN
  LOOP
    FETCH v_rc INTO v_name;
    EXIT WHEN v_rc%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(v_name);
  END LOOP;
  CLOSE v_rc;
END;
/
```

```text
Function created.

Ann
Bob

PL/SQL procedure successfully completed.
```

`SYS_REFCURSOR` passes an open result from a function to a client or another block. Whoever reads it closes it.

## A snapshot as of `OPEN`

```sql
DECLARE
  CURSOR c IS SELECT id FROM emp ORDER BY id;
  v_id emp.id%TYPE;
BEGIN
  OPEN c;
  INSERT INTO emp VALUES (9, 'New', 'ops', 1);
  LOOP
    FETCH c INTO v_id;
    EXIT WHEN c%NOTFOUND;
    DBMS_OUTPUT.PUT(v_id || ' ');
  END LOOP;
  DBMS_OUTPUT.NEW_LINE;
  CLOSE c;
  ROLLBACK;
END;
/
```

```text
1 2 3

PL/SQL procedure successfully completed.
```

Row `9`, inserted after `OPEN`, did not get into the result: a cursor sees the data as of opening ([consistent read](../../../oracle/modules/03-transactions-and-undo/expert.en.md)).

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Static SQL (cursors)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Processing Query Result Sets](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/processing-query-result-sets.html)
- [PL/SQL Language Reference: Cursor Variables](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/cursor-variables.html)
- [Database Reference: OPEN_CURSORS](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/OPEN_CURSORS.html)
- [Database Reference: PLSQL_OPTIMIZE_LEVEL](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/PLSQL_OPTIMIZE_LEVEL.html)
