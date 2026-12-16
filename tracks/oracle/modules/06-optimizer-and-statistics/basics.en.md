---
title: "Optimizer and statistics: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Optimizer and statistics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Execution plans](../05-execution-plans/basics.en.md) · **Time:** ~4 h

The module is about where the estimates in a plan come from and how to fix them. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Sample data

100,000 rows with two peculiarities: only 100 have `status = 'error'`, and `city` and `country` are correlated (Perm is always in Russia).

```sql
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), city VARCHAR2(20), country VARCHAR2(20), pad VARCHAR2(50));
INSERT INTO t SELECT level,
  CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END,
  CASE MOD(level, 10) WHEN 0 THEN 'Perm' ELSE 'Berlin' END,
  CASE MOD(level, 10) WHEN 0 THEN 'RU' ELSE 'DE' END,
  RPAD('x', 50, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX t_status_ix ON t (status);
```

```text
Table created.

100000 rows created.

Commit complete.

Index created.
```

## Statistics

```sql
SELECT NVL(TO_CHAR(num_rows), 'NULL') AS num_rows, NVL(TO_CHAR(last_analyzed), 'NULL') AS last_analyzed FROM user_tables WHERE table_name = 'T';
```

```text
NUM_ROWS                                 LAST_ANALY
---------------------------------------- ----------
NULL                                     NULL
```

There are no statistics yet. An automatic job collects them in the maintenance window, or you do:

```sql
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR ALL COLUMNS SIZE 1'); END;
/
SELECT num_rows, sample_size FROM user_tables WHERE table_name = 'T';
SELECT column_name, num_distinct, histogram FROM user_tab_col_statistics WHERE table_name = 'T' ORDER BY column_name;
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'error';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
```

```text
PL/SQL procedure successfully completed.

  NUM_ROWS SAMPLE_SIZE
---------- -----------
    100000      100000

COLUMN_NAME  NUM_DISTINCT HISTOGRAM
------------ ------------ ---------------
CITY                    2 NONE
COUNTRY                 2 NONE
ID                 100000 NONE
PAD                     1 NONE
STATUS                  2 NONE

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1601196873

-------------------------------------------------------
| Id  | Operation         | Name | Rows  | Cost (%CPU)|
-------------------------------------------------------
|   0 | SELECT STATEMENT  |      | 50000 |   308   (1)|
|   1 |  TABLE ACCESS FULL| T    | 50000 |   308   (1)|
-------------------------------------------------------

8 rows selected.
```

Without a histogram the optimizer assumes the two values of `status` split the rows equally: an estimate of 50,000 and a full scan, although there are 100 rows.

## Histogram

```sql
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR COLUMNS SIZE 254 status'); END;
/
SELECT column_name, num_distinct, histogram FROM user_tab_col_statistics WHERE table_name = 'T' AND column_name = 'STATUS';
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'error';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
EXPLAIN PLAN FOR SELECT * FROM t WHERE status = 'ok';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +COST'));
```

```text
PL/SQL procedure successfully completed.

COLUMN_NAME  NUM_DISTINCT HISTOGRAM
------------ ------------ ---------------
STATUS                  2 FREQUENCY

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 2104519108

--------------------------------------------------------------------------------
| Id  | Operation                           | Name        | Rows  | Cost (%CPU)|
--------------------------------------------------------------------------------
|   0 | SELECT STATEMENT                    |             |   100 |     3   (0)|
|   1 |  TABLE ACCESS BY INDEX ROWID BATCHED| T           |   100 |     3   (0)|
|   2 |   INDEX RANGE SCAN                  | T_STATUS_IX |   100 |     1   (0)|
--------------------------------------------------------------------------------

9 rows selected.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1601196873

-------------------------------------------------------
| Id  | Operation         | Name | Rows  | Cost (%CPU)|
-------------------------------------------------------
|   0 | SELECT STATEMENT  |      | 99900 |   308   (1)|
|   1 |  TABLE ACCESS FULL| T    | 99900 |   308   (1)|
-------------------------------------------------------

8 rows selected.
```

A frequency histogram knows the distribution: 100 rows and the index for `error`, 99,900 and a full scan for `ok`. By default (`SIZE AUTO`) Oracle builds histograms for columns that are used in conditions and are skewed.

## What to remember

- A plan is built from estimates
- Skew is visible only through a histogram
- Correlated columns need extended statistics
- Statistics become stale
- A hint is the last resort and can fail silently
- Start the analysis with `E-Rows` against `A-Rows`

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [SQL Tuning Guide: Optimizer Statistics Concepts](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/optimizer-statistics-concepts.html)
- [SQL Tuning Guide: Histograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/histograms.html)
- [PL/SQL Packages: DBMS_STATS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_STATS.html)
