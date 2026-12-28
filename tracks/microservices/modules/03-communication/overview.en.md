---
title: "Service communication"
lang: en
track: microservices
kind: module
doc: overview
slug: 03-communication
part: 1
levels: [1, 2, 3, 4]
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Service communication

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Services talk synchronously (request and response: REST, gRPC) or asynchronously (messages and events through a broker). A synchronous call is simple but couples services in time: an unavailable dependency breaks the request. Asynchronous exchange decouples services but brings duplicates, delay and eventual consistency. Choosing the style is the main decision when designing a boundary.

## Key ideas

- A synchronous call: simple, but coupled in time; availability and latency multiply.
- An asynchronous message: the sender does not wait for the receiver, and the message survives its downtime.
- A command is addressed to one receiver, an event announces a fact to an unknown number of subscribers.
- Delivery guarantee: "at most once" loses, "at least once" duplicates; "exactly once" in practice is "at least once" plus idempotency.
- An idempotent consumer makes duplicates harmless.
- An event notification makes the consumer call back; an event with state carries the needed data.
- Synchronous for user requests, asynchronous for background work and integration.

## Minimal example

An order sends a confirmation e-mail while the mail service is down:

```mermaid
sequenceDiagram
    participant C as Customer
    participant O as Orders
    participant Q as Queue
    participant M as Mail (down)
    Note over C,M: synchronous
    C->>O: place order 1
    O->>M: send e-mail
    M-->>O: error
    O-->>C: order not placed
    Note over C,M: asynchronous
    C->>O: place order 2
    O->>Q: OrderPlaced event
    O-->>C: order placed
    Q->>M: deliver
    M-->>Q: error, the message stays
    Note over M: mail is back
    Q->>M: deliver
    M-->>Q: acknowledged, message removed
```

| Moment | In the queue | E-mails sent |
|---|---|---|
| mail is down, order 2 placed | 1 | 0 |
| after recovery | 0 | 1 |


## When to use and when not

- ✅ Synchronous: the user waits for an answer and needs data now (price, stock).
- ✅ Asynchronous: notifications, integrations, recalculations, anything that can wait.
- ❌ Asynchrony for fashion: harder debugging and consistency.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | synchronous and asynchronous exchange step by step, delivery, idempotency |
| [2. Advanced](advanced.en.md) | commands, events and queries; brokers, RPC, protocol versions |
| [3. Expert](expert.en.md) | delivery semantics, ordering, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: decomposition](../02-decomposition/overview.en.md)
- Next module: [04 · Data in microservices](../04-data-management/overview.en.md)
- [Communication in distributed systems](../../../distributed-systems/modules/03-communication/overview.en.md)
- [Messaging and events](../../../system-design/modules/08-messaging-and-events/overview.en.md)
- [Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md), [gRPC](../../../grpc-and-protobuf/overview.en.md)
- [Track glossary](../../glossary.en.md)
