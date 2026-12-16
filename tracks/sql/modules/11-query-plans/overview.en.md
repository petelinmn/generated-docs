---
title: "Query plans"
lang: en
track: sql
kind: module
doc: overview
slug: 11-query-plans
part: 2
levels: [1, 2, 3, 4]
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Query plans

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A query plan is the tree of operations by which SQL is executed. `EXPLAIN` shows it without executing, `EXPLAIN ANALYZE` with actual numbers. The key to diagnosis is comparing the row estimate with the fact: a gap means stale or insufficient statistics. After that you need to understand scan methods, join algorithms and the role of `work_mem`.

## Key ideas

- `EXPLAIN` is the plan without executing, `EXPLAIN ANALYZE` executes and shows facts.
- A plan is read bottom to top: leaves are scans, above are joins, sorts, aggregates.
- Compare `rows` and `actual rows`: a gap is the main clue.
- Three joins: Nested Loop, Hash Join, Merge Join; the choice depends on sizes and indexes.
- Statistics (`ANALYZE`, `pg_stats`) underlie estimates; correlated columns need `CREATE STATISTICS`.
- `work_mem` determines whether a sort spills to disk.
- `EXPLAIN ANALYZE` on `DELETE`/`UPDATE` executes them: use `ROLLBACK`.

## Minimal example

```sql
EXPLAIN SELECT * FROM orders WHERE id = 500;
```

```text
                                QUERY PLAN
---------------------------------------------------------------------------
 Index Scan using orders_pkey on orders  (cost=0.29..8.31 rows=1 width=16)
   Index Cond: (id = 500)
(2 rows)
```

## When to use and when not to

- ✅ Any slow query: plan first, hypothesis second.
- ✅ Checking that a new index is really used.
- ❌ Optimization by feel without `EXPLAIN ANALYZE`.
- ❌ Conclusions from a small test database: on a big one the plan differs.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `EXPLAIN`, `ANALYZE`, `BUFFERS`, reading the tree |
| [2. Advanced](advanced.en.md) | join algorithms, statistics, `CREATE STATISTICS` |
| [3. Expert](expert.en.md) | `work_mem`, fixing typical plans |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: indexes](../10-indexes/overview.en.md)
- [Next module: transactions and isolation](../12-transactions-and-isolation/overview.en.md)
- [JOINs](../03-joins/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Oracle: partitioning](../../../oracle/modules/08-partitioning/overview.en.md)
