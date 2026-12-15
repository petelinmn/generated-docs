---
title: "Joins and the optimizer: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Joins and the optimizer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Query execution](../05-query-execution/basics.en.md), [SQL: joins](../../../sql/modules/03-joins/basics.en.md) · **Time:** ~2 h

A join is the most expensive operator in a typical query, and the order and method of joins make the difference between milliseconds and minutes. The module implements three classic join algorithms in Python 3.14, shows how the optimizer chooses between them in PostgreSQL 17.5 and explains where bad plans come from. Output is copied from a run.

## Three algorithms

- **Nested loop**: for each row of the left side scan the right side.
- **Hash join**: build a hash table on one side (build), scan the other (probe).
- **Merge join**: sort both sides by the key and merge them like two sorted sequences.

```python
import time

def nested_loop(R, S, rk, sk):
    out, cmp = [], 0
    for r in R:
        for s in S:
            cmp += 1
            if r[rk] == s[sk]:
                out.append(r + s)
    return out, cmp

def hash_join(R, S, rk, sk):
    table, cmp = {}, 0
    for s in S:                                   # build on the smaller side
        table.setdefault(s[sk], []).append(s); cmp += 1
    out = []
    for r in R:                                   # probe
        cmp += 1
        out += [r + s for s in table.get(r[rk], [])]
    return out, cmp

def merge_join(R, S, rk, sk):
    R, S = sorted(R, key=lambda t: t[rk]), sorted(S, key=lambda t: t[sk])   # sort cost is not counted below
    out, i, j, cmp = [], 0, 0, 0
    while i < len(R) and j < len(S):
        cmp += 1
        if R[i][rk] < S[j][sk]: i += 1
        elif R[i][rk] > S[j][sk]: j += 1
        else:
            j2 = j
            while j2 < len(S) and S[j2][sk] == R[i][rk]:
                out.append(R[i] + S[j2]); j2 += 1
            i += 1
    return out, cmp
```

Let us compare the number of comparisons on 2000 and 500 rows:

```python
# (functions from above)
R = [(i, i % 500) for i in range(2000)]          # (id, key)
S = [(k, f"s{k}") for k in range(500)]           # (key, name)
for name, fn in (("nested loop", nested_loop), ("hash join  ", hash_join), ("merge join ", merge_join)):
    out, cmp = fn(R, S, 1, 0)
    print(f"{name}: {len(out)} rows, {cmp:>9,} comparisons")
```

```text
nested loop: 2000 rows, 1,000,000 comparisons
hash join  : 2000 rows,     2,500 comparisons
merge join : 2000 rows,     2,499 comparisons
```

Nested loop made 1,000,000 comparisons (2000 × 500), hash join and merge about 2500: linear work. The cost of sorting for merge is not counted: if the inputs are not sorted, `n log n` is added.

| Algorithm | Work | Needs | Good when |
|---|---|---|---|
| Nested loop | `N × M` (with an index: `N × log M`) | nothing (with an index — fast lookups) | one side is small or the other has an index |
| Hash join | `N + M` | memory for the hash table; equality only | large unsorted inputs, key equality |
| Merge | `N + M` after sorting | sorted inputs (an index or a `Sort`) | inputs are already sorted, order is needed, range inequality |

## Choosing an algorithm in PostgreSQL

One query: orders with an amount below 10, grouped by the customer's city (200,000 orders, 20,000 customers). The optimizer chooses the cheapest plan:

```sql
SELECT (SELECT count(*) FROM customers) AS customers, (SELECT count(*) FROM orders) AS orders;
```

```text
 customers | orders
-----------+--------
     20000 | 200000
(1 row)
```

```sql
EXPLAIN SELECT c.city, count(*) FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.amount < 10 GROUP BY c.city;
```

```text
                                             QUERY PLAN
-----------------------------------------------------------------------------------------------------
 Finalize GroupAggregate  (cost=4313.44..4319.94 rows=50 width=12)
   Group Key: c.city
   ->  Gather Merge  (cost=4313.44..4319.19 rows=50 width=12)
         Workers Planned: 1
         ->  Sort  (cost=3313.43..3313.56 rows=50 width=12)
               Sort Key: c.city
               ->  Partial HashAggregate  (cost=3311.52..3312.02 rows=50 width=12)
                     Group Key: c.city
                     ->  Hash Join  (cost=559.00..3306.33 rows=1039 width=4)
                           Hash Cond: (o.customer_id = c.id)
                           ->  Parallel Seq Scan on orders o  (cost=0.00..2744.59 rows=1044 width=4)
                                 Filter: (amount < 10)
                           ->  Hash  (cost=309.00..309.00 rows=20000 width=8)
                                 ->  Seq Scan on customers c  (cost=0.00..309.00 rows=20000 width=8)
(14 rows)
```

A **hash join** was chosen: a hash table is built on `customers` (20,000 rows) and the filtered `orders` pass through it (the plan is parallel — `Gather Merge`, `Parallel Seq Scan`). Let us forbid this algorithm and see what PostgreSQL picks next. The `enable_*` parameters are for debugging: they do not forbid but make a method very expensive:

```sql
SET enable_hashjoin = off; SET enable_nestloop = off;
EXPLAIN SELECT c.city, count(*) FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.amount < 10 GROUP BY c.city;
```

```text
                                             QUERY PLAN
----------------------------------------------------------------------------------------------------
 HashAggregate  (cost=4595.45..4595.95 rows=50 width=12)
   Group Key: c.city
   ->  Merge Join  (cost=3870.08..4586.62 rows=1766 width=4)
         Merge Cond: (c.id = o.customer_id)
         ->  Index Scan using customers_pkey on customers c  (cost=0.29..640.29 rows=20000 width=8)
         ->  Sort  (cost=3869.79..3874.23 rows=1775 width=4)
               Sort Key: o.customer_id
               ->  Seq Scan on orders o  (cost=0.00..3774.00 rows=1775 width=4)
                     Filter: (amount < 10)
(9 rows)
```

Now `Merge Join`: customers are read via the primary key index (already sorted), orders are sorted. The total cost is higher (4596 versus 4320). Forbid both merge and hash:

```sql
SET enable_hashjoin = off; SET enable_mergejoin = off;
EXPLAIN SELECT c.city, count(*) FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.amount < 10 GROUP BY c.city;
```

```text
                                                   QUERY PLAN
----------------------------------------------------------------------------------------------------------------
 Finalize GroupAggregate  (cost=4460.67..4467.17 rows=50 width=12)
   Group Key: c.city
   ->  Gather Merge  (cost=4460.67..4466.42 rows=50 width=12)
         Workers Planned: 1
         ->  Sort  (cost=3460.66..3460.78 rows=50 width=12)
               Sort Key: c.city
               ->  Partial HashAggregate  (cost=3458.75..3459.25 rows=50 width=12)
                     Group Key: c.city
                     ->  Nested Loop  (cost=0.29..3453.55 rows=1039 width=4)
                           ->  Parallel Seq Scan on orders o  (cost=0.00..2744.59 rows=1044 width=4)
                                 Filter: (amount < 10)
                           ->  Index Scan using customers_pkey on customers c  (cost=0.29..0.68 rows=1 width=8)
                                 Index Cond: (id = o.customer_id)
(13 rows)
```

`Nested Loop`: for each filtered order a customer lookup runs through the `customers_pkey` index (`Index Scan … Index Cond: (id = o.customer_id)`). The cost is also higher than the hash join's (4467 versus 4320), which is why the optimizer chose hash in the first plan. The choice is the result of comparing cost estimates: the more rows are joined, the better hash looks; with few outer rows and an index a nested loop wins:

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF)
SELECT o.id FROM orders o JOIN customers c ON c.id = o.customer_id WHERE c.id = 77;
```

```text
                                                     QUERY PLAN
---------------------------------------------------------------------------------------------------------------------
 Nested Loop  (cost=4.66..50.24 rows=10 width=4) (actual rows=10 loops=1)
   ->  Index Only Scan using customers_pkey on customers c  (cost=0.29..8.30 rows=1 width=4) (actual rows=1 loops=1)
         Index Cond: (id = 77)
         Heap Fetches: 1
   ->  Bitmap Heap Scan on orders o  (cost=4.37..41.84 rows=10 width=8) (actual rows=10 loops=1)
         Recheck Cond: (customer_id = 77)
         Heap Blocks: exact=10
         ->  Bitmap Index Scan on orders_customer  (cost=0.00..4.37 rows=10 width=0) (actual rows=10 loops=1)
               Index Cond: (customer_id = 77)
(9 rows)
```

One customer (`c.id = 77`) and their ten orders were joined by PostgreSQL with a nested loop: a hash table for a single row would be wasteful.

## Access path and selectivity

The choice of how to read a table depends on the **selectivity** of the condition — the share of matching rows:

```sql
EXPLAIN (COSTS OFF) SELECT * FROM orders WHERE status = 'new';
EXPLAIN (COSTS OFF) SELECT * FROM orders WHERE status = 'done';
EXPLAIN (COSTS OFF) SELECT * FROM orders WHERE id < 100;
EXPLAIN (COSTS OFF) SELECT * FROM orders WHERE id < 150000;
```

```text
                QUERY PLAN
------------------------------------------
 Index Scan using orders_status on orders
   Index Cond: (status = 'new'::text)
(2 rows)

            QUERY PLAN
-----------------------------------
 Seq Scan on orders
   Filter: (status = 'done'::text)
(2 rows)

               QUERY PLAN
----------------------------------------
 Index Scan using orders_pkey on orders
   Index Cond: (id < 100)
(2 rows)

       QUERY PLAN
-------------------------
 Seq Scan on orders
   Filter: (id < 150000)
(2 rows)
```

The condition `status = 'new'` selects about 1% of the rows — an index is used; `status = 'done'` selects 99% — reading almost the whole table via an index is unprofitable and `Seq Scan` is chosen. Likewise `id < 100` — an index, `id < 150000` — a full read. Where does the optimizer get the share? From **statistics**:

```sql
SELECT attname, n_distinct, most_common_vals, most_common_freqs FROM pg_stats WHERE schemaname = 'di09' AND tablename = 'orders' AND attname IN ('status', 'customer_id') ORDER BY attname;
```

```text
   attname   | n_distinct | most_common_vals |       most_common_freqs
-------------+------------+------------------+-------------------------------
 customer_id |  -0.100505 | {113,1839}       | {0.00023333334,0.00023333334}
 status      |          2 | {done,new}       | {0.9907,0.0093}
(2 rows)
```

`pg_stats` holds for a column the number of distinct values (`n_distinct`; a negative one is a fraction of the row count: −0.1005 means ≈ 20,100 distinct values among 200,000 rows), the most common values and their frequencies (`most_common_vals`, `most_common_freqs`). For `status` you can see that `done` is about 99% and `new` about 1%. The statistics are gathered from a **sample** by `ANALYZE` (or automatically), so estimates are approximate:

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT * FROM orders WHERE status = 'new';
```

```text
                                                 QUERY PLAN
-------------------------------------------------------------------------------------------------------------
 Index Scan using orders_status on orders  (cost=0.29..206.93 rows=1860 width=16) (actual rows=2000 loops=1)
   Index Cond: (status = 'new'::text)
(2 rows)
```

The estimate of 1860 rows against 2000 actual: close, and the plan was chosen correctly. When estimates err badly, the optimizer chooses bad plans — that is the [advanced level](advanced.en.md).

## Key points

- Three algorithms: nested loop (few rows, an index), hash (equality, large inputs), merge (sorted inputs).
- The optimizer enumerates options and chooses by the cost **estimate**; hash, merge and nested loop differ in cost on the same query (4320, 4596, 4467).
- The way a table is read depends on the selectivity of the condition: 1% — an index, 99% — a full scan.
- Estimates come from statistics (`pg_stats`) over a sample and are approximate.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Planner/Optimizer](https://www.postgresql.org/docs/17/planner-optimizer.html)
- [PostgreSQL 17: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL 17: Multivariate Statistics Examples](https://www.postgresql.org/docs/17/multivariate-statistics-examples.html)
- [PostgreSQL 17: Controlling the Planner with Explicit JOIN Clauses](https://www.postgresql.org/docs/17/explicit-joins.html)
- [PostgreSQL 17: Query Planning settings (enable_*, join_collapse_limit, geqo)](https://www.postgresql.org/docs/17/runtime-config-query.html)
- Selinger et al. Access Path Selection in a Relational Database Management System, SIGMOD 1979
- Leis et al. How Good Are Query Optimizers, Really?, PVLDB 2015
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
