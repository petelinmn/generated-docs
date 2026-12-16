---
title: "PL/SQL language basics: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# PL/SQL language basics: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## `NULL` in conditions

```sql
DECLARE
  v_a NUMBER;
BEGIN
  IF v_a = 1 THEN DBMS_OUTPUT.PUT_LINE('equal');
  ELSIF v_a <> 1 THEN DBMS_OUTPUT.PUT_LINE('different');
  ELSE DBMS_OUTPUT.PUT_LINE('unknown');
  END IF;
  CASE v_a
    WHEN 1 THEN DBMS_OUTPUT.PUT_LINE('one');
    WHEN 2 THEN DBMS_OUTPUT.PUT_LINE('two');
  END CASE;
END;
/
```

```text
unknown
DECLARE
*
ERROR at line 1:
ORA-06592: CASE not found while executing CASE statement
ORA-06512: at line 11
Help: https://docs.oracle.com/error-help/db/ora-06592/
```

A comparison with `NULL` is "unknown", so neither `=` nor `<>` fired. A `CASE` statement without `ELSE` that finds no branch raises ORA-06592, while a `CASE` **expression** in the same situation would return `NULL`.

## Compilation errors

```sql
CREATE OR REPLACE PROCEDURE broken IS
BEGIN
  undeclared := 1;
END;
/
SHOW ERRORS
SELECT status FROM user_objects WHERE object_name = 'BROKEN';
```

```text
Warning: Procedure created with compilation errors.

Errors for PROCEDURE BROKEN:

LINE/COL ERROR
-------- -----------------------------------------------------------------
3/3      PL/SQL: Statement ignored
3/3      PLS-00201: identifier 'UNDECLARED' must be declared

STATUS
-------
INVALID
```

A stored object with errors is still created but gets the status `INVALID`. `SHOW ERRORS` and the `USER_ERRORS` view show the reason. A deployment script must check this.

## Types

```sql
DECLARE
  v_small VARCHAR2(3);
  v_int   PLS_INTEGER := 2147483647;
BEGIN
  BEGIN
    v_int := v_int + 1;
  EXCEPTION WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SQLERRM);
  END;
  BEGIN
    v_small := 'abcd';
  EXCEPTION WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SQLERRM);
  END;
  DBMS_OUTPUT.PUT_LINE('7/2=' || 7/2);
END;
/
```

```text
ORA-01426: numeric overflow
ORA-06502: PL/SQL: value or conversion error: character string buffer too small
7/2=3.5

PL/SQL procedure successfully completed.
```

`PLS_INTEGER` is a fast integer type with a fixed range and overflow. The length of `VARCHAR2` is checked on assignment. Dividing integers gives a fraction, not an integer.

## Common mistakes

- `IF x = NULL` instead of `IF x IS NULL`.
- `CASE` without `ELSE`.
- `VARCHAR2(100)` "with a margin" instead of `%TYPE` (see [module 02](../02-sql-in-plsql/basics.en.md)).

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Overview](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/overview.html)
- [PL/SQL Language Reference: Language Fundamentals](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Control Statements](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-control-statements.html)
- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
