---
title: "Quiz: job queue"
lang: en
track: mssql
kind: recipe
doc: quiz
slug: job-queue
part: 2
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: job queue

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `READPAST` do?

<details><summary>Answer</summary>

Skips locked rows. → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 Why `UPDLOCK`?

<details><summary>Answer</summary>

It reserves the row for modification. → [Minimal solution](basics.en.md)

</details>

## 3. 🟢 What does `OUTPUT inserted.*` return?

<details><summary>Answer</summary>

The new values of changed rows. → [Minimal solution](basics.en.md)

</details>

## 4. 🟢 Find the bug: `SELECT` a job, then a separate `UPDATE` without locks.

<details><summary>Answer</summary>

Two workers may take one job. → [Minimal solution](basics.en.md)

</details>

## 5. 🟡 What is a lease?

<details><summary>Answer</summary>

Ownership until `locked_until`. → [Production](advanced.en.md)

</details>

## 6. 🟡 The delivery guarantee?

<details><summary>Answer</summary>

At least once. → [Production](advanced.en.md)

</details>

## 7. 🟡 Why check `attempts` on completion?

<details><summary>Answer</summary>

To make sure the job is still ours. → [Production](advanced.en.md)

</details>

## 8. 🔴 Is it strictly FIFO?

<details><summary>Answer</summary>

No. → [Scale](expert.en.md)

</details>

## 9. 🔴 A table's advantage over a broker?

<details><summary>Answer</summary>

Atomicity with the data change. → [Scale](expert.en.md)

</details>

## 10. 🔴 Open question: the queue grows faster than processing. What do you do?

<details><summary>Key points of a good answer</summary>

Measure, add workers, check the index and locks, limit input, consider a broker.

→ [Scale](expert.en.md)

</details>
