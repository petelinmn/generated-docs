---
title: "Exercises: transactions and ACID"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 06-transactions-and-acid
part: 2
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
status: draft
updated: 2026-12-28
---

# Exercises: transactions and ACID

🌐 [Русский](exercises.ru.md) · **English**

Analysis and database tasks; answers are under spoilers.

## 1. Your own write skew

Describe a write skew schedule for the invariant "at least one doctor on call". Prove with the precedence graph that it is not serializable.

<details><summary>Hint</summary>

Both transactions read both doctors, then each takes its own doctor off call.

</details>

<details><summary>Solution</summary>

The schedule `r1(a) r1(b) r2(a) r2(b) w1(a) w2(b)` gives a cycle: `T1` reads `b`, which `T2` writes (`T1→T2`), and vice versa.

</details>

## 2. Rolling back part of the work

Write a transaction that inserts three rows where the second insert can be rolled back without losing the first and the third.

<details><summary>Hint</summary>

You need `SAVEPOINT` and `ROLLBACK TO`.

</details>

<details><summary>Solution</summary>

`BEGIN; INSERT …1; SAVEPOINT s; INSERT …2; ROLLBACK TO s; INSERT …3; COMMIT;` — after `ROLLBACK TO` the transaction continues.

</details>

## 3. Non-repeatable read

Reproduce a non-repeatable read in two PostgreSQL sessions at `READ COMMITTED` and show it is gone at `REPEATABLE READ`.

<details><summary>Hint</summary>

S1 reads a row twice; between the reads S2 updates and commits.

</details>

<details><summary>Solution</summary>

At `READ COMMITTED` S1's second read shows the new value (a new snapshot per command), at `REPEATABLE READ` the old one (one snapshot).

</details>

## 4. Transaction retry

Design the pause between retries of a transaction: exponential, with random jitter. Explain why the jitter is needed.

<details><summary>Hint</summary>

A delay `base · 2^attempt` plus a random addition.

</details>

<details><summary>Solution</summary>

A delay with jitter keeps conflicting transactions from retrying in lockstep and colliding again.

</details>
