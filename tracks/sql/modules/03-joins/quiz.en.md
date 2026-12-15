---
title: "Quiz: joins"
lang: en
track: sql
kind: module
doc: quiz
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
status: draft
updated: 2026-12-15
---

# Quiz: joins

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which join keeps all rows of the left table?

- A) INNER
- B) CROSS
- C) LEFT
- D) none

<details><summary>Answer</summary>

**C.** With `NULL` for unmatched.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many rows does a `CROSS JOIN` of 2 and 2 rows have?

- A) 4
- B) 2
- C) 1
- D) 0

<details><summary>Answer</summary>

**A.** n × m.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to get customers without orders?

- A) INNER JOIN
- B) CROSS JOIN
- C) UNION
- D) LEFT JOIN ... IS NULL or NOT EXISTS

<details><summary>Answer</summary>

**D.** Anti-join.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is a self join?

- A) two servers
- B) joining a table with itself
- C) without a condition
- D) `RIGHT` only

<details><summary>Answer</summary>

**B.** Hierarchies, pairs.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What does INNER JOIN return for rows without a match?

- A) rows with `NULL`
- B) an error
- C) nothing (drops them)
- D) zero

<details><summary>Answer</summary>

**C.** Only matching pairs.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Where to put a right-table filter in a LEFT JOIN to keep left rows?

- A) in `WHERE`
- B) in `ON`
- C) in `ORDER BY`
- D) in `LIMIT`

<details><summary>Answer</summary>

**B.** Otherwise `LEFT` degenerates.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to count orders correctly after a LEFT JOIN?

- A) `count(*)`
- B) `sum(1)`
- C) `max(*)`
- D) `count(o.id)`

<details><summary>Answer</summary>

**D.** `NULL` is not counted.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why are two "to many" JOINs dangerous?

- A) rows multiply, sums inflate
- B) slower than an index
- C) impossible
- D) change the schema

<details><summary>Answer</summary>

**A.** 2 × 2 = 4.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Which algorithm builds a hash table on the smaller table?

- A) Merge Join
- B) Nested Loop
- C) Hash Join
- D) Seq Scan

<details><summary>Answer</summary>

**C.** Visible in `EXPLAIN`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does `EXISTS` do?

- A) builds a product
- B) checks for related rows
- C) sorts
- D) deletes

<details><summary>Answer</summary>

**B.** Does not multiply rows.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 How to match `NULL` with `NULL` in a join condition?

- A) `=`
- B) `==`
- C) `LIKE`
- D) `IS NOT DISTINCT FROM`

<details><summary>Answer</summary>

**D.** `=` gives unknown.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does `LATERAL` do?

- A) lets the right side refer to the left's columns
- B) encrypts
- C) locks
- D) merges types

<details><summary>Answer</summary>

**A.** A subquery per row.
→ [Expert](expert.en.md)

</details>
