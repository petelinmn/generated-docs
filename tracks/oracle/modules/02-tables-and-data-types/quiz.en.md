---
title: "Quiz: tables and data types"
lang: en
track: oracle
kind: module
doc: quiz
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
status: draft
updated: 2026-12-16
---

# Quiz: tables and data types

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is stored after `INSERT … VALUES ('')` into a `VARCHAR2` column?

- A) A string of length 0 that is not `NULL`
- B) A space
- C) Always an error
- D) `NULL`

<details><summary>Answer</summary>

**D.** An empty string is treated as `NULL`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What goes into `NUMBER(5,2)` from the value `123.456`?

- A) `123.46`
- B) `123.456`
- C) `123.45`
- D) An error

<details><summary>Answer</summary>

**A.** Extra decimals are rounded.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the `DATE` type store?

- A) A string
- B) Date and time to the second
- C) Only the date
- D) Date and time zone

<details><summary>Answer</summary>

**B.** So a comparison with a date finds only midnight.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `'a' || NULL || 'b'` return?

- A) An error
- B) `a`
- C) `ab`
- D) `NULL`

<details><summary>Answer</summary>

**C.** Oracle ignores `NULL` in concatenation.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `ROLLBACK` do after a `CREATE TABLE` in the middle of a transaction?

- A) Everything is undone
- B) The table is dropped
- C) An error
- D) The changes before the DDL are already committed

<details><summary>Answer</summary>

**D.** DDL issues a `COMMIT`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why can keys from a sequence have gaps?

- A) `NEXTVAL` is not rolled back
- B) It is a sign of corruption
- C) Identity skips even numbers
- D) That is how `COMMIT` works

<details><summary>Answer</summary>

**A.** Rollback and cache lose numbers.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 When is an `INITIALLY DEFERRED` constraint checked?

- A) Never
- B) At `COMMIT`
- C) On each row
- D) Once a minute

<details><summary>Answer</summary>

**B.** A violation then rolls back the whole transaction.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Who sees the rows of a global temporary table?

- A) Only a DBA
- B) Everyone after `COMMIT`
- C) Only the session that inserted them
- D) All sessions

<details><summary>Answer</summary>

**C.** The definition is shared, the data is private.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 `code VARCHAR2(10)`, the table contains `A1`. What does `WHERE code = 1` return?

- A) No rows
- B) All rows
- C) Only `1`
- D) Error ORA-01722

<details><summary>Answer</summary>

**D.** The column is converted, and `A1` is not a number.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What about `UNIQUE(a, b)` and two rows `(1, NULL)`?

- A) The second is rejected
- B) Both are accepted
- C) Both are rejected
- D) Depends on the order

<details><summary>Answer</summary>

**A.** A partly `NULL` key is compared by its filled part.
→ [Expert](expert.en.md)

</details>
