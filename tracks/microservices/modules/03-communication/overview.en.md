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
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

```python
from collections import deque

class Mailer:
    def __init__(self): self.up = True; self.sent = []
    def send(self, to):
        if not self.up: raise ConnectionError("mailer is down")
        self.sent.append(to)

def place_order_sync(order_id, mailer):
    # the confirmation e-mail is part of the request
    mailer.send(f"customer-of-{order_id}")
    return f"order {order_id} placed"

class Broker:
    def __init__(self): self.queue = deque()
    def publish(self, msg): self.queue.append(msg)

def place_order_async(order_id, broker):
    broker.publish({"type": "OrderPlaced", "order_id": order_id})
    return f"order {order_id} placed"

def deliver(broker, mailer):
    while broker.queue:
        msg = broker.queue[0]
        try:
            mailer.send(f"customer-of-{msg['order_id']}")
        except ConnectionError:
            return                      # keep the message, try again later
        broker.queue.popleft()

mailer, broker = Mailer(), Broker()
mailer.up = False
try:
    print(place_order_sync(1, mailer))
except ConnectionError as e:
    print("sync:  order failed:", e)
print("async:", place_order_async(2, broker), "| queued:", len(broker.queue))
deliver(broker, mailer)
print("while mailer is down: queued", len(broker.queue), "sent", len(mailer.sent))
mailer.up = True
deliver(broker, mailer)
print("after recovery:       queued", len(broker.queue), "sent", len(mailer.sent))
```

Output:

```text
sync:  order failed: mailer is down
async: order 2 placed | queued: 1
while mailer is down: queued 1 sent 0
after recovery:       queued 0 sent 1
```

## When to use and when not

- ✅ Synchronous: the user waits for an answer and needs data now (price, stock).
- ✅ Asynchronous: notifications, integrations, recalculations, anything that can wait.
- ❌ Asynchrony for fashion: harder debugging and consistency.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | synchronous and asynchronous exchange on models, delivery, idempotency |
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
