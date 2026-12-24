---
title: "Sagas and consistency: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Sagas and consistency: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood: why a saga is not a transaction

An ACID transaction gives four properties: atomicity, consistency, isolation and durability. A saga keeps atomicity in the sense of "all or compensated" and the durability of local transactions, but loses **isolation**: intermediate states are visible to others. Consistency is eventual, not instant. This is not an implementation flaw but a property of the model, so part of the protection moves into business logic: statuses, semantic locks, version checks.

## Reference

| Concept | Meaning |
|---|---|
| local transaction | an ACID operation inside one service |
| compensating transaction | an action that undoes the result of a step |
| pivot transaction | after it the saga must complete forward |
| retryable transaction | idempotent, repeated until it succeeds |
| orchestrator | the component that drives the steps |
| choreography | coordination by events with no centre |
| outbox / inbox | tables for reliable sending and deduplication |
| semantic lock | a status signalling an unfinished operation |

## Gotchas

### A compensation that cannot be performed

An email was sent, money was transferred to an external account, goods were shipped: there is no undo. Such steps go last, and where needed "reverse" business actions are introduced (an apology email, a refund).

### The compensation itself fails

If a compensation fails, the saga stays in an inconsistent state. Compensations are idempotent and retried, and on a long failure the operator is notified.

### Duplicate commands and events

The broker delivers "at least once", so any saga command can arrive twice. Idempotency is needed at every step.

### Event order

A cancellation event can arrive before the creation event (different partitions, delays). The handler must either postpone, check the version, or store the intent.

### An outbox without cleanup

The `outbox` table grows; sent records must be deleted, otherwise the relay scans ever more rows.

### The relay as a bottleneck

One process publishes everything sequentially. Scaling: several relays split by key, or reading the transaction log (CDC) instead of polling the table.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| saga with orchestration | process visibility | an orchestrator component |
| saga with choreography | loose coupling | hard to trace, event cycles |
| 2PC | atomicity and isolation | locks, a single point of failure |
| one operation in one service | simplest | requires revisiting boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)) |
| eventual consistency without a saga | maximum independence | only fits if errors are harmless |

The trade-off: **consistency versus independence and availability**. The cheapest way is not to cut what must be atomic.

## Interview questions

## Saga review checklist

1. Every saga step has a compensation (or a justified reason for none).
2. Compensations are idempotent and can be repeated until they succeed.
3. Events are published through a transactional outbox, not a dual write.
4. Consumers are idempotent (inbox or idempotency keys).
5. Intermediate states (reservation, awaiting payment) are visible and safe for the user.
6. There are timeouts and handling for stuck sagas.
7. The choice of orchestration or choreography is justified by the number of steps and participants.

## Interview questions

<details><summary>1. What is a saga and how does it differ from a distributed transaction?</summary>

A sequence of local transactions with compensations on failure. Unlike 2PC it holds no locks and needs no coordinator that blocks participants, but it gives no isolation: intermediate states are visible.

</details>

<details><summary>2. What is a compensation and how does it differ from a rollback?</summary>

It is a new business action that undoes the result of a step (refund, cancellation, releasing a reservation). A transaction rollback erases changes; a compensation leaves history and visible intermediate states.

</details>

<details><summary>3. How does choreography differ from orchestration?</summary>

In choreography services react to events with no centre: loose coupling, but the process is hard to see. In orchestration a coordinator drives the steps: the process is visible, but there is an extra component.

</details>

<details><summary>4. What is a transactional outbox and which problem does it solve?</summary>

The event is written to a table in the same transaction as the data change; a separate process publishes it. It solves the dual-write problem: the change is saved while the event is lost.

</details>

<details><summary>5. Why must an event consumer be idempotent even with an outbox?</summary>

The relay publishes "at least once": after a crash before marking, it sends the event again. An idempotent consumer (inbox) absorbs duplicates.

</details>

<details><summary>6. Why are pivot and retryable steps needed?</summary>

The pivot is the point of no return (charging money). After it all steps are retryable and idempotent so the saga reaches the end. Non-undoable steps go after the compensatable ones.

</details>

<details><summary>7. Which anomalies are possible in a saga and how to avoid them?</summary>

Lost updates, dirty and non-repeatable reads, because there is no isolation. Semantic locks (a PENDING status), versions and commutative operations help.

</details>

<details><summary>8. Why is two-phase commit rarely used between microservices?</summary>

Participants hold locks during polling, the coordinator is a single point of failure, and the protocol tolerates network failures badly and lowers availability.

</details>

<details><summary>9. Gotcha: a compensation failed. What to do?</summary>

Retry it (it is idempotent), and on a long failure notify the operator. The saga stays in a visible "hanging" state instead of being lost.

</details>

<details><summary>10. Gotcha: is "publish the event, then write to the database" safer than the reverse?</summary>

No: if the database write fails, the event has already gone out and reports something that did not happen. The reliable option is an outbox in one transaction.

</details>

## Related materials

- [Previous module: resilience](../06-resilience/overview.en.md)
- Next module: [08 · Event-driven architecture](../08-event-driven/overview.en.md)
- [Distributed transactions in system design](../../../system-design/modules/10-distributed-transactions/overview.en.md)
- [Distributed transactions (theory)](../../../distributed-systems/modules/10-distributed-transactions/overview.en.md)
- [Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md)

## Sources

- [Microservices.io. Saga](https://microservices.io/patterns/data/saga.html)
- [Microservices.io. Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
- [Microsoft. Saga distributed transactions pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [Garcia-Molina, Salem. Sagas (1987)](https://www.cs.cornell.edu/andru/cs711/2002fa/reading/sagas.pdf)
