---
title: "Packages: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 06-packages
part: 2
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Packages: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The `emp_api` package from the basics:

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

## Session state

```sql
CREATE OR REPLACE PACKAGE counter IS
  PROCEDURE hit;
  FUNCTION hits RETURN NUMBER;
END;
/
CREATE OR REPLACE PACKAGE BODY counter IS
  g_hits NUMBER := 0;
  PROCEDURE hit IS BEGIN g_hits := g_hits + 1; END;
  FUNCTION hits RETURN NUMBER IS BEGIN RETURN g_hits; END;
END;
/
EXEC counter.hit
EXEC counter.hit
ROLLBACK;
SELECT counter.hits AS hits FROM dual;
```

```text
Package created.

Package body created.

PL/SQL procedure successfully completed.

PL/SQL procedure successfully completed.

Rollback complete.

      HITS
----------
         2
```

A package variable keeps its value between calls and is **not rolled back** by `ROLLBACK`. Each session has its own copy.

```sql
CREATE OR REPLACE PACKAGE BODY counter IS
  g_hits NUMBER := 0;
  PROCEDURE hit IS BEGIN g_hits := g_hits + 2; END;
  FUNCTION hits RETURN NUMBER IS BEGIN RETURN g_hits; END;
END;
/
SELECT counter.hits AS hits FROM dual;
```

```text
Package body created.

      HITS
----------
         0
```

After the body is recompiled the state is lost. In connection pools there is also the opposite problem: values of the "previous user" go to the next request.

## Overloading

```sql
CREATE OR REPLACE PACKAGE fmt IS
  FUNCTION show(p NUMBER) RETURN VARCHAR2;
  FUNCTION show(p DATE) RETURN VARCHAR2;
  FUNCTION show(p VARCHAR2) RETURN VARCHAR2;
END;
/
CREATE OR REPLACE PACKAGE BODY fmt IS
  FUNCTION show(p NUMBER) RETURN VARCHAR2 IS BEGIN RETURN 'number ' || p; END;
  FUNCTION show(p DATE) RETURN VARCHAR2 IS BEGIN RETURN 'date ' || TO_CHAR(p, 'DD.MM.YYYY'); END;
  FUNCTION show(p VARCHAR2) RETURN VARCHAR2 IS BEGIN RETURN 'string ' || p; END;
END;
/
BEGIN
  DBMS_OUTPUT.PUT_LINE(fmt.show(5));
  DBMS_OUTPUT.PUT_LINE(fmt.show(DATE '2026-12-16'));
  DBMS_OUTPUT.PUT_LINE(fmt.show('5'));
  DBMS_OUTPUT.PUT_LINE(fmt.show(NULL));
END;
/
```

```text
Package created.

Package body created.

  DBMS_OUTPUT.PUT_LINE(fmt.show(NULL));
                       *
ERROR at line 5:
ORA-06550: line 5, column 24:
PLS-00307: too many declarations of 'SHOW' match this call
ORA-06550: line 5, column 3:
PL/SQL: Statement ignored
Help: https://docs.oracle.com/error-help/db/ora-06550/
```

One name with different parameter types. A call with `NULL` is ambiguous and needs a `CAST`.

## Initialisation

```sql
CREATE OR REPLACE PACKAGE settings IS
  FUNCTION rate RETURN NUMBER;
END;
/
CREATE OR REPLACE PACKAGE BODY settings IS
  g_rate NUMBER;
  FUNCTION rate RETURN NUMBER IS BEGIN RETURN g_rate; END;
BEGIN
  DBMS_OUTPUT.PUT_LINE('initializing once per session');
  g_rate := 0.2;
END;
/
BEGIN
  DBMS_OUTPUT.PUT_LINE(settings.rate);
  DBMS_OUTPUT.PUT_LINE(settings.rate);
END;
/
```

```text
Package created.

Package body created.

initializing once per session
.2
.2

PL/SQL procedure successfully completed.
```

The block at the end of the body runs once per session, on the first reference to the package.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Packages](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-packages.html)
