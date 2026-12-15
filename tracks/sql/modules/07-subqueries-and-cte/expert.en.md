---
title: "Subqueries and CTEs: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Subqueries and CTEs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Planner.** Subqueries of the form `IN (SELECT ...)` and `EXISTS` are most often turned by the planner into a semi-join, and `NOT EXISTS` into an anti-join. `NOT IN` cannot be converted because of `NULL` semantics: it remains a subplan and is slower on big data.

**CTE.** Since PostgreSQL 12 a non-recursive, side-effect-free CTE referenced once is inlined; one referenced several times is materialized. `MATERIALIZED`/`NOT MATERIALIZED` override the choice. Data-modifying CTEs always run exactly once, whether or not the main query reads them, and see the same data snapshot: the order of side effects between CTEs is undefined.

**Recursion.** The working table holds rows of the last iteration. `UNION` removes duplicates (protecting from some cycles), `UNION ALL` does not. `SEARCH DEPTH/BREADTH FIRST` and `CYCLE` (PostgreSQL 14+) provide traversal order and cycle detection per the SQL standard.

**LATERAL.** For each left row the subquery is run again (nested loop); with an index on the link key it is an efficient way to get top-N per group.

## Reference

| Construct | What it gives | Note |
|---|---|---|
| `(SELECT ...)` scalar | one value | 0 rows → `NULL`, >1 → error |
| `IN (SELECT ...)` | membership | `NULL` in the list affects `NOT IN` |
| `EXISTS (SELECT ...)` | whether rows exist | independent of `NULL` |
| `= ANY`, `> ALL` | comparison with a set | `ALL` over an empty set is true |
| `WITH name AS (...)` | named subquery | inlined or materialized |
| `WITH RECURSIVE` | iteration | `UNION [ALL]`, `CYCLE`, `SEARCH` |
| `LATERAL` | dependent subquery in `FROM` | `LEFT JOIN LATERAL ... ON true` |
| `WITH ... DML RETURNING` | modification in a CTE | runs once |

## Gotchas

### Gotcha 1. `NOT IN` with `NULL`

`NOT IN (SELECT dept_id FROM emps)` returned 0 rows although HR is empty (verified); `NOT EXISTS` returned HR.

### Gotcha 2. Scalar subquery with several rows

Error "more than one row returned by a subquery used as an expression" (verified) — and only on data where more than one row appeared.

### Gotcha 3. A subquery with no rows

`dept_id = (SELECT ... WHERE name = 'Nope')` is `= NULL`: 0 rows with no error (verified).

### Gotcha 4. Infinite recursion

A cycle in data: the query hung until `statement_timeout` (verified). Use `CYCLE`, `UNION` or a depth limit.

### Gotcha 5. A CTE as an optimization fence

`MATERIALIZED` does not push the condition in and the plan is worse (verified: `CTE Scan` versus `Index Scan`).

### Gotcha 6. The `NULL` group in `ANY`

`GROUP BY dept_id` makes a group for `NULL`, its maximum got into `= ANY` (verified: Fay).

## Code review checklist

- [ ] `NOT EXISTS` is used for "no match", not `NOT IN`.
- [ ] A scalar subquery is guaranteed to return at most one row (uniqueness or `LIMIT 1` with `ORDER BY`).
- [ ] A recursive CTE has cycle protection and a depth limit.
- [ ] A CTE is not used as a "fence" without reason; `MATERIALIZED` hints are justified by the plan.
- [ ] A correlated subquery is replaced by a join or `LATERAL` if the plan shows N+1 inside the database.
- [ ] Data-modifying CTEs do not rely on the order of side effects.

## Interview questions

**1. What is the difference between a scalar and a list subquery?**

<details><summary>Answer</summary>

A scalar returns one value (one row and column), a list returns one column of many rows for `IN`/`ANY`.

</details>

**2. (Trick) (Trick) Why did `NOT IN (SELECT dept_id FROM emps)` return an empty result?**

<details><summary>Answer</summary>

The subquery contains `NULL` (Fay without a department): `x <> NULL` is `UNKNOWN`, so no row passes (verified).

</details>

**3. What is a correlated subquery?**

<details><summary>Answer</summary>

A subquery referring to columns of the outer query; logically evaluated per outer row.

</details>

**4. What matters in the `SELECT` list inside `EXISTS`?**

<details><summary>Answer</summary>

Nothing: only the existence of a row is checked.

</details>

**5. (Trick) (Trick) What does `x > ALL (empty set)` return?**

<details><summary>Answer</summary>

True: the condition holds for all (zero) values.

</details>

**6. How does a recursive CTE differ from an ordinary one?**

<details><summary>Answer</summary>

It has an anchor and a recursive part referring to the CTE itself and runs in iterations until an empty result.

</details>

**7. How to protect from a cycle in a recursive CTE?**

<details><summary>Answer</summary>

`CYCLE ... SET ... USING ...` (PG 14+), `UNION` instead of `UNION ALL`, accumulating the path, a depth limit.

</details>

**8. (Trick) (Trick) Is a CTE always materialized?**

<details><summary>Answer</summary>

No: since PostgreSQL 12 a CTE referenced once is inlined; `MATERIALIZED` disables that.

</details>

**9. Why `LATERAL`?**

<details><summary>Answer</summary>

A `FROM` subquery can refer to tables on the left: top-N per group, function calls with row columns.

</details>

**10. (Trick) (Trick) How many times does `WITH x AS (DELETE ...)` run if the main query does not read it?**

<details><summary>Answer</summary>

Exactly once: data-modifying CTEs always run.

</details>

**11. What does the planner turn `EXISTS` into?**

<details><summary>Answer</summary>

A semi-join; `NOT EXISTS` into an anti-join.

</details>

## Cheat sheet

```text
NOT EXISTS, not NOT IN   scalar: 0 rows=NULL, >1=error
WITH RECURSIVE: anchor + UNION ALL + CYCLE
LEFT JOIN LATERAL … ON true   MATERIALIZED / NOT MATERIALIZED
WITH … DELETE … RETURNING
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Subquery Expressions](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: WITH Queries (CTEs)](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: SELECT — LATERAL](https://www.postgresql.org/docs/17/sql-select.html)
