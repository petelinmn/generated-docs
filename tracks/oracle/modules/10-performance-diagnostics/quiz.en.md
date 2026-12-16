---
title: "Quiz: performance diagnostics"
lang: en
track: oracle
kind: module
doc: quiz
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
status: draft
updated: 2026-12-16
---

# Quiz: performance diagnostics

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is DB time made of?

- A) CPU only
- B) Client time
- C) Database size
- D) CPU and non-idle waits

<details><summary>Answer</summary>

**D.** Work on the server.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is an idle wait?

- A) The session has nothing to do
- B) An error
- C) A lock
- D) A slow disk

<details><summary>Answer</summary>

**A.** It is not counted.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where are statement statistics?

- A) `V$LOG`
- B) `V$SQL`
- C) `USER_TABLES`
- D) `DUAL`

<details><summary>Answer</summary>

**B.** Executions and buffers.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `buffer_gets` show?

- A) The table size
- B) Parse time
- C) Block reads from the cache
- D) The number of users

<details><summary>Answer</summary>

**C.** Logical reads.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How does ASH collect data?

- A) By tracing all statements
- B) With a daily snapshot
- C) From the redo log
- D) By sampling active sessions every second

<details><summary>Answer</summary>

**D.** Sampling.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `enq: TX - row lock contention` usually mean?

- A) Waiting for a row held by another
- B) Lack of memory
- C) A bad plan
- D) The network

<details><summary>Answer</summary>

**A.** A row lock.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why `SET_MODULE`?

- A) To open a transaction
- B) To see which part of the application loads the database
- C) To speed up a query
- D) To grant rights

<details><summary>Answer</summary>

**B.** Attribution of load.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does AWR require in Enterprise Edition?

- A) RAC
- B) Partitioning
- C) The Diagnostics Pack licence
- D) Nothing

<details><summary>Answer</summary>

**C.** A paid pack.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 `SQL*Net message from client` at the top. Conclusion?

- A) A slow disk
- B) A deadlock
- C) An index is needed
- D) The database waits for the client

<details><summary>Answer</summary>

**D.** Idle.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is the hit ratio misleading?

- A) Logical reads cost CPU too
- B) It is always 0
- C) It is not computed
- D) It depends on redo

<details><summary>Answer</summary>

**A.** Unneeded work can be done efficiently.
→ [Expert](expert.en.md)

</details>
