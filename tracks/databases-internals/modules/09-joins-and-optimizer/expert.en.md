---
title: "Joins and the optimizer: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Joins and the optimizer: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Hash join and memory.** The hash table is built on the smaller side; if it does not fit `work_mem`, the join runs in **batches**: both sides are split by the key's hash into files on disk and each batch is joined separately. In the plan this shows as `Batches > 1` ([module 05](../05-query-execution/advanced.en.md)). A hash join works for equality only.

**Merge join.** It needs inputs sorted by the key: an index provides them (like `customers_pkey` above) or a `Sort` operator. It pays off when the query needs the sort anyway (`ORDER BY`, `GROUP BY` by the same key): the order is preserved. It allows range inequalities.

**Nested loop and parameterized paths.** The inner side can be parameterized by the value of the outer row: `Index Cond: (id = o.customer_id)`. Each pass over the inner side is a separate index lookup, so the cost grows with the number of outer rows (in the verified example — one per filtered order).

**Join types.** Inner, left, right, full, as well as semi join (`EXISTS`, `IN`) and anti join (`NOT EXISTS`). Algorithms support them differently; for example `Hash Semi Join` stops at the first match, and `NOT IN` with a `NULL` in the subquery does not turn into an anti join (three-valued logic semantics).

**Join estimates.** The result size is estimated as `|R| × |S| × selectivity`, where the selectivity of key equality is about `1 / max(n_distinct)`. Errors accumulate at every join: on a chain of several tables the error can reach orders of magnitude (Leis et al., 2015).

**GEQO.** With at least `geqo_threshold` tables (12, verified) PostgreSQL searches for an order with a genetic algorithm: a random population of orders, selection and crossover. The result is non-deterministic between runs and may be worse than optimal.

**Choosing between options.** For each relation the optimizer builds a set of paths, keeping cheap and "interesting" ones (giving a needed order), then combines them following the orders from dynamic programming. The cost of each option has a startup and a total part ([module 05](../05-query-execution/expert.en.md)).

**Other optimizers.** Many DBMSs (SQL Server, Oracle, MySQL) also use cost estimation and statistics; they differ in supported hints, adaptive plans (re-optimization by actual row counts) and plan caching. In columnar and MPP systems the cost accounts for data transfer between nodes.

> ⚠️ Verify: the hash join internals (batches), join types, GEQO and the features of other DBMSs are described from documentation and literature (Selinger et al., 1979; Leis et al., 2015); the join and dynamic programming models, algorithm choice, selectivity, extended statistics and `join_collapse_limit` were verified by running.

## Reference

| Parameter | Default (verified) |
|---|---|
| `join_collapse_limit` | 8 |
| `from_collapse_limit` | 8 |
| `geqo_threshold` | 12 |
| `default_statistics_target` | 100 |

| Extended statistics | What it stores |
|---|---|
| `dependencies` | functional dependencies between columns (verified: estimate 8 → 400) |
| `ndistinct` | the number of distinct value combinations |
| `mcv` | frequent value combinations and their frequencies |

| `pg_stats` field | Meaning |
|---|---|
| `n_distinct` | the number of distinct values; a negative one is a fraction of the row count |
| `most_common_vals` / `most_common_freqs` | frequent values and their shares |
| `histogram_bounds` | bucket bounds for the remaining values |

| Tables `n` | Left-deep orders | All binary trees |
|---|---|---|
| 5 | 120 | 1,680 |
| 8 | 40,320 | 17,297,280 |
| 12 | 479,001,600 | 28,158,588,057,600 |

## Gotchas

### Gotcha 1. Independence of conditions

`city = 7 AND zip = 1007`: an estimate of 8 against 400 actual, because `zip` is determined by `city` (verified).

### Gotcha 2. Estimates change between `ANALYZE` runs

Statistics come from a sample: the estimate for `status = 'new'` was 1860, 2107 in another run, against the actual 2000.

### Gotcha 3. `enable_*` is not a ban

`enable_hashjoin = off` only makes hash expensive: if there are no alternatives, it will still be used.

### Gotcha 4. Explicit `JOIN` order with `join_collapse_limit = 1`

A bad order raised the cost from 726 to 4659 (verified).

### Gotcha 5. An index is not always faster

A condition selecting 99% of the rows is read by `Seq Scan`, not by the index (verified).

### Gotcha 6. A parallel plan is not an error

The `rows` estimate at `Parallel Seq Scan` is per worker; the total row count is larger.

## Code review checklist

- [ ] For a slow query, estimated and actual rows were compared at every node.
- [ ] Extended statistics exist for correlated columns in `WHERE`.
- [ ] Statistics are fresh (`ANALYZE`) after mass data changes.
- [ ] Conditions have no expressions over an indexed column (`WHERE f(col) = ...`).
- [ ] For a large join there are indexes on the keys or a hash join is expected.
- [ ] The `JOIN` order is not fixed without a reason (`join_collapse_limit`).
- [ ] The result of `NOT IN` was checked against `NULL` or replaced with `NOT EXISTS`.

## Interview questions

**1. Name three join algorithms and when each is good.**

<details><summary>Answer</summary>

Nested loop (few outer rows, an index), hash (equality, large inputs), merge (sorted inputs, ranges).

</details>

**2. How many comparisons does a nested loop make on 2000 and 500 rows, and hash?**

<details><summary>Answer</summary>

1,000,000 versus ~2500 (verified).

</details>

**3. (Trick) (Trick) Is an index always faster than a full scan?**

<details><summary>Answer</summary>

No: at 99% selectivity the optimizer chose `Seq Scan`; an index pays off for a small share of rows.

</details>

**4. Where does the optimizer get the share of matching rows?**

<details><summary>Answer</summary>

From `pg_stats` statistics (common values, `n_distinct`, histograms) gathered by `ANALYZE` over a sample.

</details>

**5. What does `n_distinct = -0.1005` mean?**

<details><summary>Answer</summary>

A negative one is a row share: ≈ 10% of rows are distinct, about 20,100 values among 200,000 rows.

</details>

**6. (Trick) (Trick) Why is the estimate for `city = 7 AND zip = 1007` 8, not 400?**

<details><summary>Answer</summary>

The optimizer multiplies selectivities as independent (1/50 × 1/50 × 20,000), but `zip` is determined by `city`.

</details>

**7. How to fix such an estimate?**

<details><summary>Answer</summary>

`CREATE STATISTICS … (dependencies) ON city, zip` and `ANALYZE`: the estimate became 400.

</details>

**8. Why is the join order so important?**

<details><summary>Answer</summary>

Intermediate result sizes: in the example the best order is 100 times cheaper than the worst.

</details>

**9. What is dynamic programming in an optimizer?**

<details><summary>Answer</summary>

For each subset of tables the best join method is remembered; large subsets are built from smaller ones (System R).

</details>

**10. (Trick) (Trick) Is the best plan always left-deep?**

<details><summary>Answer</summary>

No: the bushy plan `((D x E) x (C x (A x B)))` cost 422,000 against 802,000 for the best left-deep.

</details>

**11. What does GEQO do and when is it enabled?**

<details><summary>Answer</summary>

Searches the join order with a genetic algorithm when the table count is ≥ `geqo_threshold` (12).

</details>

**12. What does `join_collapse_limit = 1` do?**

<details><summary>Answer</summary>

Fixes the `JOIN` order as written; in the example the cost rose from 726 to 4659.

</details>

**13. How does a hash join work when memory is short?**

<details><summary>Answer</summary>

In batches: the sides are split by the hash into files on disk and joined piece by piece; the plan shows `Batches > 1`. ⚠️ from documentation.

</details>

## Cheat sheet

```text
nested loop N×M (index: N×logM) | hash N+M, = only | merge N+M after sort
selectivity 1% → index, 99% → Seq Scan; estimates from pg_stats (a sample)
independence of conditions → 8 instead of 400 → CREATE STATISTICS (dependencies)
order decides (×100); DP over subsets; GEQO ≥ 12; join_collapse_limit=8
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Planner/Optimizer](https://www.postgresql.org/docs/17/planner-optimizer.html)
- [PostgreSQL 17: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL 17: Multivariate Statistics Examples](https://www.postgresql.org/docs/17/multivariate-statistics-examples.html)
- [PostgreSQL 17: Controlling the Planner with Explicit JOIN Clauses](https://www.postgresql.org/docs/17/explicit-joins.html)
- [PostgreSQL 17: Query Planning settings (enable_*, join_collapse_limit, geqo)](https://www.postgresql.org/docs/17/runtime-config-query.html)
- Selinger et al. Access Path Selection in a Relational Database Management System, SIGMOD 1979
- Leis et al. How Good Are Query Optimizers, Really?, PVLDB 2015
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
