---
title: "Quiz: indexes"
lang: en
track: sql
kind: module
doc: quiz
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
status: draft
updated: 2026-12-15
---

# Quiz: indexes

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `Seq Scan` read?

- A) only the index
- B) the whole table
- C) one page
- D) the cache

<details><summary>Answer</summary>

**B.** So it is slow on big tables.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is the price of an index?

- A) nothing
- B) data loss
- C) space and slower writes
- D) forbidding `SELECT`

<details><summary>Answer</summary>

**C.** Each write updates indexes.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Does a primary key have an index?

- A) yes, created automatically
- B) no
- C) only for `bigint`
- D) only after `ANALYZE`

<details><summary>Answer</summary>

**A.** `users_pkey`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How does an index help `ORDER BY id LIMIT 3`?

- A) does not help
- B) encrypts data
- C) removes duplicates
- D) data is already ordered, no sort needed

<details><summary>Answer</summary>

**D.** Verified by the plan.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 The composite index `(country, age)` best speeds up...

- A) `age` without `country`
- B) `country` and `country + age`
- C) only `age`
- D) no query

<details><summary>Answer</summary>

**B.** Leftmost prefix.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Why does the `email` index not work for `lower(email) = 'x'`?

- A) indexes do not work with strings
- B) because of case
- C) the condition is over a function of the column
- D) because `VACUUM` is needed

<details><summary>Answer</summary>

**C.** An expression index is needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 When does the planner prefer `Seq Scan` over an index?

- A) when a large share of the table matches
- B) always
- C) when there is `ORDER BY`
- D) never

<details><summary>Answer</summary>

**A.** `WHERE active`, 90%.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `INCLUDE (country)` give?

- A) uniqueness of `country`
- B) sorting by `country`
- C) full-text search
- D) covering a query without reading the table

<details><summary>Answer</summary>

**D.** `Heap Fetches: 0`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Which index suits `tags @> ARRAY['vip']`?

- A) BRIN
- B) GIN
- C) Hash
- D) a plain B-tree on `id`

<details><summary>Answer</summary>

**B.** An inverted index.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How is `CONCURRENTLY` better than plain `CREATE INDEX` on a live table?

- A) faster
- B) creates two indexes
- C) does not block writes
- D) needs no space

<details><summary>Answer</summary>

**C.** But slower and not in a transaction.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What is needed for `Index Only Scan` without table access?

- A) `ANALYZE` after each query
- B) a unique index
- C) `LIMIT`
- D) all columns in the index and a visibility map from `VACUUM`

<details><summary>Answer</summary>

**D.** Otherwise `Heap Fetches`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why might `Bitmap Heap Scan` need a `Sort` after it?

- A) index order is lost: rows are read by pages
- B) the index is corrupt
- C) a statistics error
- D) the bitmap sorts itself

<details><summary>Answer</summary>

**A.** Visible in the last plan of the Sorting section.
→ [Expert](expert.en.md)

</details>
