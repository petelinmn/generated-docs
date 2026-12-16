---
title: "SQL inside PL/SQL: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 02-sql-in-plsql
part: 1
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# SQL inside PL/SQL: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Static SQL

SQL statements in the code are checked at compilation: a missing column is a compile error, not a run-time one. PL/SQL variables in them automatically become bind variables.

## Dependencies and invalidation

The compiler remembers which objects the code depends on. Changing a table marks the dependent objects `INVALID`, and they are recompiled on the next call.

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
COMMIT;
```

```text
Table created.

1 row created.

Commit complete.
```

```sql
CREATE OR REPLACE PROCEDURE show_first IS
  v emp%ROWTYPE;
BEGIN
  SELECT * INTO v FROM emp WHERE id = 1;
  DBMS_OUTPUT.PUT_LINE(v.name);
END;
/
SELECT status FROM user_objects WHERE object_name = 'SHOW_FIRST';
ALTER TABLE emp MODIFY name VARCHAR2(50);
SELECT status FROM user_objects WHERE object_name = 'SHOW_FIRST';
EXEC show_first
SELECT status FROM user_objects WHERE object_name = 'SHOW_FIRST';
```

```text
Procedure created.

STATUS
-------
VALID

Table altered.

STATUS
-------
INVALID

Ann

PL/SQL procedure successfully completed.

STATUS
-------
VALID
```

## Atomicity of a call

```sql
CREATE OR REPLACE PROCEDURE add_two IS
BEGIN
  INSERT INTO emp VALUES (10, 'x', 1);
  INSERT INTO emp VALUES (1, 'dup', 1);
END;
/
EXEC add_two
SELECT COUNT(*) AS employees FROM emp;
```

```text
Procedure created.

BEGIN add_two; END;

*
ERROR at line 1:
ORA-00001: unique constraint (LEARN.SYS_C008903) violated on table LEARN.EMP columns (ID)
ORA-03301: (ORA-00001 details) row with column values (ID:1) already exists
ORA-06512: at "LEARN.ADD_TWO", line 4
ORA-06512: at line 1
Help: https://docs.oracle.com/error-help/db/ora-00001/

 EMPLOYEES
----------
         1
```

An unhandled exception rolls back everything the outer call did. But once you catch it, the work done before the error **stays**:

```sql
BEGIN
  add_two;
EXCEPTION WHEN OTHERS THEN
  DBMS_OUTPUT.PUT_LINE('caught ' || SQLCODE);
END;
/
SELECT COUNT(*) AS employees FROM emp;
ROLLBACK;
```

```text
caught -1

PL/SQL procedure successfully completed.

 EMPLOYEES
----------
         2

Rollback complete.
```

## Reference

| Construct | Meaning |
|---|---|
| `SELECT … INTO v1, v2` | exactly one row |
| `SELECT … BULK COLLECT INTO coll` | all rows into a collection |
| `INSERT … RETURNING … INTO` | values of the inserted row |
| `SQL%ROWCOUNT` | number of rows of the last DML |
| `SQL%FOUND`, `SQL%NOTFOUND` | whether there were rows |
| `UPDATE … SET ROW = record` | update a whole row from a record |
| `INSERT INTO t VALUES record` | insert a `%ROWTYPE` record |
| `SAVEPOINT`, `ROLLBACK TO` | partial rollback |

| In static SQL | Allowed? |
|---|---|
| DML, `SELECT`, `MERGE`, transaction control | yes |
| DDL (`CREATE`, `TRUNCATE`) | only through `EXECUTE IMMEDIATE` |
| a variable instead of a table name | only dynamic SQL |

## Gotchas

### Gotcha 1. `NO_DATA_FOUND` disappears in a function called from SQL

The SQL engine treats this exception as "no data" and returns `NULL`; the same call from PL/SQL fails.

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
COMMIT;
```

```sql
CREATE OR REPLACE FUNCTION emp_name(p_id NUMBER) RETURN VARCHAR2 IS
  v_name emp.name%TYPE;
BEGIN
  SELECT name INTO v_name FROM emp WHERE id = p_id;
  RETURN v_name;
END;
/
SELECT NVL(emp_name(99), 'NULL, no error') AS from_sql FROM dual;
BEGIN
  DBMS_OUTPUT.PUT_LINE(emp_name(99));
END;
/
```

```text
Function created.

FROM_SQL
----------------
NULL, no error

BEGIN
*
ERROR at line 1:
ORA-01403: no data found
ORA-06512: at "LEARN.EMP_NAME", line 4
ORA-06512: at line 2
Help: https://docs.oracle.com/error-help/db/ora-01403/
```

### Gotcha 2. A failed `SELECT INTO` does not change the variable

The value stays as it was instead of becoming `NULL`. In a loop this gives "the value of the previous iteration".

```sql
DECLARE
  v_name emp.name%TYPE := 'before';
BEGIN
  BEGIN
    SELECT name INTO v_name FROM emp WHERE id = 99;
  EXCEPTION WHEN NO_DATA_FOUND THEN NULL;
  END;
  DBMS_OUTPUT.PUT_LINE('value is still ' || v_name);
END;
/
```

```text
value is still before

PL/SQL procedure successfully completed.
```

### Gotcha 3. A variable named like a column

From the advanced theory: the condition selects all rows. With `DELETE` it empties the table (review example 1).

## Code review checklist

- [ ] Parameters and variables do not repeat column names
- [ ] Types are taken with `%TYPE`/`%ROWTYPE`
- [ ] Every `SELECT INTO` is thought through for zero and several rows
- [ ] `SQL%ROWCOUNT` is checked after `UPDATE`/`DELETE` where it matters
- [ ] A procedure does not `COMMIT` for the caller
- [ ] No row-by-row logic where one statement is enough

## Code review example 1: a parameter named like a column

Bad code:

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20));
INSERT INTO emp VALUES (1, 'Ann');
INSERT INTO emp VALUES (2, 'Bob');
INSERT INTO emp VALUES (3, 'Eve');
COMMIT;
CREATE OR REPLACE PROCEDURE remove_emp(id NUMBER) IS
BEGIN
  DELETE FROM emp WHERE id = id;
  DBMS_OUTPUT.PUT_LINE('deleted ' || SQL%ROWCOUNT);
END;
/
EXEC remove_emp(2)
ROLLBACK;
```

```text
Table created.

1 row created.

1 row created.

1 row created.

Commit complete.

Procedure created.

deleted 3

PL/SQL procedure successfully completed.

Rollback complete.
```

Comments: `id = id` is true for every row with a non-empty `id`: all three were deleted.

Fixed code:

```sql
CREATE OR REPLACE PROCEDURE remove_emp(p_id emp.id%TYPE) IS
BEGIN
  DELETE FROM emp e WHERE e.id = p_id;
  IF SQL%ROWCOUNT = 0 THEN
    RAISE_APPLICATION_ERROR(-20002, 'no employee ' || p_id);
  END IF;
END;
/
EXEC remove_emp(2)
SELECT id, name FROM emp ORDER BY id;
EXEC remove_emp(2)
ROLLBACK;
```

```text
Procedure created.

PL/SQL procedure successfully completed.

        ID NAME
---------- --------------------------
         1 Ann
         3 Eve

BEGIN remove_emp(2); END;

*
ERROR at line 1:
ORA-20002: no employee 2
ORA-06512: at "LEARN.REMOVE_EMP", line 5
ORA-06512: at line 1

Rollback complete.
```

## Code review example 2: "check, then insert" with `COMMIT`

Bad code (it compiles and works with a single user):

```sql
CREATE OR REPLACE PROCEDURE save_emp(p_id emp.id%TYPE, p_name emp.name%TYPE) IS
  v_count NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_count FROM emp WHERE id = p_id;
  IF v_count = 0 THEN
    INSERT INTO emp VALUES (p_id, p_name);
  ELSE
    UPDATE emp SET name = p_name WHERE id = p_id;
  END IF;
  COMMIT;
END;
/
```

```text
Procedure created.
```

Comments: two sessions both see `v_count = 0` and the second gets ORA-00001; an extra query; the `COMMIT` also commits the caller's work.

Fixed code:

```sql
CREATE OR REPLACE PROCEDURE save_emp(p_id emp.id%TYPE, p_name emp.name%TYPE) IS
BEGIN
  MERGE INTO emp t
  USING (SELECT p_id AS id, p_name AS name FROM dual) s
  ON (t.id = s.id)
  WHEN MATCHED THEN UPDATE SET t.name = s.name
  WHEN NOT MATCHED THEN INSERT VALUES (s.id, s.name);
END;
/
EXEC save_emp(4, 'Dan')
EXEC save_emp(4, 'Daniel')
SELECT id, name FROM emp WHERE id = 4;
ROLLBACK;
```

```text
Procedure created.

PL/SQL procedure successfully completed.

PL/SQL procedure successfully completed.

        ID NAME
---------- --------------------------
         4 Daniel

Rollback complete.
```

`MERGE` does not remove the race completely either: with two concurrent inserts of one key one session gets ORA-00001, which is handled by retrying. But the extra query and the `COMMIT` are gone.

## Interview questions

**1. What happens if `SELECT INTO` finds no rows?**

<details><summary>Answer</summary>

`NO_DATA_FOUND`.

</details>

**2. And `SELECT MAX(x) INTO` over an empty set?**

<details><summary>Answer</summary>

One row with `NULL`, no exception.

</details>

**3. Why `%TYPE`?**

<details><summary>Answer</summary>

The type follows the column: fewer length errors and rewrites.

</details>

**4. What does `SQL%ROWCOUNT` show?**

<details><summary>Answer</summary>

The number of rows of the last SQL statement.

</details>

**5. How to run DDL from PL/SQL?**

<details><summary>Answer</summary>

`EXECUTE IMMEDIATE`; remember the implicit `COMMIT`.

</details>

**6. Trick: what does a `SELECT` get from a function where `NO_DATA_FOUND` occurred?**

<details><summary>Answer</summary>

`NULL` without an error.

</details>

**7. Is an insert rolled back if the exception is caught?**

<details><summary>Answer</summary>

No: only the failed statement is rolled back.

</details>

**8. What is object invalidation?**

<details><summary>Answer</summary>

After a dependency changes the object becomes `INVALID` and is recompiled on access.

</details>

**9. Why is a `COMMIT` in a procedure bad?**

<details><summary>Answer</summary>

The caller defines the transaction boundaries.

</details>

**10. Why is `MERGE` better than two statements?**

<details><summary>Answer</summary>

One pass and one atomic operation, but a key conflict in a race is still possible.

</details>

## Cheat sheet

```text
SELECT INTO: 0 rows -> NO_DATA_FOUND, >1 -> TOO_MANY_ROWS
%TYPE / %ROWTYPE
SQL%ROWCOUNT after DML
p_ parameters, v_ variables (column wins)
RETURNING ... INTO
no COMMIT in reusable procedures
NO_DATA_FOUND is silent when called from SQL
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Static SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Language Reference: Language Fundamentals (name resolution)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
