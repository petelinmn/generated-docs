---
title: "Exactly-once pipeline"
lang: en
track: kafka
kind: recipe
doc: overview
slug: exactly-once-pipeline
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Exactly-once pipeline

🌐 [Русский](overview.ru.md) · **English**

> Reading from a topic, processing and writing to another so that a crash yields neither losses nor duplicates in the result.

## In short

Results and input offsets are written in one transaction: either both become visible or neither. Result readers use `read_committed`, and `transactional.id` fences stale instances. The guarantee holds only inside Kafka. The examples ran on Kafka 4.3.1 with a single broker.

## Key ideas

- Offsets are committed by the producer inside the transaction, not by the consumer.
- Auto-commit is off.
- Readers must be `read_committed`.
- After an abort the consumer has to be rewound.
- External effects need their own idempotency.

## Minimal example

```python
producer.begin_transaction()
producer.produce("ledger", value=result)
producer.send_offsets_to_transaction(consumer.position(consumer.assignment()), consumer.consumer_group_metadata())
producer.commit_transaction()
```

## When to use and when not

| Situation | Solution |
|---|---|
| Kafka → Kafka transformation, duplicates unacceptable | transactions, as here |
| Duplicates tolerable or filtered downstream | at-least-once: simpler and faster |
| The sink is a database | idempotent writes, or offsets in the same database transaction |
| Aggregations and state | Kafka Streams with `exactly_once_v2` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | one transaction for results and offsets, a crash with no duplicates |
| [2. Advanced theory](advanced.en.md) | transaction errors, zombie instances, batches and scaling |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka exactly-once-pipeline level 5` |
| 6. Tests | not created yet — `/learn kafka exactly-once-pipeline level 6` |

## Related materials

- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [12 · Stream processing](../../modules/12-stream-processing/overview.en.md)
- [Consumer with retries and DLT](../../recipes/consumer-with-retries/overview.en.md)
- [Transactional outbox](../outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)
