---
title: "PL/SQL performance: basics"
lang: en
track: plsql
kind: module
doc: basics
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# PL/SQL performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Bulk processing](../08-bulk-processing/basics.en.md), [Procedures and functions](../05-procedures-and-functions/basics.en.md) · **Time:** ~3 h

The module is about where PL/SQL loses time. The timings depend on the machine; the orders of magnitude matter. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, grp NUMBER);
INSERT INTO t SELECT level, MOD(level, 10) FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE OR REPLACE PACKAGE stats_pkg IS
  g_calls PLS_INTEGER := 0;
END;
/
CREATE OR REPLACE FUNCTION label_of(p_grp NUMBER) RETURN VARCHAR2 IS
BEGIN
  stats_pkg.g_calls := stats_pkg.g_calls + 1;
  RETURN 'group ' || p_grp;
END;
/
```

```text
Table created.

100000 rows created.

Commit complete.

Package created.

Function created.
```

## A function in a query

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
  v_n NUMBER;
BEGIN
  stats_pkg.g_calls := 0;
  SELECT COUNT(label_of(grp)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('function per row: ' || stats_pkg.g_calls || ' calls, '
    || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  v_start := DBMS_UTILITY.GET_TIME;
  SELECT COUNT('group ' || grp) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('expression in SQL: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
END;
/
```

```text
function per row: 100000 calls, .12 s
expression in SQL: .01 s

PL/SQL procedure successfully completed.
```

Calling PL/SQL from SQL is a switch per row. An expression directly in SQL is an order of magnitude faster.

## Types for counters

```sql
DECLARE
  v_number NUMBER := 0;
  v_int    PLS_INTEGER := 0;
  v_start  PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  FOR i IN 1..10000000 LOOP v_number := v_number + 1; END LOOP;
  DBMS_OUTPUT.PUT_LINE('NUMBER: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  v_start := DBMS_UTILITY.GET_TIME;
  FOR i IN 1..10000000 LOOP v_int := v_int + 1; END LOOP;
  DBMS_OUTPUT.PUT_LINE('PLS_INTEGER: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
END;
/
```

```text
NUMBER: .15 s
PLS_INTEGER: .06 s

PL/SQL procedure successfully completed.
```

`PLS_INTEGER` uses machine arithmetic, `NUMBER` decimal software arithmetic.

## What to remember

- Measure first
- The SQL and PL/SQL border is expensive
- Cache repeated computation
- `DETERMINISTIC` is the programmer's promise
- `NOCOPY` changes semantics
- Compiler warnings are free

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Packages: DBMS_HPROF](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_HPROF.html)
