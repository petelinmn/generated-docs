---
title: "PL/SQL performance: advanced theory"
lang: en
track: plsql
kind: module
doc: advanced
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# PL/SQL performance: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The objects from the basics:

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

## Scalar subquery caching

```sql
DECLARE
  v_n NUMBER;
BEGIN
  stats_pkg.g_calls := 0;
  SELECT COUNT((SELECT label_of(t.grp) FROM dual)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('scalar subquery caching: ' || stats_pkg.g_calls || ' calls');
END;
/
```

```text
scalar subquery caching: 10 calls

PL/SQL procedure successfully completed.
```

SQL remembers subquery results by input values: 10 calls instead of 100,000. The cache size is limited and the number of calls is not guaranteed.

## `RESULT_CACHE`

```sql
CREATE OR REPLACE FUNCTION label_cached(p_grp NUMBER) RETURN VARCHAR2 RESULT_CACHE IS
BEGIN
  stats_pkg.g_calls := stats_pkg.g_calls + 1;
  RETURN 'group ' || p_grp;
END;
/
DECLARE
  v VARCHAR2(20);
BEGIN
  stats_pkg.g_calls := 0;
  FOR i IN 1..100000 LOOP
    v := label_cached(MOD(i, 10));
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('result cache: ' || stats_pkg.g_calls || ' executions for 100000 calls');
END;
/
```

```text
Function created.

result cache: 10 executions for 100000 calls

PL/SQL procedure successfully completed.
```

Results are kept in the SGA and shared by sessions; they are dropped when the tables read change. Useful for data read often and changed rarely.

## `PRAGMA UDF`

```sql
CREATE OR REPLACE FUNCTION label_udf(p_grp NUMBER) RETURN VARCHAR2 IS
  PRAGMA UDF;
BEGIN
  RETURN 'group ' || p_grp;
END;
/
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
  v_n NUMBER;
BEGIN
  SELECT COUNT(label_udf(grp)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('with PRAGMA UDF: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
END;
/
```

```text
Function created.

with PRAGMA UDF: .05 s

PL/SQL procedure successfully completed.
```

A hint to the compiler that the function is called from SQL: the switch is cheaper. There is also a function in the `WITH` of the query itself.

## Common mistakes

- Tuning `PLS_INTEGER` when the time goes on queries in a loop.
- Caching a result that depends on the session (language, user, time).

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Packages: DBMS_HPROF](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_HPROF.html)
