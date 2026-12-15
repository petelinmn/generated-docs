---
title: "Exercises: distributed transactions"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
status: draft
updated: 2026-12-15
---

# Exercises: distributed transactions

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Voting with a refusal

Add a participant to the 2PC model that does not answer (a timeout) and show that the decision is "abort".

<details><summary>Hint</summary>

No answer counts as a "no" vote.

</details>

<details><summary>Solution</summary>

`prepare()` of such a participant raises `TimeoutError`; the coordinator catches the exception and counts a "no" vote — the decision is `ABORTED`, all participants abort.

</details>

## 2. Coordinator recovery

Add a decision log to the coordinator. Show how after a restart it finishes the transaction if the decision was recorded and aborts if not.

<details><summary>Hint</summary>

Write the decision before sending.

</details>

<details><summary>Solution</summary>

No record → send `ABORTED` to all (presumed abort); a record exists → send the recorded decision to all participants in `PREPARED`.

</details>

## 3. A transfer via a saga

Implement a transfer between accounts in two shards as a saga: debit, credit, compensations. What do others see between the steps?

<details><summary>Hint</summary>

The compensation of a debit is a credit back.

</details>

<details><summary>Solution</summary>

Between the steps money is "in flight": debited but not credited; an "in progress" status or a check on reading is needed.

</details>

## 4. Your own `PREPARE`

Repeat the experiment: prepare a transaction in `psql`, find it in `pg_prepared_xacts`, finish it with `ROLLBACK PREPARED`. What is needed to run it?

<details><summary>Hint</summary>

The `max_prepared_transactions` parameter and a server restart.

</details>

<details><summary>Solution</summary>

Set `max_prepared_transactions` > 0 and restart; then `BEGIN; …; PREPARE TRANSACTION 'x'; SELECT * FROM pg_prepared_xacts; ROLLBACK PREPARED 'x';`.

</details>
