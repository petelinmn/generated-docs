---
title: "Quiz: sQL inside PL/SQL"
lang: en
track: plsql
kind: module
doc: quiz
slug: 02-sql-in-plsql
part: 1
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
status: draft
updated: 2026-12-16
---

# Quiz: sQL inside PL/SQL

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many rows must `SELECT INTO` return?

- A) Zero or one
- B) Any number
- C) At least one
- D) Exactly one

<details><summary>Answer</summary>

**D.** Otherwise there is an exception.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `v emp%ROWTYPE` declare?

- A) A record with all columns of `emp`
- B) A copy of the table
- C) A cursor
- D) A temporary table

<details><summary>Answer</summary>

**A.** The fields match the columns.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 An `UPDATE` found no rows. What happens?

- A) ORA-01001
- B) `SQL%ROWCOUNT = 0`, no error
- C) `NO_DATA_FOUND`
- D) The transaction is rolled back

<details><summary>Answer</summary>

**B.** You have to check yourself.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to run `TRUNCATE` from a block?

- A) Impossible
- B) Through `MERGE`
- C) Through `EXECUTE IMMEDIATE`
- D) Just write it

<details><summary>Answer</summary>

**C.** DDL is not part of static SQL.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 A variable `id`, the condition `WHERE id = id`. What is selected?

- A) One row
- B) Nothing
- C) A compile error
- D) All rows with a non-empty `id`

<details><summary>Answer</summary>

**D.** Both names are the column.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `SELECT COUNT(*) INTO` return for an empty table?

- A) 0
- B) `NO_DATA_FOUND`
- C) `NULL`
- D) An error

<details><summary>Answer</summary>

**A.** An aggregate gives one row.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `ROLLBACK TO s` do?

- A) Removes the point and everything before
- B) Undoes the changes after point `s`
- C) Undoes the whole transaction
- D) Commits up to `s`

<details><summary>Answer</summary>

**B.** The transaction goes on.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does `DECODE` not work in an assignment?

- A) It needs a package
- B) Numbers only
- C) It is an SQL-only function
- D) It is obsolete

<details><summary>Answer</summary>

**C.** PL/SQL uses `CASE`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 A function with `SELECT INTO` and no handler is called from a `SELECT`, there is no row. Result?

- A) ORA-01403
- B) An empty set
- C) The function is not called
- D) `NULL`

<details><summary>Answer</summary>

**D.** SQL swallows `NO_DATA_FOUND`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 After a failed `SELECT INTO v` that was caught, the variable `v`…

- A) keeps its previous value
- B) becomes `NULL`
- C) is reset to 0
- D) is undefined

<details><summary>Answer</summary>

**A.** No assignment happened.
→ [Expert](expert.en.md)

</details>
