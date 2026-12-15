---
title: "Advanced queries: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Advanced queries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Why the tricks work.** Gaps and islands relies on `value - row_number` being constant in a gap-free sequence; at a gap the difference jumps. This reduces finding "series" to an ordinary grouping. Sessions use two window steps: `lag` computes the boundary, `sum() OVER (ORDER BY ...)` turns boundaries into group ids (a cumulative sum of ones).

**Cost.** Window functions sort input by the `PARTITION BY`/`ORDER BY` keys; nested windows with different keys mean several sorts. An index `(partition, order)` may remove the sort. `LATERAL` with a per-group `LIMIT` is a nested loop: efficient with an index on the group key and ordering but run once per group.

**Recursion over a graph.** A recursive CTE builds all paths, not the shortest: the number of paths grows exponentially and with a cycle recursion is infinite (protection: `CYCLE`, accumulating the path with the condition `NOT dst = ANY(route)`, a depth limit). For weighted shortest paths on big graphs SQL is not the best tool.

**Pivot.** The set of columns is fixed at parse time, so a dynamic pivot requires generating SQL (or the `tablefunc.crosstab` extension). The alternative is to return a long format and pivot in the application.

**Deduplication.** `DELETE ... WHERE id IN (SELECT ... rn > 1)` requires a row key. Without a key the system column `ctid` can be used, but it is unstable between operations and unfit for permanent references. Then add a unique index so duplicates do not return.

**Correctness.** Before deletions check the selection: a `SELECT` with the same condition, then `BEGIN; DELETE ... RETURNING ...; ROLLBACK/COMMIT`.

## Reference

| Task | Pattern |
|---|---|
| Top-N per group | `row_number() OVER (PARTITION BY g ORDER BY x DESC)` + filter; `LATERAL ... LIMIT N` |
| One best per group | `DISTINCT ON`, `array_agg(... ORDER BY ...)[1]` |
| Series | `value - row_number()` as the group key |
| Sessions | `lag` → `CASE` → `sum() OVER` |
| Pivot | `agg(...) FILTER (WHERE ...)` |
| Unpivot | `CROSS JOIN LATERAL (VALUES ...)` |
| Duplicates | `row_number() OVER (PARTITION BY key ORDER BY ...)`, `rn > 1` |
| Calendar | `generate_series` + `LEFT JOIN` |
| Carry forward | a correlated subquery / `LATERAL` / window `last_value ... IGNORE NULLS` (not in PostgreSQL) |
| Median | `percentile_cont(0.5) WITHIN GROUP (ORDER BY x)` |
| Path in a graph | `WITH RECURSIVE` + a path array |
| JSON from rows | `json_agg`, `jsonb_agg`, `jsonb_build_object` |

## Gotchas

### Gotcha 1. Series with repeated dates

If a day has several rows, `row_number()` breaks the trick: apply `DISTINCT` by day first or use `dense_rank()`.

### Gotcha 2. `ORDER BY` in a window sum with equal values

With equal `ts` the default `RANGE` frame merges rows; add a unique key (`ORDER BY ts, id`).

### Gotcha 3. Pivot with an unknown set of values

A missing quarter gives `NULL` (verified), and new values require changing the query.

### Gotcha 4. Deleting duplicates unchecked

Run `SELECT` and `DELETE ... RETURNING` in a transaction: exactly the old rows `id` 1 and 2 were deleted (verified).

### Gotcha 5. Infinite graph recursion

In a graph with a cycle the query never finishes; use `CYCLE` or a `NOT dst = ANY(route)` check.

### Gotcha 6. Key order in `jsonb`

`jsonb` reordered keys (`items` before `category`, verified); use `json` if key order matters.

## Code review checklist

- [ ] Top-N and duplicates have a deterministic `ORDER BY` with a tie-breaker.
- [ ] The series trick is applied to data where the value is unique in the group.
- [ ] Recursion over graphs is cycle-protected and depth-limited.
- [ ] Duplicate deletions are checked with `SELECT` and run in a transaction.
- [ ] A complex query is split into named CTEs with clear names.
- [ ] Plans and indexes for `PARTITION BY`/`ORDER BY` are checked for frequent report queries.

## Interview questions

**1. How to find continuous date series?**

<details><summary>Answer</summary>

Group by `date - row_number() OVER (PARTITION BY ... ORDER BY date)`: the value is constant within a series.

</details>

**2. (Trick) (Trick) What breaks if a day has two records?**

<details><summary>Answer</summary>

`row_number()` shifts and the series "breaks"; reduce to one record per day first.

</details>

**3. How to split events into sessions?**

<details><summary>Answer</summary>

`lag` and `CASE` mark a new session on a pause, then `sum() OVER` numbers sessions.

</details>

**4. How to pivot in PostgreSQL?**

<details><summary>Answer</summary>

With conditional aggregation: `sum(x) FILTER (WHERE col = 'v')` per value (or `crosstab` from `tablefunc`).

</details>

**5. (Trick) (Trick) Why do days without data vanish from a report?**

<details><summary>Answer</summary>

Grouping is over existing rows; a `generate_series` calendar and `LEFT JOIN` are needed.

</details>

**6. How does `percentile_cont` differ from `percentile_disc`?**

<details><summary>Answer</summary>

`cont` interpolates (15), `disc` returns an actual value from the set (10) — verified on prices.

</details>

**7. How to delete duplicates keeping the newest record?**

<details><summary>Answer</summary>

Number with `row_number() OVER (PARTITION BY key ORDER BY created DESC)` and delete `rn > 1`.

</details>

**8. (Trick) (Trick) Does a recursive CTE always find the shortest path?**

<details><summary>Answer</summary>

No: it enumerates all paths, the shortest is chosen by a separate `min`; it does not finish on a cycle.

</details>

**9. `LATERAL` or `row_number()` for top-N?**

<details><summary>Answer</summary>

`LATERAL` is efficient with an index and few groups; `row_number()` reads everything once and is more portable.

</details>

**10. (Trick) (Trick) What key order does `jsonb_build_object` return?**

<details><summary>Answer</summary>

`jsonb` order is by key length and value, not insertion order (verified).

</details>

**11. How to get the value "from the row with the maximum" without a window?**

<details><summary>Answer</summary>

`(array_agg(name ORDER BY price DESC))[1]` or `DISTINCT ON`.

</details>

## Cheat sheet

```text
top-N: row_number()/LATERAL   series: d - row_number()
sessions: lag→CASE→sum() OVER   pivot: FILTER, unpivot: LATERAL VALUES
dupes: rn>1   calendar: generate_series + LEFT JOIN
median: percentile_cont   graph: WITH RECURSIVE + CYCLE
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Window Functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: WITH Queries](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: Set Returning Functions (generate_series)](https://www.postgresql.org/docs/17/functions-srf.html)
- [PostgreSQL: JSON Functions](https://www.postgresql.org/docs/17/functions-json.html)
