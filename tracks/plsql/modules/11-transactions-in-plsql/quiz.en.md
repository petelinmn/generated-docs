---
title: "Quiz: transactions in PL/SQL"
lang: en
track: plsql
kind: module
doc: quiz
slug: 11-transactions-in-plsql
part: 3
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
status: draft
updated: 2026-12-16
---

# Quiz: transactions in PL/SQL

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an unhandled error in a procedure undo?

- A) Nothing
- B) Only the last DDL
- C) The changes of that call
- D) Always the whole transaction

<details><summary>Answer</summary>

**C.** Statement-level atomicity.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `ROLLBACK TO x` do?

- A) Commits
- B) Ends the session
- C) Drops the table
- D) Undoes changes after `x`

<details><summary>Answer</summary>

**D.** A partial rollback.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 When are row locks released?

- A) On `COMMIT` or `ROLLBACK`
- B) Right after `UPDATE`
- C) On read
- D) Never

<details><summary>Answer</summary>

**A.** End of the transaction.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `NOWAIT` do?

- A) Commits
- B) Errors at once if the row is busy
- C) Waits forever
- D) Skips

<details><summary>Answer</summary>

**B.** ORA-00054.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `SKIP LOCKED` do?

- A) Waits
- B) Gives an error
- C) Skips busy rows
- D) Releases another lock

<details><summary>Answer</summary>

**C.** Queues.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Does an autonomous transaction see the caller's uncommitted changes?

- A) Yes
- B) Only with `SELECT`
- C) Only its own columns
- D) No

<details><summary>Answer</summary>

**D.** A separate transaction.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 An error is caught and not re-raised. Changes before it?

- A) Stay in the transaction
- B) Are rolled back
- C) Are committed
- D) Are deleted

<details><summary>Answer</summary>

**A.** The code decides.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to catch another change without a lock?

- A) An index
- B) A version column
- C) `NOCOPY`
- D) `DETERMINISTIC`

<details><summary>Answer</summary>

**B.** Check `SQL%ROWCOUNT`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does ORA-00060 undo?

- A) The session
- B) Nothing
- C) One statement
- D) The whole transaction

<details><summary>Answer</summary>

**C.** The code must roll back.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What to repeat after ORA-08177?

- A) Only the `UPDATE`
- B) Only the `COMMIT`
- C) Nothing
- D) The whole transaction with its read

<details><summary>Answer</summary>

**D.** The data is stale.
→ [Expert](expert.en.md)

</details>
