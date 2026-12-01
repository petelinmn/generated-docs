---
title: "RPC over RabbitMQ"
lang: en
track: rabbitmq
kind: recipe
doc: overview
slug: rpc
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,rpc,correlation-id,direct-reply-to,timeout]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# RPC over RabbitMQ

🌐 [Русский](overview.ru.md) · **English**

> Request and reply through a broker: a request queue, a reply address and a correlation id.

## Key ideas

- `reply_to` tells the server where to answer, `correlation_id` links the answer to the request.
- Direct reply-to removes the need to declare a reply queue.
- A client timeout is mandatory.
- Return errors explicitly, not by silence.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | server and client |
| [2. Advanced theory](advanced.en.md) | timeouts, errors, idempotency |
| [3. Expert theory](expert.en.md) | alternatives, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rabbitmq rpc level 5` |
| 6. Tests | not created yet — `/learn rabbitmq rpc level 6` |

## Related materials

- [04 · Messaging patterns](../../modules/04-messaging-patterns/overview.en.md)
- [System design: API design](../../../system-design/modules/05-api-design/overview.en.md)
