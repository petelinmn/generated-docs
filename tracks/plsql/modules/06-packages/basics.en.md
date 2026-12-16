---
title: "Packages: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 06-packages
part: 2
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Packages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Procedures and functions](../05-procedures-and-functions/basics.en.md) · **Time:** ~3 h

The module is about the main unit of code organisation in PL/SQL. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Specification

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
INSERT INTO emp VALUES (2, 'Bob', 90);
COMMIT;
CREATE OR REPLACE PACKAGE emp_api IS
  c_max_raise CONSTANT NUMBER := 50;
  e_too_much EXCEPTION;
  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER);
  FUNCTION total RETURN NUMBER;
END emp_api;
/
```

```text
Table created.

1 row created.

1 row created.

Commit complete.

Package created.
```

## Body

```sql
CREATE OR REPLACE PACKAGE BODY emp_api IS
  PROCEDURE check_percent(p_percent NUMBER) IS  -- private: not in the specification
  BEGIN
    IF p_percent > c_max_raise THEN
      RAISE e_too_much;
    END IF;
  END;

  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER) IS
  BEGIN
    check_percent(p_percent);
    UPDATE emp SET salary = salary * (1 + p_percent / 100) WHERE id = p_id;
  END;

  FUNCTION total RETURN NUMBER IS
    v NUMBER;
  BEGIN
    SELECT SUM(salary) INTO v FROM emp;
    RETURN v;
  END;
END emp_api;
/
BEGIN
  emp_api.raise_salary(1, 10);
  DBMS_OUTPUT.PUT_LINE('total ' || emp_api.total);
  emp_api.raise_salary(1, 80);
EXCEPTION
  WHEN emp_api.e_too_much THEN DBMS_OUTPUT.PUT_LINE('raise is above ' || emp_api.c_max_raise);
END;
/
ROLLBACK;
```

```text
Package body created.

total 200
raise is above 50

PL/SQL procedure successfully completed.

Rollback complete.
```

Call with a dot: `emp_api.raise_salary`. Everything declared in the specification is public: subprograms, constants, types, exceptions.

## The hidden stays hidden

```sql
BEGIN
  emp_api.check_percent(1);
END;
/
```

```text
  emp_api.check_percent(1);
          *
ERROR at line 2:
ORA-06550: line 2, column 11:
PLS-00302: component 'CHECK_PERCENT' must be declared
ORA-06550: line 2, column 3:
PL/SQL: Statement ignored
Help: https://docs.oracle.com/error-help/db/ora-06550/
```

## What to remember

- The specification is the contract
- Private things live in the body
- State is per session and not rolled back
- Replacing a body does not break callers
- Names can be overloaded
- Initialisation happens once per session

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Packages](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-packages.html)
