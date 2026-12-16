---
title: "Testing and code review: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 15-testing-and-code-review
part: 3
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Testing and code review: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## PL/Scope: questions about code

The objects needed:

```sql
CREATE OR REPLACE FUNCTION discount(p_total NUMBER) RETURN NUMBER IS
BEGIN
  IF p_total < 0 THEN
    RAISE_APPLICATION_ERROR(-20050, 'negative total');
  ELSIF p_total > 100 THEN
    RETURN p_total * 0.1;
  END IF;
  RETURN 0;
END;
/
```

```sql
CREATE TABLE orders_t (id NUMBER PRIMARY KEY, total NUMBER);
```

```sql
ALTER SESSION SET plscope_settings = 'IDENTIFIERS:ALL, STATEMENTS:ALL';
CREATE OR REPLACE PROCEDURE add_order(p_id NUMBER, p_total NUMBER) IS
  v_unused NUMBER;
BEGIN
  INSERT INTO orders_t VALUES (p_id, p_total - discount(p_total));
END;
/
SELECT d.name, d.line
FROM user_identifiers d
WHERE d.object_name = 'ADD_ORDER' AND d.type = 'VARIABLE' AND d.usage = 'DECLARATION'
  AND NOT EXISTS (SELECT 1 FROM user_identifiers u
                  WHERE u.signature = d.signature AND u.usage IN ('REFERENCE', 'ASSIGNMENT'));
SELECT type, line, full_text FROM user_statements WHERE object_name = 'ADD_ORDER';
```

```text
Session altered.

Procedure created.

NAME                                          LINE
--------------------------------------------- ----
V_UNUSED                                         2

TYPE              LINE FULL_TEXT
----------------- ---- --------------------------------------------------------------------------------
INSERT               4 INSERT INTO ORDERS_T VALUES (:B2 , :B1 - DISCOUNT(:B1 ))
```

PL/Scope saves information about identifiers and statements at compilation: this is how unused variables, naming violations and all SQL in code are found.

## Dependencies and invalid objects

```sql
SELECT name, type FROM user_dependencies WHERE referenced_name = 'DISCOUNT' ORDER BY name, type;
ALTER TABLE orders_t ADD (note VARCHAR2(10));
SELECT object_name, object_type, status FROM user_objects WHERE object_name = 'ADD_ORDER';
```

```text
NAME                                          TYPE
--------------------------------------------- -------------------
ADD_ORDER                                     PROCEDURE
TEST_DISCOUNT                                 PACKAGE BODY

Table altered.

OBJECT_NAME    OBJECT_TYPE  STATUS
-------------- ------------ ----------
ADD_ORDER      PROCEDURE    INVALID
```

```sql
EXEC add_order(2, 10)
SELECT line, SUBSTR(text, 1, 60) AS text FROM user_errors WHERE name = 'ADD_ORDER';
```

```text
BEGIN add_order(2, 10); END;

      *
ERROR at line 1:
ORA-06550: line 1, column 7:
PLS-00905: object LEARN.ADD_ORDER is invalid
ORA-06550: line 1, column 7:
PL/SQL: Statement ignored
Help: https://docs.oracle.com/error-help/db/ora-06550/

LINE TEXT
---- ------------------------------------------------------------
   4 PL/SQL: ORA-00947: not enough values
   4 PL/SQL: SQL Statement ignored
```

A table change made the procedure invalid; on a call Oracle tries to recompile, and the error appears only then: here the `INSERT` without a column list no longer fits. Always list the columns, and after a migration check `USER_OBJECTS` for `INVALID`.

## The order of a review

1. Transactions: who commits, what happens on error.
2. Exceptions: nothing swallowed.
3. SQL: loops replaceable by a query; binding.
4. Privileges: `AUTHID`, dynamic SQL.
5. Signatures: `%TYPE`, defaults.
6. Tests on boundaries and errors.

## Reference

| Tool | What it finds |
|---|---|
| utPLSQL | behaviour |
| `PLSQL_WARNINGS` | dead code, `WHEN OTHERS` without `RAISE` |
| PL/Scope | unused items, names, statements |
| `USER_DEPENDENCIES` | what a change affects |
| `USER_OBJECTS.STATUS` | invalid objects |
| `USER_ERRORS` | compilation errors |

| What to test | Example |
|---|---|
| boundaries | exactly 100 |
| `NULL` | an unknown total |
| errors | a negative value, the code |
| side effects | rows in tables |
| empty and multiple sets | 0 and many rows |

## Gotchas

### Gotcha 1. An error test that always passes

If there is no explicit failure after the call and `WHEN OTHERS` accepts any code, the test checks nothing. Compare `SQLCODE`.

### Gotcha 2. `NULL` in a comparison

`IF expected <> actual` does not fire with `NULL`: check it explicitly.

### Gotcha 3. Package state

Package variables live in the session and carry over between tests.

## Code review checklist

- [ ] There are tests for boundaries, `NULL` and errors
- [ ] A test rolls back its changes
- [ ] The tested code does not commit
- [ ] No compiler warnings
- [ ] `INSERT` lists the columns
- [ ] No `INVALID` after a migration

## Interview questions

**1. What is PL/SQL tested with?**

<details><summary>Answer</summary>

utPLSQL.

</details>

**2. How to isolate a test?**

<details><summary>Answer</summary>

`SAVEPOINT` and rollback; no commit in the code.

</details>

**3. What is PL/Scope?**

<details><summary>Answer</summary>

Information about identifiers and statements collected by the compiler.

</details>

**4. What is conditional compilation?**

<details><summary>Answer</summary>

Choosing code with flags at compilation.

</details>

**5. When does an object become `INVALID`?**

<details><summary>Answer</summary>

When something it depends on changes.

</details>

**6. Trick: is recompilation always successful?**

<details><summary>Answer</summary>

No; the error shows up at the call.

</details>

**7. How to catch `WHEN OTHERS THEN NULL`?**

<details><summary>Answer</summary>

Compiler warnings and review.

</details>

**8. What to check besides the return value?**

<details><summary>Answer</summary>

Table changes and error codes.

</details>

**9. Where to see dependencies?**

<details><summary>Answer</summary>

`USER_DEPENDENCIES`.

</details>

**10. What prevents testing a procedure with `COMMIT`?**

<details><summary>Answer</summary>

The changes cannot be rolled back.

</details>

## Cheat sheet

```text
test: arrange, call, assert, rollback
boundaries, NULL, errors
utPLSQL: --%suite, --%test, ut.expect(..).to_equal(..)
warnings + PL/Scope + INVALID check
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: PL/Scope and Conditional Compilation](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [Database Development Guide: PL/Scope](https://docs.oracle.com/en/database/oracle/oracle-database/26/adfns/plscope.html)
- [utPLSQL](https://www.utplsql.org/utPLSQL/latest/)
