---
title: "Testing and code review: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 15-testing-and-code-review
part: 3
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Testing and code review: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Packages](../06-packages/basics.en.md), [Exceptions](../04-exceptions/basics.en.md) · **Time:** ~3 h

The module is about tests and checking code. utPLSQL is not installed: a small `assert_pkg` package is written for the examples. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## The code under test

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

```text
Function created.
```

## The assertion package

```sql
CREATE OR REPLACE PACKAGE assert_pkg IS
  PROCEDURE equals(p_name VARCHAR2, p_expected NUMBER, p_actual NUMBER);
  PROCEDURE report;
END;
/
CREATE OR REPLACE PACKAGE BODY assert_pkg IS
  g_run    PLS_INTEGER := 0;
  g_failed PLS_INTEGER := 0;

  PROCEDURE equals(p_name VARCHAR2, p_expected NUMBER, p_actual NUMBER) IS
  BEGIN
    g_run := g_run + 1;
    IF p_expected = p_actual OR (p_expected IS NULL AND p_actual IS NULL) THEN
      DBMS_OUTPUT.PUT_LINE('ok   ' || p_name);
    ELSE
      g_failed := g_failed + 1;
      DBMS_OUTPUT.PUT_LINE('FAIL ' || p_name || ': expected ' || NVL(TO_CHAR(p_expected), 'NULL') || ', got ' || NVL(TO_CHAR(p_actual), 'NULL'));
    END IF;
  END;

  PROCEDURE report IS
  BEGIN
    DBMS_OUTPUT.PUT_LINE(g_run || ' tests, ' || g_failed || ' failed');
    g_run := 0;
    g_failed := 0;
  END;
END;
/
```

```text
Package created.

Package body created.
```

## Tests

```sql
CREATE OR REPLACE PACKAGE test_discount IS
  PROCEDURE run;
END;
/
CREATE OR REPLACE PACKAGE BODY test_discount IS
  PROCEDURE negative_total_is_rejected IS
    v NUMBER;
  BEGIN
    v := discount(-1);
    assert_pkg.equals('negative total raises', 1, 0);
  EXCEPTION
    WHEN OTHERS THEN
      assert_pkg.equals('negative total raises', -20050, SQLCODE);
  END;

  PROCEDURE run IS
  BEGIN
    assert_pkg.equals('small total', 0, discount(50));
    assert_pkg.equals('boundary 100', 0, discount(100));
    assert_pkg.equals('large total', 20, discount(200));
    assert_pkg.equals('unknown total', NULL, discount(NULL));
    negative_total_is_rejected;
    assert_pkg.report;
  END;
END;
/
EXEC test_discount.run
```

```text
Package created.

Package body created.

ok   small total
ok   boundary 100
ok   large total
FAIL unknown total: expected NULL, got 0
ok   negative total raises
5 tests, 1 failed

PL/SQL procedure successfully completed.
```

The test found a defect: for an unknown total the function returned 0, as if there were no discount, instead of `NULL` or an error. Check boundaries (100), `NULL` and errors, not only the usual case.

## What to remember

- Tests live in the database
- Check boundaries and `NULL`
- Roll the changes back
- Code without `COMMIT` is testable
- Database tools help review
- Watch for `INVALID`

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: PL/Scope and Conditional Compilation](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [Database Development Guide: PL/Scope](https://docs.oracle.com/en/database/oracle/oracle-database/26/adfns/plscope.html)
- [utPLSQL](https://www.utplsql.org/utPLSQL/latest/)
