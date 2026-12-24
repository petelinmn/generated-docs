---
title: "Sagas and consistency: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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
