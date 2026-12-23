---
title: "Exchanges and routing: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 02-exchanges-and-routing
part: 1
tags: [rabbitmq, exchange, routing-key, binding, topic-exchange, fanout, direct-exchange, headers-exchange]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Exchanges and routing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Messaging basics and the AMQP model](../01-messaging-basics/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-messaging-basics/basics.en.md) an order went through the default exchange straight into one queue. A real shop needs more. The "order paid" event is for accounting, and "order shipped" is for delivery; "order created" must reach the warehouse, the mailer and analytics at once; and messages about European orders matter only to the European team. If the publisher knows every recipient and sends to each of them, it becomes coupled to them. Routing is the job of the **exchange**: the producer only names the kind of event.

The module answers:

1. **What an exchange does** and how its types (direct, fanout, topic, headers) differ.
2. **How bindings and the routing key decide** which queues receive a message.
3. **Which type to choose** for a given task.

After the module you will create exchanges of every type, bind queues to them and predict from the output where any message ends up. Next come [queues and delivery](../03-queues-and-delivery/basics.en.md) and [messaging patterns](../04-messaging-patterns/basics.en.md).

## What an exchange does

An analogy: a postal sorting centre. A letter arrives with an address (the routing key), a clerk checks the rules (bindings) and puts copies into mailboxes (queues). The centre itself stores nothing.

A producer publishes **(exchange, routing key, message)**. The exchange looks through its **bindings**, the links "exchange → queue" with a key or a condition, and copies the message into every queue whose binding matches. The matching rule depends on the exchange **type**. An exchange stores nothing: if no queue matches, the message disappears.

```mermaid
flowchart LR
    P[Producer] -->|"routing key:<br/>orders.eu.paid"| E{{Exchange<br/>the type sets the rule}}
    E -->|binding 1 matches| Q1[Queue A]
    E -->|binding 2 matches| Q2[Queue B]
    E -.->|binding 3 does not match| Q3[Queue C]
```

| Type | Matching rule |
|---|---|
| default | routing key = queue name |
| `direct` | binding key **equals** the routing key |
| `fanout` | all bound queues, the key is ignored |
| `topic` | the binding key is a pattern of dot-separated words |
| `headers` | message headers match |

A binding is a many-to-many link: one queue may have several bindings to one exchange (like `support` in the example above), and one exchange has bindings to many queues. If a message matches several bindings of the **same** queue, it arrives there once. An exchange can also be bound to another exchange, which builds routing chains, but bindings to queues are enough for a first acquaintance.

## Preparation

A broker and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. A shared `rabbit_utils.py` for the experiments:

```python
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def drain(queue_name):
    """Read everything from a queue and return the bodies as strings."""
    time.sleep(0.3)  # publishing is asynchronous: give the broker a moment
    bodies = []
    while True:
        method, _, body = channel.basic_get(queue_name, auto_ack=True)
        if method is None:
            return bodies
        bodies.append(body.decode())


def setup(exchange, exchange_type, bindings):
    """Declare an exchange and one exclusive queue per entry of `bindings`.

    `bindings` maps a queue name to a list of binding keys (strings) or to a
    list of header tables (dicts, for a headers exchange)."""
    channel.exchange_declare(exchange, exchange_type=exchange_type)
    for queue_name, keys in bindings.items():
        channel.queue_declare(queue_name, exclusive=True)
        for key in keys:
            if isinstance(key, str):
                channel.queue_bind(queue_name, exchange, routing_key=key)
            else:
                channel.queue_bind(queue_name, exchange, arguments=key)
```

- `drain` takes everything from a queue (with `auto_ack=True`, acceptable for experiments) and returns the message bodies; the pause is needed because publishing is asynchronous.
- `setup` declares an exchange and one queue per dictionary entry with the given bindings. The queues are `exclusive`: private to the connection and removed with it ([module 01](../01-messaging-basics/basics.en.md#queues-must-be-durable-or-exclusive)), so the experiments leave nothing behind.

## The default exchange

The nameless exchange `""` is a `direct` exchange that the broker binds to every queue under the queue's own name. That is why `basic_publish("", "orders", …)` lands in the queue `orders`. It cannot be declared, deleted or bound by hand.

## Direct

A message goes to the queues whose binding key **equals** the routing key. Example: order statuses — accounting needs payments, delivery needs shipments, support needs shipments and cancellations.

`default_direct.py`:

```python
from rabbit_utils import channel, drain, setup

# The default exchange routes by queue name
channel.queue_declare("orders", durable=True)
channel.basic_publish("", "orders", b"order-1")
print("default exchange:", drain("orders"))

# A direct exchange: a message goes to queues whose binding key equals the routing key
setup("order-status", "direct", {
    "accounting": ["paid"],
    "delivery": ["shipped"],
    "support": ["shipped", "cancelled"],
})
for status in ("paid", "shipped", "cancelled", "refunded"):
    channel.basic_publish("order-status", status, f"order-1 {status}".encode())
for queue_name in ("accounting", "delivery", "support"):
    print(f"{queue_name:<11}", drain(queue_name))
```

```text
default exchange: ['order-1']
accounting  ['order-1 paid']
delivery    ['order-1 shipped']
support     ['order-1 shipped', 'order-1 cancelled']
```

Walk-through:

- The first line is the default exchange: the order reached the queue `orders`.
- The queue `support` has two binding keys (`shipped` and `cancelled`) and received both messages; `delivery` received only `shipped`.
- The status `refunded` matched no binding, and the message **disappeared** without any error.

## Fanout

Every bound queue receives a copy; the routing key is ignored. Good for broadcasting: the "order created" event is needed by the warehouse, the mailer and analytics at once.

`fanout.py`:

```python
from rabbit_utils import channel, drain, setup

setup("order-created", "fanout", {"warehouse": ["x"], "mailer": ["y"], "analytics": ["z"]})
channel.basic_publish("order-created", "ignored-key", b"order-2 created")
for queue_name in ("warehouse", "mailer", "analytics"):
    print(f"{queue_name:<10}", drain(queue_name))
```

```text
warehouse  ['order-2 created']
mailer     ['order-2 created']
analytics  ['order-2 created']
```

All three queues received a copy although the publishing key `ignored-key` matches none of the binding keys (`x`, `y`, `z`): on a fanout exchange binding keys play no role. A new recipient joins by binding its queue, and the publisher does not change.

## Topic

The routing key is words separated by dots (`orders.eu.paid`: orders, region, status). In a binding key `*` means **exactly one word** and `#` means **zero or more words**.

`topic.py`:

```python
from rabbit_utils import channel, drain, setup

setup("order-events", "topic", {
    "eu-team": ["orders.eu.*"],
    "accounting": ["orders.*.paid"],
    "audit": ["orders.#"],
    "support": ["#.cancelled"],
})
for key in ("orders.eu.created", "orders.us.paid", "orders.eu.paid", "orders.us.cancelled", "orders"):
    channel.basic_publish("order-events", key, key.encode())
for queue_name in ("eu-team", "accounting", "audit", "support"):
    print(f"{queue_name:<11}", drain(queue_name))
```

```text
eu-team     ['orders.eu.created', 'orders.eu.paid']
accounting  ['orders.us.paid', 'orders.eu.paid']
audit       ['orders.eu.created', 'orders.us.paid', 'orders.eu.paid', 'orders.us.cancelled', 'orders']
support     ['orders.us.cancelled']
```

Walk-through:

- `orders.eu.*` (the European team) — any event of the region `eu`.
- `orders.*.paid` (accounting) — payments from any region: `*` stands for the one word between `orders` and `paid`.
- `orders.#` (audit) — everything that starts with `orders`, **including** the bare `orders` (`#` also matches zero words).
- `#.cancelled` (support) — everything that ends with `cancelled`.
- A binding without `*` and `#` behaves like `direct`, and a lone `#` matches any key (like fanout).

## Headers

Routing looks at the message **headers** and ignores the routing key. A binding carries a table of headers and the special argument `x-match`: `all` requires every header to match, `any` requires at least one.

`headers.py`:

```python
import pika

from rabbit_utils import channel, drain, setup

setup("documents", "headers", {
    "all-match": [{"x-match": "all", "format": "pdf", "type": "invoice"}],
    "any-match": [{"x-match": "any", "format": "pdf", "type": "invoice"}],
})
documents = ({"format": "pdf", "type": "invoice"}, {"format": "pdf"}, {"format": "zip"})
for headers in documents:
    channel.basic_publish("documents", "", str(headers).encode(), pika.BasicProperties(headers=headers))
print("all:", drain("all-match"))
print("any:", drain("any-match"))
```

```text
all: ["{'format': 'pdf', 'type': 'invoice'}"]
any: ["{'format': 'pdf', 'type': 'invoice'}", "{'format': 'pdf'}"]
```

The queue `all-match` received only the document where both headers match; `any-match` received both documents that have `format: pdf` or `type: invoice`. The `zip` document matched nobody. Use headers when there are several attributes that do not form a hierarchy of words.

## Choosing a type

| Need | Type |
|---|---|
| Straight into a queue by name | default exchange |
| An exact category (status, event type) | `direct` |
| Every subscriber | `fanout` |
| A hierarchical pattern (region, status) | `topic` |
| Several independent attributes | `headers` |

Topic exchanges cover most real needs; `direct` and `fanout` are special cases of them.

## When to use

| Scenario | Suitable choice |
|---|---|
| A single task queue | default exchange |
| Different services need different statuses | `direct` |
| An event must reach all subscribers | `fanout` |
| Subscriptions by pattern (region, type, severity) | `topic` |
| Selection by a set of document properties | `headers` |

| Criterion | RabbitMQ exchanges | [Kafka](../../../kafka/modules/01-kafka-basics/basics.en.md) topics and keys | Conditions in publisher code |
|---|---|---|---|
| Who decides where a message goes | the broker, by bindings | the publisher picks the topic; readers filter | the publisher |
| A new recipient | bind a queue, the publisher is unchanged | subscribe to the topic | change the publisher |
| Filtering by pattern | yes (`topic`) | no, the consumer filters | in code |
| A copy for each recipient | yes, each queue has its own | no, readers share one log | in code |

## Try it yourself

<details>
<summary>1. Declare the existing exchange <code>order-events</code> (type <code>topic</code>) again with the type <code>direct</code>. What happens?</summary>

The broker closes the channel: `406 PRECONDITION_FAILED - inequivalent arg 'type' for exchange 'order-events' in vhost '/': received 'direct' but current is 'topic'`. The exchange type is set at creation and cannot change; redeclaring is allowed only with the same parameters.

</details>

<details>
<summary>2. Publish a message to an exchange with no bound queues. Is there an error?</summary>

No: publishing succeeds and the message disappears. A loss can be detected with the `mandatory` flag or publisher confirms ([module 05](../05-reliability/basics.en.md)).

</details>

<details>
<summary>3. Which of the keys <code>orders.eu.paid</code>, <code>orders.paid</code>, <code>orders</code> match the binding <code>orders.*</code>?</summary>

Only `orders.paid`: `*` stands for exactly one word. `orders.eu.paid` has two words after `orders`, and `orders` has none. To match all three, bind with `orders.#`.

</details>

## Beginner mistakes

- ❌ Publishing to a named exchange without binding a queue → ✅ bind first; otherwise the message is dropped.
- ❌ Expecting `*` to match several words → ✅ `*` is one word, `#` is any number of words, including zero.
- ❌ Filtering by key on a fanout exchange → ✅ the key is ignored; use `direct` or `topic`.
- ❌ Forgetting `x-match` on a headers binding → ✅ set `all` or `any` explicitly.
- ❌ Redeclaring an exchange with another type → ✅ `406 PRECONDITION_FAILED`.
- ❌ Binding the same queue twice with the same parameters and expecting duplicates → ✅ a binding is idempotent; copies need different queues.

## Summary

- An exchange accepts a message and copies it into the matching queues; it stores nothing itself.
- The default exchange routes by queue name; `direct` by key equality; `fanout` to everyone; `topic` by pattern (`*` one word, `#` zero or more); `headers` by headers.
- A message that matches no queue silently disappears.
- The exchange type is set at creation and does not change.
- A new recipient joins by binding its own queue; the publisher stays the same.
- Most tasks are covered by `topic` (and its special cases).

**Next:** the message reached a queue, but what happens to it there? How does the broker hand it to several consumers, what is prefetch, and can a message be given a lifetime? See [module 03 · Queues and delivery](../03-queues-and-delivery/basics.en.md). Unroutable messages and the alternate exchange are in the [advanced theory](advanced.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — unroutable messages, alternate exchange
- Before: [01 · Messaging basics and the AMQP model](../01-messaging-basics/basics.en.md)
- Next module: [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md)
- Analogue: [Kafka: topics and partitions](../../../kafka/modules/01-kafka-basics/basics.en.md)

## Sources

- [AMQP 0-9-1 Model Explained](https://www.rabbitmq.com/tutorials/amqp-concepts)
- [Exchanges](https://www.rabbitmq.com/docs/exchanges)
- [Tutorial 4: Routing](https://www.rabbitmq.com/tutorials/tutorial-four-python)
- [Tutorial 5: Topics](https://www.rabbitmq.com/tutorials/tutorial-five-python)
