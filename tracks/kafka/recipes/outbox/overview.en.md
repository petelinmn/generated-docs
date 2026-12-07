---
title: "Transactional outbox"
lang: en
track: kafka
kind: recipe
doc: overview
slug: outbox
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-07
---

# Transactional outbox

🌐 [Русский](overview.ru.md) · **English**

> Changing data in a database and publishing an event so that neither happens without the other.

## In short

Writing to a database and to Kafka atomically is impossible: they are two systems. The outbox solves it: the event is saved into a table by the same transaction as the change, and a separate relay moves rows to Kafka with retries. Delivery becomes at-least-once, so the consumer filters duplicates by event id. The examples ran with SQLite and Kafka 4.3.1.

## Key ideas

- Do not publish an event straight from a business transaction.
- The event and the change share one database transaction.
- The relay may resend: an `event-id` is needed.
- The message key is the entity id.
- The outbox must be purged and monitored.

## Minimal example

```python
with db:
    db.execute("INSERT INTO orders VALUES (?, ?)", (order_id, total))
    db.execute("INSERT INTO outbox (event_id, topic, key, payload) VALUES (?, ?, ?, ?)", event)
```

## When to use and when not

| Situation | Solution |
|---|---|
| The event must match the data | an outbox |
| Losing a rare event is acceptable (a metric, a log) | send directly after the commit |
| Many tables and high load | an outbox with CDC (Debezium) |
| All logic is Kafka → Kafka | Kafka transactions, no outbox |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the dual write problem, the outbox table and the relay |
| [2. Advanced theory](advanced.en.md) | ordering, several relays, an idempotent consumer and cleanup |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka outbox level 5` |
| 6. Tests | not created yet — `/learn kafka outbox level 6` |

## Related materials

- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [08 · Kafka Connect](../../modules/08-kafka-connect/overview.en.md)
- [Exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)
- [RabbitMQ: outbox](../../../rabbitmq/recipes/outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)
