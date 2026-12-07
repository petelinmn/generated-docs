---
title: "Consumer with retries and a dead-letter topic"
lang: en
track: kafka
kind: recipe
doc: overview
slug: consumer-with-retries
part: 2
levels: [1, 2, 3, 4]
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Consumer with retries and a dead-letter topic

🌐 [Русский](overview.ru.md) · **English**

> Handling failures without stalling a partition or losing messages: retries, delayed topics and a dead-letter topic.

## In short

Errors are either transient (retry) or permanent (set aside). In-place retries keep ordering but stall the partition; retry topics free it at the price of ordering. Whatever fails goes to a dead-letter topic with the reason and source coordinates, and only then is the offset committed. The examples ran on Kafka 4.3.1.

## Key ideas

- Write to the DLT first, then commit the offset.
- Do not retry permanent errors.
- Retry with growing delays and a limit.
- Redelivery happens, so the handler must be idempotent.
- A DLT nobody watches or processes is a bin.

## Minimal example

```python
outcome, attempt = process(msg)
if outcome != "ok":
    send("orders.dlt", msg.value(), headers={"error": outcome})
consumer.commit(message=msg, asynchronous=False)
```

## When to use and when not

| Requirement | Strategy |
|---|---|
| Strict per-key ordering | retry in place; on a permanent error stop and investigate |
| Order does not matter, failures are transient | delayed retry topics |
| Queue-like work wanting built-in redelivery | a queue broker, or share groups |
| A whole dependency is down | pause consumption instead of pouring everything into the DLT |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | classifying errors, in-place retries and a DLT |
| [2. Advanced theory](advanced.en.md) | delayed retry topics, headers, idempotency and replaying the DLT |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka consumer-with-retries level 5` |
| 6. Tests | not created yet — `/learn kafka consumer-with-retries level 6` |

## Related materials

- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.en.md)
- [RabbitMQ: task queue with retries](../../../rabbitmq/recipes/task-queue-with-retries/overview.en.md)
- [System design: retries and timeouts](../../../system-design/modules/09-reliability-patterns/overview.en.md)
