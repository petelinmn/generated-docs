---
title: "Transactional outbox"
lang: en
track: rabbitmq
kind: recipe
doc: overview
slug: outbox
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Transactional outbox

🌐 [Русский](overview.ru.md) · **English**

> An event is written to the database in the same transaction as the data, and a separate process publishes it to the broker.

## Key ideas

- You cannot atomically write to a database and publish to a broker: an intermediary, the outbox table, is needed.
- A record is marked sent only after the broker confirms.
- Delivery becomes "at least once".
- The receiver filters repeats by `message_id`.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | schema, relay, receiver |
| [2. Advanced theory](advanced.en.md) | parallel relays, ordering, cleanup |
| [3. Expert theory](expert.en.md) | alternatives, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rabbitmq outbox level 5` |
| 6. Tests | not created yet — `/learn rabbitmq outbox level 6` |

## Related materials

- [05 · Reliability](../../modules/05-reliability/overview.en.md)
- [Outbox in PostgreSQL](../../../postgresql/recipes/outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)
