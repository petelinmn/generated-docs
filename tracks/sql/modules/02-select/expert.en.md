---
title: "SELECT: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# SELECT: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The logical model.** A query is a pipeline over sets: `FROM` builds source rows, `WHERE` discards, `SELECT` computes expressions, `ORDER BY` orders, `LIMIT` cuts. The planner may execute differently physically if the result is the same. That is why the alias `p` is unavailable in `WHERE` (the error in the example) but available in `ORDER BY`.

**Types and division.** The type of arithmetic is determined by operand types: `int / int` is integer (truncation toward zero), `numeric` is decimal. `round(numeric)` rounds "away from zero", `round(float8)` follows platform rules (in the example 2.5 → 2).

**Sorting and NULL.** By default `NULL` is greater than any value: with `ASC` it is last, with `DESC` first; `NULLS FIRST/LAST` overrides it.

**Pagination.** `OFFSET n` does not skip rows "for free": the executor gets and discards the first `n`; a keyset condition `WHERE key > $last` uses an index and costs the same for any page.

**`FETCH FIRST`.** Standard syntax, equivalent to `LIMIT`; `WITH TIES` adds rows equal to the last by the sort key.

## Reference

| Construct | Purpose | Note |
|---|---|---|
| `SELECT expr AS a` | a computed column | the alias is visible in `ORDER BY` |
| `WHERE` | row filter | true keeps, `NULL` drops |
| `BETWEEN a AND b` | an inclusive range | boundaries are included |
| `IN (...)` | list membership | careful with `NOT IN` and `NULL` |
| `LIKE`/`ILIKE` | a pattern | `%`, `_`; `ILIKE` is PostgreSQL |
| `DISTINCT` | unique rows | over all select-list columns |
| `ORDER BY ... NULLS LAST` | sorting | `NULL` is greatest |
| `LIMIT/OFFSET`, `FETCH FIRST` | limiting | set an order |
| `CASE` | a conditional expression | first true branch |
| `::`, `CAST` | type conversion | an error on bad format |

## Gotchas

### Gotcha 1. Alias in WHERE

`WHERE p > 100` fails: column `p` does not exist (verified).

### Gotcha 2. Integer division

`7 / 2` = 3 (verified); cast to `numeric` or use `7 / 2.0`.

### Gotcha 3. `round` differs

`round(2.5)` for `numeric` is 3, for `float8` it is 2 (verified).

### Gotcha 4. `NULL` and sorting

`DESC` puts `NULL` first (by default); `NULLS LAST` is needed.

### Gotcha 5. `LIMIT` without `ORDER BY`

The result is arbitrary and may differ between runs.

### Gotcha 6. Deep `OFFSET`

Time grows with the page number; use keyset.

## Code review checklist

- [ ] No `SELECT *` in application code.
- [ ] `LIMIT` is always with `ORDER BY` on a unique key (or a total order).
- [ ] `NULL` in conditions and sorting is handled explicitly.
- [ ] Types in arithmetic and division are checked.
- [ ] For large outputs — keyset instead of `OFFSET`.
- [ ] Columns in `WHERE` are not wrapped in functions without an expression index.

## Interview questions

**1. In what logical order do `WHERE` and `SELECT` run?**

<details><summary>Answer</summary>

`WHERE` before `SELECT`, so aliases from the select list are unavailable in it.

</details>

**2. (Trick) (Trick) Why does `ORDER BY p` work while `WHERE p > 100` does not?**

<details><summary>Answer</summary>

`ORDER BY` runs after `SELECT` (verified).

</details>

**3. What does `7 / 2` return for integers?**

<details><summary>Answer</summary>

`3` (verified).

</details>

**4. How does `ILIKE` differ from `LIKE`?**

<details><summary>Answer</summary>

It ignores case; it is a PostgreSQL extension.

</details>

**5. (Trick) (Trick) Where will `NULL` end up with `ORDER BY stock DESC`?**

<details><summary>Answer</summary>

First: in PostgreSQL `NULL` is greatest; `NULLS LAST` fixes it.

</details>

**6. Why is `ORDER BY` needed with `LIMIT`?**

<details><summary>Answer</summary>

Otherwise the set of rows is arbitrary.

</details>

**7. Which scales worse: `OFFSET` or keyset?**

<details><summary>Answer</summary>

`OFFSET`: it reads and discards all previous rows.

</details>

**8. (Trick) (Trick) Is `round(2.5)` for `numeric` and `float8` the same?**

<details><summary>Answer</summary>

No: 3 and 2 (verified).

</details>

**9. What does `FETCH FIRST n ROWS WITH TIES` do?**

<details><summary>Answer</summary>

Adds rows equal to the last by the sort key.

</details>

**10. How to get the next page by keyset?**

<details><summary>Answer</summary>

`WHERE id > $last ORDER BY id LIMIT n`.

</details>

## Cheat sheet

```text
FROM→WHERE→SELECT→ORDER BY→LIMIT
alias not visible in WHERE, visible in ORDER BY
NULL is greatest: NULLS LAST   LIMIT with ORDER BY
keyset: WHERE id > $last   7/2=3
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL: Pattern Matching](https://www.postgresql.org/docs/17/functions-matching.html)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
