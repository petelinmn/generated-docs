---
title: "Service communication: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 03-communication
part: 1
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Service communication: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood: why "exactly once" is "at least once" plus idempotency

Two sides cannot learn at the same time that a message was delivered: the acknowledgement may be lost too (the "two generals" problem, see [distributed systems](../../../distributed-systems/modules/03-communication/overview.en.md)). A sender that did not receive an acknowledgement must choose between a loss and a duplicate. So brokers guarantee "at least once", and "exactly once" is achieved in specific scenarios where writing the result and committing the consumer position happen atomically or processing is idempotent.

## Reference

| Concept | Meaning |
|---|---|
| timeout | a limit on waiting for an answer; without it a dependency failure hangs the request |
| idempotency | repeated processing does not change the result |
| idempotency key | an identifier used to filter duplicates |
| dead letter queue | a queue for messages that could not be processed after retries |
| backpressure | the consumer slows the producer so as not to overflow |
| consumer group | a group of consumers sharing the load |
| message schema | the format and the rules of its evolution |

## Gotchas

### Acknowledging before processing

If a consumer acknowledges a message **before** processing and crashes, the message is lost. Acknowledge after success; the duplicate that may result is removed by idempotency.

### A "poison" message

A message that always fails in processing blocks the queue if it is retried endlessly. A retry limit and a dead letter queue are needed.

### A synchronous chain disguised as asynchronous

If service A publishes a message and at once waits for a reply from B, coupling in time is back, and with it the distributed monolith.

### Idempotency in storage, not in memory

Processed ids must not be remembered only in the consumer's memory: after a restart the list is lost. Ids are stored in the same database and the same transaction as the result.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| synchronous RPC | simple, an answer at once | coupling in time, cascading failures |
| a queue | decoupling, retries | delay, duplicates |
| an event log | re-reading, many consumers | order only within a partition, harder operation |
| a shared database | fast at the start | this is a distributed monolith |

The trade-off: **coupling in time versus the complexity of consistency**. Asynchrony removes the first and strengthens the second.

## Communication review checklist

1. For every call it is decided whether it is synchronous or asynchronous, and why.
2. Every synchronous call has a timeout and a failure behavior.
3. Message consumers are idempotent.
4. Events contain what consumers need, or a call back is justified.
5. There are no chains of synchronous calls longer than the latency budget.
6. The message format is described and versioned.
7. Messages that could not be processed go to a dead letter queue instead of being lost.

## Interview questions

<details><summary>1. How does a synchronous call differ from an asynchronous message?</summary>

A synchronous call requires the receiver to be available now and gives an answer at once; availability and latency of a chain multiply. An asynchronous message decouples services in time: it survives the receiver's downtime, but brings delay, duplicates and eventual consistency.

</details>

<details><summary>2. What is idempotency and why is it important in messaging?</summary>

Repeated processing does not change the result. Brokers guarantee "at least once", so duplicates are unavoidable, and an idempotent consumer makes them harmless.

</details>

<details><summary>3. Why is "exactly once" in practice "at least once" plus idempotency?</summary>

The delivery acknowledgement can be lost too, so the sender chooses between a loss and a duplicate. The "exactly once" effect is obtained by filtering duplicates by id or by writing the result and the position atomically.

</details>

<details><summary>4. When to choose an event and when a command?</summary>

An event announces a fact and does not know receivers; it suits many interested services. A command is addressed to one known executor and suits distributing tasks.

</details>

<details><summary>5. What is the difference between an event notification and an event-carried state transfer?</summary>

A notification carries identifiers, and the consumer calls back for data. An event with state carries the needed fields: no calls back, but events are bigger and consumers keep copies of data.

</details>

<details><summary>6. What is a dead letter queue for?</summary>

A "poison" message that always fails would otherwise block processing under endless retries. After the retry limit it is moved to a separate queue for analysis.

</details>

<details><summary>7. Trick: a consumer acknowledges a message on receipt. What is wrong?</summary>

If it crashes before finishing, the message is lost. Acknowledge after successful processing and remove duplicates with idempotency.

</details>

<details><summary>8. How to keep the order of events of one order?</summary>

Use a partition key equal to the order identifier: order is guaranteed within a partition.

</details>

<details><summary>9. When is a synchronous call better than an asynchronous one?</summary>

When the user waits for a result and data is needed now (price, stock, card check). Hiding such a call behind a queue adds delay without a gain.

</details>

<details><summary>10. Trick: a service publishes an event and at once waits for a reply. Is the system asynchronous?</summary>

No. Coupling in time is back, the system behaves as synchronous but with the extra complexity of a broker.

</details>

## Related materials

- [Previous module: decomposition](../02-decomposition/overview.en.md)
- Next module: [04 · Data in microservices](../04-data-management/overview.en.md)
- [Communication in distributed systems](../../../distributed-systems/modules/03-communication/overview.en.md)
- [Messaging and events](../../../system-design/modules/08-messaging-and-events/overview.en.md)
- [Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md), [gRPC](../../../grpc-and-protobuf/overview.en.md)

## Sources

- [Microservices.io. Communication style](https://microservices.io/patterns/communication-style/messaging.html)
- [Microsoft. Interservice communication](https://learn.microsoft.com/azure/architecture/microservices/design/interservice-communication)
- [Fowler. What do you mean by Event-Driven?](https://martinfowler.com/articles/201701-event-driven.html)
