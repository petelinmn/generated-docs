---
title: "Performance and plans: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Performance and plans: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A query is parsed, optimized by cost and turned into a plan that is cached. Operators ask each other for rows; columnstore indexes allow processing them in batches (batch mode). Sorts and hashes get memory in advance (a memory grant): when underestimated they spill into `tempdb`.

## Operators to look at

| Operator | Meaning |
|---|---|
| Index Seek / Scan | search or full read |
| Key Lookup | the index does not cover the query |
| Nested Loops, Hash Match, Merge Join | join method |
| Sort, Hash Aggregate | need memory |
| Parallelism | exchange between threads |
| Warnings | `tempdb` spill, implicit conversion |

## Settings

| Setting | Value on a new container | Meaning |
|---|---|---|
| `max degree of parallelism` | 0 | no limit from this setting |
| `cost threshold for parallelism` | 5 | threshold for a parallel plan |
| `max server memory (MB)` | 2147483647 | unlimited |
| `optimize for ad hoc workloads` | 0 | caching of single-use plans |

```sql
SELECT name, value_in_use FROM sys.configurations
WHERE name IN ('max degree of parallelism', 'cost threshold for parallelism',
               'max server memory (MB)', 'optimize for ad hoc workloads');
```

In production the defaults are usually reconsidered with measurements.

## Wait statistics

`sys.dm_os_wait_stats` shows what threads have waited for since the server started: I/O, locks, CPU. It is a way to find the bottleneck before guessing.

## Gotchas

- A local variable gives the optimizer no value at compile time (unlike a parameter): the estimate uses average density unless `OPTION (RECOMPILE)` is used.
- Stale statistics give wrong estimates.
- `SELECT *` defeats covering indexes.
- Index hints outlive data changes and become a problem.

## Trade-offs

An exact plan every time costs compilation; a shared cached one is cheap but may not fit. Change indexes and the query first, hints last.

## Interview questions

**1. What is an execution plan?**

<details><summary>Answer</summary>

The order of operators chosen by the optimizer.

</details>

**2. Estimated versus actual?**

<details><summary>Answer</summary>

The actual one has real row counts and appears after execution.

</details>

**3. What is parameter sniffing?**

<details><summary>Answer</summary>

Using parameter values at compile time; the plan is then reused.

</details>

**4. How do you deal with it?**

<details><summary>Answer</summary>

An index, `RECOMPILE`, `OPTIMIZE FOR`, PSP, Query Store.

</details>

**5. Why statistics?**

<details><summary>Answer</summary>

To estimate row counts.

</details>

**6. What is Query Store?**

<details><summary>Answer</summary>

A history of plans and metrics in the database.

</details>

**7. What does a large estimate/actual gap mean?**

<details><summary>Answer</summary>

A problem with statistics or with the condition itself.

</details>

**8. What is a memory grant?**

<details><summary>Answer</summary>

Memory given to a query for sorts and hashes.

</details>

**9. Trick: is a seek always better than a scan?**

<details><summary>Answer</summary>

No: on a skewed value a seek with lookups gave 150089 reads versus 1629.

</details>

**10. Where do you start looking for a server bottleneck?**

<details><summary>Answer</summary>

Wait statistics and the costliest queries in Query Store.

</details>

## Cheat sheet

- Measure → plan → fix → measure.
- Compare estimates with actuals.
- Query Store is on: use it.

## Sources

- [Query processing architecture guide](https://learn.microsoft.com/sql/relational-databases/query-processing-architecture-guide?view=sql-server-ver16)
- [sys.dm_os_wait_stats](https://learn.microsoft.com/sql/relational-databases/system-dynamic-management-views/sys-dm-os-wait-stats-transact-sql?view=sql-server-ver16)
- [Query hints](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-query?view=sql-server-ver16)

## Related materials

- [Operations](../14-operations/overview.en.md)
