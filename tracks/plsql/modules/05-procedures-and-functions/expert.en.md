---
title: "Procedures and functions: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 05-procedures-and-functions
part: 1
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Procedures and functions: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Privileges: `AUTHID`

```sql
SELECT object_name, authid FROM user_procedures WHERE object_name IN ('YEARLY', 'RAISE_SALARY') AND procedure_name IS NULL ORDER BY 1;
CREATE OR REPLACE PROCEDURE whoami AUTHID CURRENT_USER IS
BEGIN
  DBMS_OUTPUT.PUT_LINE(SYS_CONTEXT('USERENV', 'CURRENT_USER'));
END;
/
SELECT object_name, authid FROM user_procedures WHERE object_name = 'WHOAMI';
```

```text
OBJECT_NAME    AUTHID
-------------- ------------
RAISE_SALARY   DEFINER
YEARLY         DEFINER

Procedure created.

OBJECT_NAME    AUTHID
-------------- ------------
WHOAMI         CURRENT_USER
```

`DEFINER` (default) runs the code with the privileges of the **owner**: a user gets only `EXECUTE` and no access to the tables, which is the base of an API made of procedures. Privileges granted to the owner through roles do not apply in such code. `CURRENT_USER` runs with the privileges of the caller.

```sql
CREATE OR REPLACE FUNCTION yearly(p_salary NUMBER) RETURN NUMBER DETERMINISTIC IS
BEGIN
  RETURN p_salary * 12;
END;
/
SELECT name, yearly(salary) AS per_year FROM emp ORDER BY id;
```

```sql
CREATE OR REPLACE PROCEDURE raise_salary(
  p_id      IN  emp.id%TYPE,
  p_percent IN  NUMBER DEFAULT 10,
  p_new     OUT emp.salary%TYPE) IS
BEGIN
  UPDATE emp SET salary = salary * (1 + p_percent / 100) WHERE id = p_id
  RETURNING salary INTO p_new;
END;
/
DECLARE
  v NUMBER;
BEGIN
  raise_salary(1, p_new => v);
  DBMS_OUTPUT.PUT_LINE('default: ' || v);
  raise_salary(p_new => v, p_id => 2, p_percent => 50);
  DBMS_OUTPUT.PUT_LINE('named: ' || v);
  ROLLBACK;
END;
/
```

## `DETERMINISTIC`

```sql
CREATE TABLE calls (n NUMBER);
CREATE OR REPLACE FUNCTION slow_square(p NUMBER) RETURN NUMBER DETERMINISTIC IS
BEGIN
  DBMS_OUTPUT.PUT_LINE('computing ' || p);
  RETURN p * p;
END;
/
SELECT slow_square(3) AS a FROM dual CONNECT BY level <= 4;
```

```text
Table created.

Function created.

         A
----------
         9
         9
         9
         9

computing 3
```

For four rows with one argument the function ran once. `DETERMINISTIC` is your promise that the result depends only on the arguments; Oracle may reuse a value but does not have to. A false promise gives wrong results.

## Local subprograms

```sql
DECLARE
  FUNCTION is_even(n PLS_INTEGER) RETURN BOOLEAN;
  FUNCTION is_odd(n PLS_INTEGER) RETURN BOOLEAN IS
  BEGIN
    RETURN n <> 0 AND is_even(n - 1);
  END;
  FUNCTION is_even(n PLS_INTEGER) RETURN BOOLEAN IS
  BEGIN
    RETURN n = 0 OR is_odd(n - 1);
  END;
BEGIN
  DBMS_OUTPUT.PUT_LINE(CASE WHEN is_even(10) THEN '10 is even' ELSE '10 is odd' END);
END;
/
```

```text
10 is even

PL/SQL procedure successfully completed.
```

Subprograms can be declared inside a block; mutual recursion needs a forward declaration.

## Reference

| Construct | Meaning |
|---|---|
| `CREATE OR REPLACE PROCEDURE p(a IN type DEFAULT x, b OUT type)` | a procedure |
| `FUNCTION f(…) RETURN type` | a function |
| `DETERMINISTIC` | the result depends only on the arguments |
| `RESULT_CACHE` | result cache across sessions |
| `PIPELINED` | a table function, see [module 13](../13-object-types-and-pipelined/overview.en.md) |
| `AUTHID DEFINER \| CURRENT_USER` | whose privileges |
| `PARALLEL_ENABLE` | allow parallel execution |
| `PRAGMA UDF` | optimisation for calls from SQL |

A parameter type is declared **without a size**: `VARCHAR2`, not `VARCHAR2(10)`; the caller sets the size. `%TYPE` is the most convenient.

Named arguments work in calls from SQL too:

```sql
CREATE OR REPLACE FUNCTION bonus(p_salary NUMBER, p_rate NUMBER DEFAULT 0.1) RETURN NUMBER IS
BEGIN
  RETURN p_salary * p_rate;
END;
/
SELECT bonus(100) AS a, bonus(100, p_rate => 0.2) AS b FROM dual;
```

```text
Function created.

         A          B
---------- ----------
        10         20
```

## Gotchas

### Gotcha 1. A path without `RETURN`

It compiles but fails with ORA-06503 exactly on a rare value.

### Gotcha 2. `OUT` is not seen after an error

The variable kept its old value (example above).

### Gotcha 3. A function for every row of a query

A context switch SQL ↔ PL/SQL for every row. Write simple logic in SQL, otherwise use `PRAGMA UDF` or an SQL macro.

## Code review checklist

- [ ] A function returns on every path
- [ ] A function has no side effects
- [ ] Parameter types through `%TYPE`
- [ ] `DETERMINISTIC` is declared only where it is true
- [ ] `AUTHID` is chosen and explained
- [ ] Calls with several parameters use names

## Interview questions

**1. A procedure against a function?**

<details><summary>Answer</summary>

A function returns a value and can take part in expressions and SQL.

</details>

**2. Which parameter modes exist?**

<details><summary>Answer</summary>

`IN`, `OUT`, `IN OUT`.

</details>

**3. What are definer rights?**

<details><summary>Answer</summary>

The code runs with the privileges of its owner.

</details>

**4. Do roles apply inside a definer procedure?**

<details><summary>Answer</summary>

No, direct privileges are needed.

</details>

**5. What does `NOCOPY` mean?**

<details><summary>Answer</summary>

A hint to pass `OUT`/`IN OUT` by reference.

</details>

**6. Trick: what does the caller see in `OUT` after an exception?**

<details><summary>Answer</summary>

The old value.

</details>

**7. Can a function with `UPDATE` be called from a `SELECT`?**

<details><summary>Answer</summary>

No, ORA-14551.

</details>

**8. Why `DETERMINISTIC`?**

<details><summary>Answer</summary>

It allows reusing the result and creating indexes on the function.

</details>

**9. Can a parameter size be given?**

<details><summary>Answer</summary>

No, only the type.

</details>

**10. What is overloading?**

<details><summary>Answer</summary>

One name with different parameters, only in packages and locally.

</details>

## Cheat sheet

```text
IN read-only, OUT starts NULL, IN OUT both
call by name: p(p_id => 1)
function: RETURN on every path, no side effects
AUTHID DEFINER (default) / CURRENT_USER
DETERMINISTIC is a promise
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Subprograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-subprograms.html)
- [PL/SQL Language Reference: Invoker and Definer Rights](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-subprograms.html)
