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
updated: 2026-12-25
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

## A mass campaign

A request "to all 10 million users" is not turned into 10 million inserts within one HTTP call:

1. Accept a campaign: audience, template, send window.
2. A background job reads recipients in keyset portions and enqueues tasks, remembering its position.
3. The task key is `(campaign_id, user_id)`: restarting a portion creates no duplicates.
4. Provider limits set the pace: at 500 emails per second, 10 million emails take 20,000 seconds, more than five hours.
5. The campaign can be paused and cancelled: the state is checked before each portion.

Send a small share first and watch bounces and complaints: a template mistake must not reach everyone.

## Several providers

| Scheme | Advantage | Drawback |
|---|---|---|
| primary and backup | simple | the backup is not "warmed up" and may reject a sudden flow |
| traffic split by shares | both are constantly verified | two integrations and different statuses |
| choice by country or type | price and deliverability | the routing table needs maintenance |

Switching to the backup after a timeout may produce a duplicate: the first provider may have accepted the message. For a login code that is tolerable; for a message about money taken it confuses the user.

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

**5. What should be logged about a login code?**

<details><summary>Answer</summary>

The notification identifier, channel and status. Not the code itself, the full number or address.

</details>

**6. A user unsubscribed while the campaign is already queued. Send it?**

<details><summary>Answer</summary>

No: preferences are checked right before sending, not only at enqueueing.

</details>

**7. The campaign queue has been growing for hours. What do you do?**

<details><summary>Answer</summary>

Compare the arrival rate with the provider's throughput. More workers will not help if its limit is reached; a send window and cancelling stale messages are needed.

</details>

**8. A trick: does a unique key at intake prevent a duplicate email?**

<details><summary>Answer</summary>

Only against a repeated request from a service. A worker that dies after calling the provider and before acknowledging the queue sends again.

</details>

**9. Why limit how many codes can be requested for a number?**

<details><summary>Answer</summary>

Otherwise the login form is used to flood someone's phone and spend your money (SMS pumping).

</details>

**10. How is the service tested without real sends?**

<details><summary>Answer</summary>

The provider behind an interface with a fake, controlled time and the provider's test mode; in a test environment, a list of allowed recipients.

</details>

## Code review checklist

- [ ] Intake saves the idempotency key and the task atomically.
- [ ] Only transient errors are retried, with a limit, a pause and jitter.
- [ ] A message has a lifetime; preferences are checked before sending.
- [ ] Urgent and mass messages share neither queue nor workers.
- [ ] Time is computed in the user's zone and comes from `TimeProvider`.
- [ ] Codes and personal data do not reach logs or dead letters in the clear.

## Related materials

- [Kafka delivery semantics](../../../kafka/modules/05-delivery-semantics/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)

## Sources

- [Competing Consumers](https://learn.microsoft.com/azure/architecture/patterns/competing-consumers)
- [Circuit Breaker](https://learn.microsoft.com/azure/architecture/patterns/circuit-breaker)
