---
title: "Event-driven architecture: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Event-driven architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Before, services stored the current state and called each other ([03 · Service communication](../03-communication/overview.en.md)). In module 07 events were already a way to coordinate a saga ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)). Here the event becomes the basis of data storage and of building views. By the end the reader can:

- distinguish an event, a command and a query;
- restore a state from an event log (event sourcing);
- build a read model with a projection (CQRS) and explain what it costs;
- understand why event versions are needed.

The module relies on event-based interaction ([03 · Service communication](../03-communication/overview.en.md)), eventual consistency ([04 · Data in microservices](../04-data-management/overview.en.md)) and reliable event publication ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).

## Event, command, query

An analogy: a bank statement. A statement does not store "balance 70" but lists operations: "deposit +100", "purchase −30". The balance is computed by adding.

- A **command** is a request to do something: `PayOrder`. It can be rejected.
- An **event** is a fact that has already happened: `OrderPaid`. The name is in the past tense, it cannot be undone, only a new event can be added.
- A **query** is a question about the state: "how much has the customer spent?".

## Event sourcing

The usual model stores the current state and overwrites it. **Event sourcing** stores not the state but a log of events; the state is obtained by a **fold**: events are applied in order to an empty state.

```mermaid
flowchart LR
    E1[1. OrderPlaced: book ×1] --> E2[2. ItemAdded: pen ×2] --> E3[3. OrderPaid]
```

| Events applied | Status | Items |
|---|---|---|
| 0 | no order | — |
| 1 | `placed` | book ×1 |
| 2 | `placed` | book ×1, pen ×2 |
| 3 | `paid` | book ×1, pen ×2 |


### Walkthrough

- The last table row is the state after all three events: the order is paid and holds a book and two pens.
- The row with two events is the state at that moment: the status is still `placed`. Time travel comes for free: just apply fewer events.
- The log is append-only, events never change. A mistake is fixed by a new event, not by editing an old one.
- The fold function is pure: a state and an event give a new state. So the result is deterministic.

What this gives: a full audit (who changed what), debugging by replay, and any new view built from past events. The price: the log grows, and "current state" queries need a fold or a projection.


## CQRS and projections

Reading the log for every query is inconvenient. **CQRS** (command query responsibility segregation) separates the **write model**, which accepts commands and appends events, from the **read model**, optimised for queries. The read model is built by a **projection**: a process that reads events and updates a convenient table.

```mermaid
flowchart LR
    C[Command: pay] --> W[Write model] --> L[(Event log)]
    L --> P[Projection<br/>keeps a checkpoint]
    P --> R[(Totals by customer)]
    Q[Query] --> R
```

Three `OrderPaid` events: order 1 (ada, 30), order 2 (ada, 20), order 3 (bob, 10).

| Moment | checkpoint | Read model |
|---|---|---|
| commands done, the projection has not run yet | 0 | empty |
| the projection has read the log | 3 | ada: 50, bob: 10 |
| the model is deleted, checkpoint reset | 0 | empty |
| the projection has read the log again | 3 | ada: 50, bob: 10 |


### Walkthrough

- After the commands the log is filled but the read model is empty: the projection has not run yet. That is **eventual consistency**: reads lag behind writes.
- After the projection the model holds totals by customer (`ada: 50`, `bob: 10`).
- The `checkpoint` position remembers how many events were processed: the projection resumes where it stopped, not from the start.
- A projection can be deleted and rebuilt with the same result: it is derived from the log. So adding a new view for a new query is easy: run the projection over the old events.


## Events change: versions

An event is stored for years while the code changes. If `name` was replaced by `first` and `last`, old events cannot be rewritten (the log is immutable). So an old event is converted to the current shape when read: **upcasting**.

```mermaid
flowchart LR
    S1["v1 in the log<br/>name: Ada Lovelace"] --> U{upcaster}
    S2["v2 in the log<br/>first: Ada, last: King"] --> U
    U --> A["v2 shape<br/>first: Ada, last: Lovelace"]
    U --> B["v2 shape<br/>first: Ada, last: King"]
```


### Walkthrough

- A version 1 event has one field, `name`; a version 2 event has two.
- The upcaster turns v1 into v2 on read, while v2 events stay as they are. The rest of the code sees only the current shape, and nothing changes in the log.


## A scenario: order history and reports

An online shop needs two different views of orders. The orders service accepts commands ("add an item", "pay", "cancel") and must check rules strictly: a cancelled order cannot be paid. Analysts and the "My orders" pages need fast queries: totals per customer, a list of orders for a month, statuses. These tasks pull the data model in different directions.

### Why one model is inconvenient

A table optimal for writing (normalised, with constraints) is poor for reports (many joins). A table convenient for reports (denormalised) is poor for checking rules. In a single model a compromise is unavoidable and both tasks suffer. CQRS removes the compromise: writing and reading each get their own model, connected by a stream of events.

### The log as the source of truth

In the module's examples the event log is the only source of truth. Projections are derived: if the "totals per customer" projection turns out wrong, it is fixed in code and rebuilt from the log. For the shop this means an error in discount calculation can be corrected retroactively without losing facts (who paid and when). With an ordinary state table there is no such option: the old value has already been overwritten.

### What events give other services

Log events can be published to other services ([03 · Service communication](../03-communication/overview.en.md)): stock subscribes to `OrderPaid` to start picking; mailing subscribes to send an email. They are published through an outbox ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)) so that an event is not lost. It is important to distinguish internal log events from public event contracts: public ones must be stable, internal ones change freely ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

### The price of the approach

- **Eventual consistency.** Right after payment the "My orders" page may not yet show the new status. The interface must cope: for example show the command result at once without waiting for the projection.
- **Log growth.** Events accumulate; long-lived aggregates need snapshots ([08 · Event-driven architecture](../08-event-driven/overview.en.md), advanced level).
- **Debugging complexity.** To understand the current state the events must be "replayed"; log viewing tools are needed.
- **Schema changes.** Events are stored for years, so upcasting is needed.

### When event sourcing is excessive

A country reference, user settings, a simple catalogue are data without important history. Storing them in ordinary tables is simpler and cheaper. Event sourcing is justified where the history is itself a value: payments, orders, stock movements, audit.

### How to start small

The whole system need not move to events. A reasonable path: keep ordinary storage but publish events about changes (through an outbox) and build projections for reading. This gives part of the benefits of CQRS without rebuilding storage. Event sourcing is introduced later and only for the aggregates where history is needed.

## A scenario: adding a new subscriber to an event

The main promise of event-driven architecture is that the sender does not know the receivers. Let us test it with an example: the "order paid" event is already published by the orders service, and stock reads it. Marketing asks to award bonuses for paid orders.

### What needs to be done

1. The marketing team creates its own service or module with a separate consumer group and subscribes to the topic of payment events.
2. It reads the event schema and takes the needed fields: the order identifier, the buyer, the amount.
3. It makes the handler idempotent: redelivery of the same event must not award bonuses twice.
4. It adds metrics: lag from the end of the topic, the number of errors, processing time.

The orders service does not change and is not released again. Stock does not notice the new reader: every consumer group has its own reading position.

### What can go wrong

| Situation | Consequence | What to do |
|---|---|---|
| the event arrived twice | double award | a deduplication key, for example the event identifier |
| events arrived in a different order | a cancellation was processed before the payment | a version or time in the event, a state check |
| the event lacks a needed field | the subscriber has to ask the sender | extend the event compatibly, do not remove fields |
| the handler fails on one event | lag grows, everything stands behind a "poison" message | a dead-letter queue and an alert |
| history from before the subscription is needed | old orders did not get bonuses | reread the topic from the start or load a snapshot |

### An event or a command

If marketing needs the bonuses to be awarded for certain and by this very service, that is already a command, and the sender must know the receiver. An event says "it happened", not "do it". The subscriber is free to react, ignore or react later. Mixing the two notions creates hidden coupling: the orders service starts to depend on someone having handled its event.

### How to assess the maturity of the approach

- A new subscriber connects without changes to the sender.
- A subscriber survives its own unavailability and catches up with events.
- Event schemas are versioned and checked for compatibility.
- A lag indicator is visible for every consumer.
- There is a procedure to rebuild a derived model from events.

If some of the items are not met, events turn into an inconvenient way to call someone else's code: coupling remains but has become invisible.

## When to use

| Situation | Approach |
|---|---|
| an audit, history and time travel are needed | event sourcing |
| reads and writes differ greatly | CQRS with projections |
| several views of the same data are needed | projections from one log |
| simple CRUD without history | an ordinary table |
| not suitable: the team is not ready for eventual consistency | stay with a single model |

Comparison of approaches:

| Criterion | Stateful CRUD | Event sourcing | An audit log beside CRUD |
|---|---|---|---|
| change history | none | complete | yes (separate) |
| a new view retroactively | impossible | possible | impossible |
| complexity | low | high | medium |
| reading the current state | simple | fold or projection | simple |
| data deletion (GDPR) | simple | hard | simple |

Event exchange between services is [03 · Service communication](../03-communication/overview.en.md), brokers are [Kafka](../../../kafka/overview.en.md).

## Try it yourself

1. Add one more `ItemAdded` after the third event in the event sourcing trace: 3 more of `book`. How many books are in the state?
2. What happens to the CQRS projection if it runs twice in a row with no new events?
3. What happens if the upcaster does not handle version 1?

<details><summary>Answers</summary>

1. Four: `1 + 3`. The fold adds up quantities of the same item.
2. Nothing new: `checkpoint` already equals the log length, so events are not processed again.
3. Code expecting `first` and `last` fails on a v1 event: the old event has only `name`.

</details>


## Common beginner mistakes

- ❌ Editing events in the log instead of adding new ones.
- ❌ Naming events as commands (`PayOrder` instead of `OrderPaid`).
- ❌ Assuming a read immediately sees a write.
- ❌ Applying event sourcing to a simple reference table.
- ❌ Not planning event versions.

## Summary

- An event is a fact in the past tense; a command is a request; a query is a question.
- Event sourcing stores an event log; the state is its fold.
- CQRS separates write and read; reads are built by projections, which can be rebuilt.
- Reads lag behind writes: this is eventual consistency.
- Old events are brought to the current schema on read (upcasting).

**Next:** how to observe such a system — logs, metrics, tracing — is in module [09 · Observability](../09-observability/overview.en.md).

## Related materials

- [Previous module: sagas and consistency](../07-sagas-and-consistency/overview.en.md)
- Next module: [09 · Observability](../09-observability/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Architecture styles in system design](../../../system-design/modules/11-architecture-styles/overview.en.md)

## Sources

- [Microsoft. Event Sourcing pattern](https://learn.microsoft.com/azure/architecture/patterns/event-sourcing)
- [Microsoft. CQRS pattern](https://learn.microsoft.com/azure/architecture/patterns/cqrs)
- [Martin Fowler. Event Sourcing](https://martinfowler.com/eaaDev/EventSourcing.html)
- [Martin Fowler. CQRS](https://martinfowler.com/bliki/CQRS.html)
