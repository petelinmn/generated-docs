---
title: "The relational model: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# The relational model: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The model.** A relation is a set of tuples without order or duplicates (in theory); an SQL table is a multiset: duplicates are allowed unless there is a key. Row order is defined only by `ORDER BY`.

**Three-valued logic.** Predicates return `true`, `false` or `NULL` (unknown). `WHERE`, `JOIN ... ON` and `HAVING` pass only `true`; a `CHECK` constraint, by contrast, passes `NULL` (it rejects only `false`). So `CHECK (price > 0)` does not forbid `NULL` in `price`: `NOT NULL` is needed.

**Uniqueness.** `UNIQUE` treats `NULL`s as distinct (the default behavior); in PostgreSQL 15+ you can write `UNIQUE NULLS NOT DISTINCT`.

**Referential integrity.** Checked on changes to both tables; the default action is `NO ACTION` (a deferred check is allowed), `RESTRICT` rejects immediately.

## Reference

| Concept | What it does | Note |
|---|---|---|
| `PRIMARY KEY` | uniqueness and `NOT NULL` | one per table |
| `FOREIGN KEY` | referential integrity | delete action configurable |
| `UNIQUE` | uniqueness | `NULL`s are not equal to each other |
| `NOT NULL` | forbids `NULL` | separate from `CHECK` |
| `CHECK` | expression check | `NULL` passes |
| `IS NULL` | test for unknown | instead of `= NULL` |
| `IS DISTINCT FROM` | `NULL`-aware comparison | `NULL` equals `NULL` |
| `COALESCE` | a default value | first non-`NULL` |

## Gotchas

### Gotcha 1. `= NULL` is never true

`NULL = NULL` gives `NULL` (verified); use `IS NULL`.

### Gotcha 2. `NOT IN` with a list containing `NULL`

Returns 0 rows (verified: 0 versus 1).

### Gotcha 3. `<>` loses rows with `NULL`

Clara vanished from `city <> 'Riga'` (verified).

### Gotcha 4. `UNIQUE` and several `NULL`s

Two rows with `email IS NULL` were inserted without error (verified).

### Gotcha 5. `CHECK` passes `NULL`

`NOT NULL` is needed as well.

### Gotcha 6. Order without `ORDER BY`

Not guaranteed and may change between queries.

## Code review checklist

- [ ] Every table has a primary key.
- [ ] Relationships are expressed by foreign keys, not conventions.
- [ ] Mandatory fields have `NOT NULL`.
- [ ] No `= NULL` and no `NOT IN` over a subquery that can return `NULL`.
- [ ] No lists in cells: data is atomic.
- [ ] Result order is set by `ORDER BY` if it matters.

## Interview questions

**1. How does an SQL table differ from a relation in theory?**

<details><summary>Answer</summary>

It is a multiset: duplicates are allowed without a key; row order is undefined.

</details>

**2. (Trick) (Trick) What does `SELECT NULL = NULL` return?**

<details><summary>Answer</summary>

`NULL` (unknown), not `true` (verified).

</details>

**3. Why did `city <> 'Riga'` not return Clara?**

<details><summary>Answer</summary>

Her `city IS NULL`; the comparison is unknown and `WHERE` keeps only true.

</details>

**4. How does `IS DISTINCT FROM` differ from `<>`?**

<details><summary>Answer</summary>

Treats `NULL` as an ordinary value: `NULL IS DISTINCT FROM 'x'` is true.

</details>

**5. (Trick) (Trick) How many rows does `NOT IN ('Riga', NULL)` give?**

<details><summary>Answer</summary>

0: comparison with `NULL` makes the condition non-true for all (verified).

</details>

**6. Can two rows with `NULL` be inserted into a `UNIQUE` column?**

<details><summary>Answer</summary>

Yes: `NULL`s are not equal to each other (verified); `NULLS NOT DISTINCT` changes this.

</details>

**7. What does a foreign key do by default on deleting the parent?**

<details><summary>Answer</summary>

Forbids it if referencing rows exist (verified).

</details>

**8. (Trick) (Trick) Will `CHECK (price > 0)` forbid `NULL`?**

<details><summary>Answer</summary>

No: `CHECK` rejects only `false`; `NOT NULL` is needed.

</details>

**9. What is 1NF?**

<details><summary>Answer</summary>

Atomic values: no lists or repeating groups in a cell.

</details>

**10. What does `count(col)` count compared to `count(*)`?**

<details><summary>Answer</summary>

Only rows where `col` is not `NULL`.

</details>

## Cheat sheet

```text
NULL = unknown: IS NULL, IS DISTINCT FROM
NOT IN + NULL → 0 rows (use NOT EXISTS)
PK/FK/UNIQUE/NOT NULL/CHECK (CHECK passes NULL)
order only by ORDER BY   a fact is stored once
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Comparison Functions and Operators](https://www.postgresql.org/docs/17/functions-comparison.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [E. F. Codd, A Relational Model of Data for Large Shared Data Banks (1970)](https://dl.acm.org/doi/10.1145/362384.362685)
