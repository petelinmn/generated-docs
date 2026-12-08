---
title: "Transactional outbox"
lang: en
track: postgresql
kind: recipe
doc: overview
slug: outbox
part: 3
levels: [1, 2, 3, 4]
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-01
---

# Transactional outbox

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The outbox publishes events reliably: the event is written to a table in the same transaction as the data, and a relay sends it to the broker.

## Key ideas

- No dual write.
- `FOR UPDATE SKIP LOCKED` for several workers.
- At-least-once delivery and an idempotent consumer.
- The order of `id` is not the commit order.

## Minimal example

```sql
BEGIN;
INSERT INTO orders (total) VALUES (10);
INSERT INTO outbox (topic, payload) VALUES ('order.created', '{"total": 10}');
COMMIT;
```

## When to use and when not

- ✅ A data change must produce an event without loss.
- ❌ Losing an event is acceptable and sending after commit is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | the table and the transaction |
| [2. Production](advanced.en.md) | the relay and idempotency |
| [3. Scale](expert.en.md) | ordering, alternatives, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql outbox level 5` |
| 6. Tests | not created yet — `/learn postgresql outbox level 6` |

## Related materials

- Prerequisites: [transactions](../../modules/06-transactions/overview.en.md)
- The same idea in other tracks: [distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md), [Kafka delivery](../../../kafka/modules/05-delivery-semantics/overview.en.md)
- [Recipe: outbox with RabbitMQ](../../../rabbitmq/recipes/outbox/overview.en.md)
- Receiving events and PostgreSQL data in ClickHouse: [Integrations](../../../clickhouse/modules/13-integrations/overview.en.md)
