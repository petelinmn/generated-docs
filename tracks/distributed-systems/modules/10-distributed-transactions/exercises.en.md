---
title: "Exercises: distributed transactions"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
status: draft
updated: 2026-12-28
---

# Exercises: distributed transactions

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. Abort by a vote

Show that one "no" vote aborts everyone even if the rest are prepared.

<details><summary>Hint</summary>

Recall the coordinator's decision rule.

</details>

<details><summary>Solution</summary>

The coordinator decides abort, all states are `aborted`: a commit needs a "yes" from everyone.

</details>

## 2. A participant timeout

Give a participant a timeout: after it, in `prepared`, it asks its peers. When can it decide?

<details><summary>Hint</summary>

Recall the termination protocol: asking peers.

</details>

<details><summary>Solution</summary>

Only if someone is `committed`/`aborted`/`init`; if all are `prepared` — blocking.

</details>

## 3. A saga with two failures

A compensation can fail too; how to handle it?

<details><summary>Hint</summary>

Retry the compensation.

</details>

<details><summary>Solution</summary>

Compensations are idempotent and retried until success; the saga log is stored durably.

</details>

## 4. Inbox

Design a table of processed ids for the consumer in the same transaction as the effect.

<details><summary>Hint</summary>

Check the key first, then apply.

</details>

<details><summary>Solution</summary>

A repeated message with the same id is skipped: the effect happens once, even on a failure after applying.

</details>
