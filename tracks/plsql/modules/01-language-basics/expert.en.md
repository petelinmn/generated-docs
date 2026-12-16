---
title: "PL/SQL language basics: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# PL/SQL language basics: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What happens at compilation

The source is stored in the dictionary; the PL/SQL compiler turns it into byte code (`INTERPRETED` mode) or machine code (`NATIVE`). SQL inside a block is executed by the SQL engine, procedural statements by the PL/SQL engine; moving between them is called a context switch.

```sql
SELECT name, value FROM v$parameter WHERE name IN ('plsql_code_type', 'plsql_optimize_level', 'plsql_warnings') ORDER BY name;
```

```text
NAME                       VALUE
-------------------------- --------------------
plsql_code_type            INTERPRETED
plsql_optimize_level       2
plsql_warnings             DISABLE:ALL
```

```sql
CREATE OR REPLACE PROCEDURE greet(p_name VARCHAR2) IS
BEGIN
  DBMS_OUTPUT.PUT_LINE('Hi, ' || p_name);
END;
/
SELECT line, RTRIM(text, CHR(10)) AS text FROM user_source WHERE name = 'GREET' ORDER BY line;
EXEC greet('Oracle')
```

```text
Procedure created.

LINE TEXT
---- ------------------------------------------------------------
   1 PROCEDURE greet(p_name VARCHAR2) IS
   2 BEGIN
   3   DBMS_OUTPUT.PUT_LINE('Hi, ' || p_name);
   4 END;

Hi, Oracle

PL/SQL procedure successfully completed.
```

## Warnings

```sql
ALTER SESSION SET plsql_warnings = 'ENABLE:ALL';
CREATE OR REPLACE PROCEDURE warned IS
  v NUMBER;
BEGIN
  IF FALSE THEN
    v := 1;
  END IF;
EXCEPTION WHEN OTHERS THEN NULL;
END;
/
SHOW ERRORS
ALTER SESSION SET plsql_warnings = 'DISABLE:ALL';
```

```text
Session altered.

SP2-0804: Procedure created with compilation warningsHelp: https://docs.oracle.com/error-help/db/sp2-0804/

Errors for PROCEDURE WARNED:

LINE/COL ERROR
-------- -----------------------------------------------------------------
1/1      PLW-05018: unit WARNED omitted optional AUTHID clause; default
         value DEFINER used

5/5      PLW-06002: Unreachable code
7/16     PLW-06002: Unreachable code
7/16     PLW-06009: procedure "WARNED" OTHERS handler does not end in
         RAISE

Session altered.
```

`PLSQL_WARNINGS` turns on compiler hints: unreachable code, `WHEN OTHERS` without `RAISE`, a missing `AUTHID`. It is free static analysis.

## Conditional compilation

```sql
ALTER SESSION SET plsql_ccflags = 'debug:TRUE';
BEGIN
  $IF $$debug $THEN
    DBMS_OUTPUT.PUT_LINE('debug build, line ' || $$PLSQL_LINE);
  $ELSE
    DBMS_OUTPUT.PUT_LINE('release build');
  $END
END;
/
```

```text
Session altered.

debug build, line 3

PL/SQL procedure successfully completed.
```

`$IF` directives are processed before compilation: a disabled branch does not get into the code. `$$PLSQL_LINE` and `$$PLSQL_UNIT` are handy for logs.

## Reference

| Construct | Syntax |
|---|---|
| block | `[DECLARE …] BEGIN … [EXCEPTION …] END;` |
| constant | `name CONSTANT type := value;` |
| type of a column and of a row | `tab.col%TYPE`, `tab%ROWTYPE` |
| condition | `IF … THEN … ELSIF … ELSE … END IF;` |
| `CASE` statement | `CASE x WHEN a THEN …; ELSE …; END CASE;` |
| loops | `LOOP`, `WHILE cond LOOP`, `FOR i IN [REVERSE] a..b LOOP` … `END LOOP;` |
| control | `EXIT [label] [WHEN …]`, `CONTINUE [label] [WHEN …]`, `GOTO` |
| empty statement | `NULL;` |

| Type | Feature |
|---|---|
| `NUMBER` | decimal, as in SQL |
| `PLS_INTEGER`, `BINARY_INTEGER` | 32-bit integer, fast, overflow raises ORA-01426 |
| `SIMPLE_INTEGER` | no `NULL` and no overflow check |
| `BOOLEAN` | `TRUE`, `FALSE`, `NULL` |
| `VARCHAR2(n)` | up to 32767 bytes in PL/SQL |

Assigning a fraction to an integer type, and an empty loop range:

```sql
DECLARE
  v_int PLS_INTEGER;
BEGIN
  v_int := 2.5;
  DBMS_OUTPUT.PUT_LINE('2.5 -> ' || v_int);
  v_int := -2.5;
  DBMS_OUTPUT.PUT_LINE('-2.5 -> ' || v_int);
  FOR i IN 1..0 LOOP DBMS_OUTPUT.PUT_LINE('never'); END LOOP;
  FOR i IN 3..1 LOOP DBMS_OUTPUT.PUT_LINE('never'); END LOOP;
  DBMS_OUTPUT.PUT_LINE('0.5 = ' || 0.5);
END;
/
```

```text
2.5 -> 3
-2.5 -> -3
0.5 = .5

PL/SQL procedure successfully completed.
```

The loop `FOR i IN 3..1` never runs: the reverse order is written `REVERSE 1..3`.

## Gotchas

### Gotcha 1. Three values instead of two

An empty string is `NULL`, and `NOT NULL` is still `NULL`, so the `ELSE` branch runs.

```sql
DECLARE
  v_a VARCHAR2(10) := '';
  v_b BOOLEAN;
BEGIN
  DBMS_OUTPUT.PUT_LINE(CASE WHEN v_a IS NULL THEN 'empty string is NULL' ELSE 'not null' END);
  IF NOT v_b THEN DBMS_OUTPUT.PUT_LINE('not b'); ELSE DBMS_OUTPUT.PUT_LINE('else branch'); END IF;
  DBMS_OUTPUT.PUT_LINE('[' || 'a' || v_a || 'b' || ']');
END;
/
```

```text
empty string is NULL
else branch
[ab]

PL/SQL procedure successfully completed.
```

### Gotcha 2. The `CASE` statement fails, the expression does not

From the advanced theory: ORA-06592 when there is no matching branch and no `ELSE`.

### Gotcha 3. `SET SERVEROUTPUT OFF`

An application usually does not read the `DBMS_OUTPUT` buffer. An error "logged" this way disappears without a trace (review example 2).

## Code review checklist

- [ ] No `= NULL` or `<> NULL` comparisons, the `NULL` branch is thought through
- [ ] Every `CASE` has an `ELSE`
- [ ] A function returns on every path
- [ ] Magic numbers are named constants
- [ ] No `WHEN OTHERS` without `RAISE`
- [ ] No `INVALID` objects after deployment; warnings are reviewed

## Code review example 1: a function that forgets `NULL`

Bad code:

```sql
CREATE OR REPLACE FUNCTION shipping(p_total NUMBER) RETURN NUMBER IS
  v_cost NUMBER;
BEGIN
  IF p_total < 100 THEN v_cost := 10; END IF;
  IF p_total >= 100 THEN v_cost := 0; END IF;
  RETURN v_cost;
END;
/
SELECT NVL(TO_CHAR(shipping(NULL)), 'NULL') AS cost FROM dual;
```

```text
Function created.

COST
------
NULL
```

Comments: two independent `IF` statements instead of one decision; with `NULL` neither fires and the function silently returns `NULL`, which then spreads over the whole order total; unnamed numbers.

Fixed code:

```sql
CREATE OR REPLACE FUNCTION shipping(p_total NUMBER) RETURN NUMBER IS
  c_free_from CONSTANT NUMBER := 100;
  c_fee       CONSTANT NUMBER := 10;
BEGIN
  IF p_total IS NULL THEN
    RAISE_APPLICATION_ERROR(-20001, 'order total is required');
  END IF;
  RETURN CASE WHEN p_total >= c_free_from THEN 0 ELSE c_fee END;
END;
/
SELECT shipping(50) AS small, shipping(100) AS big FROM dual;
SELECT shipping(NULL) FROM dual;
```

```text
Function created.

     SMALL        BIG
---------- ----------
        10          0

SELECT shipping(NULL) FROM dual
       *
ERROR at line 1:
ORA-20001: order total is required
ORA-06512: at "LEARN.SHIPPING", line 6
```

## Code review example 2: a swallowed error

Bad code:

```sql
CREATE TABLE audit_log (msg VARCHAR2(10));
CREATE OR REPLACE PROCEDURE write_log(p_msg VARCHAR2) IS
BEGIN
  INSERT INTO audit_log VALUES (p_msg);
EXCEPTION WHEN OTHERS THEN
  DBMS_OUTPUT.PUT_LINE('error: ' || SQLERRM);
END;
/
SET SERVEROUTPUT OFF
EXEC write_log('a message that is too long')
SELECT COUNT(*) AS logged FROM audit_log;
SET SERVEROUTPUT ON SIZE UNLIMITED
```

```text
Table created.

Procedure created.

PL/SQL procedure successfully completed.

    LOGGED
----------
         0
```

Comments: the block "completed successfully" and there is no row. `WHEN OTHERS` without `RAISE` turns any error into silence, and the message goes into a buffer that nobody reads.

Fixed code: the handler is simply removed:

```sql
CREATE OR REPLACE PROCEDURE write_log(p_msg VARCHAR2) IS
BEGIN
  INSERT INTO audit_log VALUES (p_msg);
END;
/
EXEC write_log('a message that is too long')
```

```text
Procedure created.

BEGIN write_log('a message that is too long'); END;

*
ERROR at line 1:
ORA-12899: value too large for column "LEARN"."AUDIT_LOG"."MSG" (actual: 26, maximum: 10)
ORA-06512: at "LEARN.WRITE_LOG", line 3
ORA-06512: at line 1
Help: https://docs.oracle.com/error-help/db/ora-12899/
```

## Interview questions

**1. What does a block consist of?**

<details><summary>Answer</summary>

`DECLARE` (optional), `BEGIN`, `EXCEPTION` (optional), `END;`.

</details>

**2. How does an anonymous block differ from a procedure?**

<details><summary>Answer</summary>

An anonymous one is not stored and has no name; a procedure is compiled once and called by name.

</details>

**3. The value of an uninitialised variable?**

<details><summary>Answer</summary>

`NULL`.

</details>

**4. `PLS_INTEGER` against `NUMBER`?**

<details><summary>Answer</summary>

`PLS_INTEGER` is faster (hardware arithmetic) but limited to 32 bits.

</details>

**5. What does `/` do in SQL\*Plus?**

<details><summary>Answer</summary>

Sends the buffer with the block for execution.

</details>

**6. Trick: what does `IF v <> 1` do when `v IS NULL`?**

<details><summary>Answer</summary>

The branch does not run: the result is "unknown".

</details>

**7. `CASE` statement and expression with no matching branch?**

<details><summary>Answer</summary>

The statement raises ORA-06592, the expression returns `NULL`.

</details>

**8. What happens to a procedure with a compilation error?**

<details><summary>Answer</summary>

The object is created with the status `INVALID`; errors are in `USER_ERRORS`.

</details>

**9. Where does PL/SQL run?**

<details><summary>Answer</summary>

On the server, in the PL/SQL engine; its SQL is passed to the SQL engine.

</details>

**10. What is conditional compilation?**

<details><summary>Answer</summary>

`$IF … $END` directives that select code before compilation.

</details>

## Cheat sheet

```text
DECLARE ... BEGIN ... EXCEPTION ... END;  then /
:= assign,  = compare,  IS NULL
ELSIF (not ELSEIF)
CASE statement without ELSE -> ORA-06592
FOR i IN 1..n (counter is declared by the loop)
SET SERVEROUTPUT ON
SHOW ERRORS / USER_ERRORS
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Overview](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/overview.html)
- [PL/SQL Language Reference: Language Fundamentals](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Control Statements](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-control-statements.html)
- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
