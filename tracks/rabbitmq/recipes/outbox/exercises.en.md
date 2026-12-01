---
title: "Exercises: outbox"
lang: en
track: rabbitmq
kind: recipe
doc: exercises
slug: outbox
part: 2
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Exercises: outbox

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Several orders

**Task:** create five orders and publish them.

<details><summary>Solution</summary>

Call `create_order` five times before `relay`; the relay returns the number of rows sent.

</details>

## 2. 🟡 Rollback

**Task:** make sure an error inside the transaction leaves neither an order nor an event.

<details><summary>Solution</summary>

Raise inside the `with db:` block after both inserts and check `SELECT COUNT(*)` in both tables — zeros.

</details>

## 3. 🟡 Inbox

**Task:** replace the set with a table.

<details><summary>Solution</summary>

A table `inbox(message_id TEXT PRIMARY KEY)`; `INSERT` in one transaction, `sqlite3.IntegrityError` means a duplicate, then `basic_ack`.

</details>

## 4. 🔴 Cleanup

**Task:** delete sent rows in batches.

<details><summary>Solution</summary>

`DELETE FROM outbox WHERE id IN (SELECT id FROM outbox WHERE sent = 1 ORDER BY id LIMIT 1000)` on a schedule.

</details>
