---
title: "Sagas and consistency: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Sagas and consistency: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): saga, compensations, choreography and orchestration, outbox.

## What a saga does without isolation

A saga does not isolate intermediate states: a parallel operation can see a reservation without payment. Typical anomalies: lost updates (two sagas change one entity), dirty reads (reading what will later be cancelled), non-repeatable reads. The countermeasures are called **semantic locks** and related techniques:

- **semantic lock**: a record gets an "in progress" status (`PENDING`), and other operations either wait or are refused;
- **commutative updates**: operations whose order does not matter;
- **pessimistic ordering**: put the steps that are hardest to undo last;
- **versioning**: check the entity version before changing it.

## Step types

| Type | What it is | Example |
|---|---|---|
| compensatable | can be undone | stock reservation |
| pivot | the point of no return: after it the saga must run to the end | charging money |
| retryable | after the pivot: repeated until it succeeds | shipping the goods, an email |

Order: compensatable steps first, then the pivot, then retryable steps that must eventually complete.

## Inbox and an idempotent consumer

The **inbox** table stores ids of processed messages. In one transaction the consumer writes the id and the result: a repeat finds the record and does nothing. This turns "at least once" into an "exactly once" effect.

## Stuck sagas

A saga can get stuck: the orchestrator crashed, a message was lost. Store the saga state in a database, set step timeouts, and have a process that finds "hanging" sagas and either continues them or starts compensations. The saga state must be visible to the operator: without it failures cannot be investigated.

## The orchestrator as a state machine

An orchestrator is conveniently modelled as a finite state machine: states ("awaiting reservation", "awaiting payment"), events and transitions. The state is saved after every transition, so the orchestrator can be restarted and continue. For complex processes ready-made engines (for example Temporal, Camunda) are used: they take over state storage and retries.

## No isolation and the semantic lock

A saga's local transactions are visible to everyone at once, and a decision made on someone else's unfinished data can turn out wrong. Example: a credit limit of 100 and two sagas of 80 each.

```mermaid
sequenceDiagram
    participant A as Saga 1
    participant C as Credit limit 100
    participant B as Saga 2
    Note over A,B: check now, write later
    A->>C: is 80 free?
    C-->>A: yes, 100 is free
    B->>C: is 80 free?
    C-->>B: yes, 100 is free
    A->>C: spend 80
    B->>C: spend 80
    Note over C: spent 160 of 100
    Note over A,B: semantic lock
    A->>C: reserve 80 (pending)
    C-->>A: accepted
    B->>C: reserve 80
    C-->>B: declined, 20 is free
    A->>C: compensation: cancel the reservation
    B->>C: retry reserving 80
    C-->>B: accepted
    B->>C: confirm 80
    Note over C: spent 80, pending 0
```

When sagas check the limit first and write at the end, both see 100 free and spend 160. A semantic lock records the intent at once: the `pending` amount is already unavailable to others but not yet spent. The second saga is declined; after the first one compensates, the same reservation goes through.

| Operation | What happens to the limit |
|---|---|
| free | `limit − spent − pending` |
| reserve | increases `pending` if enough is free |
| confirm | moves the amount from `pending` to `spent` |
| cancel (compensation) | removes the amount from `pending` |

In a real system the check and the increase of `pending` are one conditional `UPDATE`. You also have to decide what a declined saga does: fail at once, wait or retry later, since the reason for the refusal may disappear a second later.


## When to use

| Situation | Approach |
|---|---|
| parallel sagas over one entity | semantic locks and versions |
| there is an irreversible step | place it after all compensatable steps |
| the process is long, needs timeouts and observability | an orchestrator as a state machine or a ready-made engine |
| a message could arrive twice | inbox |
| not suitable: a saga without stored state | any orchestrator failure loses the process |

## Try it yourself

1. Which step type are: reserving stock, charging money, sending an email?
2. Why does an order have a `PENDING` status during the saga?
3. What must be stored so that a restarted orchestrator can continue the saga?

<details><summary>Answers</summary>

1. Reservation is compensatable, charging is the pivot (after it the saga must run to the end), the email is retryable.
2. It warns other operations that the entity is being changed: they can be delayed or rejected instead of reading an incomplete state.
3. The current step, the completed steps and the data for compensations; the state is saved after every transition.

</details>

## Common mistakes

- ❌ A pivot step at the start of the saga.
- ❌ Saga state only in memory.
- ❌ No handling of stuck sagas.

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
