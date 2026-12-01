---
title: "Joins and subqueries: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Joins and subqueries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood: physical joins

The `JOIN` you write does not define the algorithm, the optimizer picks it.

| Algorithm | How it works | When it pays off |
|---|---|---|
| Nested Loops | for each outer row it searches the inner input | few outer rows and an index inside |
| Merge | walks two sorted inputs | both inputs already ordered by the key |
| Hash | builds a hash table over the smaller input | large unindexed inputs; needs memory |

Hints `INNER HASH JOIN`, `OPTION (LOOP JOIN)` fix the choice; a hint inside the `JOIN` also forces the join order (the server warns). Use them only after analysing the [plan](../09-performance-plans/overview.en.md).

`EXISTS` becomes a semi join: the search stops at the first match.

## Subquery predicate reference

| Form | Meaning | Empty subquery |
|---|---|---|
| `x IN (...)` | equals at least one | false |
| `x = ANY (...)` / `SOME` | the same | false |
| `x > ALL (...)` | greater than every one | **true** |
| `EXISTS (...)` | there is a row | false |

A scalar subquery must return at most one row, otherwise error 512; zero rows give `NULL`.

`IS [NOT] DISTINCT FROM` (SQL Server 2022) compares with `NULL` taken into account. `GENERATE_SERIES` (2022, needs compatibility level 160) produces a number series.

## Gotchas

### Two "many" joins multiply sums

```sql
SELECT c.id, COUNT(*), SUM(o.total)
FROM customers c
JOIN orders o  ON o.customer_id = c.id
JOIN orders o2 ON o2.customer_id = c.id
WHERE c.id = 1
GROUP BY c.id;
-- 4 rows and 140.00 instead of 70.00
```

Aggregate each branch separately first (a CTE or `APPLY`), then join.

### NULL does not equal NULL

```sql
SELECT COUNT(*) FROM orders a JOIN orders b ON a.customer_id = b.customer_id WHERE a.id = 13;                -- 0
SELECT COUNT(*) FROM orders a JOIN orders b ON a.customer_id IS NOT DISTINCT FROM b.customer_id WHERE a.id = 13; -- 1
```

### ALL over an empty set is true

`x > ALL (SELECT y FROM b WHERE 1 = 0)` lets every row through.

## Trade-offs

Use `JOIN` when you need columns of both sides; `EXISTS` when you need only the fact; `APPLY` when the right side depends on the row (top-N per group). For top-N over many rows compare `APPLY` with `ROW_NUMBER()` by their plans.

## Interview questions

**1. `INNER` versus `LEFT`?**

<details><summary>Answer</summary>

`LEFT` keeps left rows without a pair.

</details>

**2. Where do you filter the right table with a `LEFT JOIN`?**

<details><summary>Answer</summary>

In `ON` if the left rows must stay.

</details>

**3. Why did `NOT IN` return nothing?**

<details><summary>Answer</summary>

The subquery contains a `NULL`.

</details>

**4. `EXISTS` or `IN`?**

<details><summary>Answer</summary>

The optimizer often builds the same plan; the difference is `NULL` semantics under negation.

</details>

**5. What does `CROSS APPLY` do?**

<details><summary>Answer</summary>

Runs the right side per left row and drops rows with no result.

</details>

**6. Is a CTE materialized?**

<details><summary>Answer</summary>

No.

</details>

**7. How is recursion limited?**

<details><summary>Answer</summary>

100 by default, `MAXRECURSION` up to 32767, 0 for no limit.

</details>

**8. `UNION` versus `UNION ALL`?**

<details><summary>Answer</summary>

The first removes duplicates and spends resources on it.

</details>

**9. Trick: what does `x > ALL` over an empty set give?**

<details><summary>Answer</summary>

True.

</details>

**10. Which physical joins exist?**

<details><summary>Answer</summary>

Nested Loops, Merge, Hash.

</details>

**11. Why is a sum after two joins inflated?**

<details><summary>Answer</summary>

Rows multiply.

</details>

## Cheat sheet

- No pair but the row is needed: `LEFT`.
- Negation: `NOT EXISTS`.
- Top-N per group: `APPLY` or `ROW_NUMBER`.
- Index foreign keys.

## Sources

- [Joins (physical)](https://learn.microsoft.com/sql/relational-databases/performance/joins?view=sql-server-ver16)
- [IS DISTINCT FROM](https://learn.microsoft.com/sql/t-sql/queries/is-distinct-from-transact-sql?view=sql-server-ver16)
- [GENERATE_SERIES](https://learn.microsoft.com/sql/t-sql/functions/generate-series-transact-sql?view=sql-server-ver16)

## Related materials

- [Performance and plans](../09-performance-plans/overview.en.md)
