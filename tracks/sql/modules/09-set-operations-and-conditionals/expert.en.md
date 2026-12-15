---
title: "Set operations and conditional expressions: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Set operations and conditional expressions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Implementation.** `UNION` is an `Append` of two plans with a `HashAggregate` (or `Sort` + `Unique`) on top; `UNION ALL` is just `Append`. `INTERSECT` and `EXCEPT` are implemented by a `SetOp` node (hash or sort). Row comparison in set operations uses "not distinct" (`IS NOT DISTINCT FROM`): two `NULL`s are the same.

**Types.** The result column type is determined by the type resolution rules for `UNION`, `CASE` and similar constructs: `int` + `numeric` → `numeric`; incompatible types are an error at parse time (verified with `'a'` and `int`). `unknown` literals are coerced to the type of the other branches.

**CASE and COALESCE.** Branches are evaluated lazily left to right; constant expressions, however, may be folded at planning time, so with a constant division by zero in an untaken branch check the plan. `COALESCE` and `CASE` are the only constructs whose laziness you can rely on; the evaluation order of arguments of other functions and operators is undefined.

**ORDER BY.** After `UNION` you can sort only by names/numbers of result columns, not arbitrary expressions.

## Reference

| Operation | Duplicates | `NULL` | Note |
|---|---|---|---|
| `UNION` | removes | equal | Hash/Sort |
| `UNION ALL` | keeps | — | `Append` |
| `INTERSECT` | removes | equal | higher precedence than `UNION` |
| `INTERSECT ALL` | `min(n,m)` | equal | |
| `EXCEPT` | removes | equal | asymmetric |
| `EXCEPT ALL` | `n−m` | equal | |
| `CASE` | — | a `NULL` condition → next | no `ELSE` → `NULL` |
| `COALESCE(a,b,…)` | — | first non-`NULL` | lazy |
| `NULLIF(a,b)` | — | `NULL` if `a=b` | guard against `/0` |
| `greatest`/`least` | — | ignore `NULL` | PostgreSQL |

## Gotchas

### Gotcha 1. `NULL` falls into `ELSE`

The order with `status = NULL` landed in "paid" via `<> 'paid'` (verified). Use `IS DISTINCT FROM` or an explicit branch.

### Gotcha 2. `UNION` and `NULL`

Two `NULL`s collapsed into one although `NULL = NULL` is not true (verified: 5 rows).

### Gotcha 3. `INTERSECT` precedence

`a UNION b INTERSECT 3` gave 4 rows, with parentheses one (verified).

### Gotcha 4. `ORDER BY ... DESC` and `NULL`

In descending order `NULL` comes first and takes a slot in `LIMIT` (verified).

### Gotcha 5. `NOT IN` versus `EXCEPT`

`NOT IN` with `NULL` gave 0 rows, `EXCEPT` gave one (verified).

### Gotcha 6. `CASE` without `ELSE`

Unmatched values give `NULL` (verified: `cancelled` and `NULL` in `code`); `sum` ignores them.

## Code review checklist

- [ ] `UNION ALL`, not `UNION`, is used when gluing without duplicates.
- [ ] `CASE` handles `NULL` and always has a sensible `ELSE`.
- [ ] Comparisons with nullable columns use `IS [NOT] DISTINCT FROM`.
- [ ] `INTERSECT`/`UNION` precedence is checked or parentheses are explicit.
- [ ] Columns of `UNION` parts match types explicitly (casts).
- [ ] Division is protected by `NULLIF(x, 0)`.

## Interview questions

**1. What is the difference between `UNION` and `UNION ALL`?**

<details><summary>Answer</summary>

`UNION` removes duplicates (extra work), `UNION ALL` keeps all rows.

</details>

**2. (Trick) (Trick) How many rows does `UNION` of `a` and `b` give if each has one `NULL`?**

<details><summary>Answer</summary>

One `NULL` row: `NULL`s are equal when comparing sets (verified: 5 rows in total).

</details>

**3. What do `INTERSECT` and `EXCEPT` do?**

<details><summary>Answer</summary>

Intersection and difference of row sets; both remove duplicates.

</details>

**4. (Trick) (Trick) What is the precedence of `UNION` and `INTERSECT`?**

<details><summary>Answer</summary>

`INTERSECT` binds tighter than `UNION`; `UNION` and `EXCEPT` are equal and go left to right.

</details>

**5. What does `CASE` return if no condition matched and there is no `ELSE`?**

<details><summary>Answer</summary>

`NULL`.

</details>

**6. (Trick) (Trick) Where does a row go if the `WHEN` condition yields `NULL`?**

<details><summary>Answer</summary>

To the next branch and finally into `ELSE` (verified).

</details>

**7. What is `NULLIF(a, b)` for?**

<details><summary>Answer</summary>

Returns `NULL` if `a = b`: protection from division by zero, turning empty strings into `NULL`.

</details>

**8. How does `COALESCE` differ from `NVL`/`ISNULL` in other DBMSs?**

<details><summary>Answer</summary>

`COALESCE` is standard SQL, takes any number of arguments and is portable; `NVL`/`ISNULL` are dialect-specific two-argument forms.

</details>

**9. (Trick) (Trick) Does `greatest(1, NULL, 3)` ignore `NULL` in PostgreSQL?**

<details><summary>Answer</summary>

Yes, the result is 3 (verified). In other DBMSs it may be `NULL`.

</details>

**10. Why is `UNION ALL` faster than `UNION`?**

<details><summary>Answer</summary>

It needs no hash aggregation or sort to remove duplicates: just `Append`.

</details>

**11. How to apply `ORDER BY ... LIMIT` to one part of a `UNION`?**

<details><summary>Answer</summary>

Wrap the part in parentheses.

</details>

## Cheat sheet

```text
UNION ALL if no duplicates   INTERSECT binds tighter than UNION
all set operations: NULLs equal   NOT IN+NULL=empty, EXCEPT ok
CASE: NULL → ELSE   IS DISTINCT FROM
COALESCE / NULLIF(x,0)   greatest ignores NULL (PG)
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Combining Queries (UNION, INTERSECT, EXCEPT)](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL: Conditional Expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL: UNION, CASE, and Related Constructs (type resolution)](https://www.postgresql.org/docs/17/typeconv-union-case.html)
