---
title: "Performance and plans: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Performance and plans: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Parameter sniffing

A procedure's plan is built for the parameter values of the first call and reused. On skewed data this shows.

> For a clean experiment Parameter Sensitive Plan optimization (2022) is turned off.

```sql
ALTER DATABASE SCOPED CONFIGURATION SET PARAMETER_SENSITIVE_PLAN_OPTIMIZATION = OFF;
GO
CREATE PROCEDURE by_grp @g int AS SELECT MAX(pad) FROM t WHERE grp = @g;
GO
SET STATISTICS IO ON;
EXEC by_grp 55000;   -- 5 logical reads
EXEC by_grp 1;       -- 150089: the seek plan reused for 50000 rows
GO
EXEC sp_recompile 'by_grp';
GO
EXEC by_grp 1;       -- 1629: compiled for 1, a scan
EXEC by_grp 55000;   -- 1629: the scan reused for one row
```

## What you can do

| Technique | Effect | Price |
|---|---|---|
| `OPTION (RECOMPILE)` | a plan for current values | compilation every time |
| `OPTION (OPTIMIZE FOR (...))` | a plan for a chosen value | may not suit others |
| a suitable covering index | one plan good for all | space and writes |
| PSP (compatibility level 160) | several plan variants for one query | does not help every case |
| Query Store hints | fix without changing code | needs maintenance |

## Statistics

They describe the distribution of values. By default they are created and updated automatically.

```sql
SELECT s.name, p.rows, p.rows_sampled, p.modification_counter
FROM sys.stats s
CROSS APPLY sys.dm_db_stats_properties(s.object_id, s.stats_id) p
WHERE s.object_id = OBJECT_ID('t');

DBCC SHOW_STATISTICS ('t', 'ix_grp') WITH STAT_HEADER;
```

## Query Store

It keeps a history of queries, plans and metrics inside the database, so you can find a query that got more expensive and force the earlier plan. In SQL Server 2022 it is on by default for new databases.

```sql
SELECT actual_state_desc FROM sys.database_query_store_options;   -- READ_WRITE
```

## Sources

- [Parameter Sensitive Plan optimization](https://learn.microsoft.com/sql/relational-databases/performance/parameter-sensitive-plan-optimization?view=sql-server-ver16)
- [Query Store](https://learn.microsoft.com/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store?view=sql-server-ver16)

## Related materials

- [Procedures](../07-programmability/overview.en.md)
