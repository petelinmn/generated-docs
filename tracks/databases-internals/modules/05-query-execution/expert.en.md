---
title: "Query execution: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Query execution: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The PostgreSQL executor.** The planner builds a `Plan` tree, the executor a parallel `PlanState` tree; each node implements a function that returns the next row (`ExecProcNode`) — the same Volcano model. A row travels as a slot (`TupleTableSlot`): column values are parsed from the page lazily, on access.

**The planner.** It builds **paths** — candidates with a cost estimate (startup and total) — and chooses the cheapest, turning it into a plan. For each relation it enumerates access methods (sequential, by index, by bitmap), for joins — order and algorithm ([module 09](../09-joins-and-optimizer/expert.en.md)). Row estimates come from statistics ([SQL: query plans](../../../sql/modules/11-query-plans/expert.en.md)); estimation errors are the main source of bad plans.

**Two costs.** A node has a startup cost (before the first row) and a total cost (to the last). `LIMIT` blends them: the planner may prefer a plan with a high total but low startup cost if the first rows are needed. Blocking operators have a startup cost close to the total.

**Views and rules.** A view is implemented as a `_RETURN` rule of type `SELECT`; at the rewrite stage it is expanded into a subquery, which the planner then "pulls up" and merges with the outer one (pull-up). So a view has no plan of its own (verified above).

**Parallel execution.** A `Gather` node starts worker processes, each executing a subtree over its share of data (for example `Parallel Seq Scan`), and the leader process collects the rows. The number of workers is limited by `max_parallel_workers_per_gather` and the startup cost.

**JIT.** For expensive queries (the `jit_above_cost` threshold) PostgreSQL may compile expressions and tuple deforming with LLVM; for short queries the compilation overhead outweighs the gain.

**Plan cache.** Prepared statements can reuse a plan ([SQL in applications](../../../sql/modules/16-sql-in-applications/advanced.en.md)).

> ⚠️ Verify: the internal structures (`PlanState`, `ExecProcNode`, `Gather`, LLVM JIT) are described from PostgreSQL documentation and sources; in this environment plans, cost formulas and setting values were verified.

## Reference

| Operator | Blocking | Example in PostgreSQL |
|---|---|---|
| Scan, Filter, Project | no | `Seq Scan`, `Index Scan` |
| Limit | no (stops its input) | `Limit` |
| Sort | yes | `Sort` (top-N heapsort with `LIMIT`) |
| Hash join | yes on the build side | `Hash Join` |
| Hash aggregate | yes | `HashAggregate` |
| Nested loop | no | `Nested Loop` (+ `Materialize` for repeats) |

| Formula | Default (verified) |
|---|---|
| Full scan | `pages × 1.0 + rows × 0.01` |
| + a per-row condition | `+ rows × 0.0025` |
| `seq_page_cost` / `cpu_tuple_cost` / `cpu_operator_cost` | 1 / 0.01 / 0.0025 |
| `join_collapse_limit` / `geqo_threshold` | 8 / 12 |

## Gotchas

### Gotcha 1. `ORDER BY ... LIMIT` reads everything

Without an index `Seq Scan` returned 100,000 rows for five (verified); with an index — five.

### Gotcha 2. Cost is not time

1636 is abstract units, a sum of pages and rows; plans of one query can be compared, but not seconds.

### Gotcha 3. A view has no plan

`EXPLAIN` of a query on a view shows the table underneath (verified).

### Gotcha 4. A blocking operator eats memory

`HashAggregate` and `Sort` are bounded by `work_mem`; when exceeded, data spills to disk (`Batches > 1`).

### Gotcha 5. Extra columns weigh the pipeline down

Row width (`width`) affects sort and hash memory: select the columns you need.

### Gotcha 6. Nested Loop without an index

`Rows Removed by Join Filter: 147` — all pairs were checked by brute force; `Materialize` remembers the inner side but does not save from quadratic work.

## Code review checklist

- [ ] The plan is checked with `EXPLAIN (ANALYZE)`: actual and estimated rows are close.
- [ ] For `ORDER BY ... LIMIT` there is an index and no sort appears in the plan.
- [ ] `SELECT` lists the needed columns, not `*`.
- [ ] Blocking nodes fit in `work_mem` (no spill to disk).
- [ ] Statistics are current (`ANALYZE`): row estimates are plausible.
- [ ] For queries with many joins it is checked that the join order is deliberate.

## Interview questions

**1. What stages does query execution consist of?**

<details><summary>Answer</summary>

Parse, analyze, rewrite (views), plan (choosing a plan by cost), execute.

</details>

**2. What is the Volcano model?**

<details><summary>Answer</summary>

An iterator pull model: an operator has `open`/`next`/`close`, rows are requested from child operators one at a time.

</details>

**3. (Trick) (Trick) How many rows will `SELECT * FROM t WHERE ... LIMIT 5` read?**

<details><summary>Answer</summary>

Exactly as many as needed for five matches: laziness stops the scan (9 of a million on the model, 13 in PostgreSQL).

</details>

**4. Why is `ORDER BY ... LIMIT` without an index expensive?**

<details><summary>Answer</summary>

`Sort` is a blocking operator: all input is needed, 100,000 rows were read for five; an index returns rows in order.

</details>

**5. Name blocking operators.**

<details><summary>Answer</summary>

`Sort`, hash table construction in `Hash Join`, `HashAggregate`: they need all input (or the build side).

</details>

**6. How is the cost of `Seq Scan` computed?**

<details><summary>Answer</summary>

`pages × seq_page_cost + rows × cpu_tuple_cost` (+ `rows × cpu_operator_cost` per condition): 636 + 1000 = 1636, with a filter 1886.

</details>

**7. (Trick) (Trick) Does a view have its own plan?**

<details><summary>Answer</summary>

No: at the rewrite stage it is substituted into the query and the plan is built on the tables.

</details>

**8. How does vectorized execution differ from Volcano?**

<details><summary>Answer</summary>

An operator processes a batch of rows per call: less overhead (5.2× on the model) and better CPU cache use.

</details>

**9. What does `Materialize` do?**

<details><summary>Answer</summary>

Remembers the inner side's rows so as not to recompute them for every outer row (`loops=50` without re-reading `users`).

</details>

**10. (Trick) (Trick) Why can't cost 1636 be taken as seconds?**

<details><summary>Answer</summary>

These are abstract units, a sum of page reads and row processing by constants, not time.

</details>

**11. What are startup and total cost?**

<details><summary>Answer</summary>

Startup — before the first row, total — to the last; `LIMIT` and blocking operators blend them differently.

</details>

**12. What is `geqo_threshold` for?**

<details><summary>Answer</summary>

With 12 or more tables a full enumeration of join orders is impossible, and PostgreSQL switches to a genetic algorithm.

</details>

## Cheat sheet

```text
parse → analyze → rewrite → plan → execute
Volcano: open/next/close, pull, a row per call
blocking: Sort, Hash build, HashAgg
Seq Scan cost = pages×1.0 + rows×0.01 (+ rows×0.0025 per condition)
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Overview of PostgreSQL Internals (path of a query)](https://www.postgresql.org/docs/17/query-path.html)
- [PostgreSQL 17: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL 17: Planner Cost Constants](https://www.postgresql.org/docs/17/runtime-config-query.html#RUNTIME-CONFIG-QUERY-CONSTANTS)
- [PostgreSQL 17: The Rule System (views)](https://www.postgresql.org/docs/17/rules-views.html)
- Graefe. Volcano — An Extensible and Parallel Query Evaluation System, IEEE TKDE, 1994
- Boncz et al. MonetDB/X100: Hyper-Pipelining Query Execution, CIDR 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
