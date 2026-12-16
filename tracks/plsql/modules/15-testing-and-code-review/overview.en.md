---
title: "Testing and code review"
lang: en
track: plsql
kind: module
doc: overview
slug: 15-testing-and-code-review
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Testing and code review

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

PL/SQL is tested inside the database: a test calls the code, compares the result and rolls the changes back. The common framework is utPLSQL; its idea is easy to see on a small assertion package. Review relies on the tools of the database itself: compiler warnings, PL/Scope, the dependency dictionary.

## Key ideas

- Tests live in the database
- Check boundaries and `NULL`
- Roll the changes back
- Code without `COMMIT` is testable
- Database tools help review
- Watch for `INVALID`

## Minimal example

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

## When you need this

- **Needed:** for any logic in the database that will be changed.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | assertion package and tests |
| [2. Advanced](advanced.en.md) | isolation, conditional compilation, utPLSQL |
| [3. Expert](expert.en.md) | PL/Scope, dependencies, review order |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: scheduler](../14-scheduler-and-concurrency/overview.en.md)
- [Review examples: exceptions](../04-exceptions/expert.en.md)
- [Review examples: dynamic SQL](../10-dynamic-sql/expert.en.md)
- [Testing](../../../testing/overview.en.md)
- [Track glossary](../../glossary.en.md)
