---
title: "Quiz: scheduler and concurrency"
lang: en
track: plsql
kind: module
doc: quiz
slug: 14-scheduler-and-concurrency
part: 3
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
status: draft
updated: 2026-12-16
---

# Quiz: scheduler and concurrency

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What runs jobs on a schedule?

- A) `DBMS_OUTPUT`
- B) `DBMS_SQL`
- C) `DBMS_ASSERT`
- D) `DBMS_SCHEDULER`

<details><summary>Answer</summary>

**D.** The scheduler.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where is the result of a run?

- A) `USER_SCHEDULER_JOB_RUN_DETAILS`
- B) `USER_TABLES`
- C) `DUAL`
- D) In the client console

<details><summary>Answer</summary>

**A.** The log.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `FREQ=DAILY; BYHOUR=2` mean?

- A) Once in 2 days
- B) Every day at 2
- C) Every 2 hours
- D) Twice a day

<details><summary>Answer</summary>

**B.** Calendar syntax.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `SKIP LOCKED` do?

- A) Waits
- B) Commits
- C) Skips busy rows
- D) Breaks locks

<details><summary>Answer</summary>

**C.** A queue.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `DBMS_LOCK.REQUEST` return on timeout?

- A) An exception
- B) 0
- C) 4
- D) 1

<details><summary>Answer</summary>

**D.** A result code.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 `ROLLBACK` after `CREATE_JOB`?

- A) The job stays
- B) The job disappears
- C) An error
- D) It is disabled

<details><summary>Answer</summary>

**A.** The call commits.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Who sees the exception of a job?

- A) Nobody anywhere
- B) Only the run log
- C) The creator at once
- D) All sessions

<details><summary>Answer</summary>

**B.** A background process.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why `release_on_commit`?

- A) To grant rights
- B) To keep the job
- C) To release the lock with the transaction
- D) To speed up

<details><summary>Answer</summary>

**C.** Otherwise until the session ends.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is dangerous in `ROWNUM = 1` with `SKIP LOCKED`?

- A) It locks everything
- B) It gives a deadlock
- C) It does not compile
- D) It may return nothing while free rows exist

<details><summary>Answer</summary>

**D.** The order of application.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What must a job have for a safe rerun?

- A) Idempotence
- B) `NOCOPY`
- C) Autonomy
- D) A trigger

<details><summary>Answer</summary>

**A.** Reruns are inevitable.
→ [Expert](expert.en.md)

</details>
