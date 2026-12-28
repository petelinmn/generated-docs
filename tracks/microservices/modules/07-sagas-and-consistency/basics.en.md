---
title: "Sagas and consistency: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Sagas and consistency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In a monolith, placing an order is one transaction: all or nothing ([01 · What microservices are](../01-what-are-microservices/overview.en.md)). When stock, orders and payment are separate services with separate databases ([04 · Data in microservices](../04-data-management/overview.en.md)), there is no shared transaction, and every step can fail ([06 · Resilience](../06-resilience/overview.en.md)). This module teaches how to perform such operations consistently: undo them with compensating actions and publish events reliably.

The module relies on database per service ([04 · Data in microservices](../04-data-management/overview.en.md)), asynchronous messages and idempotency ([03 · Service communication](../03-communication/overview.en.md)) and call resilience ([06 · Resilience](../06-resilience/overview.en.md)). By the end the reader can:

- describe a saga, its steps and compensations, and trace one step by step;
- explain how choreography differs from orchestration;
- use a transactional outbox so events are not lost, and understand why idempotent consumers are needed.

## Why there is no "one transaction" across services

An analogy: a wedding agency. It must book a hall, a restaurant and a photographer. Bookings go one after another; if the photographer refuses, the hall and restaurant are cancelled (with a deposit refund). There is no "single transaction" across the three companies: each decides for itself.

Formally one can use **two-phase commit**: the coordinator asks all participants "are you ready?", then orders "commit". But participants hold locks for the whole polling time, the coordinator is a single point of failure, and the protocol tolerates network failures badly. Microservices rarely use it ([distributed transactions](../../../distributed-systems/modules/10-distributed-transactions/overview.en.md)). A **saga** is used instead.

## A saga: steps and compensations

A **saga** is a sequence of local transactions, one in each service. If a step fails, **compensations** run: actions that undo the result of the previous steps, in reverse order.

```mermaid
flowchart LR
    A[reserve stock] --> B[create order] --> C[charge payment]
    C -. failure .-> CB[cancel order]
    CB --> CA[release reservation]
```

A trace of an order whose card is declined (stock before the saga is 5):

| # | Action | Stock | Order |
|---|---|---|---|
| 1 | reserve stock | 4 | none |
| 2 | create order | 4 | created |
| 3 | charge payment: card declined | 4 | created |
| 4 | compensation: cancel order | 4 | cancelled |
| 5 | compensation: release reservation | 5 | cancelled |


### Walkthrough

- Two steps were done, the third failed.
- Compensations run in reverse order: first cancel the order, then release the reservation. The order is reversed because steps may depend on each other.
- The stock is back to 5, but the order did not disappear, it became cancelled: a compensation is a **new business action**, not a rollback. While the saga ran, intermediate states were visible in the system (a reservation without payment).
- The difference from a database transaction: a transaction has no visible interval, a saga does. So the business needs statuses like "awaiting payment" and protection from concurrent operations on the same entity.
- A compensation can fail too, so it must be idempotent and retried until it succeeds.


## Choreography and orchestration

A saga can be coordinated in two ways.

**Choreography**: there is no centre, each service listens to events and publishes its own.

```mermaid
flowchart LR
    O[OrderPlaced] -->|stock| S[StockReserved]
    S -->|billing: card accepted| P[PaymentTaken]
    P -->|delivery| SH[ShipmentCreated]
    S -->|billing: card declined| F[PaymentFailed]
    F -->|stock| R[StockReleased]
```

| Order | Chain of events |
|---|---|
| successful | `OrderPlaced → StockReserved → PaymentTaken → ShipmentCreated` |
| card declined | `OrderPlaced → StockReserved → PaymentFailed → StockReleased` |


### Walkthrough

- Nobody called another service directly: each reacted to an event.
- The compensation (release the reservation) is triggered by the `PaymentFailed` event, not by a coordinator.
- Plus: services are loosely coupled, a subscriber (analytics, say) can be added without changing the others.
- Minus: the saga logic is spread over handlers, and the logs hardly show which step it is at and what comes next. As the number of steps grows, choreography turns into "event spaghetti".

**Orchestration**: a central component, the **orchestrator**, knows the steps, sends commands and decides what to do on failure.

```mermaid
sequenceDiagram
    participant O as Orchestrator
    participant S as Stock
    participant Z as Orders
    participant P as Payment
    O->>S: reserve
    O->>Z: create order
    O->>P: charge
    P-->>O: declined
    O->>Z: cancel order
    O->>S: release reservation
```

Plus: the whole process is in one place, easy to change and observe. Minus: the orchestrator is one more component, and the services' business rules must not leak into it.

| Criterion | Choreography | Orchestration |
|---|---|---|
| coupling of services | loose | services depend on the orchestrator |
| process visibility | spread over services | in one place |
| number of steps | suits 2–4 | suits long processes |
| risk | event cycle, "spaghetti" | a "god" orchestrator |
| changing the process | in several services | in the orchestrator |


## Reliable event publication: outbox

A saga relies on events, but how do you guarantee that the event is published once the service has written its changes to the database? The naive way: write to the database, then send to the broker. Between these two actions the process can crash and the broker can be down.

```mermaid
sequenceDiagram
    participant S as Order service
    participant DB as Database
    participant R as Relay
    participant B as Broker
    Note over S,B: dual write
    S->>DB: save the order
    S--xB: publish (broker down)
    Note over B: the event is lost
    Note over S,B: outbox
    S->>DB: in one transaction: order + outbox row
    R->>DB: read unsent rows
    R--xB: broker down, retry later
    R->>B: publish
    Note over R: crashes before marking "sent"
    R->>DB: after restart reads the row again
    R->>B: publish once more (duplicate)
    R->>DB: mark "sent"
```

| Variant | Order saved | Events in the broker |
|---|---|---|
| dual write, broker down | yes | 0 — lost |
| outbox, broker down | yes | 0, the row waits |
| outbox, broker back | yes | 1 |
| relay crashed after publishing | yes | 2 — a duplicate |


### Walkthrough

- **Dual write**: the data is in the database, but the other services learn nothing.
- **Transactional outbox**: the event is written to an `outbox` table in the same transaction as the order: both are saved or neither. A separate process, the relay, reads unsent rows and publishes them.
- While the broker is down the row stays unsent and goes out after recovery.
- If the relay crashed after publishing but before marking "sent", the event goes out again. This is at-least-once delivery, so the consumer must be **idempotent**, for example by keeping the ids of processed messages in an inbox table in one transaction with the result ([03 · Communication](../03-communication/overview.en.md)).


## A scenario: checkout step by step

Consider an online shop order from the point of view of three services: stock, orders and payment. The customer presses "Pay", and the system must perform a chain of actions, each of which changes data in its own service.

| Step | Service | Action | Compensation |
|---|---|---|---|
| 1 | stock | reserve the goods | release the reservation |
| 2 | orders | create the order in the "awaiting payment" status | mark the order cancelled |
| 3 | payment | charge the money | refund the money |
| 4 | orders | confirm the order | — (the last step) |

The order is not accidental. Steps that are easy to undo (a reservation, an order in waiting) come first, then the step with real money. If payment is in the middle and steps that can fail follow it, money would have to be refunded, which is costlier and more unpleasant for the customer. The general rule: irreversible actions are placed as late as possible.

### What the customer and the system see between steps

While the saga runs, the order exists in an intermediate state. That is why an order needs a status ("awaiting payment") rather than "placed" at once: the "My orders" page and the shipping service must tell the finished from the unfinished. If shipping receives an order before payment is confirmed, the goods leave unpaid. So events that start further processes (for example `OrderConfirmed`) are published only at the end of the saga.

### What to do if a service is unavailable in the middle of a saga

A failing step is not the only problem. The payment service may accept a request, charge the money and not manage to answer. The orchestrator does not know what happened: was the payment made or not. Repeating the request without protection risks charging twice. So every step gets an **operation identifier**, and the receiving service remembers the ones already executed: a repeat with the same identifier returns the earlier result ([03 · Service communication](../03-communication/overview.en.md)). It is the combination of retries ([06 · Resilience](../06-resilience/overview.en.md)) and idempotency that makes a saga reliable.

### How to choose between orchestration and choreography for an order

For four steps with compensations both options fit. Choreography is convenient if the process is simple and other subscribers may join (analytics, mailing). Orchestration is convenient if you need to see the state of each order, set timeouts ("payment did not arrive in 15 minutes — cancel the order") and change the order of steps in one place. In practice shops often start with choreography and move to an orchestrator as the number of steps grows.

### What to observe

A running saga needs metrics: how many sagas were started, how many completed successfully, how many were compensated and how many "hung" longer than allowed. A growing number of compensations signals a problem in one of the services; a growing number of hung ones signals lost messages or a failed orchestrator ([09 · Observability](../09-observability/overview.en.md)).

## When to use

| Situation | Approach |
|---|---|
| an operation changes data in 2–4 services, steps are undoable | saga, choreography |
| a long process with branching | orchestration |
| an event must be published after a data change | transactional outbox |
| a step cannot be undone (an email was sent) | put such steps at the end of the saga |
| not suitable: the operation needs strict isolation and atomicity | keep it in one service |

Comparison of approaches:

| Criterion | Distributed transaction (2PC) | Saga | One operation in one service |
|---|---|---|---|
| atomicity | yes | no (compensations) | yes |
| isolation | yes | no (intermediate states are visible) | yes |
| locks | long | none | short |
| service independence | low | high | not needed |
| complexity | protocol and coordinator | compensations and states | minimal |

The theory of consistency is in [distributed systems](../../../distributed-systems/modules/10-distributed-transactions/overview.en.md) and [system design](../../../system-design/modules/10-distributed-transactions/overview.en.md).

## Try it yourself

1. In the order saga the second step, creating the order, failed. Which compensations run?
2. What happens to the event if the relay first marks the row "sent" and then publishes and crashes between the two?
3. A subscriber that counts metrics on `PaymentTaken` is added to the choreography. Do other services have to change?

<details><summary>Answers</summary>

1. Only releasing the reservation: only completed steps are compensated, the failed step and those after it never ran.
2. The event is lost: the row is already marked but nothing was published. So the order is publish first, then mark (with the risk of a duplicate, absorbed by an idempotent consumer).
3. No: the subscriber just listens to the event. That is a strength of choreography.

</details>


## Common beginner mistakes

- ❌ Treating a compensation as a rollback: it is an action, and intermediate states are visible.
- ❌ A dual write "to the database, then to the broker" without an outbox.
- ❌ Non-idempotent compensations and consumers: a repeat breaks the data.
- ❌ Putting a non-undoable step at the start of the saga.
- ❌ An orchestrator that contains the services' business rules.

## Summary

- An operation across several services is run as a saga: local transactions plus compensations in reverse order.
- A compensation is a business action; intermediate states are visible, and there is no isolation.
- Choreography couples services loosely, orchestration makes the process visible.
- An outbox writes the event in the same transaction, and the relay publishes it "at least once".
- Consumers and compensations must be idempotent.

**Next:** how to build a whole system on events (event sourcing, CQRS) is in module [08 · Event-driven architecture](../08-event-driven/overview.en.md); how to observe a saga is in module [09 · Observability](../09-observability/overview.en.md).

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
