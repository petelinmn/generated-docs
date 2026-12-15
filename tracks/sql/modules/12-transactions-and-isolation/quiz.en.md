---
title: "Quiz: transactions and isolation"
lang: en
track: sql
kind: module
doc: quiz
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
status: draft
updated: 2026-12-15
---

# Quiz: transactions and isolation

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does "A" in ACID mean?

- A) availability
- B) authorization
- C) atomicity: all or nothing
- D) archiving

<details><summary>Answer</summary>

**C.** The transaction rolls back as a whole.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens after an error inside `BEGIN`?

- A) the transaction is aborted, `ROLLBACK` is needed
- B) the following statements run
- C) data is saved
- D) the server restarts

<details><summary>Answer</summary>

**A.** "current transaction is aborted".
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is PostgreSQL's default isolation level?

- A) `SERIALIZABLE`
- B) `REPEATABLE READ`
- C) `READ UNCOMMITTED`
- D) `READ COMMITTED`

<details><summary>Answer</summary>

**D.** Verified with `SHOW`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `SAVEPOINT` do?

- A) commits the transaction
- B) lets you roll back part of a transaction
- C) copies a table
- D) locks a table

<details><summary>Answer</summary>

**B.** `ROLLBACK TO s1`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Will a session see another's uncommitted changes?

- A) yes, always
- B) only at `SERIALIZABLE`
- C) no, PostgreSQL has no dirty reads
- D) only for `UPDATE`

<details><summary>Answer</summary>

**C.** Even at `READ UNCOMMITTED`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Why is the result 150, not 160, in the lost update example?

- A) a PostgreSQL bug
- B) the application wrote a computed value, overwriting another change
- C) the disk failed
- D) `CHECK` fired

<details><summary>Answer</summary>

**B.** `balance = balance + n` is needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does `FOR UPDATE` behave on a busy row without `NOWAIT`?

- A) an error at once
- B) skips
- C) returns the old value
- D) waits for release and reads the new value

<details><summary>Answer</summary>

**D.** Verified: 150.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which level catches write skew?

- A) `SERIALIZABLE`
- B) `REPEATABLE READ`
- C) `READ COMMITTED`
- D) none

<details><summary>Answer</summary>

**A.** With a retry on `40001`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How to prevent a deadlock between two transfers?

- A) increase `work_mem`
- B) add an index
- C) lock accounts in one order
- D) use `TRUNCATE`

<details><summary>Answer</summary>

**C.** E.g. ascending `id`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What is `SKIP LOCKED` for?

- A) speed up `INSERT`
- B) queues: each worker takes free rows
- C) sorting
- D) removing duplicates

<details><summary>Answer</summary>

**B.** Verified: only row 2 returned.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What makes a `REPEATABLE READ` transaction "snapshot"?

- A) a table lock
- B) a copy of the whole database
- C) a log
- D) a single visibility snapshot per transaction

<details><summary>Answer</summary>

**D.** Taken at the first statement.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Where are row locks stored in PostgreSQL?

- A) in the row version on the page
- B) in a shared in-memory lock table
- C) in the WAL
- D) in `pg_class`

<details><summary>Answer</summary>

**A.** So their count is not limited by memory.
→ [Expert](expert.en.md)

</details>
