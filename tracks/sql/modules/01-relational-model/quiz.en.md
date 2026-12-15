---
title: "Quiz: the relational model"
lang: en
track: sql
kind: module
doc: quiz
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
status: draft
updated: 2026-12-15
---

# Quiz: the relational model

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What unambiguously identifies a row?

- A) a foreign key
- B) a primary key
- C) an index
- D) the order

<details><summary>Answer</summary>

**B.** And is never `NULL`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to test an unknown value?

- A) `= NULL`
- B) `== NULL`
- C) `<> NULL`
- D) `IS NULL`

<details><summary>Answer</summary>

**D.** Comparisons with `NULL` are unknown.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `NULL = NULL` give?

- A) `NULL`
- B) `true`
- C) `false`
- D) an error

<details><summary>Answer</summary>

**A.** Verified.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a foreign key do?

- A) speeds up queries
- B) encrypts
- C) forbids referring to something non-existent
- D) sorts

<details><summary>Answer</summary>

**C.** Referential integrity.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Is row order guaranteed without `ORDER BY`?

- A) yes
- B) no
- C) only for the key
- D) only in PostgreSQL

<details><summary>Answer</summary>

**B.** Only `ORDER BY` defines order.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 How many rows does `x NOT IN (…, NULL)` return?

- A) all
- B) half
- C) zero
- D) one

<details><summary>Answer</summary>

**C.** Verified: 0.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `IS DISTINCT FROM` account for?

- A) `NULL` as an ordinary value
- B) only numbers
- C) case
- D) time zone

<details><summary>Answer</summary>

**A.** `NULL` equals `NULL`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `count(col)` do?

- A) counts all rows
- B) counts unique ones
- C) fails on `NULL`
- D) counts rows where `col` is not `NULL`

<details><summary>Answer</summary>

**D.** `count(*)` counts rows.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does 3NF mean?

- A) no keys
- B) no dependence of non-key attributes on each other
- C) no `NULL`
- D) one table

<details><summary>Answer</summary>

**B.** Removes anomalies.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How many `NULL`s does `UNIQUE` allow by default?

- A) one
- B) two
- C) any number
- D) none

<details><summary>Answer</summary>

**C.** Verified with two inserts.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does `CHECK` do with a `NULL` result?

- A) rejects
- B) fails
- C) warns
- D) passes

<details><summary>Answer</summary>

**D.** Only `false` is rejected.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How to make `UNIQUE` not distinguish `NULL`s?

- A) `UNIQUE NULLS NOT DISTINCT` (PostgreSQL 15+)
- B) `UNIQUE ALL`
- C) `PRIMARY NULL`
- D) impossible

<details><summary>Answer</summary>

**A.** A constraint option.
→ [Expert](expert.en.md)

</details>
