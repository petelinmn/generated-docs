---
title: "Exercises: locking and isolation"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
status: draft
updated: 2026-12-15
---

# Exercises: locking and isolation

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Lock order

Write a transfer function between two accounts so that a deadlock is impossible for transfers in both directions.

<details><summary>Hint</summary>

Lock the rows in ascending `id` order.

</details>

<details><summary>Solution</summary>

`SELECT … WHERE id IN (a, b) ORDER BY id FOR UPDATE`, then two `UPDATE`s: both transactions take the rows in the same order, so a cycle is impossible.

</details>

## 2. Your own job queue

Implement a `jobs` table and a "take the next job and mark it done" query for several parallel workers.

<details><summary>Hint</summary>

`UPDATE … WHERE id = (SELECT … FOR UPDATE SKIP LOCKED LIMIT 1) RETURNING id`.

</details>

<details><summary>Solution</summary>

`UPDATE jobs SET done = true WHERE id = (SELECT id FROM jobs WHERE NOT done ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED) RETURNING id;` — each worker gets its own job without waiting.

</details>

## 3. Optimistic locking

Add a `version` column and write an update that fails explicitly: 0 affected rows means a conflict.

<details><summary>Hint</summary>

The condition `WHERE id = ? AND version = ?` and `SET version = version + 1`.

</details>

<details><summary>Solution</summary>

`UPDATE t SET v = ?, version = version + 1 WHERE id = ? AND version = ?`; if `rowcount = 0`, read again and retry.

</details>

## 4. Model: lock upgrade

In the `LockManager` model two transactions first take S on `x`, then both request X. What happens and what is it called?

<details><summary>Hint</summary>

Each waits for the other to release S.

</details>

<details><summary>Solution</summary>

Each waits for the other: `find_deadlock` returns a cycle. This is a deadlock from a lock upgrade; it can be avoided by taking X at once (`FOR UPDATE`).

</details>
