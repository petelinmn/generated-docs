---
title: "Joins: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Joins: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Semantics.** Logically a join is a Cartesian product with an `ON` filter; outer joins then add unmatched rows with `NULL`. The `ON` condition of an outer join defines which rows "matched", while `WHERE` applies to the finished result — hence the difference in the example (2 rows versus 4).

**Algorithms.** The planner chooses Nested Loop, Hash Join or Merge Join by cost estimate; the result is the same, the speed changes. The optimizer may reorder inner joins, outer ones only to a limited extent.

**USING and NATURAL.** `JOIN ... USING (col)` merges same-named columns into one; `NATURAL JOIN` joins on all same-named columns automatically and breaks when a column is added — avoid it.

**LATERAL.** Lets the right side refer to columns of the left (a subquery per row); see [conditionals and LATERAL](../09-set-operations-and-conditionals/overview.en.md).

**Comparison with NULL.** `a.col = b.col` does not match for `NULL`; to match `NULL` with `NULL` use `IS NOT DISTINCT FROM`.

## Reference

| Join | Result | Unmatched rows |
|---|---|---|
| `INNER JOIN` | matching pairs | dropped |
| `LEFT JOIN` | all left + matching right | left kept, right `NULL` |
| `RIGHT JOIN` | all right + matching left | right kept |
| `FULL JOIN` | all rows of both | both sides kept |
| `CROSS JOIN` | n × m | — |
| `USING (c)` | join on a same-named column | as in the chosen type |
| `LATERAL` | a subquery per row | depends on the type |
| `EXISTS` | presence of related rows | does not multiply |

## Gotchas

### Gotcha 1. A WHERE filter kills a LEFT JOIN

`WHERE o.total > 50` returned 2 rows instead of 4 (verified); the condition belongs in `ON`.

### Gotcha 2. `count(*)` after LEFT JOIN

Boris got 1 instead of 0 (verified); count `count(o.id)`.

### Gotcha 3. Row multiplication

Two "to many" joins multiply: 4 rows for Anna (verified); sums inflate.

### Gotcha 4. `NATURAL JOIN`

Breaks when a same-named column is added; specify `ON`/`USING`.

### Gotcha 5. Joining on `NULL`

Rows with `NULL` in the key do not match (customer Dmitri; order 13).

### Gotcha 6. No join condition

A comma or `CROSS JOIN` without `WHERE` gives n × m rows.

## Code review checklist

- [ ] Every join has an explicit `ON` condition.
- [ ] For outer joins right-table conditions are in `ON`, not `WHERE`.
- [ ] Aggregates after `LEFT JOIN` count the right column (`count(o.id)`).
- [ ] "To many" joins are not multiplied before an aggregate.
- [ ] Join columns are indexed.
- [ ] No `NATURAL JOIN`.

## Interview questions

**1. Which rows does a `LEFT JOIN` return?**

<details><summary>Answer</summary>

All rows of the left table; for unmatched ones the right columns are `NULL`.

</details>

**2. (Trick) (Trick) Why did `LEFT JOIN ... WHERE o.total > 50` return 2 rows, not 4?**

<details><summary>Answer</summary>

`WHERE` dropped rows with `NULL` (verified); the condition is needed in `ON`.

</details>

**3. How to find customers without orders?**

<details><summary>Answer</summary>

`LEFT JOIN ... WHERE o.id IS NULL` or `NOT EXISTS`.

</details>

**4. How many rows does a 2 × 2 `CROSS JOIN` give?**

<details><summary>Answer</summary>

4.

</details>

**5. (Trick) (Trick) Why is `count(*)` equal to 1 for Boris?**

<details><summary>Answer</summary>

`LEFT JOIN` produced one row with `NULL`; `count(o.id)` is needed (verified).

</details>

**6. How does `EXISTS` differ from a `JOIN` for checking a relation?**

<details><summary>Answer</summary>

It does not multiply parent rows.

</details>

**7. Why `a.id < b.id` in a self join by city?**

<details><summary>Answer</summary>

Excludes the pair with itself and mirrored duplicates.

</details>

**8. (Trick) (Trick) Will rows with `NULL` in the key match with `a.k = b.k`?**

<details><summary>Answer</summary>

No; use `IS NOT DISTINCT FROM` for that.

</details>

**9. Which join algorithms does PostgreSQL have?**

<details><summary>Answer</summary>

Nested Loop, Hash Join, Merge Join.

</details>

**10. Why is `NATURAL JOIN` avoided?**

<details><summary>Answer</summary>

It depends on column names and breaks when they are added.

</details>

## Cheat sheet

```text
INNER matching   LEFT all left   FULL both sides   CROSS n×m
right-table filter — in ON, not WHERE
anti-join: NOT EXISTS   count(o.id), not count(*)
Hash/Nested Loop/Merge
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Joined Tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-JOIN)
- [PostgreSQL: Subquery Expressions (EXISTS)](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: Planner — join strategies](https://www.postgresql.org/docs/17/planner-optimizer.html)
