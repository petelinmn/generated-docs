---
title: "Quiz: subqueries and CTEs"
lang: en
track: sql
kind: module
doc: quiz
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
status: draft
updated: 2026-12-15
---

# Quiz: subqueries and CTEs

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a scalar subquery with no rows return?

- A) an error
- B) 0
- C) `NULL`
- D) an empty string

<details><summary>Answer</summary>

**C.** Comparison with `NULL` finds nothing.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens if a scalar subquery returned two rows?

- A) an error
- B) the first is taken
- C) the last is taken
- D) `NULL`

<details><summary>Answer</summary>

**A.** Verified.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is `EXISTS` for?

- A) sorting
- B) counting rows
- C) joining tables
- D) checking for rows

<details><summary>Answer</summary>

**D.** The `SELECT` content is irrelevant.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `WITH name AS (...)` give?

- A) an index
- B) a named subquery
- C) a new table in the database
- D) a transaction

<details><summary>Answer</summary>

**B.** Lives only within one query.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What does a "correlated" subquery mean?

- A) slow
- B) with an index
- C) referring to the outer row
- D) recursive

<details><summary>Answer</summary>

**C.** Logically per row.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Why is `NOT IN` dangerous?

- A) always slow
- B) with `NULL` in the subquery the result is empty
- C) does not work with numbers
- D) changes data

<details><summary>Answer</summary>

**B.** Use `NOT EXISTS`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What parts make up a recursive CTE?

- A) index and table
- B) only `UNION`
- C) a query and its copy
- D) anchor and recursive part

<details><summary>Answer</summary>

**D.** Joined by `UNION [ALL]`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How does `CYCLE` help?

- A) stops the walk on a repeated key
- B) speeds up the query
- C) removes `NULL`
- D) creates an index

<details><summary>Answer</summary>

**A.** PostgreSQL 14+.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is `LEFT JOIN LATERAL ... ON true` for?

- A) for removing duplicates
- B) for sorting
- C) for a dependent subquery preserving left rows
- D) for locking

<details><summary>Answer</summary>

**C.** Top-N per group.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How many times will `WITH d AS (DELETE ...)` run without reading `d`?

- A) never
- B) once
- C) once per row
- D) depends on the plan

<details><summary>Answer</summary>

**B.** Data-modifying CTEs always run.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does the planner turn `NOT EXISTS` into?

- A) a sort
- B) an index
- C) a hash aggregate
- D) an anti-join

<details><summary>Answer</summary>

**D.** `NOT IN` cannot be converted that way.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does `MATERIALIZED` do?

- A) forbids inlining the CTE, computes it separately
- B) creates a table
- C) adds a cache
- D) speeds up an index

<details><summary>Answer</summary>

**A.** In the plan — `CTE Scan`.
→ [Expert](expert.en.md)

</details>
