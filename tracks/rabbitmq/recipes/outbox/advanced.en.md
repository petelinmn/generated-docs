---
title: "Outbox: production"
lang: en
track: rabbitmq
kind: recipe
doc: advanced
slug: outbox
part: 2
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Outbox: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Several relays

So that two instances do not take the same rows, claim them with a lock that skips busy ones: `FOR UPDATE SKIP LOCKED` in PostgreSQL, `UPDLOCK, READPAST` in SQL Server. This reduces duplicates but does not remove the need for an idempotent receiver.

## Ordering

A single relay reading by `id` publishes in order, but commit order may differ from id order, and several relays do not preserve order. If order matters for one object, add a version number and check it in the receiver.

## Deduplication in the receiver

In the example the set lives in memory. In a real system processed `message_id` values are written to the receiver's database **in the same transaction** as the effect, with a unique constraint.

## Operations

- delete or archive sent rows, or the table grows;
- an index on unsent rows;
- a metric: the age of the oldest unsent record;
- on `UnroutableError` and `NackError` do not mark the row, report to monitoring.
