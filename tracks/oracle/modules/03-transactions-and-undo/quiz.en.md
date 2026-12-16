---
title: "Quiz: transactions and undo"
lang: en
track: oracle
kind: module
doc: quiz
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
status: draft
updated: 2026-12-16
---

# Quiz: transactions and undo

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 `A` changed a row and did not commit. What does `B` see with a plain `SELECT`?

- A) It waits
- B) An error
- C) The old value without waiting
- D) The new value

<details><summary>Answer</summary>

**C.** The read comes from undo.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 `B` updates the same row as unfinished `A`. What happens?

- A) `B` overwrites at once
- B) `A` is rolled back
- C) ORA-01555
- D) `B` waits

<details><summary>Answer</summary>

**D.** A writer blocks a writer at row level.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `FOR UPDATE SKIP LOCKED` do?

- A) Returns only unlocked rows
- B) Waits for all rows
- C) Releases other locks
- D) Reads dirty data

<details><summary>Answer</summary>

**A.** Busy rows are skipped.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is a consistent read built from?

- A) From an index
- B) From undo
- C) From redo
- D) From temporary space

<details><summary>Answer</summary>

**B.** Undo keeps previous values.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is cancelled on ORA-00060?

- A) The whole victim transaction
- B) The session
- C) One statement
- D) Both transactions

<details><summary>Answer</summary>

**C.** The application decides to roll back.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What causes ORA-08177?

- A) Any read
- B) Lack of memory
- C) A duplicate key
- D) Changing a row committed by others after a `SERIALIZABLE` transaction started

<details><summary>Answer</summary>

**D.** The transaction is repeated.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why can deleting a parent wait for an insert of an unrelated child?

- A) There is no index on the foreign key
- B) It is always so
- C) Too little undo
- D) `READ ONLY` is on

<details><summary>Answer</summary>

**A.** A lock on the child table is taken.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which moment does a query see in `READ COMMITTED`?

- A) The start of the session
- B) The start of the statement
- C) The start of the transaction
- D) The end of the statement

<details><summary>Answer</summary>

**B.** The next statement sees new commits.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Two `SERIALIZABLE` transactions change different rows based on a common sum. Result?

- A) Deadlock
- B) The first is rolled back
- C) Both commit, the rule is broken
- D) The second gets ORA-08177

<details><summary>Answer</summary>

**C.** This is write skew.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Which error is likely for a long report under heavy writing?

- A) ORA-00060
- B) ORA-00001
- C) ORA-02091
- D) ORA-01555

<details><summary>Answer</summary>

**D.** The needed versions are pushed out of undo.
→ [Expert](expert.en.md)

</details>
