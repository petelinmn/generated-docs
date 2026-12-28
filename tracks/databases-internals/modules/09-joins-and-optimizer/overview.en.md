---
title: "Joins and the optimizer"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 09-joins-and-optimizer
part: 2
levels: [1, 2, 3, 4]
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Joins and the optimizer

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Joins run with three algorithms: nested loop, hash and merge; the optimizer chooses the cheapest by cost estimate and enumerates join orders by dynamic programming (for large queries, by a genetic algorithm). Estimates come from statistics over a sample and can err on correlated columns: extended statistics fix the estimate.

## Key ideas

- Nested loop, hash, merge: 1,000,000 versus ~2500 comparisons.
- The optimizer chooses by cost estimate: hash 4320, nested loop 4467, merge 4596.
- Selectivity decides the access path: 1% — an index, 99% — a full scan.
- Statistics (`pg_stats`) are gathered from an `ANALYZE` sample; estimates are approximate.
- Independence of conditions gives an error: an estimate of 8 instead of 400; `CREATE STATISTICS` fixes it.
- Join order decides: the best is 100 times cheaper than the worst; enumeration by dynamic programming.
- `join_collapse_limit = 1` fixed the order: cost 4659 instead of 726.

## Minimal example

| 2000 rows and 500 rows joined by a key | Comparisons and lookups |
|---|---|
| Nested loop | 1,000,000 |
| Hash join | 2,500 |


## When to use and when not to

- ✅ To understand why the optimizer chose a particular plan and to fix bad estimates.
- ✅ When analyzing slow queries with several joins.
- ❌ As a guarantee that other DBMSs' plans work the same way: implementation details come from documentation and are marked.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | three join algorithms, algorithm choice in PostgreSQL, selectivity and the access path, `pg_stats` |
| [2. Advanced](advanced.en.md) | estimation errors on correlated columns, extended statistics, order enumeration, dynamic programming, `join_collapse_limit` |
| [3. Expert](expert.en.md) | the hash join and parameterized path internals, GEQO, optimizer comparison, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: locking and isolation](../08-locking-and-isolation/overview.en.md)
- [Next module: columnar storage](../10-columnar-storage/overview.en.md)
- [Query execution](../05-query-execution/overview.en.md)
- [B-tree](../02-btree/overview.en.md)
- [SQL: joins](../../../sql/modules/03-joins/overview.en.md)
- [SQL: query plans](../../../sql/modules/11-query-plans/overview.en.md)
- [Algorithms](../../../algorithms/overview.en.md)
- [Track glossary](../../glossary.en.md)
