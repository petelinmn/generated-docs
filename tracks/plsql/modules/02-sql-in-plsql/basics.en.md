---
title: "SQL inside PL/SQL: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 02-sql-in-plsql
part: 1
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# SQL inside PL/SQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [PL/SQL language basics](../01-language-basics/basics.en.md), [SQL: data modification](../../../sql/modules/05-data-modification/basics.en.md) · **Time:** ~3 h

The module is about reading and changing data from a block. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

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

## SELECT INTO

```sql
DECLARE
  v_name emp.name%TYPE;
  v_row  emp%ROWTYPE;
BEGIN
  SELECT name INTO v_name FROM emp WHERE id = 1;
  SELECT * INTO v_row FROM emp WHERE id = 2;
  DBMS_OUTPUT.PUT_LINE(v_name || ', ' || v_row.name || ' earns ' || v_row.salary);
END;
/
```

```text
Ann, Bob earns 90

PL/SQL procedure successfully completed.
```

`%TYPE` takes the type of a column, `%ROWTYPE` of a whole row: if the table changes, the code does not have to.

## Exactly one row

```sql
DECLARE
  v_name emp.name%TYPE;
BEGIN
  BEGIN
    SELECT name INTO v_name FROM emp WHERE id = 99;
  EXCEPTION WHEN NO_DATA_FOUND THEN DBMS_OUTPUT.PUT_LINE('no row');
  END;
  BEGIN
    SELECT name INTO v_name FROM emp WHERE dept = 'dev';
  EXCEPTION WHEN TOO_MANY_ROWS THEN DBMS_OUTPUT.PUT_LINE('more than one row');
  END;
  SELECT MAX(name) INTO v_name FROM emp WHERE id = 99;
  DBMS_OUTPUT.PUT_LINE('aggregate returns ' || NVL(v_name, 'NULL'));
END;
/
```

```text
no row
more than one row
aggregate returns NULL

PL/SQL procedure successfully completed.
```

No rows is `NO_DATA_FOUND`, more than one is `TOO_MANY_ROWS`. An aggregate without `GROUP BY` always returns one row, so there is no exception and the value is `NULL`.

## DML and its result

```sql
DECLARE
  v_total emp.salary%TYPE;
BEGIN
  UPDATE emp SET salary = salary + 10 WHERE dept = 'dev';
  DBMS_OUTPUT.PUT_LINE('updated ' || SQL%ROWCOUNT);
  UPDATE emp SET salary = salary WHERE id = 99;
  DBMS_OUTPUT.PUT_LINE('found: ' || CASE WHEN SQL%FOUND THEN 'yes' ELSE 'no' END);
  UPDATE emp SET salary = salary + 5 WHERE id = 3 RETURNING salary INTO v_total;
  DBMS_OUTPUT.PUT_LINE('returning ' || v_total);
  ROLLBACK;
END;
/
```

```text
updated 2
found: no
returning 85

PL/SQL procedure successfully completed.
```

`SQL%ROWCOUNT` and `SQL%FOUND` refer to the **last** SQL statement. An `UPDATE` with no matching rows is not an error: check the counter yourself. `RETURNING … INTO` gives the new value without a second query.

## What to remember

- `SELECT INTO` is exactly one row
- Take types with `%TYPE`
- The DML result is in `SQL%ROWCOUNT`
- A column beats a variable with the same name
- The caller controls the transaction
- One statement beats "check, then change"

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Static SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Language Reference: Language Fundamentals (name resolution)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
