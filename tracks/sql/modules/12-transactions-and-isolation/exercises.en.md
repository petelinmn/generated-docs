---
title: "Exercises: transactions and isolation"
lang: en
track: sql
kind: module
doc: exercises
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
status: draft
updated: 2026-12-15
---

# Exercises: transactions and isolation

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Money transfer

Write a 30 transfer from Ann to Bob so that nothing changes when funds are insufficient.

<details><summary>Hint</summary>

Transaction + `CHECK`.

</details>

<details><summary>Solution</summary>

`BEGIN; UPDATE acc SET balance = balance - 30 WHERE id = 1; UPDATE acc SET balance = balance + 30 WHERE id = 2; COMMIT;` — `CHECK (balance >= 0)` aborts the whole transaction on insufficient funds.

</details>

## 2. A counter without losses

Two clients increment a counter concurrently. How to avoid a lost update?

<details><summary>Hint</summary>

An atomic expression.

</details>

<details><summary>Solution</summary>

`UPDATE counters SET n = n + 1 WHERE id = 1;` instead of reading and writing from the application.

</details>

## 3. A job queue

Several workers each take one unprocessed job without waiting for each other.

<details><summary>Hint</summary>

`FOR UPDATE SKIP LOCKED LIMIT 1`.

</details>

<details><summary>Solution</summary>

`WITH j AS (SELECT id FROM jobs WHERE status='new' ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED) UPDATE jobs SET status='run' FROM j WHERE jobs.id = j.id RETURNING jobs.*;`

</details>

## 4. On-call doctors

How to guarantee at least one doctor stays on call with concurrent departures?

<details><summary>Hint</summary>

`SERIALIZABLE` with retry or locking a shared row.

</details>

<details><summary>Solution</summary>

`BEGIN ISOLATION LEVEL SERIALIZABLE; ...; COMMIT;` and retry on SQLSTATE `40001`; or `SELECT ... FOR UPDATE` over all on-call doctors before the check.

</details>
