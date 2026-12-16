---
title: "PL/SQL language basics: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# PL/SQL language basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL: SELECT](../../../sql/modules/02-select/basics.en.md) · **Time:** ~3 h

The module is about the block, variables and control structures. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## The first block

```sql
BEGIN
  DBMS_OUTPUT.PUT_LINE('Hello from PL/SQL');
END;
/
```

```text
Hello from PL/SQL

PL/SQL procedure successfully completed.
```

A block ends with `END;`, and a line with a single slash `/` sends it for execution in SQL\*Plus. `DBMS_OUTPUT` writes to a session buffer: without `SET SERVEROUTPUT ON` you see nothing.

## Variables

```sql
DECLARE
  c_rate   CONSTANT NUMBER := 0.2;
  v_price  NUMBER(8,2) := 100;
  v_total  NUMBER(8,2);
  v_note   VARCHAR2(20);
  v_count  PLS_INTEGER NOT NULL := 0;
BEGIN
  v_total := v_price * (1 + c_rate);
  DBMS_OUTPUT.PUT_LINE('total=' || v_total);
  DBMS_OUTPUT.PUT_LINE('note is ' || CASE WHEN v_note IS NULL THEN 'NULL' ELSE v_note END);
  v_count := v_count + 1;
  DBMS_OUTPUT.PUT_LINE('count=' || v_count);
END;
/
```

```text
total=120
note is NULL
count=1

PL/SQL procedure successfully completed.
```

An uninitialised variable is `NULL`. `CONSTANT` and `NOT NULL` require a value in the declaration. Assignment is `:=`, comparison is `=`.

## Scope

```sql
<<outer_block>>
DECLARE
  v_x NUMBER := 1;
BEGIN
  DECLARE
    v_x NUMBER := 2;
  BEGIN
    DBMS_OUTPUT.PUT_LINE('inner=' || v_x || ' outer=' || outer_block.v_x);
  END;
END;
/
```

```text
inner=2 outer=1

PL/SQL procedure successfully completed.
```

A nested block sees the variables of the outer one; a variable with the same name hides them. The outer one is reachable through the block label.

## Conditions and loops

```sql
DECLARE
  v_i PLS_INTEGER := 0;
BEGIN
  FOR i IN REVERSE 1..3 LOOP
    DBMS_OUTPUT.PUT('for ' || i || '; ');
  END LOOP;
  DBMS_OUTPUT.NEW_LINE;
  LOOP
    v_i := v_i + 1;
    CONTINUE WHEN v_i = 2;
    EXIT WHEN v_i > 4;
    DBMS_OUTPUT.PUT('loop ' || v_i || '; ');
  END LOOP;
  DBMS_OUTPUT.NEW_LINE;
  WHILE v_i > 3 LOOP
    v_i := v_i - 1;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('after while: ' || v_i);
END;
/
```

```text
for 3; for 2; for 1;
loop 1; loop 3; loop 4;
after while: 3

PL/SQL procedure successfully completed.
```

`ELSIF` has no second `E`. `FOR` declares its own counter; `CONTINUE WHEN` and `EXIT WHEN` steer the loop.

## What to remember

- The program unit is a block
- Variables are `NULL` by default
- The logic is three-valued
- A `CASE` statement needs a matching branch
- An object with errors gets `INVALID`
- What SQL can do is not written as a loop

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Overview](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/overview.html)
- [PL/SQL Language Reference: Language Fundamentals](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Control Statements](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-control-statements.html)
- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
