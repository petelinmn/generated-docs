---
title: "Joins and the optimizer: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Joins and the optimizer: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Row count estimation: the optimizer's weak spot

The optimizer chooses a plan by the **estimate** of the number of rows (cardinality) at each step. An error at the first step carries over to the next ones: a wrong input size turns into a wrong choice of algorithm and order. A typical cause is the assumption of **independence** of conditions: the selectivity of `A AND B` is computed as the product of selectivities. But if the columns are related, that is wrong. In the `customers` table the postal code is determined by the city (`zip = 1000 + city`):

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT * FROM customers WHERE city = 7 AND zip = 1007;
```

```text
                                      QUERY PLAN
--------------------------------------------------------------------------------------
 Seq Scan on customers  (cost=0.00..409.00 rows=8 width=12) (actual rows=400 loops=1)
   Filter: ((city = 7) AND (zip = 1007))
   Rows Removed by Filter: 19600
(3 rows)
```

The optimizer estimated `rows=8`, while in fact 400 — a 50-fold error: `1/50 × 1/50 × 20,000 = 8`. The condition on `zip` adds nothing to `city`, but the optimizer does not know it. **Extended statistics** help: an object that stores a dependency between columns:

```sql
CREATE STATISTICS cz_dep (dependencies) ON city, zip FROM customers;
ANALYZE customers;
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT * FROM customers WHERE city = 7 AND zip = 1007;
```

```text
                                       QUERY PLAN
----------------------------------------------------------------------------------------
 Seq Scan on customers  (cost=0.00..409.00 rows=400 width=12) (actual rows=400 loops=1)
   Filter: ((city = 7) AND (zip = 1007))
   Rows Removed by Filter: 19600
(3 rows)
```

After `CREATE STATISTICS … (dependencies)` and `ANALYZE` the estimate became `rows=400`, equal to the actual value. For such cases there are also `ndistinct` (the number of distinct combinations) and `mcv` (frequent value combinations).

## The number of possible join orders

For a query of `n` tables the join order gives a huge number of plans. Take a chain `A–B–C–D–E`:

| Table | Rows | Join | Selectivity |
|---|---|---|---|
| A | 1,000 | A–B | 1/100,000 |
| B | 100,000 | B–C | 1/50 |
| C | 50 | C–D | 1/50 |
| D | 20,000 | D–E | 1/10 |
| E | 10 | — | — |

The size of the result for a set of tables is the product of their cardinalities and of the selectivities of the joins inside the set. The cost of a plan is the sum of the sizes of all intermediate results (the `C_out` metric). Two left-deep orders:

| Order | Sizes of the intermediate results step by step | `C_out` |
|---|---|---|
| A, B, C, D, E | 1,000 → 1,000 → 400,000 → 400,000 | 802,000 |
| C, B, D, E, A | 100,000 → 40,000,000 → 40,000,000 → 400,000 | 80,500,000 |

Five tables give 120 permutations, of which 16 have no cross product (the next table is linked by a predicate to at least one joined table). The best of them is `ABCDE`, the worst `CBDEA`: a difference of 100 times. The order decides.

For large `n` trying everything is impossible: dynamic programming over subsets is used (the System R method, Selinger, 1979). For every set of tables the best way to join it is remembered, and larger sets are built from smaller ones.

```mermaid
flowchart TD
    R["result: 400,000 rows"] --> DE["D x E: 20,000"]
    R --> ABC["C x (A x B): 1,000"]
    DE --> D["D"]
    DE --> E["E"]
    ABC --> C["C"]
    ABC --> AB["A x B: 1,000"]
    AB --> A["A"]
    AB --> B["B"]
```

This is a **bushy** tree, in which two intermediate results are joined: `C_out` = 20,000 + 1,000 + 1,000 + 400,000 = 422,000. It is almost twice as cheap as the best left-deep order (802,000), which adds one table at a time. But the number of plans grows fast:

| `n` | Left-deep orders (`n!`) | All binary trees (`(2n−2)!/(n−1)!`) |
|---|---|---|
| 4 | 24 | 120 |
| 6 | 720 | 30,240 |
| 8 | 40,320 | 17,297,280 |
| 10 | 3,628,800 | 17,643,225,600 |
| 12 | 479,001,600 | 28,158,588,057,600 |

With 12 tables there are 479 million left-deep orders and 28 trillion binary trees. That is why the optimizer uses dynamic programming only up to a threshold, and for large queries the approximate **genetic algorithm** (GEQO).


## Join order in PostgreSQL

```sql
SHOW join_collapse_limit; SHOW from_collapse_limit; SHOW geqo_threshold; SHOW default_statistics_target;
```

```text
 join_collapse_limit
---------------------
 8
(1 row)

 from_collapse_limit
---------------------
 8
(1 row)

 geqo_threshold
----------------
 12
(1 row)

 default_statistics_target
---------------------------
 100
(1 row)
```

Dynamic programming works while the number of tables in one `FROM` is at most `join_collapse_limit` and `from_collapse_limit` (8 each): inside this window the optimizer freely reorders tables; with 12 or more tables (`geqo_threshold`) GEQO is switched on. A three-table query with a condition on the region:

```sql
EXPLAIN SELECT count(*) FROM orders o JOIN customers c ON c.id = o.customer_id JOIN regions r ON r.id = c.city WHERE r.name = 'r7';
```

```text
                                            QUERY PLAN
--------------------------------------------------------------------------------------------------
 Aggregate  (cost=726.02..726.03 rows=1 width=8)
   ->  Nested Loop  (cost=1.93..716.07 rows=3980 width=0)
         ->  Hash Join  (cost=1.64..367.59 rows=400 width=4)
               Hash Cond: (c.city = r.id)
               ->  Seq Scan on customers c  (cost=0.00..309.00 rows=20000 width=8)
               ->  Hash  (cost=1.62..1.62 rows=1 width=4)
                     ->  Seq Scan on regions r  (cost=0.00..1.62 rows=1 width=4)
                           Filter: (name = 'r7'::text)
         ->  Index Only Scan using orders_customer on orders o  (cost=0.29..0.77 rows=10 width=4)
               Index Cond: (customer_id = c.id)
(10 rows)
```

The optimizer started from the smallest side: it picked one row from `regions`, joined it with `customers` (getting the 400 customers of this region) and for each found orders by the index (`Index Only Scan` on `orders_customer`). If reordering of tables is forbidden (`join_collapse_limit = 1` — the order as written in `FROM`), and in the query `orders` is joined with `customers` first:

```sql
SET join_collapse_limit = 1;
EXPLAIN SELECT count(*) FROM orders o JOIN customers c ON c.id = o.customer_id JOIN regions r ON r.id = c.city WHERE r.name = 'r7';
```

```text
                                              QUERY PLAN
-------------------------------------------------------------------------------------------------------
 Finalize Aggregate  (cost=4659.28..4659.29 rows=1 width=8)
   ->  Gather  (cost=4659.17..4659.28 rows=1 width=8)
         Workers Planned: 1
         ->  Partial Aggregate  (cost=3659.17..3659.18 rows=1 width=8)
               ->  Hash Join  (cost=560.64..3653.31 rows=2341 width=0)
                     Hash Cond: (c.city = r.id)
                     ->  Hash Join  (cost=559.00..3318.36 rows=117056 width=4)
                           Hash Cond: (o.customer_id = c.id)
                           ->  Parallel Seq Scan on orders o  (cost=0.00..2450.47 rows=117647 width=4)
                           ->  Hash  (cost=309.00..309.00 rows=20000 width=8)
                                 ->  Seq Scan on customers c  (cost=0.00..309.00 rows=20000 width=8)
                     ->  Hash  (cost=1.62..1.62 rows=1 width=4)
                           ->  Seq Scan on regions r  (cost=0.00..1.62 rows=1 width=4)
                                 Filter: (name = 'r7'::text)
(14 rows)
```

Now `orders` and `customers` are joined first (117,056 rows of an intermediate result), only then is the region filtered: cost 4659 versus 726 — more than 6 times higher. An explicit `JOIN` order is a "hint" to the optimizer; the order is restricted deliberately (for example, in queries over very many tables), not out of habit.

## What to do about bad plans

1. **Compare the estimate with the fact** (`EXPLAIN (ANALYZE)`): look for the node where `rows` differs from `actual rows` several times over.
2. Refresh statistics (`ANALYZE`); for frequently used columns with uneven distribution raise `default_statistics_target` (100 by default) or the column's target.
3. For related columns create extended statistics (verified above).
4. Simplify the query: avoid expressions over columns in conditions (the optimizer does not know their selectivity).
5. As a last resort — hints through session parameters (`SET enable_nestloop = off`) or extensions; PostgreSQL has no built-in hints.

> ⚠️ Verify: the statement that PostgreSQL has no built-in planner hints (other DBMSs have them) is based on documentation; in this module the algorithms, estimates and plans were verified by running.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Planner/Optimizer](https://www.postgresql.org/docs/17/planner-optimizer.html)
- [PostgreSQL 17: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL 17: Multivariate Statistics Examples](https://www.postgresql.org/docs/17/multivariate-statistics-examples.html)
- [PostgreSQL 17: Controlling the Planner with Explicit JOIN Clauses](https://www.postgresql.org/docs/17/explicit-joins.html)
- [PostgreSQL 17: Query Planning settings (enable_*, join_collapse_limit, geqo)](https://www.postgresql.org/docs/17/runtime-config-query.html)
- Selinger et al. Access Path Selection in a Relational Database Management System, SIGMOD 1979
- Leis et al. How Good Are Query Optimizers, Really?, PVLDB 2015
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
