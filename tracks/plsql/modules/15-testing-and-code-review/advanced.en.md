---
title: "Testing and code review: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 15-testing-and-code-review
part: 3
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Testing and code review: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The function and the assertion package from the basics:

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

## Tests that change data

```sql
CREATE TABLE orders_t (id NUMBER PRIMARY KEY, total NUMBER);
CREATE OR REPLACE PROCEDURE add_order(p_id NUMBER, p_total NUMBER) IS
BEGIN
  INSERT INTO orders_t VALUES (p_id, p_total - discount(p_total));
END;
/
DECLARE
  v NUMBER;
BEGIN
  SAVEPOINT test_start;
  add_order(1, 200);
  SELECT total INTO v FROM orders_t WHERE id = 1;
  assert_pkg.equals('order stores the discounted total', 180, v);
  ROLLBACK TO test_start;
  SELECT COUNT(*) INTO v FROM orders_t;
  assert_pkg.equals('the test left no data', 0, v);
  assert_pkg.report;
END;
/
```

```text
Table created.

Procedure created.

ok   order stores the discounted total
ok   the test left no data
2 tests, 0 failed

PL/SQL procedure successfully completed.
```

A `SAVEPOINT` before the test and a rollback after it leave the schema as it was. It does not work if the code under test commits itself: one more reason not to commit inside procedures.

## Debug code only when needed

```sql
CREATE OR REPLACE PROCEDURE trace_me IS
BEGIN
  $IF $$debug $THEN
    DBMS_OUTPUT.PUT_LINE('debug build');
  $ELSE
    DBMS_OUTPUT.PUT_LINE('release build');
  $END
END;
/
EXEC trace_me
ALTER PROCEDURE trace_me COMPILE PLSQL_CCFLAGS = 'debug:TRUE';
EXEC trace_me
```

```text
Procedure created.

release build

PL/SQL procedure successfully completed.

Procedure altered.

debug build

PL/SQL procedure successfully completed.
```

Conditional compilation (`$IF`) switches branches with `PLSQL_CCFLAGS` flags, with no cost in a normal build.

## utPLSQL

utPLSQL is installed into a separate schema; tests are packages with `--%suite` and `--%test` annotations, checks like `ut.expect(actual).to_equal(expected)`, a rollback after every test and reports for CI.

```sql
CREATE OR REPLACE PACKAGE test_discount IS
  --%suite(discount)

  --%test(large total gets ten percent)
  PROCEDURE large_total;
END;
/
CREATE OR REPLACE PACKAGE BODY test_discount IS
  PROCEDURE large_total IS
  BEGIN
    ut.expect(discount(200)).to_equal(20);
  END;
END;
/
```

> ⚠️ Verify: this example was not run, utPLSQL is not installed.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: PL/Scope and Conditional Compilation](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [Database Development Guide: PL/Scope](https://docs.oracle.com/en/database/oracle/oracle-database/26/adfns/plscope.html)
- [utPLSQL](https://www.utplsql.org/utPLSQL/latest/)
