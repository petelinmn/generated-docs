---
title: "Cursors and the Shared Pool: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Cursors and the Shared Pool: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The table from the basics:

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), pad VARCHAR2(50));
INSERT INTO t SELECT level, CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END, RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
```

## Bind peeking

On a hard parse the optimizer peeks at the value of the variable and builds a plan for it. Later executions use the same plan, even if the value is very different.

```sql
VARIABLE s VARCHAR2(10)
EXEC :s := 'error'
SELECT COUNT(pad) FROM t WHERE status = :s;
EXEC :s := 'ok'
SELECT COUNT(pad) FROM t WHERE status = :s;
SELECT child_number, executions, is_bind_sensitive, is_bind_aware, plan_hash_value
FROM v$sql WHERE sql_text = 'SELECT COUNT(pad) FROM t WHERE status = :s' ORDER BY child_number;
```

```text
PL/SQL procedure successfully completed.

COUNT(PAD)
----------
       100

PL/SQL procedure successfully completed.

COUNT(PAD)
----------
     99900

CHILD_NUMBER EXECUTIONS I I PLAN_HASH_VALUE
------------ ---------- - - ---------------
           0          2 Y N      2431115341
```

`is_bind_sensitive = Y`: Oracle noticed that the plan depends on the value (there is a histogram).

## Adaptive cursor sharing

```sql
SELECT COUNT(pad) FROM t WHERE status = :s;
SELECT COUNT(pad) FROM t WHERE status = :s;
EXEC :s := 'error'
SELECT COUNT(pad) FROM t WHERE status = :s;
SELECT child_number, executions, is_bind_aware, is_shareable, plan_hash_value
FROM v$sql WHERE sql_text = 'SELECT COUNT(pad) FROM t WHERE status = :s' ORDER BY child_number;
```

```text
COUNT(PAD)
----------
     99900

COUNT(PAD)
----------
     99900

PL/SQL procedure successfully completed.

COUNT(PAD)
----------
       100

CHILD_NUMBER EXECUTIONS I I PLAN_HASH_VALUE
------------ ---------- - - ---------------
           0          2 N N      2431115341
           1          2 Y Y      2966233522
           2          1 Y Y      2431115341
```

After several executions child cursors with `is_bind_aware = Y` and different plans appeared: one for the rare value, one for the frequent one. The first cursor became unusable (`is_shareable = N`).

## Common mistakes

- Gluing values into SQL: thousands of cursors and SQL injection.
- Turning on `CURSOR_SHARING=FORCE` as a solution instead of fixing the code.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [SQL Tuning Guide: Improving Real-World Performance Through Cursor Sharing](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/improving-rwp-cursor-sharing.html)
- [Database Concepts: Memory Architecture (Shared Pool)](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Reference: CURSOR_SHARING](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/CURSOR_SHARING.html)
