---
title: "Query execution: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Query execution: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Blocking operators and pipelines

An operator that needs its whole input before returning the first row is called **blocking** (a pipeline breaker): `Sort`, hash table construction in `HashJoin`, `HashAgg`. A plan is divided into pipelines between such operators. Aggregation by groups in a real plan:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT country_id, count(*) FROM users GROUP BY country_id ORDER BY country_id LIMIT 3;
```

```text
                            QUERY PLAN
------------------------------------------------------------------
 Limit (actual rows=3 loops=1)
   ->  Sort (actual rows=3 loops=1)
         Sort Key: country_id
         Sort Method: top-N heapsort  Memory: 25kB
         ->  HashAggregate (actual rows=50 loops=1)
               Group Key: country_id
               Batches: 1  Memory Usage: 24kB
               ->  Seq Scan on users (actual rows=100000 loops=1)
(8 rows)
```

`HashAggregate` read all 100,000 rows and produced 50 groups, with a `Sort` by 50 groups and `Limit` on top. Note `Batches: 1`: the hash table fit in memory (`work_mem`); when memory runs short the operator spills part of the data to disk in batches.

## Rescans and Materialize

A nested loop (`Nested Loop`) reads the inner input again for each outer row. To avoid recomputing it, the planner puts a `Materialize` — an operator that remembers rows:

```sql
SET enable_hashjoin = off; SET enable_mergejoin = off;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT u.id, c.code FROM users u JOIN countries c ON c.id = u.country_id WHERE u.id <= 3;
```

```text
                                 QUERY PLAN
----------------------------------------------------------------------------
 Nested Loop (actual rows=3 loops=1)
   Join Filter: (c.id = u.country_id)
   Rows Removed by Join Filter: 147
   ->  Seq Scan on countries c (actual rows=50 loops=1)
   ->  Materialize (actual rows=3 loops=50)
         ->  Index Scan using users_pkey on users u (actual rows=3 loops=1)
               Index Cond: (id <= 3)
(7 rows)
```

The inner side (`Materialize`) ran `loops=50` times by the number of `countries` rows, but the query to `users` ran once: the result is remembered. The line `Rows Removed by Join Filter: 147` is the price of this scheme without an index or hash.

## Tuple versus vector

The Volcano model calls `next()` for **every row** at **every operator**: millions of function calls and poor use of the processor cache. The alternative is **vectorized execution**: an operator processes a batch of a thousand rows per call (MonetDB/X100, columnar databases, [module 10](../10-columnar-storage/basics.en.md)).

```mermaid
flowchart LR
    subgraph T["tuple at a time"]
        T1["next() → 1 row"] --> T2["check the condition"] --> T3["next() → 1 row"]
    end
    subgraph V["vector at a time"]
        V1["next() → 1024 rows"] --> V2["a tight loop over the batch"]
    end
```

An example measurement on an interpreted prototype: a filter over 300,000 rows, every tenth passes.

| Way | Calls per level | Time |
|---|---|---|
| one row at a time | ~300,000 | 51 ms |
| batches of 1024 | ~300 | 11 ms |

Batch processing is several times faster: the overhead of a call is divided by the batch size, and inside the batch the loop is simple. The numbers depend on the machine and the language; the order of the difference matters. A third approach is **compiling the query into machine code** (data-centric, HyPer; in PostgreSQL JIT, on by default, `jit = on`): the pipeline turns into one loop without `next()` calls.


## Planner parameters

What can be viewed and tuned:

```sql
SELECT name, setting FROM pg_settings WHERE name IN ('geqo_threshold','join_collapse_limit','from_collapse_limit','jit','max_parallel_workers_per_gather','enable_material','work_mem') ORDER BY name;
```

```text
              name               | setting
---------------------------------+---------
 enable_material                 | on
 from_collapse_limit             | 8
 geqo_threshold                  | 12
 jit                             | on
 join_collapse_limit             | 8
 max_parallel_workers_per_gather | 2
 work_mem                        | 4096
(7 rows)
```

`work_mem` (in KB) limits the memory of one sort or hash node; `max_parallel_workers_per_gather = 2` allows up to two helper processes per parallel node. For queries with many joins a full enumeration of order is impossible: beyond `join_collapse_limit` and `from_collapse_limit` tables (8 each) the planner does not reconsider order, and with 12 or more tables (`geqo_threshold`) it switches to a genetic algorithm ([module 09](../09-joins-and-optimizer/advanced.en.md)).

## EXPLAIN VERBOSE

`VERBOSE` shows which columns each node returns and full table names:

```sql
EXPLAIN (ANALYZE, VERBOSE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT upper(name) FROM users WHERE id = 5;
```

```text
                            QUERY PLAN
-------------------------------------------------------------------
 Index Scan using users_pkey on di05.users (actual rows=1 loops=1)
   Output: upper(name)
   Index Cond: (users.id = 5)
(3 rows)
```

`Output` holds the computed expression `upper(name)`; the lookup uses a condition on the primary key. A node's list of output columns affects row width (`width` in the plan), and so memory in sorting and hashing: extra columns of `SELECT *` make the pipeline heavier.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Overview of PostgreSQL Internals (path of a query)](https://www.postgresql.org/docs/17/query-path.html)
- [PostgreSQL 17: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL 17: Planner Cost Constants](https://www.postgresql.org/docs/17/runtime-config-query.html#RUNTIME-CONFIG-QUERY-CONSTANTS)
- [PostgreSQL 17: The Rule System (views)](https://www.postgresql.org/docs/17/rules-views.html)
- Graefe. Volcano — An Extensible and Parallel Query Evaluation System, IEEE TKDE, 1994
- Boncz et al. MonetDB/X100: Hyper-Pipelining Query Execution, CIDR 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
