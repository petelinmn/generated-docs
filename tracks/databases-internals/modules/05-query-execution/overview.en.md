---
title: "Query execution"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 05-query-execution
part: 1
levels: [1, 2, 3, 4]
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Query execution

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A query goes through parse, analyze, rewrite, plan and execute. A plan is a tree of operators; in the Volcano model each operator returns one row on a `next()` call, so `LIMIT` can stop the work while `Sort` and hash table construction block the pipeline. Plan cost is computed by a formula from the page and row counts.

## Key ideas

- The query path: parse → analyze → rewrite → plan → execute.
- A plan is a tree of operators; leaves read data.
- Volcano: `open`/`next`/`close`, rows are requested from the bottom up one at a time.
- Laziness: `LIMIT` stops the pipeline (9 rows of a million).
- Blocking operators (`Sort`, hash table build, `HashAgg`) read all input.
- Scan cost = pages × 1.0 + rows × 0.01 (verified).
- Vectorization and JIT lower the per-row overhead.

## Minimal example

```python
def scan(rows):
    for r in rows:
        yield r

def limit(it, n):
    for i, r in enumerate(it):
        if i >= n:
            return
        yield r

print(list(limit(scan(range(10**9)), 3)))   # lazy: a billion rows are never created
```

```text
[0, 1, 2]
```

## When to use and when not to

- ✅ To read `EXPLAIN` as a tree of operators and see where a query blocks.
- ✅ When choosing an index for `ORDER BY ... LIMIT` and analyzing memory (`work_mem`).
- ❌ As an instruction to write your own query executor for a production DBMS: the model is educational.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | query stages, the Volcano iterator model, operators Scan/Filter/Project/Limit/Sort/HashJoin/HashAgg |
| [2. Advanced](advanced.en.md) | real PostgreSQL plans, early stop, the cost formula, views |
| [3. Expert](expert.en.md) | blocking operators, Materialize, vectorization, JIT, planner parameters |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: WAL and recovery](../04-wal-and-recovery/overview.en.md)
- [Next module: transactions and ACID](../06-transactions-and-acid/overview.en.md)
- [Joins and the optimizer](../09-joins-and-optimizer/overview.en.md)
- [SQL: query plans](../../../sql/modules/11-query-plans/overview.en.md)
- [ClickHouse: vectorized execution](../../../clickhouse/overview.en.md)
- [Compilers](../../../compilers/overview.en.md)
- [Track glossary](../../glossary.en.md)
