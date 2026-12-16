---
title: "Packages: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 06-packages
part: 2
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Packages: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Dependencies

Code that calls a package depends on the **specification**, not on the body.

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

```sql
CREATE OR REPLACE PROCEDURE uses_api IS
BEGIN
  DBMS_OUTPUT.PUT_LINE(emp_api.total);
END;
/
CREATE OR REPLACE PACKAGE BODY emp_api IS
  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER) IS BEGIN NULL; END;
  FUNCTION total RETURN NUMBER IS BEGIN RETURN 0; END;
END emp_api;
/
SELECT object_name, object_type, status FROM user_objects WHERE object_name IN ('USES_API', 'EMP_API') ORDER BY 1, 2;
CREATE OR REPLACE PACKAGE emp_api IS
  c_max_raise CONSTANT NUMBER := 60;
  e_too_much EXCEPTION;
  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER);
  FUNCTION total RETURN NUMBER;
END emp_api;
/
SELECT object_name, object_type, status FROM user_objects WHERE object_name IN ('USES_API', 'EMP_API') ORDER BY 1, 2;
```

```text
Procedure created.

Package body created.

OBJECT_NAME    OBJECT_TYPE  STATUS
-------------- ------------ -------
EMP_API        PACKAGE      VALID
EMP_API        PACKAGE BODY VALID
USES_API       PROCEDURE    VALID

Package created.

OBJECT_NAME    OBJECT_TYPE  STATUS
-------------- ------------ -------
EMP_API        PACKAGE      VALID
EMP_API        PACKAGE BODY INVALID
USES_API       PROCEDURE    VALID
```

Replacing the body did not touch the calling procedure. Changing the specification made the body `INVALID` (in this version a procedure that does not use what changed stayed `VALID`: Oracle tracks dependencies in detail).

## `SERIALLY_REUSABLE`

```sql
CREATE OR REPLACE PACKAGE once IS
  PRAGMA SERIALLY_REUSABLE;
  g NUMBER := 0;
END;
/
BEGIN once.g := 10; DBMS_OUTPUT.PUT_LINE(once.g); END;
/
BEGIN DBMS_OUTPUT.PUT_LINE(once.g); END;
/
```

```text
Package created.

10

PL/SQL procedure successfully completed.

0

PL/SQL procedure successfully completed.
```

The pragma makes the state live only within one server call: it saves memory with thousands of sessions and stops values from "leaking".

## Reference

| Where declared | Visibility | Lifetime |
|---|---|---|
| specification | everyone with `EXECUTE` | session |
| body | the package only | session |
| inside a subprogram | it only | call |

| Feature | Note |
|---|---|
| overloading | difference by number, order or type families; not by return type |
| forward declaration | for mutual calls inside the body |
| cursors in the specification | a shared cursor per session; easy to forget to close |
| `ACCESSIBLE BY` | who may call |

| Error | Cause |
|---|---|
| ORA-04068 | package state discarded after recompilation |
| PLS-00302 | the name is not declared in the specification |
| PLS-00307 | ambiguous call of an overloaded subprogram |

## Gotchas

### Gotcha 1. `ROLLBACK` does not roll back variables

The counter stayed 2 after the rollback.

### Gotcha 2. State is lost at deployment

In running sessions, after replacing a body with variables, the first call may raise ORA-04068; the client must retry.

### Gotcha 3. A public variable

Anyone can change it. Give access through functions and keep the variable in the body.

## Code review checklist

- [ ] Only what is needed is in the specification
- [ ] No public mutable variables
- [ ] Package state does not depend on a particular pool connection
- [ ] Overloads create no ambiguity
- [ ] The initialisation block does not fail
- [ ] A package covers one subject area

## Interview questions

**1. Why a package?**

<details><summary>Answer</summary>

Grouping, hiding the implementation, fewer invalidations, state and overloading.

</details>

**2. What is visible outside?**

<details><summary>Answer</summary>

Only what the specification declares.

</details>

**3. When does the initialisation block run?**

<details><summary>Answer</summary>

On the first reference in a session.

</details>

**4. How long do package variables live?**

<details><summary>Answer</summary>

For the whole session.

</details>

**5. Trick: does `ROLLBACK` roll back package variables?**

<details><summary>Answer</summary>

No.

</details>

**6. What is ORA-04068?**

<details><summary>Answer</summary>

The package state was discarded because of recompilation.

</details>

**7. Why separate specification and body?**

<details><summary>Answer</summary>

To change the implementation without invalidating dependents.

</details>

**8. Can you overload by return type?**

<details><summary>Answer</summary>

No.

</details>

**9. What is `SERIALLY_REUSABLE`?**

<details><summary>Answer</summary>

State for one server call.

</details>

**10. How does a package function differ in SQL?**

<details><summary>Answer</summary>

It obeys the same limits: no data changes in a query.

</details>

## Cheat sheet

```text
specification = public API, body = implementation
package variables live per session, ignore ROLLBACK
recompiling a body keeps callers valid
overload by parameters, not by return type
initialization block runs once per session
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Packages](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-packages.html)
