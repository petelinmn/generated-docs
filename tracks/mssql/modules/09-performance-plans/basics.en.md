---
title: "Performance and plans: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Performance and plans: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [indexes](../05-indexes/basics.en.md) · **Time:** ~3 h

## Execution plan

Using statistics, the optimizer picks a way to run a query. That is the plan.

| How to see it | What you get |
|---|---|
| `SET SHOWPLAN_TEXT ON` | the estimated plan as text, the query is not run |
| "Actual Execution Plan" in SSMS, `SET STATISTICS XML ON` | the actual plan with real row counts |
| `SET STATISTICS IO ON` | pages read |
| `SET STATISTICS TIME ON` | compile and execution time |

## A skewed test bed

```sql
CREATE TABLE t (id int IDENTITY PRIMARY KEY, grp int NOT NULL, pad char(200) NOT NULL DEFAULT 'x');
INSERT t (grp) SELECT CASE WHEN value <= 50000 THEN 1 ELSE value END FROM GENERATE_SERIES(1, 60000);
CREATE INDEX ix_grp ON t (grp);
UPDATE STATISTICS t WITH FULLSCAN;
```

50,000 rows have `grp = 1`, the other values are unique. For `grp = 55000` an index seek with a table visit is best, for `grp = 1` a full scan:

| Query `SELECT MAX(pad) FROM t WHERE grp = ...` | Operator |
|---|---|
| `1` | Clustered Index Scan |
| `55000` | Index Seek + Key Lookup |

## Where to start

1. Measure (`STATISTICS IO`, time).
2. Look at the actual plan: costliest operators, estimates versus actuals.
3. Fix the cause: an index, a condition, statistics.
4. Measure again.

## Beginner mistakes

- ❌ Trusting the "cost percentage": it is an estimate.
- ❌ Creating every index a plan suggests without checking.

## Sources

- [Execution plan overview](https://learn.microsoft.com/sql/relational-databases/performance/execution-plans?view=sql-server-ver16)
- [Statistics](https://learn.microsoft.com/sql/relational-databases/statistics/statistics?view=sql-server-ver16)

## Related materials

- [PostgreSQL: EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
