---
title: "Service communication: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 03-communication
part: 1
tags: [communication, synchronous, asynchronous, idempotency, delivery-guarantees, events]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Service communication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

After choosing boundaries ([02 · Decomposition](../02-decomposition/overview.en.md)) services have to talk: operations that cross a boundary are unavoidable. The module covers two styles of communication, synchronous and asynchronous, shows on models how they differ in failures, and teaches choosing a style for a task.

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

An order must send a confirmation e-mail. In the first variant the e-mail is sent inside the request; in the second the order publishes a message to a queue and a separate consumer sends it.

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

### Walk-through

- The synchronous variant: the mail service is unavailable and the **order is not placed**, although the e-mail has nothing to do with the order. The availability of order placement is now no higher than the availability of mail.
- The asynchronous variant: the order is placed (`order 2 placed`), the message waits in the queue (`queued: 1`).
- While mail is unavailable the message stays in the queue (`queued 1 sent 0`): the consumer does not delete it until sending succeeds.
- After recovery the message is delivered (`queued 0 sent 1`). The user got the e-mail late, but the order did not suffer.
- The price of asynchrony: the e-mail may come later, and the order does not see the sending error. That is acceptable for an e-mail, not for checking a payment card.

## Delivery guarantees and duplicates

Asynchronous exchange runs into the question: what to do if a message or its acknowledgement is lost? Three options:

| Guarantee | How it works | What it pays |
|---|---|---|
| at most once | send and forget | messages are lost |
| at least once | retry until acknowledged | duplicates |
| exactly once | in practice: "at least once" plus idempotent processing | complexity and overhead |

```python
import random

def run(retries: int, loss: float, seed=5, messages=1000):
    """The channel loses messages or acknowledgements; the sender retries until acked."""
    rnd = random.Random(seed)
    delivered = {}          # message id -> how many times the consumer processed it
    for mid in range(messages):
        for _ in range(1 + retries):
            if rnd.random() >= loss:                 # message reaches the consumer
                delivered[mid] = delivered.get(mid, 0) + 1
                if rnd.random() >= loss:             # ack reaches the sender
                    break
    lost = messages - len(delivered)
    dup = sum(1 for n in delivered.values() if n > 1)
    return lost, dup

for retries in (0, 3):
    lost, dup = run(retries, 0.2)
    kind = "at-most-once " if retries == 0 else "at-least-once"
    print(f"{kind} retries={retries}: lost={lost}, duplicated={dup}")

# An idempotent consumer remembers processed ids, so duplicates do no harm.
rnd = random.Random(5)
processed, effects = set(), 0
def handle(mid):
    global effects
    if mid in processed: return
    processed.add(mid); effects += 1
for mid in range(1000):
    for _ in range(4):
        if rnd.random() >= 0.2:
            handle(mid)
            if rnd.random() >= 0.2: break
print("idempotent consumer: effects =", effects, "of 1000")
```

Output:

```text
at-most-once  retries=0: lost=209, duplicated=0
at-least-once retries=3: lost=0, duplicated=195
idempotent consumer: effects = 1000 of 1000
```

### Walk-through

- With no retries a channel losing 20 % loses 209 messages of 1000 (`lost=209`), but has no duplicates.
- Three retries remove the loss (`lost=0`) but lead to duplicates: 195 messages were processed twice (the acknowledgement was lost and the sender sent the message again).
- An **idempotent consumer** remembers the ids of processed messages and skips repeats: the result is exactly 1000 effects out of 1000. Idempotency turns "at least once" into "exactly once" by effect.
- The conclusion: losses and duplicates are two sides of one problem. Choose "at least once" and make consumers idempotent. The patterns around this (inbox, outbox) are in module [07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md).

## Command, event, query

Messages come in three kinds, and the kind suggests responsibility:

| Kind | Meaning | Receiver | Example |
|---|---|---|---|
| command | "do" | one, known | `ReserveStock` |
| event | "happened" | an unknown number of subscribers | `OrderPlaced` |
| query | "give data" | one, an answer is awaited | `GetPrice` |

An event describes a **fact in the past tense**; the sender does not know who subscribes or what they do. This decouples services: new subscribers are added without changing the publisher. A command creates a dependency on the receiver: the sender knows it.

## What to put into an event

The event `OrderPlaced` can be "light" (identifiers only) or "with state" (with the needed data).

```python
# Event notification vs event-carried state transfer: how many calls does the consumer make back?
CUSTOMERS = {7: {"name": "Ada", "email": "ada@example.com"}}
calls_back = 0

def customer_api(customer_id):
    global calls_back
    calls_back += 1
    return CUSTOMERS[customer_id]

def on_notification(event):                 # event carries only ids
    customer = customer_api(event["customer_id"])
    return customer["email"]

def on_state_transfer(event):               # event carries what the consumer needs
    return event["customer_email"]

n = 1000
for _ in range(n):
    on_notification({"type": "OrderPlaced", "order_id": 1, "customer_id": 7})
print("notification:   calls back =", calls_back)
calls_back = 0
for _ in range(n):
    on_state_transfer({"type": "OrderPlaced", "order_id": 1, "customer_id": 7, "customer_email": "ada@example.com"})
print("state transfer: calls back =", calls_back)
```

Output:

```text
notification:   calls back = 1000
state transfer: calls back = 0
```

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

1. In the delivery model set the loss to `0.5`. What happens to losses and duplicates with three retries?
2. Change `deliver` so that a message is removed from the queue before sending. What happens when mail is unavailable?
3. In `eventstate` add another field the consumer needs (`name`) to the notification event. How many calls back are there?

<details><summary>Answers</summary>

1. Losses grow to 65 messages out of 1000 (all four attempts failed, a probability of about 6 %), and duplicates become 330: the acknowledgement is lost in half of the cases. With no retries there would be 525 losses and no duplicates. The worse the channel, the more idempotency is needed.
2. The message is lost: it was removed before a confirmed send, and the send failed. Removal must come after success (as in the example).
3. The number of calls back does not change (1000): one field does not make a notification "heavy". The call back is needed precisely because the event holds no data; as soon as the data is put into the event, the calls disappear.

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
