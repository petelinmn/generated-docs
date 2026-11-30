---
title: "Notification service: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: notification-service
part: 2
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Notification service: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Exactly once cannot be guaranteed

If the provider accepted a message and the reply was lost, you do not know the outcome. Retrying duplicates, not retrying loses. Pass your own idempotency key to the provider if it supports one, and decide which is worse for that message type.

## Failures

| Failure | Response |
|---|---|
| provider down | [circuit breaker](../../modules/09-reliability-patterns/overview.en.md), a second provider, hold in the queue |
| a worker dies mid-send | the message returns to the queue: idempotency needed |
| a poison message | cap attempts, dead letters, manual review |
| a send to everyone | throttle to provider limits, spread over time |
| a stale notification | time to live: do not send a login code an hour later |

## What to measure

Time from intake to hand-off per priority, error rate per provider, queue depth and age, dead letter size.

## Gotchas

- Quiet hours belong to the user's time zone; the example uses UTC.
- An in-memory limit counter fails across instances: use a shared one, see the [rate limiter](../distributed-rate-limiter/overview.en.md).
- Identical retry delays across clients create waves: add jitter.

## Interview questions

**1. Why `202`?**

<details><summary>Answer</summary>

Processing is asynchronous: accepted, outcome unknown.

</details>

**2. How do you avoid duplicates?**

<details><summary>Answer</summary>

An idempotency key at intake, a unique index, idempotent workers; no full guarantee with an external provider.

</details>

**3. What is a dead letter queue?**

<details><summary>Answer</summary>

A place for messages that could not be processed, so they do not block others.

</details>

**4. How do you protect urgent messages?**

<details><summary>Answer</summary>

Separate queues and dedicated workers, without starving the rest.

</details>

## Related materials

- [Kafka delivery semantics](../../../kafka/modules/05-delivery-semantics/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)

## Sources

- [Competing Consumers](https://learn.microsoft.com/azure/architecture/patterns/competing-consumers)
- [Circuit Breaker](https://learn.microsoft.com/azure/architecture/patterns/circuit-breaker)
