---
title: "Quiz: sELECT"
lang: en
track: sql
kind: module
doc: quiz
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
status: draft
updated: 2026-12-15
---

# Quiz: sELECT

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `AS` give in the select list?

- A) a filter
- B) a column alias
- C) sorting
- D) an index

<details><summary>Answer</summary>

**B.** A result name.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which operator matches a pattern ignoring case in PostgreSQL?

- A) `=`
- B) `LIKE`
- C) `IN`
- D) `ILIKE`

<details><summary>Answer</summary>

**D.** A PostgreSQL extension.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `7 / 2` return for integers?

- A) 3
- B) 3.5
- C) 4
- D) an error

<details><summary>Answer</summary>

**A.** Verified.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `DISTINCT` do?

- A) sorts
- B) counts
- C) removes duplicate rows
- D) encrypts

<details><summary>Answer</summary>

**C.** Over all select-list columns.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Does `LIMIT 3` guarantee the same rows without `ORDER BY`?

- A) yes
- B) no
- C) only for the key
- D) only in PostgreSQL

<details><summary>Answer</summary>

**B.** The order is undefined.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Why does `WHERE p > 100` fail if `p` is an alias?

- A) a typo
- B) no index
- C) `WHERE` runs before `SELECT`
- D) types do not match

<details><summary>Answer</summary>

**C.** Verified: column "p" does not exist.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does keyset pagination give?

- A) a constant page cost
- B) jumping to any page
- C) sorting
- D) duplicates

<details><summary>Answer</summary>

**A.** Through a key condition.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where does `NULL` go with `ORDER BY x DESC` by default?

- A) at the end
- B) disappears
- C) randomly
- D) at the start

<details><summary>Answer</summary>

**D.** `NULL` is greatest.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How to cast a number to text?

- A) `price::text`
- B) `price.text`
- C) `text(price)` always
- D) impossible

<details><summary>Answer</summary>

**B.** Or `CAST(price AS text)`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does `CASE` do?

- A) a loop
- B) a join
- C) a conditional expression
- D) an index

<details><summary>Answer</summary>

**C.** The first true branch.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 How does `round(2.5)` for `float8` differ from `numeric`?

- A) no difference
- B) gives 3
- C) fails
- D) gives 2 (to even), `numeric` gives 3

<details><summary>Answer</summary>

**D.** Verified.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does `WITH TIES` do?

- A) includes rows equal to the last by the sort key
- B) removes duplicates
- C) links tables
- D) locks rows

<details><summary>Answer</summary>

**A.** Part of `FETCH FIRST`.
→ [Expert](expert.en.md)

</details>
