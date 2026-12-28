---
title: "Query execution: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Query execution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL: SELECT](../../../sql/modules/02-select/basics.en.md), [SQL: query plans](../../../sql/modules/11-query-plans/basics.en.md) · **Time:** ~2 h

SQL says **what** to get but not **how**. Between the query text and the result there is a pipeline that parses the query, chooses a way to execute it and runs a tree of operators. The module walks through this path, explains the classic execution model (Volcano) and checks it against real PostgreSQL 17.5 plans.

## The path of a query

1. **Parse**: the text becomes a tree; syntax errors are raised here.
2. **Analyze**: table and column names are matched against the schema, types are checked.
3. **Rewrite**: views are replaced by their definitions.
4. **Plan**: the optimizer enumerates ways to execute and chooses the cheapest by cost estimate.
5. **Execute**: the executor runs the tree of operators and returns rows to the client.

A plan is a **tree of operators**: leaves read tables and indexes, inner nodes filter, join, sort and aggregate.

## The Volcano model: operators with `next()`

The most common execution model is the **iterator** model (Volcano, Graefe, 1994). Every operator has three methods: `open()`, `next()` and `close()`. `next()` returns the next row or "no more rows". An operator does not hold the whole result: it **pulls** rows from its child one at a time, when they are needed (the pull model).

| Operator | What it does on `next()` | Accumulates rows |
|---|---|---|
| Scan | returns the next row of the table | no |
| Filter | pulls rows from the child until a matching one is found | no |
| Project | takes a row and keeps the needed columns | no |
| Limit | stops pulling after `n` rows | no |
| Sort | first takes the whole input, then returns rows one by one | the whole input |
| HashJoin | first builds a hash table over one side, then goes over the other | the build side |
| HashAgg | first reads the whole input into groups | the groups |

The query "names of users from country 1" is `Project(Filter(Scan(users)))`:

```mermaid
sequenceDiagram
    participant C as Client
    participant P as Project
    participant F as Filter (country = 1)
    participant S as Scan users
    C->>P: next()
    P->>F: next()
    F->>S: next()
    S-->>F: (1, user1, 1)
    F-->>P: matches
    P-->>C: (1, user1)
    C->>P: next()
    P->>F: next()
    F->>S: next()
    S-->>F: (2, user2, 2) — no match
    F->>S: next()
    S-->>F: (3, user3, 0) — no match
    F->>S: next()
    S-->>F: (4, user4, 1)
    F-->>P: matches
    P-->>C: (4, user4)
```

The root asks `Project` for a row, it asks `Filter`, and that asks `Scan`. A row moves up the tree without accumulating. Every operator is small and does not know what is below it: this makes the set of operators extensible.


## Laziness and early stop

Since rows are pulled one at a time, `LIMIT` can stop the whole chain. A table of a million rows numbered 0–999,999:

```mermaid
flowchart BT
    subgraph A["without sorting"]
        S1[Scan] --> F1["Filter: even"] --> L1["Limit 5"]
    end
    subgraph B["with a descending sort"]
        S2[Scan] --> O2["Sort"] --> L2["Limit 5"]
    end
```

| Plan | Result | Rows read from the table |
|---|---|---|
| Limit 5 over Filter | 0, 2, 4, 6, 8 | 9 |
| Limit 5 over Sort | 999999 … 999995 | 1,000,000 |

The first query read only nine rows of a million: five even numbers were collected and `Limit` stopped pulling. In the second there is a `Sort` under `Limit`, a **blocking operator**: to return the first row it must get the **whole** input, and the table was read in full. That is why `ORDER BY ... LIMIT` without a suitable index is expensive.


## Join and aggregation

`HashJoin` builds a hash table over one side (build), then reads the other (probe) and finds matches. `HashAgg` groups rows.

| users (id, name, country) | countries (id, code) |
|---|---|
| 1, ann, 10 | 10, NL |
| 2, bob, 20 | 20, FR |
| 3, eve, 10 | 40, DE |
| 4, dan, 30 | |

```mermaid
flowchart BT
    C["Scan countries"] -->|build| J["HashJoin by country id"]
    U["Scan users"] -->|probe| J
    J --> P["Project name, code"]
    U2["Scan users"] --> G["HashAgg: count by country"]
```

| Join result | Aggregation result (country, count) |
|---|---|
| ann NL, bob FR, eve NL | 10 — 2, 20 — 1, 30 — 1 |

Country 30 is missing from the reference table, so `dan` disappeared from the join result (an inner join), while the aggregate counted everyone: two rows in group 10.


## The same plan in PostgreSQL

`EXPLAIN` shows the tree of operators. A query with a join, a filter, a sort and `LIMIT`:

```sql
EXPLAIN (COSTS OFF)
SELECT u.name, c.code FROM users u JOIN countries c ON c.id = u.country_id WHERE u.id < 1000 ORDER BY u.name LIMIT 5;
```

```text
                        QUERY PLAN
----------------------------------------------------------
 Limit
   ->  Sort
         Sort Key: u.name
         ->  Hash Join
               Hash Cond: (u.country_id = c.id)
               ->  Index Scan using users_pkey on users u
                     Index Cond: (id < 1000)
               ->  Hash
                     ->  Seq Scan on countries c
(9 rows)
```

Read it by nesting, from the bottom up: `Index Scan` and `Seq Scan` are leaves, `Hash Join` joins them, `Sort` sorts the result, `Limit` takes five rows. These are the same operators we implemented.

Early stop in a real plan:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM users WHERE name LIKE 'user1%' LIMIT 5;
```

```text
                   QUERY PLAN
-------------------------------------------------
 Limit (actual rows=5 loops=1)
   ->  Seq Scan on users (actual rows=5 loops=1)
         Filter: (name ~~ 'user1%'::text)
         Rows Removed by Filter: 8
(4 rows)
```

`Seq Scan` returned only five rows (`actual rows=5`) and skipped eight (`Rows Removed by Filter: 8`): the scan stopped as soon as `Limit` got its five rows. Now the same selection with a sort by a non-indexed column:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM users ORDER BY name LIMIT 5;
```

```text
                         QUERY PLAN
------------------------------------------------------------
 Limit (actual rows=5 loops=1)
   ->  Sort (actual rows=5 loops=1)
         Sort Key: name
         Sort Method: top-N heapsort  Memory: 25kB
         ->  Seq Scan on users (actual rows=100000 loops=1)
(5 rows)
```

`Sort` is a blocking operator: `Seq Scan` returned all 100,000 rows before `Sort` returned the first. PostgreSQL uses a `top-N heapsort` (keeps only the best five rows in memory, 25 kB), but everything still has to be read. If the sort matches an index:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM users ORDER BY id LIMIT 5;
```

```text
                             QUERY PLAN
--------------------------------------------------------------------
 Limit (actual rows=5 loops=1)
   ->  Index Scan using users_pkey on users (actual rows=5 loops=1)
(2 rows)
```

`Index Scan` returns rows already in the right order, and `Limit` stops it after five: the sort disappeared from the plan.

## Where cost numbers come from

The optimizer estimates cost in abstract units. For a full scan it is computed by the formula `pages × seq_page_cost + rows × cpu_tuple_cost`. Check on the `users` table:

```sql
SELECT relpages, reltuples::int AS tuples FROM pg_class WHERE oid = 'users'::regclass;
SHOW seq_page_cost; SHOW cpu_tuple_cost; SHOW cpu_operator_cost;
EXPLAIN SELECT * FROM users;
```

```text
 relpages | tuples
----------+--------
      636 | 100000
(1 row)

 seq_page_cost
---------------
 1
(1 row)

 cpu_tuple_cost
----------------
 0.01
(1 row)

 cpu_operator_cost
-------------------
 0.0025
(1 row)

                          QUERY PLAN
--------------------------------------------------------------
 Seq Scan on users  (cost=0.00..1636.00 rows=100000 width=17)
(1 row)
```

636 pages × 1.0 + 100,000 rows × 0.01 = 1636 — exactly what `EXPLAIN` showed. Checking the formula and adding a condition (`+ rows × cpu_operator_cost`):

```sql
SELECT relpages * 1.0 + reltuples * 0.01 AS seq_scan_cost FROM pg_class WHERE oid = 'users'::regclass;
EXPLAIN SELECT * FROM users WHERE country_id = 7;
```

```text
 seq_scan_cost
---------------
          1636
(1 row)

                         QUERY PLAN
------------------------------------------------------------
 Seq Scan on users  (cost=0.00..1886.00 rows=2007 width=17)
   Filter: (country_id = 7)
(2 rows)
```

```sql
SELECT relpages * 1.0 + reltuples * (0.01 + 0.0025) AS seq_scan_with_filter FROM pg_class WHERE oid = 'users'::regclass;
```

```text
 seq_scan_with_filter
----------------------
                 1886
(1 row)
```

1636 + 100,000 × 0.0025 = 1886: exactly what `Seq Scan` with a filter costs. Cost is not seconds but a sum of page reads and row processing by constants; what matters is not the absolute value but comparing plans.

## Views vanish

A view is a saved query; at the rewrite stage it is substituted into the query:

```sql
CREATE VIEW big_users AS SELECT * FROM users WHERE id > 99000;
EXPLAIN (COSTS OFF) SELECT name FROM big_users WHERE country_id = 7;
```

```text
              QUERY PLAN
--------------------------------------
 Index Scan using users_pkey on users
   Index Cond: (id > 99000)
   Filter: (country_id = 7)
(3 rows)
```

The plan has no view `big_users`: what remains is an `Index Scan` on the table with the condition `id > 99000` from the definition and the filter `country_id = 7` from the query.

## Takeaways

- A query goes through parse, analyze, rewrite, plan and execute.
- A plan is a tree of operators; in the Volcano model each operator requests rows from its children through `next()`.
- Laziness lets `LIMIT` stop work: the first query read 9 rows of a million.
- `Sort`, hash table construction and `HashAgg` are blocking: they need all their input.
- Cost is a formula by page and row counts; you can verify it by hand.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Overview of PostgreSQL Internals (path of a query)](https://www.postgresql.org/docs/17/query-path.html)
- [PostgreSQL 17: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL 17: Planner Cost Constants](https://www.postgresql.org/docs/17/runtime-config-query.html#RUNTIME-CONFIG-QUERY-CONSTANTS)
- [PostgreSQL 17: The Rule System (views)](https://www.postgresql.org/docs/17/rules-views.html)
- Graefe. Volcano — An Extensible and Parallel Query Evaluation System, IEEE TKDE, 1994
- Boncz et al. MonetDB/X100: Hyper-Pipelining Query Execution, CIDR 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
