---
title: "Query plans: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Query plans: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Stages.** A query goes through parsing, rewriting (views, rules), planning (planner/optimizer) and execution (executor). The planner enumerates access methods and join orders/algorithms, estimates the cost of each and picks the cheapest. For a small number of tables the search is exhaustive (dynamic programming); with more tables than `geqo_threshold` (default 12) the genetic optimizer GEQO takes over.

**Cost model.** Cost is built from parameters: `seq_page_cost` (1.0), `random_page_cost` (4.0), `cpu_tuple_cost` (0.01), `cpu_index_tuple_cost`, `cpu_operator_cost`. The unit is the cost of a sequential page read. On SSDs `random_page_cost` is often lowered (1.1–1.5). The two numbers in `cost=a..b` are startup cost and total cost.

**Estimates.** Condition selectivity is computed from `pg_statistic` (visible via `pg_stats`): `NULL` fraction, `n_distinct`, most common values (MCV), histogram, correlation. Conditions on different columns are independent by default; dependencies, multi-column `n_distinct` and multi-column MCV come through `CREATE STATISTICS`. Join estimation relies on key `n_distinct`. Estimation errors accumulate up the tree.

**Execution.** The executor is a pipeline (the Volcano model): each node gives the next row to its parent on request. Some nodes are blocking (`Sort`, `Hash` while building) and must get all input. `loops` shows how many times a node ran, so `actual rows` and time in `EXPLAIN ANALYZE` are **per pass**: for `loops=19` the total row count is the product.

**Parallelism.** The planner may add `Gather` nodes and parallel scans for large tables (`max_parallel_workers_per_gather`).

**Plan cache.** Prepared statements (`PREPARE`) use custom plans for the first five executions, then may switch to a generic plan (`plan_cache_mode`).

## Reference

| Node | What it does |
|---|---|
| `Seq Scan` | reads the whole table |
| `Index Scan` / `Index Only Scan` | index lookup (+ table / without it) |
| `Bitmap Index Scan` + `Bitmap Heap Scan` | index → page bitmap → table |
| `Nested Loop` / `Hash Join` / `Merge Join` | join algorithms |
| `Sort` / `Incremental Sort` | sorting (`quicksort`, `top-N heapsort`, `external merge`) |
| `HashAggregate` / `GroupAggregate` | aggregation by hash / over sorted input |
| `Limit`, `Unique`, `Append`, `SetOp` | other operations |
| `Memoize` | cache of results of the inner side of Nested Loop |
| `Gather` | collecting results of parallel workers |

| `EXPLAIN` option | Purpose |
|---|---|
| `ANALYZE` | execute and show facts |
| `BUFFERS` | cache and disk pages |
| `VERBOSE` | columns, schemas |
| `COSTS`, `TIMING`, `SUMMARY` | enable/disable output parts |
| `FORMAT JSON` | machine format |
| `SETTINGS`, `WAL` | changed parameters, WAL volume |

## Gotchas

### Gotcha 1. `EXPLAIN ANALYZE` executes the query

`EXPLAIN ANALYZE DELETE` found 1800 rows to delete; without `ROLLBACK` they would be gone (verified: 100,000 after rollback).

### Gotcha 2. Estimate 100 times too low

Independent `zip` and `city` gave `rows=1` instead of 100 (verified); `CREATE STATISTICS ... (dependencies)` fixed it.

### Gotcha 3. `loops` multiplies

In `Index Scan ... loops=19` rows and time are per pass: the total is the product (verified on the join: `rows=1 loops=19`).

### Gotcha 4. Sort on disk

With `work_mem = 64kB` sorting 100,000 rows went to disk (`external merge Disk: 2608kB`), with 64 MB — in memory (verified).

### Gotcha 5. Stale statistics

A new table without `ANALYZE`: estimate 251 rows instead of 5000 (verified).

### Gotcha 6. `enable_*` in production

Forcing an algorithm (Merge Join, Nested Loop) helps diagnosis but masks a statistics problem in production.

## Code review checklist

- [ ] Every slow query has `EXPLAIN (ANALYZE, BUFFERS)` on realistic data.
- [ ] Order-of-magnitude gaps between `rows`/`actual rows` are explained (statistics, correlation, `ANALYZE`).
- [ ] `EXPLAIN ANALYZE` of modifying commands runs in a transaction with rollback.
- [ ] Sorts and hashes fit `work_mem`, or it is deliberate.
- [ ] `enable_*` and `random_page_cost` are not changed "by eye" in production.
- [ ] `ANALYZE` runs after bulk loads.

## Interview questions

**1. How does `EXPLAIN` differ from `EXPLAIN ANALYZE`?**

<details><summary>Answer</summary>

`EXPLAIN` is only the plan estimate; `ANALYZE` executes the query and shows actual rows, loops, time.

</details>

**2. (Trick) (Trick) What happens with `EXPLAIN ANALYZE DELETE ...` without a transaction?**

<details><summary>Answer</summary>

The rows are really deleted: ANALYZE executes the command. Use `BEGIN ... ROLLBACK`.

</details>

**3. What does `cost=0.29..8.31` mean?**

<details><summary>Answer</summary>

Startup and total cost in planner units (not milliseconds).

</details>

**4. (Trick) (Trick) What does `actual rows=1 loops=19` mean?**

<details><summary>Answer</summary>

One pass returned 1 row on average; the node ran 19 times, about 19 rows in total.

</details>

**5. When does the planner choose Hash Join?**

<details><summary>Answer</summary>

For large unsorted inputs and an equality condition, if the hash table fits `work_mem`.

</details>

**6. What is `ANALYZE` for?**

<details><summary>Answer</summary>

Collects column statistics for planner estimates.

</details>

**7. (Trick) (Trick) Why is estimate `rows=1` against actual 100 not an index problem?**

<details><summary>Answer</summary>

The planner multiplied selectivities of dependent columns; `CREATE STATISTICS` is needed.

</details>

**8. What does `work_mem` do?**

<details><summary>Answer</summary>

Memory limit per sort/hash node; beyond it — temporary files on disk.

</details>

**9. Which three join algorithms does PostgreSQL have?**

<details><summary>Answer</summary>

Nested Loop, Hash Join, Merge Join.

</details>

**10. (Trick) (Trick) Can `enable_nestloop = off` be trusted in production?**

<details><summary>Answer</summary>

No: it is diagnostics; it forbids the algorithm globally and hides the real cause (usually statistics).

</details>

**11. What is `Memoize`?**

<details><summary>Answer</summary>

A node caching the inner side result of Nested Loop by the parameter key.

</details>

## Cheat sheet

```text
EXPLAIN (ANALYZE, BUFFERS)   rows vs actual rows
loops × actual rows   DML: BEGIN…ROLLBACK
Nested Loop / Hash / Merge   work_mem → Sort Disk
ANALYZE · CREATE STATISTICS   enable_* only for diagnostics
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL: Planner Method Configuration](https://www.postgresql.org/docs/17/runtime-config-query.html)
- [PostgreSQL: CREATE STATISTICS](https://www.postgresql.org/docs/17/sql-createstatistics.html)
