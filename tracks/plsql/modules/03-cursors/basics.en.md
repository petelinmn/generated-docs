---
title: "Cursors: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 03-cursors
part: 1
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Cursors: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL inside PL/SQL](../02-sql-in-plsql/basics.en.md) · **Time:** ~3 h

The module is about reading many rows. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

1 row created.

Commit complete.
```

## A loop over a query

```sql
BEGIN
  FOR r IN (SELECT dept, COUNT(*) AS n, SUM(salary) AS total FROM emp GROUP BY dept ORDER BY dept) LOOP
    DBMS_OUTPUT.PUT_LINE(r.dept || ': ' || r.n || ' people, ' || r.total);
  END LOOP;
END;
/
```

```text
dev: 2 people, 190
ops: 1 people, 80

PL/SQL procedure successfully completed.
```

The cursor is opened, read and closed automatically, the variable `r` is declared by the loop.

## An explicit cursor

```sql
DECLARE
  CURSOR c_emp(p_dept emp.dept%TYPE) IS
    SELECT name, salary FROM emp WHERE dept = p_dept ORDER BY name;
  v_emp c_emp%ROWTYPE;
BEGIN
  OPEN c_emp('dev');
  LOOP
    FETCH c_emp INTO v_emp;
    EXIT WHEN c_emp%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(c_emp%ROWCOUNT || '. ' || v_emp.name || ' ' || v_emp.salary);
  END LOOP;
  CLOSE c_emp;
END;
/
```

```text
1. Ann 100
2. Bob 90

PL/SQL procedure successfully completed.
```

The order: `OPEN`, `FETCH` in a loop, exit on `%NOTFOUND`, `CLOSE`. A cursor can have parameters.

| Attribute | Meaning |
|---|---|
| `%FOUND` / `%NOTFOUND` | whether the last `FETCH` returned a row |
| `%ROWCOUNT` | how many rows have been read |
| `%ISOPEN` | whether the cursor is open |

## What to remember

- A `FOR` loop is the default choice
- Explicit cursor: `OPEN`, `FETCH`, check, `CLOSE`
- A `REF CURSOR` returns a result
- A cursor sees the data as of `OPEN`
- Unclosed cursors lead to ORA-01000
- One SQL statement beats a loop

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Static SQL (cursors)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Processing Query Result Sets](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/processing-query-result-sets.html)
- [PL/SQL Language Reference: Cursor Variables](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/cursor-variables.html)
- [Database Reference: OPEN_CURSORS](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/OPEN_CURSORS.html)
- [Database Reference: PLSQL_OPTIMIZE_LEVEL](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/PLSQL_OPTIMIZE_LEVEL.html)
