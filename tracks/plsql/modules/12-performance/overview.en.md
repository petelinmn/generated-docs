---
title: "PL/SQL performance"
lang: en
track: plsql
kind: module
doc: overview
slug: 12-performance
part: 3
levels: [1, 2, 3, 4]
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# PL/SQL performance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The main losses in PL/SQL are not in computation but at the border with SQL: row-by-row loops and functions in queries. First rewrite to SQL and batches, then cache (`RESULT_CACHE`, scalar subquery caching), and only then tune the small things: types, `NOCOPY`, compilation. All after measuring.

## Key ideas

- Measure first
- The SQL and PL/SQL border is expensive
- Cache repeated computation
- `DETERMINISTIC` is the programmer's promise
- `NOCOPY` changes semantics
- Compiler warnings are free

## Minimal example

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

## When you need this

- **Needed:** when a measurement showed the bottleneck is in PL/SQL.
- **Not needed:** in advance.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | switches and types |
| [2. Advanced](advanced.en.md) | subquery cache, `RESULT_CACHE`, `UDF` |
| [3. Expert](expert.en.md) | `NOCOPY`, warnings, compilation, profile |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: transactions](../11-transactions-in-plsql/overview.en.md)
- [Next module: object types](../13-object-types-and-pipelined/overview.en.md)
- [Oracle: performance diagnostics](../../../oracle/modules/10-performance-diagnostics/overview.en.md)
- [Oracle: cursors and the Shared Pool](../../../oracle/modules/07-cursors-and-shared-pool/overview.en.md)
- [Track glossary](../../glossary.en.md)
