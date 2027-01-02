---
title: "Optimizer and statistics"
lang: en
track: oracle
kind: module
doc: overview
slug: 06-optimizer-and-statistics
part: 2
levels: [1, 2, 3, 4]
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Optimizer and statistics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The cost-based optimizer picks a plan from **statistics**: rows, blocks, distinct values and histograms. A wrong estimate of the number of rows (cardinality) leads to a bad plan. Skewed data is handled by histograms, correlated columns by extended statistics; hints are the last resort.

## Key ideas

- A plan is built from estimates
- Skew is visible only through a histogram
- Correlated columns need extended statistics
- Statistics become stale
- A hint is the last resort and can fail silently
- Start the analysis with `E-Rows` against `A-Rows`

## Minimal example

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

## When you need this

- **Needed:** when the plan is bad although indexes exist.
- **Statistics first, hints later.**

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | statistics and histograms |
| [2. Advanced](advanced.en.md) | correlated columns, stale statistics |
| [3. Expert](expert.en.md) | estimation formulas, hints, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: execution plans](../05-execution-plans/overview.en.md)
- [Next module: cursors and the Shared Pool](../07-cursors-and-shared-pool/overview.en.md)
- [Database internals: joins and optimizer](../../../databases-internals/modules/09-joins-and-optimizer/overview.en.md)
- [PostgreSQL: EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
- [Track glossary](../../glossary.en.md)
