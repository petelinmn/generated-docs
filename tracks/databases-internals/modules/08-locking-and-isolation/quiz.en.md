---
title: "Quiz: locking and isolation"
lang: en
track: databases-internals
kind: module
doc: quiz
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
status: draft
updated: 2026-12-15
---

# Quiz: locking and isolation

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which pair of locks is compatible?

- A) X and X
- B) S and S
- C) S and X
- D) none

<details><summary>Answer</summary>

**B.** Readers share the shared lock; writing is exclusive. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `SKIP LOCKED` do?

- A) skips rows locked by others
- B) waits for any lock
- C) releases others' locks
- D) aborts the transaction

<details><summary>Answer</summary>

**A.** The second worker took job 2 without waiting for job 1. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did `pg_locks` show after an `UPDATE` of three rows?

- A) three row locks
- B) a database lock
- C) nothing
- D) table and index locks and the transaction id, no rows

<details><summary>Answer</summary>

**D.** Row locks are written in `xmax`. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why did the last `SELECT` wait in the `ALTER TABLE` scenario?

- A) the table was dropped
- B) `SELECT` always waits
- C) it queued behind the waiting `ALTER TABLE`
- D) S1 was writing

<details><summary>Answer</summary>

**C.** The lock queue: a request waits for an incompatible one ahead. See [basics](basics.en.md).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does the cycle `['T1', 'T2']` in the wait-for graph show?

- A) T1 finished
- B) the locks are compatible
- C) a deadlock
- D) an error in the graph

<details><summary>Answer</summary>

**C.** Each waits for the other's lock. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How to avoid deadlocks when updating several rows?

- A) take locks in one order, e.g. ascending `id`
- B) increase `deadlock_timeout`
- C) use `NOWAIT`
- D) disable transactions

<details><summary>Answer</summary>

**A.** A single order excludes a cycle. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many doctors were on call after `REPEATABLE READ` in the write skew scenario?

- A) 2
- B) 1
- C) depends on the order
- D) 0

<details><summary>Answer</summary>

**D.** Both transactions committed: the invariant is broken. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to do after `could not serialize access … pivot`?

- A) ignore
- B) retry the transaction
- C) lower the isolation level
- D) restart the server

<details><summary>Answer</summary>

**B.** This is a normal SSI failure (`40001`). See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What did S2 see after `FOR UPDATE` and S1's commit?

- A) only doctor 2: the condition was re-checked
- B) both doctors
- C) nothing
- D) an error

<details><summary>Answer</summary>

**A.** The `WHERE` is re-checked on the new version. See [advanced](advanced.en.md).
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What is a dangerous structure in SSI?

- A) two locks on one row
- B) a lock cycle
- C) two consecutive rw-dependencies where the last transaction committed first
- D) two consecutive writes

<details><summary>Answer</summary>

**C.** Then one transaction is aborted. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 11. 🔴 Why does `FOR UPDATE` not protect against phantoms?

- A) it locks only existing rows
- B) it does not work at `READ COMMITTED`
- C) it locks the whole table
- D) because it is slow

<details><summary>Answer</summary>

**A.** New matching rows can still be inserted. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What do SIREAD locks do?

- A) block reads
- B) block writes
- C) speed up indexes
- D) remember what was read to find rw-dependencies and block nothing

<details><summary>Answer</summary>

**D.** This is the basis of SSI. See [expert](expert.en.md).
→ [Expert](expert.en.md)

</details>
