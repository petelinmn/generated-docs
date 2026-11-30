---
title: "Quiz: outbox"
lang: en
track: postgresql
kind: recipe
doc: quiz
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: outbox

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [production](advanced.en.md) · 🔴 [scale](expert.en.md).

## 1. 🟢 Where is the event stored?

- A) Only in the broker
- B) In a table in the same transaction
- C) In the application log
- D) In a cache

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 The transaction rolled back. The event

- A) Is sent
- B) Does not exist
- C) Stays in the outbox
- D) Is duplicated

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 3. 🟡 The delivery guarantee

- A) At most once
- B) At least once
- C) Exactly once automatically
- D) None

<details><summary>Answer</summary>

**B.** → [Production](advanced.en.md)

</details>

## 4. 🟡 What does `SKIP LOCKED` do?

- A) Skips locked rows
- B) Turns locks off
- C) Global ordering
- D) Deletes rows

<details><summary>Answer</summary>

**A.** → [Production](advanced.en.md)

</details>

## 5. 🟡 How do you make the consumer idempotent?

<details><summary>Answer</summary>

Store processed `event_id` values under a primary key, in the same transaction as the effect. → [Production](advanced.en.md)

</details>

## 6. 🔴 Find the bug: the relay reads `WHERE id > :last_id`.

<details><summary>Answer</summary>

Rows with a lower `id` that commit late are skipped. → [Scale](expert.en.md)

</details>

## 7. 🔴 Is `NOTIFY` enough without polling?

- A) Yes
- B) No: notifications are not kept for disconnected listeners
- C) Yes under `SERIALIZABLE`
- D) Only on a replica

<details><summary>Answer</summary>

**B.** → [Scale](expert.en.md)

</details>
