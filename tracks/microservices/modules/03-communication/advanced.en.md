---
title: "Service communication: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 03-communication
part: 1
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Service communication: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics level](basics.en.md): synchronous and asynchronous exchange, delivery, idempotency.

## Synchronous protocols between services

| Protocol | Strengths | Limitations |
|---|---|---|
| REST over HTTP/JSON | universal, understandable, cacheable | a text format, no strict contract without OpenAPI |
| gRPC (HTTP/2, protobuf) | compact, strict contract, streams | harder to debug, needs proxy support |
| GraphQL | the client picks fields | harder to cache and to limit load |

For external clients REST is more common, for calls between one's own services gRPC is often used. Any synchronous call must have a timeout, bounded retries and a failure behavior ([06 · Resilience](../06-resilience/overview.en.md)).

## Brokers and delivery models

- **Queue**: a message is received by one consumer of a group; convenient for distributing tasks.
- **Topic (publish-subscribe)**: a message is received by all subscribers; convenient for events.
- **Event log**: events are stored, a consumer reads from the needed position and can re-read; convenient for recovery and analytics.

The broker becomes a critical component: its unavailability stops the exchange, so it is made redundant, and publishing goes through a transactional outbox (module [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).

## Message ordering

Order is guaranteed only within one queue or partition. Events of one order need one partition: the key is the order identifier. A consumer that needs global order scales poorly; more often order is needed within an entity.

## Request-response over messages

Sometimes a message needs an answer: the sender specifies a **correlation id** and the address of a reply queue. This combines decoupling in time with waiting for a result, but returns coupling in time: if the answer is needed at once, a synchronous call is simpler.

## Order within a key: a model

A global order of all messages is almost never needed, but the order of one order's events is. The model spreads the events of three orders over two partitions in two ways; the second consumer works faster than the first.

```python
# Order inside one key: the partition is chosen by the order id.
import zlib

events = [(order, step) for step in ("created", "paid", "shipped") for order in ("A", "B", "C")]

def deliver(partition_of):
    queues = [[], []]
    for n, (order, step) in enumerate(events):
        queues[partition_of(n, order)].append((order, step))
    # The second consumer is faster, so its whole queue is processed first.
    return queues[1] + queues[0]

def broken_orders(processed):
    seen = {}
    for order, step in processed:
        seen.setdefault(order, []).append(step)
    return sorted(o for o, steps in seen.items() if steps != ["created", "paid", "shipped"])

round_robin = deliver(lambda n, order: n % 2)
by_key = deliver(lambda n, order: zlib.crc32(order.encode()) % 2)

print("round robin, broken:", broken_orders(round_robin))
print("by order id, broken:", broken_orders(by_key))
```

Output:

```text
round robin, broken: ['A', 'B', 'C']
by order id, broken: []
```

With round robin the events of one order go to different consumers, and "paid" is processed before "created" — all three orders are broken. When the partition is chosen by the order identifier, the order holds at any consumer speed. A stable hash (`crc32`) is used: the built-in `hash` of strings differs between Python runs.

Order by key is also lost for other reasons: changing the number of partitions changes where keys go, and a delayed retry of one message lets the following ones pass.

## When to use

| Situation | Approach |
|---|---|
| a user request, data needed now | gRPC or REST with a timeout |
| distributing tasks | a queue and a group of consumers |
| several interested services | a topic or an event log |
| order within an entity | partition key = entity identifier |
| not suitable: global order of all events | revisit the requirements: it scales poorly |

## Try it yourself

1. Which message kind suits "recalculate the order price" and which "order paid"?
2. Why do all events of an order need one partition key?
3. When is request-response over a queue worse than a plain HTTP call?

<details><summary>Answers</summary>

1. "Recalculate the price" is a command (one executor), "order paid" is an event (a fact for many).
2. Order is guaranteed within a partition: events of one order must land in one partition, otherwise a consumer may see "cancelled" before "created".
3. When the answer is needed at once: a queue adds delay and complexity without a decoupling gain.

</details>

## Common mistakes

- ❌ One topic for everything without keys: no order.
- ❌ A consumer without retries and a dead letter queue: a "poison" message stops processing.
- ❌ The same message format without versions: any change breaks consumers (see [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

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
