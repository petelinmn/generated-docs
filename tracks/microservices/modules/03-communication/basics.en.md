---
title: "Service communication: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 03-communication
part: 1
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Service communication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

After choosing boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)) services have to talk: operations that cross a boundary are unavoidable. The module covers two styles of communication, synchronous and asynchronous, shows step by step how they differ in failures, and teaches choosing a style for a task.

Two things from earlier modules are needed: the price of the network ([01 · What microservices are](../01-what-are-microservices/overview.en.md)), where delays and unavailability multiply, and service boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)). By the end of the module the reader can:

- tell a synchronous call from an asynchronous message and name what each pays;
- explain delivery guarantees and why idempotency is needed;
- choose between a command, an event and a query, and between an event notification and an event with state.

## Two styles of communication

An analogy: a telephone and e-mail. A call (a **synchronous call**) works while the other party is available: the answer comes at once, but if the party is busy the conversation does not happen. A letter (an **asynchronous message**) is sent and waits in the mailbox until the addressee reads it; the sender carries on but gets no immediate answer.

```mermaid
flowchart LR
    subgraph Sync["Synchronous"]
        A1[orders] -- request --> B1[mail]
        B1 -- response --> A1
    end
    subgraph Async["Asynchronous"]
        A2[orders] -- message --> Q[(queue)]
        Q --> B2[mail]
    end
```

| Property | Synchronous call (REST, gRPC) | Asynchronous message (queue, topic) |
|---|---|---|
| coupling in time | both services must be available now | the receiver may be unavailable |
| answer | at once | later or as a separate message |
| chain availability | product of availabilities | depends on the broker |
| order and duplicates | simple | must be thought through |
| debugging | a direct call trace | end-to-end tracing is needed |
| fits | user requests, reading data | notifications, integrations, background work |

## Experiment: what happens when a dependency is unavailable

An order has to send a confirmation e-mail. In the first variant the e-mail is sent inside the request, in the second the order publishes a message to a queue and a separate consumer does the sending.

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


### Walk-through

- Synchronous variant: the mail service is down and **the order is not placed**, although the e-mail has nothing to do with the order. Order placement is now no more available than mail.
- Asynchronous variant: the order is placed, the message waits in the queue.
- While mail is down the consumer does not remove the message: it is removed only after a successful send.
- After recovery the e-mail is delivered late, and the order was not affected.
- The price of asynchrony: the e-mail may arrive later and the order will not see a sending error. For an e-mail that is acceptable, for a payment card check it is not.


## Delivery guarantees and duplicates

Asynchronous exchange runs into a question: what if the message or the acknowledgement is lost? Three options:

| Guarantee | How it works | The price |
|---|---|---|
| at-most-once | send and forget | messages are lost |
| at-least-once | retry until an acknowledgement arrives | duplicates |
| exactly-once | in practice: at-least-once plus idempotent processing | complexity and overhead |

```mermaid
sequenceDiagram
    participant S as Sender
    participant C as Consumer
    S--xC: message m1 is lost
    Note over S: no acknowledgement, retry
    S->>C: m1 (retry)
    C->>C: processed, remembered m1
    C--xS: acknowledgement is lost
    Note over S: no acknowledgement, retry
    S->>C: m1 (once more)
    C->>C: m1 already seen, no second effect
    C-->>S: acknowledgement
```

An estimate for a channel losing 20% of messages and acknowledgements, over 1,000 messages:

| Mode | Expected lost | Expected processed twice or more |
|---|---|---|
| no retries | about 200 | 0 |
| up to three retries | about 2 | about 190 |


### Walk-through

- Without retries about every fifth message is lost, but there are no duplicates.
- Retries almost remove the losses (all four attempts fail with probability `0.2^4 ≈ 0.16%`) but cause duplicates: the acknowledgement is lost and the sender sends the message again.
- An **idempotent consumer** remembers the ids of processed messages and skips repeats: the number of effects equals the number of delivered messages. Idempotency turns at-least-once into exactly-once in effect.
- Conclusion: losses and duplicates are two sides of one problem. Choose at-least-once and make consumers idempotent. The patterns around this (inbox, outbox) are in module [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md).


## Command, event, query

Messages come in three kinds, and the kind suggests responsibility:

| Kind | Meaning | Receiver | Example |
|---|---|---|---|
| command | "do" | one, known | `ReserveStock` |
| event | "happened" | an unknown number of subscribers | `OrderPlaced` |
| query | "give data" | one, an answer is awaited | `GetPrice` |

An event describes a **fact in the past tense**; the sender does not know who subscribes or what they do. This decouples services: new subscribers are added without changing the publisher. A command creates a dependency on the receiver: the sender knows it.

## What to put into an event

The `OrderPlaced` event can be "thin" (ids only) or "with state" (with the needed data). The consumer needs the customer's e-mail address:

```mermaid
sequenceDiagram
    participant O as Orders
    participant N as Notifications
    participant C as Customers
    Note over O,C: event notification
    O->>N: OrderPlaced (order_id, customer_id)
    N->>C: give me the customer's email
    C-->>N: email
    Note over O,C: event-carried state
    O->>N: OrderPlaced (order_id, customer_id, customer_email)
    Note over N: nobody has to be called
```

| Variant | Calls back per 1,000 events |
|---|---|
| notification | 1,000 |
| with state | 0 |


### Walk-through

- An **event notification**: on every event the consumer calls the customers service back for an address: 1000 events, 1000 calls back. Asynchrony is gone: the consumer again depends on another service's availability.
- An **event-carried state transfer**: the address is in the event itself, no calls back. The price is bigger events and consumers keeping copies of data (see [04 · Data in microservices](../04-data-management/overview.en.md)).
- The rule: if the consumer almost always needs the same data, include it in the event; otherwise use a notification with an identifier.

## What to do while waiting for an answer

Every synchronous call must have a **timeout**, a limit on waiting. Without it a slow dependency holds the caller's threads and connections, the request queue grows, and one service's failure cascades into the others. A timeout is chosen smaller than the overall request budget: if the user waits two seconds at most and the chain has four calls, each can get only a few hundred milliseconds. What to do when the timeout expires is a business decision: retry, return a fallback value (for example a cached price) or honestly report an error. These techniques are covered in module [06 · Resilience](../06-resilience/overview.en.md).

## How to choose a way to communicate: a line of reasoning

The choice between a synchronous call and a message is not a matter of taste. A sequence of questions helps, and it is useful to go through it for every interaction in the shop example.

### Question 1. Is the answer needed right now

If the user waits for a result on the screen (the price of a product, availability, the cart total), a synchronous call is needed: a request and a response in one connection. If the result is needed later or nobody needs it immediately (a confirmation email, recomputing recommendations, an export to analytics), a message fits: the sender puts it into a queue and moves on.

### Question 2. What happens if the receiver is unavailable

With a synchronous call the sender itself becomes unavailable for this operation or has to wait. It must be decided in advance: show an error, take a value from a cache, use a fallback behaviour? With a message the receiver may be unavailable for hours, messages wait in the queue, but the sender must accept that the result appears later.

### Question 3. How many receivers

If the action is needed by one service, a call or a command into a queue is enough. If several interested parties must learn about an event and the sender need not know them, publishing an event fits: a new subscriber appears without changing the sender.

### Question 4. What happens on a repeat

Any network loses responses: the request arrived but the response did not. The sender repeats the request. If the operation changes state (charge money, create an order), idempotency is needed: a repeat with the same key must not produce a second effect. Without it retries turn from a means of reliability into a source of duplicates.

### Typical pairings in the shop

| Interaction | Choice | Reason |
|---|---|---|
| show a price in the catalogue | synchronous call, cache | the answer is needed at once, data is read often |
| place an order | synchronous call with an idempotency key | the user waits for a result, a repeat must not duplicate the order |
| notify the buyer | a message in a queue | it can be done later, a failure must not break the order |
| update analytics | an event | many consumers, the sender does not know them |

### What to avoid

- Long chains of synchronous calls: the availability of a chain equals the product of the availabilities of its links, and latencies add up.
- Calls without a timeout: a hung receiver occupies the sender's threads and spreads as a cascade of failures.
- Retries without a limit and without a pause: all clients repeat requests at once to an already overloaded service.
- Messages without a deduplication key: a broker may deliver a message more than once.

A good habit: for every new interaction write down in one line what happens when the receiver fails, when the response is delayed and when the request is repeated. If one of the questions has no answer, the decision is not ready.

## When to use

| Situation | Style |
|---|---|
| the user waits for an answer and data is needed now | a synchronous query (REST, gRPC) |
| a business event many care about | an event through a broker |
| a task for one executor that can wait | a command in a queue |
| heavy background processing | a queue with consumers and retries |
| not suitable: an operation where the result is needed at once (checking a card) | a synchronous call; do not hide it behind a queue |

Comparison of technologies:

| Criterion | REST (HTTP) | gRPC | Queue (RabbitMQ) | Event log (Kafka) |
|---|---|---|---|---|
| style | request-response | request-response, streams | messages | events, re-reading |
| contract | OpenAPI | `.proto`, strict | message format | event schema |
| speed | medium | high | high | high throughput |
| good for | external APIs | calls between services | tasks, routing | event streams, analytics |

Details of the technologies are in the [gRPC](../../../grpc-and-protobuf/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md) and [Kafka](../../../kafka/overview.en.md) tracks; the theory of delivery is in [distributed systems](../../../distributed-systems/modules/03-communication/overview.en.md).

## Try it yourself

1. The channel now loses half of the messages and acknowledgements, not 20%, with the same three retries. What happens to losses and duplicates?
2. The consumer starts removing the message from the queue before sending the e-mail. What happens when mail is down?
3. One more field the consumer needs, the name but not the address, is added to the notification event. How many calls back will there be?

<details><summary>Answers</summary>

1. Losses grow to about 6% (`0.5^4`), and duplicates become ordinary: the acknowledgement is lost half of the time. Without retries half of the messages would be lost but there would be no duplicates. The worse the channel, the more idempotency is needed.
2. The message is lost: it was removed before a successful send, and the send failed. Remove it after success.
3. The same: one per event. A call is needed as long as at least one required field is missing from the event.

</details>


## Common beginner mistakes

- ❌ A chain of synchronous calls "out of habit": availability and latency multiply.
- ❌ Asynchronous exchange without idempotency: duplicates break data.
- ❌ An event as a command: "SendEmail" instead of "OrderPlaced"; the publisher is tied to the receiver.
- ❌ Deleting a message before successful processing.
- ❌ Hiding behind a queue an operation whose result the user needs at once.

## Summary

- A synchronous call is simpler but couples services in time; an asynchronous message decouples them at the price of delay and complexity.
- The "at least once" guarantee gives duplicates; an idempotent consumer makes them harmless.
- A command is addressed to one receiver, an event announces a fact to all who care.
- An event with state removes calls back but creates copies of data.
- The style is chosen by the task: synchronous for users, asynchronous for background and integration.

**Next:** where to keep data with such communication and how to obtain other services' data — in module [04 · Data in microservices](../04-data-management/overview.en.md); how to protect against call failures — in module [06 · Resilience](../06-resilience/overview.en.md).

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
