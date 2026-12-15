---
title: "Query plans: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Query plans: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Join algorithms

The planner picks one of three algorithms.

**Hash Join** — builds a hash table of the smaller side and scans the larger; good for large unsorted inputs:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*), sum(o.amount) FROM orders o JOIN customers c ON c.id = o.customer_id GROUP BY c.country;
```

```text
                              QUERY PLAN
-----------------------------------------------------------------------
 HashAggregate (actual rows=5 loops=1)
   Group Key: c.country
   Batches: 1  Memory Usage: 24kB
   ->  Hash Join (actual rows=100000 loops=1)
         Hash Cond: (o.customer_id = c.id)
         ->  Seq Scan on orders o (actual rows=100000 loops=1)
         ->  Hash (actual rows=10000 loops=1)
               Buckets: 16384  Batches: 1  Memory Usage: 519kB
               ->  Seq Scan on customers c (actual rows=10000 loops=1)
(9 rows)
```

The hash table of `customers` (10,000 rows) took 519 kB of memory, `orders` was read sequentially.

**Merge Join** — merges two sorted inputs (the order can come from an index). Disable hash and nested loop with planner settings to see it (experiments only!):

```sql
SET enable_hashjoin = off; SET enable_nestloop = off;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*), sum(o.amount) FROM orders o JOIN customers c ON c.id = o.customer_id GROUP BY c.country;
```

```text
                                        QUERY PLAN
-------------------------------------------------------------------------------------------
 HashAggregate (actual rows=5 loops=1)
   Group Key: c.country
   Batches: 1  Memory Usage: 24kB
   ->  Merge Join (actual rows=100000 loops=1)
         Merge Cond: (o.customer_id = c.id)
         ->  Index Scan using orders_customer_idx on orders o (actual rows=100000 loops=1)
         ->  Index Scan using customers_pkey on customers c (actual rows=10000 loops=1)
(7 rows)
```

**Nested Loop** — for each outer row looks up matches in the inner one; ideal when there are few outer rows and an index inside. Forced here for a big join; note the `Memoize` node caching lookup results (`Hits: 90000`, `Misses: 10000`):

```sql
SET enable_hashjoin = off; SET enable_mergejoin = off;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*), sum(o.amount) FROM orders o JOIN customers c ON c.id = o.customer_id GROUP BY c.country;
```

```text
                                          QUERY PLAN
----------------------------------------------------------------------------------------------
 HashAggregate (actual rows=5 loops=1)
   Group Key: c.country
   Batches: 1  Memory Usage: 24kB
   ->  Nested Loop (actual rows=100000 loops=1)
         ->  Seq Scan on orders o (actual rows=100000 loops=1)
         ->  Memoize (actual rows=1 loops=100000)
               Cache Key: o.customer_id
               Cache Mode: logical
               Hits: 90000  Misses: 10000  Evictions: 0  Overflows: 0  Memory Usage: 1055kB
               ->  Index Scan using customers_pkey on customers c (actual rows=1 loops=10000)
                     Index Cond: (id = o.customer_id)
(11 rows)
```

| Algorithm | Good when | Bad when |
|---|---|---|
| Nested Loop | few outer rows, index on the inner | many outer rows without an index |
| Hash Join | large unsorted inputs, equality | the hash table does not fit `work_mem` (goes to disk) |
| Merge Join | inputs already sorted, range inequalities | an expensive sort is needed |

Parameters like `enable_hashjoin` are a diagnostic tool, not production settings.

## Statistics

The planner reads `pg_stats`:

```sql
SELECT attname, n_distinct, correlation FROM pg_stats WHERE schemaname = 'm11' AND tablename = 'orders' ORDER BY attname;
```

```text
   attname   | n_distinct |  correlation
-------------+------------+---------------
 amount      |        500 | -0.0018722567
 created     |        365 |   0.011638972
 customer_id |       9987 |   0.013199853
 id          |         -1 |             1
(4 rows)
```

`n_distinct` is the number of distinct values (a negative value is a fraction of rows: `-1` means all distinct), `correlation` is the match of value order to the physical row order (1 — ordered; near 0 — shuffled; it affects the choice between Index Scan and Bitmap Scan). The most common values:

```sql
SELECT most_common_vals, most_common_freqs FROM pg_stats WHERE schemaname = 'm11' AND tablename = 'customers' AND attname = 'country';
```

```text
 most_common_vals |   most_common_freqs
------------------+-----------------------
 {DE,FR,PL,UK,US} | {0.2,0.2,0.2,0.2,0.2}
(1 row)
```

### Correlated columns

By default the planner treats conditions on different columns as independent and multiplies selectivities. Here `zip` and `city` determine each other fully, and the estimate is 100 times too low (`rows=1` versus `actual rows=100`):

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT count(*) FROM customers WHERE zip = 'Z7' AND city = 'C7';
```

```text
                                        QUERY PLAN
-------------------------------------------------------------------------------------------
 Aggregate  (cost=214.00..214.01 rows=1 width=8) (actual rows=1 loops=1)
   ->  Seq Scan on customers  (cost=0.00..214.00 rows=1 width=0) (actual rows=100 loops=1)
         Filter: ((zip = 'Z7'::text) AND (city = 'C7'::text))
         Rows Removed by Filter: 9900
(4 rows)
```

`CREATE STATISTICS` with dependencies fixes the estimate:

```sql
CREATE STATISTICS cust_zip_city (dependencies) ON zip, city FROM customers; ANALYZE customers;
```

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT count(*) FROM customers WHERE zip = 'Z7' AND city = 'C7';
```

```text
                                         QUERY PLAN
---------------------------------------------------------------------------------------------
 Aggregate  (cost=214.25..214.26 rows=1 width=8) (actual rows=1 loops=1)
   ->  Seq Scan on customers  (cost=0.00..214.00 rows=100 width=0) (actual rows=100 loops=1)
         Filter: ((zip = 'Z7'::text) AND (city = 'C7'::text))
         Rows Removed by Filter: 9900
(4 rows)
```

Now the estimate `rows=100` matches the fact. The plan did not change, but for joins such an error leads to poor algorithms.

## Memory: work_mem

Sorts and hashes use up to `work_mem` per node. If they do not fit, they go to disk:

```sql
SET work_mem = '64kB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM orders ORDER BY amount, id;
```

```text
                      QUERY PLAN
-------------------------------------------------------
 Sort (actual rows=100000 loops=1)
   Sort Key: amount, id
   Sort Method: external merge  Disk: 2608kB
   ->  Seq Scan on orders (actual rows=100000 loops=1)
(4 rows)
```

```sql
SET work_mem = '64MB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM orders ORDER BY amount, id;
```

```text
                      QUERY PLAN
-------------------------------------------------------
 Sort (actual rows=100000 loops=1)
   Sort Key: amount, id
   Sort Method: quicksort  Memory: 6198kB
   ->  Seq Scan on orders (actual rows=100000 loops=1)
(4 rows)
```

Disk (`external merge`, 2.6 MB) versus memory (`quicksort`, 6.2 MB): in memory the structure is larger but much faster. Raise `work_mem` carefully: it is allocated per node and per connection.

## Typical fixes

The "latest order of a customer" query sorts the found rows:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM orders WHERE customer_id = 42 ORDER BY created DESC LIMIT 1;
```

```text
                                     QUERY PLAN
-------------------------------------------------------------------------------------
 Limit (actual rows=1 loops=1)
   ->  Sort (actual rows=1 loops=1)
         Sort Key: created DESC
         Sort Method: top-N heapsort  Memory: 25kB
         ->  Bitmap Heap Scan on orders (actual rows=10 loops=1)
               Recheck Cond: (customer_id = 42)
               Heap Blocks: exact=10
               ->  Bitmap Index Scan on orders_customer_idx (actual rows=10 loops=1)
                     Index Cond: (customer_id = 42)
(9 rows)
```

An index `(customer_id, created DESC)` removes the sort and reads one row:

```sql
CREATE INDEX orders_cust_created_idx ON orders (customer_id, created DESC);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM orders WHERE customer_id = 42 ORDER BY created DESC LIMIT 1;
```

```text
                                    QUERY PLAN
----------------------------------------------------------------------------------
 Limit (actual rows=1 loops=1)
   ->  Index Scan using orders_cust_created_idx on orders (actual rows=1 loops=1)
         Index Cond: (customer_id = 42)
(3 rows)
```

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL: Planner Method Configuration](https://www.postgresql.org/docs/17/runtime-config-query.html)
- [PostgreSQL: CREATE STATISTICS](https://www.postgresql.org/docs/17/sql-createstatistics.html)
