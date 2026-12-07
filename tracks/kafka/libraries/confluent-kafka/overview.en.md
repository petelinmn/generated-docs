---
title: "confluent-kafka"
lang: en
track: kafka
kind: library
doc: overview
slug: confluent-kafka
part: 2
levels: [1, 2, 3, 4]
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-07
---

# confluent-kafka

🌐 [Русский](overview.ru.md) · **English**

> The Apache Kafka client for Python built on the C library librdkafka: producer, consumer, administration and transactions.

## In short

The client is asynchronous inside: `produce` puts a message into a local queue and the outcome arrives in a callback that runs only when you call `poll` or `flush`. Settings are named as in librdkafka and their defaults differ from the Java client. The examples ran with confluent-kafka 2.16.2 on Kafka 4.3.1.

## Key ideas

- One producer per process; one consumer per thread.
- Without `flush` before exit messages are lost.
- Check errors in the delivery callback and in `msg.error()`.
- Idempotence is off by default.
- Key partitioning differs from Java.

## Minimal example

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092", "enable.idempotence": True})
producer.produce("payments", key="ann", value="10", on_delivery=lambda err, msg: err and print(err))
producer.flush()
```

## When to use and when not

| Situation | Choice |
|---|---|
| Performance, transactions, Confluent support | confluent-kafka |
| No binary packages allowed | a pure Python client (`kafka-python`) |
| A fully asyncio application | `AIOProducer`/`AIOConsumer`, or `aiokafka` |
| A script for a couple of messages | the console tools |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the producer, consumer and admin client |
| [2. Advanced theory](advanced.en.md) | delivery reports, queue overflow, committing offsets, rebalancing and errors |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka confluent-kafka level 5` |
| 6. Tests | not created yet — `/learn kafka confluent-kafka level 6` |

## Related materials

- [02 · Producers](../../modules/02-producers/overview.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [Kafka CLI](../../tools/kafka-cli/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md)
