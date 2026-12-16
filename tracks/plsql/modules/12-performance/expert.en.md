---
title: "PL/SQL performance: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# PL/SQL performance: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## `NOCOPY`

```sql
DECLARE
  TYPE t_list IS TABLE OF VARCHAR2(10) INDEX BY PLS_INTEGER;
  v_list t_list;
  PROCEDURE by_value(p IN OUT t_list) IS
  BEGIN
    p(1) := 'changed';
    RAISE VALUE_ERROR;
  END;
  PROCEDURE by_reference(p IN OUT NOCOPY t_list) IS
  BEGIN
    p(1) := 'changed';
    RAISE VALUE_ERROR;
  END;
BEGIN
  v_list(1) := 'original';
  BEGIN by_value(v_list); EXCEPTION WHEN VALUE_ERROR THEN NULL; END;
  DBMS_OUTPUT.PUT_LINE('IN OUT after an exception: ' || v_list(1));
  BEGIN by_reference(v_list); EXCEPTION WHEN VALUE_ERROR THEN NULL; END;
  DBMS_OUTPUT.PUT_LINE('IN OUT NOCOPY after an exception: ' || v_list(1));
END;
/
```

```text
IN OUT after an exception: original
IN OUT NOCOPY after an exception: changed

PL/SQL procedure successfully completed.
```

`IN OUT` is passed by copying in and out, so on an exception the caller keeps the old value. `NOCOPY` passes by reference: no copies, but changes are visible even after an error. It is a hint the compiler may ignore.

## Compiler warnings

```sql
ALTER SESSION SET plsql_warnings = 'ENABLE:ALL';
CREATE OR REPLACE PROCEDURE noisy(p_list IN OUT VARCHAR2) IS
BEGIN
  IF FALSE THEN
    DBMS_OUTPUT.PUT_LINE('never');
  END IF;
EXCEPTION
  WHEN OTHERS THEN NULL;
END;
/
SELECT line, attribute, SUBSTR(text, 1, 60) AS text FROM user_errors WHERE name = 'NOISY' ORDER BY sequence;
ALTER SESSION SET plsql_warnings = 'DISABLE:ALL';
```

```text
Session altered.

SP2-0804: Procedure created with compilation warningsHelp: https://docs.oracle.com/error-help/db/sp2-0804/

LINE ATTRIBUTE TEXT
---- --------- ------------------------------------------------------------
   1 WARNING   PLW-07203: parameter 'P_LIST' may benefit from use of the NO
   1 WARNING   PLW-05018: unit NOISY omitted optional AUTHID clause; defaul
   7 WARNING   PLW-06009: procedure "NOISY" OTHERS handler does not end in
   7 WARNING   PLW-06002: Unreachable code
   4 WARNING   PLW-06002: Unreachable code

Session altered.
```

## Optimisation level and code type

```sql
SELECT name, plsql_optimize_level AS lvl, plsql_code_type AS code_type FROM user_plsql_object_settings WHERE name = 'LABEL_OF';
```

```text
NAME                                                 LVL CODE_TYPE
--------------------------------------------- ---------- ------------
LABEL_OF                                               2 INTERPRETED
```

`PLSQL_OPTIMIZE_LEVEL = 2` (default) moves and removes redundant code, 3 also inlines subprograms. `PLSQL_CODE_TYPE = NATIVE` compiles to machine code: it speeds up computation, not SQL.

> ⚠️ Verify: native compilation does not run in the Free lite study image (ORA-06590, no privileges on the shared memory directory), so its gain was not measured.

## Profiling

`DBMS_HPROF` builds a hierarchical profile: the time in every subprogram and in SQL; `DBMS_PROFILER` works line by line. Both need separate privileges and result tables.

## Reference

| Technique | Helps when | Price |
|---|---|---|
| rewrite to SQL | row-by-row logic | — |
| `BULK COLLECT`, `FORALL` | many rows with PL/SQL | memory |
| subquery `(SELECT f(x) FROM dual)` | few distinct inputs | readability |
| `DETERMINISTIC` | a pure function | wrong results if it is not pure |
| `RESULT_CACHE` | frequent reads, rare changes | SGA memory, cache locks |
| `PRAGMA UDF` | a function for SQL | may get slower from PL/SQL |
| `NOCOPY` | large `IN OUT` collections | partial changes on error |
| `NATIVE` | heavy computation | compilation |

| Tool | What it gives |
|---|---|
| `DBMS_UTILITY.GET_TIME` | hundredths of a second |
| `DBMS_HPROF` | a profile by subprogram |
| `PLSQL_WARNINGS` | hints at compilation |
| `V$SQL` | the share of statements |

## Gotchas

### Gotcha 1. The number of function calls is not guaranteed

SQL may call it more or fewer times than there are rows; do not rely on side effects.

### Gotcha 2. `DETERMINISTIC` is a promise

Oracle does not check; a function reading a table will give stale values in an index and caches.

### Gotcha 3. Measuring on a cold cache

The first run includes parsing and disk reads: repeat measurements.

## Code review checklist

- [ ] There is a measurement before and after
- [ ] No queries in a loop that SQL can replace
- [ ] Functions in `WHERE` and `SELECT` are justified
- [ ] `RESULT_CACHE` only for suitable data
- [ ] `NOCOPY` does not break error behaviour
- [ ] Compiler warnings are reviewed

## Interview questions

**1. Where does PL/SQL usually lose time?**

<details><summary>Answer</summary>

In switches with SQL.

</details>

**2. What does `PRAGMA UDF` do?**

<details><summary>Answer</summary>

Makes calling the function from SQL cheaper.

</details>

**3. `RESULT_CACHE` against `DETERMINISTIC`?**

<details><summary>Answer</summary>

A shared cache with invalidation against a promise of purity.

</details>

**4. What is scalar subquery caching?**

<details><summary>Answer</summary>

Reusing a result by input within a query.

</details>

**5. Why is `PLS_INTEGER` faster?**

<details><summary>Answer</summary>

Hardware arithmetic.

</details>

**6. Trick: does `NOCOPY` only speed up?**

<details><summary>Answer</summary>

No, it changes behaviour on an exception.

</details>

**7. Will `NATIVE` speed up queries?**

<details><summary>Answer</summary>

No, only PL/SQL code.

</details>

**8. How to profile?**

<details><summary>Answer</summary>

`DBMS_HPROF`.

</details>

**9. What is optimisation level 3?**

<details><summary>Answer</summary>

It adds subprogram inlining.

</details>

**10. Where to start?**

<details><summary>Answer</summary>

Measure and find the most expensive part.

</details>

## Cheat sheet

```text
measure first
SQL > bulk > row by row
cache: scalar subquery, RESULT_CACHE
PRAGMA UDF for functions called from SQL
NOCOPY changes error behaviour
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Packages: DBMS_HPROF](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_HPROF.html)
