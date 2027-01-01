---
title: "Sagas and consistency"
lang: en
track: microservices
kind: module
doc: overview
slug: 07-sagas-and-consistency
part: 2
levels: [1, 2, 3, 4]
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Sagas and consistency

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An operation that changes data in several services cannot be one transaction. A saga splits it into local transactions with compensating actions: when a step fails, the completed steps are undone in reverse order. Choreography builds a saga on events with no centre, orchestration on a coordinator. A transactional outbox guarantees that an event is not lost between the database write and publication; idempotent consumers absorb duplicates.

## Key ideas

- A saga is a sequence of local transactions; a failed step triggers compensations of the completed steps.
- A compensation is a new business action (cancel, refund), not a rollback: intermediate states are visible.
- Choreography: services react to each other's events; orchestration: a coordinator drives the steps.
- A dual write (database and broker) loses events; a transactional outbox writes the event in the same transaction.
- Publishing from the outbox gives "at least once": the consumer must be idempotent (inbox).
- Two-phase commit between services is rarely used: it blocks and tolerates failures badly.
- Sagas give eventual consistency, not isolation: semantic countermeasures are needed.

## Minimal example

An order of three steps in which the third is declined. Only completed steps are compensated, in reverse order.

```mermaid
sequenceDiagram
    participant O as Saga orchestrator
    participant S as Stock
    participant Z as Orders
    participant P as Payment
    O->>S: reserve the item
    S-->>O: done (stock 5 → 4)
    O->>Z: create the order
    Z-->>O: created
    O->>P: charge
    P-->>O: card declined
    O->>Z: compensation: cancel the order
    O->>S: compensation: release the reservation
    Note over S,P: stock 5, order cancelled, not paid
```


## When to use and when not

- ✅ An operation touches several services and each step can be undone by an action.
- ✅ Events must be published reliably after a data change: outbox.
- ❌ If the operation must be strictly atomic and isolated: keep it in one service.
- ❌ Two-phase commit for ordinary microservices: locks and dependence on the coordinator.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a saga with compensations, outbox and idempotency step by step |
| [2. Advanced](advanced.en.md) | choreography and orchestration, inbox, isolation, stuck sagas |
| [3. Expert](expert.en.md) | compensation failures, semantic locks, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: resilience](../06-resilience/overview.en.md)
- Next module: [08 · Event-driven architecture](../08-event-driven/overview.en.md)
- [Distributed transactions in system design](../../../system-design/modules/10-distributed-transactions/overview.en.md)
- [Distributed transactions (theory)](../../../distributed-systems/modules/10-distributed-transactions/overview.en.md)
- [Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [06 · Sagas (Go microservices)](../../../go-microservices/modules/06-sagas/overview.en.md)
