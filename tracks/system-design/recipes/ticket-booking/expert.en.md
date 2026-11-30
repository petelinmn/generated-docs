---
title: "Ticket booking: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Ticket booking: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Payment and the hold

The dangerous moment: money taken but the hold expired. Options: a hold longer than the payment timeout; extend it when payment starts; authorize, confirm the seat, only then capture. In every case an automatic refund is needed.

## Scale

Events are independent: shard by `event_id`. One hot venue does not split that easily: a queue, splitting into sectors and a remaining counter for unseated tickets help.

## Failures

| Failure | Response |
|---|---|
| service dies after a hold | the hold expires by itself |
| payment succeeded, confirm failed | retry confirm idempotently or refund |
| stale seat map | `409` on hold, refresh the map |
| the queue is lost | ordering becomes unfair: persist the queue |

## Interview questions

**1. How do you rule out double selling?**

<details><summary>Answer</summary>

An atomic conditional update or a row lock; a unique constraint.

</details>

**2. Why does a hold expire?**

<details><summary>Answer</summary>

Abandoned carts must not block seats.

</details>

**3. Optimistic or pessimistic locking for a blockbuster sale?**

<details><summary>Answer</summary>

Under heavy contention optimistic retries are costly; limiting the incoming flow helps.

</details>

**4. How do you resist bots?**

<details><summary>Answer</summary>

Per-user limits, checks when joining the queue, a cap on seats.

</details>

## Related materials

- [Payment system](../payment-system/overview.en.md)
- [Rate limiter](../distributed-rate-limiter/overview.en.md)

## Sources

- [Throttling pattern](https://learn.microsoft.com/azure/architecture/patterns/throttling)
