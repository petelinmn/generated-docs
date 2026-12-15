---
title: "Joins and the optimizer: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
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

For a query of `n` tables the join order gives a huge number of plans. Take a chain `A–B–C–D–E` with given sizes and join selectivities. We estimate the size of the result of any subset of tables and the cost of a plan as the sum of the sizes of intermediate results (the `C_out` metric):

```python
import itertools

# cardinalities and join selectivities of a chain query A - B - C - D - E
card = {"A": 1000, "B": 100000, "C": 50, "D": 20000, "E": 10}
sel = {("A", "B"): 1 / 100000, ("B", "C"): 1 / 50, ("C", "D"): 1 / 50, ("D", "E"): 1 / 10}

def size(rels):
    """Estimated rows after joining the set: product of cardinalities times the selectivities inside the set."""
    n = 1.0
    for r in rels:
        n *= card[r]
    for (a, b), s in sel.items():
        if a in rels and b in rels:
            n *= s
    return n

def cost(order):
    """C_out: the sum of the sizes of all intermediate results of a left-deep plan."""
    return sum(size(frozenset(order[:i])) for i in range(2, len(order) + 1))

def connected(order):
    return all(any(tuple(sorted((order[i], p))) in sel or (p, order[i]) in sel for p in order[:i]) for i in range(1, len(order)))
```

Let us enumerate all orders without cross products (where the next table is linked by a predicate to at least one already joined):

```python
# (card, sel, size, cost, connected from above)
orders = [o for o in itertools.permutations(card) if connected(o)]
costs = sorted((cost(o), "".join(o)) for o in orders)
print("orders without cross products:", len(orders), "of", len(list(itertools.permutations(card))))
print("best :", costs[0][1], f"{costs[0][0]:,.0f}")
print("worst:", costs[-1][1], f"{costs[-1][0]:,.0f}")
print("ratio worst/best: %.0f" % (costs[-1][0] / costs[0][0]))
```

```text
orders without cross products: 16 of 120
best : ABCDE 802,000
worst: CBDEA 80,500,000
ratio worst/best: 100
```

Of 120 permutations 16 connected ones remain; the best order `ABCDE` is 100 times cheaper than the worst, `CBDEA`. The order decides. For large `n` enumeration is impossible: dynamic programming over subsets is used (the System R method, Selinger, 1979). For each subset of tables the best way to join it is remembered, and large subsets are built from small ones:

```python
def best_plan(rels):
    """Selinger-style dynamic programming over subsets (bushy trees allowed): best[S] = cheapest way to join S."""
    best = {frozenset([r]): (0.0, r) for r in rels}
    for k in range(2, len(rels) + 1):
        for subset in map(frozenset, itertools.combinations(rels, k)):
            for i in range(1, k // 2 + 1):
                for left in map(frozenset, itertools.combinations(sorted(subset), i)):
                    right = subset - left
                    if left not in best or right not in best:
                        continue
                    if not any((a in left and b in right) or (a in right and b in left) for a, b in sel):
                        continue                           # no join predicate: skip a cross product
                    c = best[left][0] + best[right][0] + size(subset)
                    if subset not in best or c < best[subset][0]:
                        best[subset] = (c, f"({best[left][1]} x {best[right][1]})")
    return best[frozenset(rels)]
```

```python
# (card, sel, size from above, plus best_plan)
import math
c, plan = best_plan(list(card))
print(f"DP plan: {plan}   cost {c:,.0f}")
for n in range(4, 13):
    left_deep = math.factorial(n)
    bushy = math.factorial(2 * (n - 1)) // math.factorial(n - 1)
    print(f"n={n:>2}: left-deep orders {left_deep:>12,}   all binary trees {bushy:>20,}")
```

```text
DP plan: ((D x E) x (C x (A x B)))   cost 422,000
n= 4: left-deep orders           24   all binary trees                  120
n= 5: left-deep orders          120   all binary trees                1,680
n= 6: left-deep orders          720   all binary trees               30,240
n= 7: left-deep orders        5,040   all binary trees              665,280
n= 8: left-deep orders       40,320   all binary trees           17,297,280
n= 9: left-deep orders      362,880   all binary trees          518,918,400
n=10: left-deep orders    3,628,800   all binary trees       17,643,225,600
n=11: left-deep orders   39,916,800   all binary trees      670,442,572,800
n=12: left-deep orders  479,001,600   all binary trees   28,158,588,057,600
```

Dynamic programming found the plan `((D x E) x (C x (A x B)))` costing 422,000 — a **bushy** tree where two intermediate results are joined. It is twice as good as the best left-deep order (802,000), which builds a chain by adding one table at a time. However the number of plans grows explosively: at 12 tables there are 479 million left-deep orders and 28 trillion binary trees in all. So the optimizer uses dynamic programming only up to a threshold and for large queries an approximate **genetic algorithm** (GEQO).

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
