---
title: "Packages"
lang: en
track: plsql
kind: module
doc: overview
slug: 06-packages
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Packages

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A package groups related types, variables and subprograms. The **specification** is the public interface, the **body** the implementation; what is hidden in the body is not reachable from outside. Package variables live for the whole session, the body can be changed without breaking dependent code, and subprogram names can be overloaded.

## Key ideas

- The specification is the contract
- Private things live in the body
- State is per session and not rolled back
- Replacing a body does not break callers
- Names can be overloaded
- Initialisation happens once per session

## Minimal example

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

## When you need this

- **Needed:** almost always instead of standalone procedures.
- **Careful:** state in applications with a connection pool.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | specification, body, private elements |
| [2. Advanced](advanced.en.md) | state, overloading, initialisation |
| [3. Expert](expert.en.md) | dependencies, `SERIALLY_REUSABLE`, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: procedures and functions](../05-procedures-and-functions/overview.en.md)
- [Next module: collections and records](../07-collections-and-records/overview.en.md)
- [Oracle: architecture](../../../oracle/modules/01-architecture/overview.en.md)
- [Software design](../../../software-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
