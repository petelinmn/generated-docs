---
title: "Cursors and the Shared Pool: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Cursors and the Shared Pool: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Oracle architecture](../01-architecture/basics.en.md), [Optimizer and statistics](../06-optimizer-and-statistics/basics.en.md) · **Time:** ~4 h

The module is about parsing statements and why applications need bind variables. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

100,000 rows, a hundred of them with `error`; `status` has an index and a histogram.

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), pad VARCHAR2(50));
INSERT INTO t SELECT level, CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END, RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
```

```text
Table created.

100000 rows created.

Commit complete.

Index created.

PL/SQL procedure successfully completed.
```

## Texts must match

```sql
SELECT COUNT(*) FROM t WHERE id = 1;
select count(*) from t where id = 1;
SELECT COUNT(*)  FROM t WHERE id = 1;
SELECT sql_text, executions FROM v$sql
WHERE UPPER(sql_text) LIKE 'SELECT COUNT(*)%FROM T WHERE ID = 1' AND parsing_schema_name = 'LEARN'
ORDER BY sql_text;
```

```text
  COUNT(*)
----------
         1

  COUNT(*)
----------
         1

  COUNT(*)
----------
         1

SQL_TEXT                         EXECUTIONS
-------------------------------- ----------
SELECT COUNT(*)  FROM t WHERE id          1
 = 1

SELECT COUNT(*) FROM t WHERE id           1
= 1

select count(*) from t where id           1
= 1
```

Three "identical" queries gave three cursors: case and spaces are part of the key. Hence the rule: build SQL in the application in one way and pass values as variables.

## Bind variables against literals

```sql
DECLARE
  v_n NUMBER;
  FUNCTION hard_parses RETURN NUMBER IS
    v NUMBER;
  BEGIN
    SELECT s.value INTO v FROM v$mystat s JOIN v$statname n ON n.statistic# = s.statistic#
    WHERE n.name = 'parse count (hard)';
    RETURN v;
  END;
BEGIN
  v_n := hard_parses;
  FOR i IN 1..1000 LOOP
    EXECUTE IMMEDIATE 'SELECT /* a */ id FROM t WHERE id = ' || i;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('literals: hard parses ' || CASE WHEN hard_parses - v_n >= 1000 THEN '>= 1000' ELSE '< 1000' END);
  v_n := hard_parses;
  FOR i IN 1..1000 LOOP
    EXECUTE IMMEDIATE 'SELECT /* b */ id FROM t WHERE id = :id' USING i;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('binds: hard parses ' || CASE WHEN hard_parses - v_n < 20 THEN '< 20' ELSE '>= 20' END);
END;
/
```

```text
literals: hard parses >= 1000
binds: hard parses < 20

PL/SQL procedure successfully completed.
```

A thousand different literals are a thousand hard parses; with the `:id` variable there is one parse. A hard parse is expensive: CPU and Shared Pool latches do not scale with the number of sessions.

## What to remember

- A cursor is reused on exact text
- Bind variables are the default
- A hard parse does not scale
- The first parse peeks at the value
- One statement can have several plans
- DDL invalidates cursors

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [SQL Tuning Guide: Improving Real-World Performance Through Cursor Sharing](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/improving-rwp-cursor-sharing.html)
- [Database Concepts: Memory Architecture (Shared Pool)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Reference: CURSOR_SHARING](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/CURSOR_SHARING.html)
