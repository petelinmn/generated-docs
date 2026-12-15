---
title: "Quiz: data modification"
lang: en
track: sql
kind: module
doc: quiz
slug: 05-data-modification
part: 1
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
status: draft
updated: 2026-12-15
---

# Quiz: data modification

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `RETURNING` give after `INSERT`?

- A) nothing
- B) the inserted rows' values
- C) a query plan
- D) lock count

<details><summary>Answer</summary>

**B.** For instance a generated `id`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `UPDATE` without `WHERE` do?

- A) nothing
- B) an error
- C) only the first row
- D) changes all rows

<details><summary>Answer</summary>

**D.** Dangerous.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `GENERATED ALWAYS AS IDENTITY` mean?

- A) the database generates the value, no manual setting
- B) the value is entered by hand
- C) the column is unique only in the table
- D) the column is encrypted

<details><summary>Answer</summary>

**A.** `OVERRIDING SYSTEM VALUE` is needed.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `ROLLBACK` do?

- A) commits
- B) drops the table
- C) undoes the transaction's changes
- D) restarts the server

<details><summary>Answer</summary>

**C.** The data came back.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Which command adds rows?

- A) `SELECT`
- B) `INSERT`
- C) `ALTER`
- D) `GRANT`

<details><summary>Answer</summary>

**B.** Several at a time are possible.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does `ON CONFLICT DO NOTHING ... RETURNING id` return on conflict?

- A) the existing row's id
- B) an error
- C) nothing
- D) all rows

<details><summary>Answer</summary>

**C.** Verified: 0 rows.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `EXCLUDED`?

- A) the row that was attempted to insert
- B) the deleted row
- C) the MERGE source table
- D) an index

<details><summary>Answer</summary>

**A.** Used in `DO UPDATE`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to see what `MERGE` did to a row?

- A) impossible
- B) `EXPLAIN`
- C) `COUNT`
- D) `RETURNING merge_action()`

<details><summary>Answer</summary>

**D.** PostgreSQL 17.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why are there gaps in `id`?

- A) a bug
- B) sequences are not rolled back
- C) because of an index
- D) because of `NULL`

<details><summary>Answer</summary>

**B.** Do not rely on continuity.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does `DELETE ... USING` do?

- A) drops the table
- B) sorts
- C) deletes rows by a condition on another table
- D) copies

<details><summary>Answer</summary>

**C.** A join analog.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What happens to the old row version on `UPDATE` in PostgreSQL?

- A) deleted at once
- B) stays forever
- C) encrypted
- D) marked obsolete, removed by `VACUUM`

<details><summary>Answer</summary>

**D.** MVCC.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does `MERGE` risk under concurrent insertion?

- A) a uniqueness violation and an error
- B) losing the table
- C) nothing
- D) an automatic `UPSERT`

<details><summary>Answer</summary>

**A.** `ON CONFLICT` is more reliable for upsert.
→ [Expert](expert.en.md)

</details>
