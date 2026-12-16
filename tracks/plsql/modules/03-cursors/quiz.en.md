---
title: "Quiz: cursors"
lang: en
track: plsql
kind: module
doc: quiz
slug: 03-cursors
part: 1
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
status: draft
updated: 2026-12-16
---

# Quiz: cursors

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `FOR r IN (SELECT …)` do?

- A) Copies the table
- B) Locks the rows
- C) Opens, reads and closes the cursor itself
- D) Only declares a cursor

<details><summary>Answer</summary>

**C.** This is an implicit cursor loop.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where to put `EXIT WHEN c%NOTFOUND`?

- A) Before `OPEN`
- B) After the processing
- C) After `CLOSE`
- D) Right after `FETCH`

<details><summary>Answer</summary>

**D.** Otherwise the old row is processed.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `c%ROWCOUNT` show?

- A) The number of rows read so far
- B) The number of rows in the table
- C) The batch size
- D) The number of columns

<details><summary>Answer</summary>

**A.** It grows with each fetch.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to return a set of rows from a function to a client?

- A) `COMMIT`
- B) `SYS_REFCURSOR`
- C) `DBMS_OUTPUT`
- D) `%ROWTYPE`

<details><summary>Answer</summary>

**B.** A cursor variable passes an open result.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is in the variable after a `FETCH` that found no row?

- A) 0
- B) Garbage
- C) The previous value
- D) `NULL`

<details><summary>Answer</summary>

**C.** The variable does not change.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Does a cursor see a row inserted after `OPEN`?

- A) Yes
- B) Only with `FOR UPDATE`
- C) Only after `COMMIT`
- D) No

<details><summary>Answer</summary>

**D.** A snapshot as of opening.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 A second `OPEN` of an open explicit cursor gives…

- A) `CURSOR_ALREADY_OPEN`
- B) Nothing
- C) `NO_DATA_FOUND`
- D) A restart of reading

<details><summary>Answer</summary>

**A.** ORA-06511.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does ORA-01000 mean?

- A) Wrong password
- B) Too many open cursors
- C) No data
- D) Deadlock

<details><summary>Answer</summary>

**B.** Usually a leak.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 About how many fetch calls does a `FOR` loop make for 1000 rows at optimisation level 2?

- A) 1
- B) 500
- C) About 10
- D) 1000

<details><summary>Answer</summary>

**C.** It reads 100 rows at a time.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is `SQL%ROWCOUNT` after `COMMIT`?

- A) The number of committed rows
- B) `NULL`
- C) 1
- D) 0

<details><summary>Answer</summary>

**D.** The attribute describes the last SQL statement.
→ [Expert](expert.en.md)

</details>
