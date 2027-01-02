---
title: "Performance and query plans"
lang: en
track: mssql
kind: module
doc: overview
slug: 09-performance-plans
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Performance and query plans

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Plans and measurements show why a query is slow; statistics and the plan cache explain why it became slow.

## Key ideas

- Measure first.
- Estimates versus actuals.
- Parameter sniffing on skewed data.
- Query Store keeps history.

## Minimal example

```sql
SET STATISTICS IO ON;
SELECT MAX(pad) FROM t WHERE grp = 1;
```

## When to use and when not

- ✅ Slow and frequently run queries.
- ❌ Optimizing "just in case" without measurements.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | plans and measurements |
| [2. Advanced](advanced.en.md) | sniffing, statistics, Query Store |
| [3. Expert](expert.en.md) | operators, settings, waits |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 09 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [indexes](../05-indexes/overview.en.md)
- Next: [partitioning](../10-partitioning/overview.en.md)
- Counterpart: [PostgreSQL: EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.en.md)
