---
title: "Quiz: window functions"
lang: en
track: sql
kind: module
doc: quiz
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
status: draft
updated: 2026-12-15
---

# Quiz: window functions

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Does a window function collapse rows?

- A) yes, like `GROUP BY`
- B) no
- C) only with `PARTITION BY`
- D) only with `DISTINCT`

<details><summary>Answer</summary>

**B.** Every row remains.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `PARTITION BY region` do?

- A) sorts
- B) removes duplicates
- C) joins tables
- D) splits rows into independent groups

<details><summary>Answer</summary>

**D.** The window is computed within a group.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Two rows have an equal key. `rank` will give...

- A) the same rank, then a gap
- B) different ranks
- C) an error
- D) `NULL`

<details><summary>Answer</summary>

**A.** 1, 1, 3.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to filter by the result of `row_number()`?

- A) in `WHERE` of the same statement
- B) in `GROUP BY`
- C) via a subquery or CTE
- D) impossible

<details><summary>Answer</summary>

**C.** Windows are computed after `WHERE`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is `lag(x)` for?

- A) the next row's value
- B) the previous row's value
- C) a sum
- D) an average

<details><summary>Answer</summary>

**B.** `lead` is the opposite.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 The default frame with `ORDER BY`:

- A) the whole partition
- B) only the current row
- C) `RANGE` from the start to the current row (with peers)
- D) one previous row

<details><summary>Answer</summary>

**C.** So equal keys are counted together.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `last_value(x) OVER (ORDER BY d)` show with the default frame?

- A) the current value
- B) the last in the partition
- C) `NULL`
- D) the first

<details><summary>Answer</summary>

**A.** The frame ends at the current row.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to compute a moving average over three rows?

- A) `avg() OVER ()`
- B) `GROUP BY`
- C) `lag` three times in `WHERE`
- D) `avg() OVER (ORDER BY d ROWS BETWEEN 2 PRECEDING AND CURRENT ROW)`

<details><summary>Answer</summary>

**D.** A three-row frame.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `DISTINCT ON (region)` do?

- A) removes all duplicates
- B) keeps the first row of each region by `ORDER BY`
- C) counts regions
- D) sorts descending

<details><summary>Answer</summary>

**B.** A PostgreSQL extension.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Does PostgreSQL 17 have `QUALIFY`?

- A) yes
- B) only in `jsonb`
- C) no, a subquery is needed
- D) only in `WITH`

<details><summary>Answer</summary>

**C.** Verified: syntax error.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What runs first: window functions or `WHERE`?

- A) window functions
- B) simultaneously
- C) depends on the plan
- D) `WHERE`

<details><summary>Answer</summary>

**D.** Windows come after `WHERE`/`GROUP BY`/`HAVING`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 When is `RANGE` with an offset allowed?

- A) with a single sort key of a suitable type
- B) always
- C) only for strings
- D) only without `ORDER BY`

<details><summary>Answer</summary>

**A.** Numeric, date/time or interval.
→ [Expert](expert.en.md)

</details>
