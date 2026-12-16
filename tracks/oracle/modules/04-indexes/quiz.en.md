---
title: "Quiz: indexes"
lang: en
track: oracle
kind: module
doc: quiz
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
status: draft
updated: 2026-12-16
---

# Quiz: indexes

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `TABLE ACCESS BY INDEX ROWID` mean?

- A) A sort
- B) Rows are read by addresses from the index
- C) The whole table is read
- D) An index is built

<details><summary>Answer</summary>

**B.** The index gave the `ROWID`s and the rows are fetched by them.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 An index on `email` and the condition `UPPER(email) = …`?

- A) The query fails
- B) A new index is created
- C) The index is not used
- D) It is always used

<details><summary>Answer</summary>

**C.** An index on the expression is needed.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Does a primary key get an index?

- A) No
- B) Only with a hint
- C) Only a bitmap
- D) Yes, automatically

<details><summary>Answer</summary>

**D.** It enforces uniqueness.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What do extra indexes slow down?

- A) Data changes
- B) Only reads
- C) Connecting
- D) Nothing

<details><summary>Answer</summary>

**A.** Each one has to be maintained.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 An index `(status, created)`, a condition on `created` only. A possible access?

- A) `HASH JOIN`
- B) `INDEX SKIP SCAN`
- C) `INDEX UNIQUE SCAN`
- D) Only an error

<details><summary>Answer</summary>

**B.** It pays off with few values of `status`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why does `a IS NULL` read the whole table despite an index on `a`?

- A) A `COMMIT` is needed
- B) `NULL` equals 0
- C) `NULL`s are not stored in it
- D) The index is broken

<details><summary>Answer</summary>

**C.** An all-`NULL` key is not indexed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `ALTER INDEX … INVISIBLE` do?

- A) Drops it
- B) Stops maintaining it
- C) Encrypts it
- D) Hides it from the optimizer but maintains it

<details><summary>Answer</summary>

**D.** A safe check before dropping.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `CREATE UNIQUE INDEX … (CASE WHEN deleted IS NULL THEN email END)` give?

- A) Uniqueness among non-deleted rows
- B) A ban on deletes
- C) Uniqueness of all emails
- D) Always an error

<details><summary>Answer</summary>

**A.** `NULL`s do not take part.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 The clustering factor is about the number of rows. What does it mean?

- A) The index is a bitmap
- B) Reading a range through the index is expensive
- C) The index is perfect
- D) The table is empty

<details><summary>Answer</summary>

**B.** Almost every row is in another block.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What does `filter` on an index step mean?

- A) The index is not used
- B) A statistics error
- C) Rows are discarded after the walk, the range is not narrowed
- D) The range is narrowed

<details><summary>Answer</summary>

**C.** Only `access` narrows.
→ [Expert](expert.en.md)

</details>
