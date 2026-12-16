---
title: "Quiz: exceptions"
lang: en
track: plsql
kind: module
doc: quiz
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
status: draft
updated: 2026-12-16
---

# Quiz: exceptions

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where are exceptions handled?

- A) In `COMMIT`
- B) In the `EXCEPTION` section
- C) In `DECLARE`
- D) In `FINALLY`

<details><summary>Answer</summary>

**B.** PL/SQL has no `FINALLY`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What runs after an exception in the middle of a block?

- A) The whole block again
- B) Nothing ever
- C) The handler, not the rest of the block
- D) The next statement

<details><summary>Answer</summary>

**C.** There is no return to the failing place.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which codes are available to an application?

- A) −1…−999
- B) Any
- C) Only positive
- D) −20999…−20000

<details><summary>Answer</summary>

**D.** The range of `RAISE_APPLICATION_ERROR`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `DUP_VAL_ON_INDEX` mean?

- A) A uniqueness violation
- B) An empty result
- C) Division by zero
- D) No privileges

<details><summary>Answer</summary>

**A.** ORA-00001.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 `v VARCHAR2(2) := 'abc'` in `DECLARE`. Who catches it?

- A) The compiler
- B) Only an outer block
- C) This same block
- D) Nobody ever

<details><summary>Answer</summary>

**B.** The declaration section is not covered by its own `EXCEPTION`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How to learn the line where the error arose?

- A) `SQL%ROWCOUNT`
- B) `USER_ERRORS`
- C) `FORMAT_ERROR_BACKTRACE`
- D) `SQLCODE`

<details><summary>Answer</summary>

**C.** `USER_ERRORS` holds compilation errors.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why an autonomous transaction for a log?

- A) It speeds up the insert
- B) It disables triggers
- C) It removes all locks
- D) The record survives a rollback of the main one

<details><summary>Answer</summary>

**D.** It is committed separately.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the third argument `TRUE` of `RAISE_APPLICATION_ERROR` give?

- A) Keeps the original error stack
- B) Commits
- C) Suppresses the error
- D) Writes a log

<details><summary>Answer</summary>

**A.** The cause is not lost.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 An `UPDATE` succeeded, the next failed and was caught without `ROLLBACK`. The first one…

- A) is repeated
- B) stays in the transaction
- C) is rolled back
- D) commits itself

<details><summary>Answer</summary>

**B.** Only the failed statement is rolled back.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How is a local `e_local` seen in an outer `OTHERS`?

- A) By the name `e_local`
- B) As `NO_DATA_FOUND`
- C) `SQLCODE = 1`
- D) `SQLCODE = 0`

<details><summary>Answer</summary>

**C.** User-Defined Exception.
→ [Expert](expert.en.md)

</details>
