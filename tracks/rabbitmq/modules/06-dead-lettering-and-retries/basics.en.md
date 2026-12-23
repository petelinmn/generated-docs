---
title: "Dead-lettering and retries: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 06-dead-lettering-and-retries
part: 2
tags: [rabbitmq, dead-letter-exchange, dlx, x-death, poison-message, message-ttl]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Dead-lettering and retries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md), [05 · Reliability](../05-reliability/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 03](../03-queues-and-delivery/basics.en.md) a consumer that could not handle an order replied with `nack` or `reject`. With `requeue=True` the message returns to the queue and arrives again at once, and so on in a circle: an order with bad data loops and occupies a worker forever. With `requeue=False` the message is simply discarded and nobody learns about it. A third option is needed: **set the message aside for review** or **retry later**, and no more than a few times.

The module answers:

1. **What dead-lettering is** and when a message becomes "dead".
2. **How to set up a queue for review** and what the broker records about the message.
3. **How to build a retry with a delay** and a limit on attempts.

After the module you will be able to configure a queue so that failed orders are neither lost nor looping, and to explain from the `x-death` header what happened to a message. The next step is [queue types](../07-queue-types/basics.en.md), which have their own mechanism for limiting retries.

## Why dead-lettering

An analogy: a mail-processing office with a "unclaimed" bin. A letter that cannot be delivered is neither thrown away nor sent round in circles: it goes into a special bin with a note saying why it was not delivered, and is handled separately.

A **dead letter exchange (DLX)** is an exchange to which the broker itself redirects a queue's "dead" messages. It is an ordinary exchange: a queue for review (the dead letter queue) is bound to it, and the message lands there by routing key. A queue names its DLX in its arguments at declaration.

```mermaid
flowchart LR
    P[Publisher] --> W[(work)]
    W -->|consumer took it| C[Consumer]
    C -->|reject, requeue=False| W
    W -.->|dead message| X{{dlx}}
    X --> D[(dead)]
    D --> H[Manual review]
```

A message becomes "dead" (dead-lettered) in one of these cases:

| Reason (`reason`) | When |
|---|---|
| `rejected` | the consumer did `reject` or `nack` with `requeue=False` |
| `expired` | the message TTL expired (`expiration` on the message or `x-message-ttl` on the queue); deleting the queue itself by `x-expires` does not dead-letter |
| `maxlen` | the message was pushed out by `x-max-length` (with `drop-head`) |

> A fourth reason, `delivery_limit`, belongs to quorum queues ([module 07](../07-queue-types/basics.en.md)); it is verified in the [advanced theory](advanced.en.md#delivery-limit-of-quorum-queues).

Terms used in the examples:

- **TTL** (time to live) — how long a message may stay in a queue: after that it "dies".
- **`x-death`** — a header the broker adds to a dead message: a list of records "from which queue, for which reason, how many times".

## Preparation

A broker and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. A shared `rabbit_utils.py`:

```python
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def get(queue_name, timeout=2.0):
    """First message of a queue as (method, properties, body); (None, None, None) after the timeout."""
    deadline = time.monotonic() + timeout
    while True:
        method, properties, body = channel.basic_get(queue_name, auto_ack=True)
        if method is not None or time.monotonic() > deadline:
            return method, properties, body
        time.sleep(0.05)


def show(properties):
    """The x-death header, shortened to the interesting keys."""
    keys = ("count", "reason", "queue", "exchange", "routing-keys")
    return [{k: death[k] for k in keys} for death in (properties.headers or {}).get("x-death", [])]


def reset(*queues, exchanges=()):
    """Delete the named queues and exchanges so every script starts clean."""
    for name in queues:
        channel.queue_delete(name)
    for name in exchanges:
        channel.exchange_delete(name)


def connect():
    """Open one more connection (a worker needs its own)."""
    return pika.Connection(pika.ConnectionParameters("localhost"))
```

- `get` waits for a message up to a timeout: messages do not reach a queue instantly.
- `show` keeps only the interesting fields of `x-death`.
- `reset` deletes queues and exchanges so each example starts on a clean bench.
- `connect` opens an extra connection for a worker.

## Setup

A DLX is set by queue arguments: `x-dead-letter-exchange` and, optionally, `x-dead-letter-routing-key` (otherwise the original routing key stays). An exchange `dlx`, a queue `dead` bound to it with the key `dead`, and a work queue `work` with these arguments are needed.

## A rejected message

`dlx_reject.py` configures the queues, rejects a message in `work` and reads it from the queue `dead`.

```python
from rabbit_utils import channel, get, reset, show

reset("work", "dead", exchanges=["dlx"])
channel.exchange_declare("dlx", "direct")
channel.queue_declare("dead", durable=True)
channel.queue_bind("dead", "dlx", "dead")
channel.queue_declare("work", durable=True, arguments={
    "x-dead-letter-exchange": "dlx",
    "x-dead-letter-routing-key": "dead",
})

channel.basic_publish("", "work", b"bad-order")
method, _, _ = channel.basic_get("work")
channel.basic_reject(method.delivery_tag, requeue=False)  # the consumer gives up on the message

method, properties, body = get("dead")
print("rejected:", body, show(properties))
print("first/last death reason:", properties.headers.get("x-first-death-reason"),
      properties.headers.get("x-last-death-reason"))
print("routing key now:", method.routing_key)
reset("work", "dead", exchanges=["dlx"])
```

```text
rejected: b'bad-order' [{'count': 1, 'reason': 'rejected', 'queue': 'work', 'exchange': '', 'routing-keys': ['work']}]
first/last death reason: rejected rejected
routing key now: dead
```

Walk-through:

- The rejected order ended up in the queue `dead` instead of vanishing or returning to `work`.
- The broker added the `x-death` header: the record says the message died in the queue `work` for the reason `rejected`, once (`count: 1`). The summary fields `x-first-death-reason` and `x-last-death-reason` give the same without parsing the list.
- The routing key became `dead` — from `x-dead-letter-routing-key`. Without that argument it would have stayed `work`.

## Without a DLX the message vanishes

If a queue has no DLX, `reject` with `requeue=False` simply discards the message.

```python
import time

from rabbit_utils import channel, reset

reset("plain")
channel.queue_declare("plain", durable=True)  # no dead-letter exchange
channel.basic_publish("", "plain", b"bad-order")
method, _, _ = channel.basic_get("plain")
channel.basic_reject(method.delivery_tag, requeue=False)
time.sleep(0.3)
print("plain queue depth:", channel.queue_declare("plain", passive=True).method.message_count)
reset("plain")
```

```text
plain queue depth: 0
```

The queue is empty and the message lies nowhere. That is why every work queue gets a DLX and a queue for review. If the DLX has no binding for the message's key, the message also disappears silently: in a verification run, after unbinding the queue `dead`, the second rejected message appeared nowhere ([advanced theory](advanced.en.md#a-dlx-with-no-route)).

## Other reasons

An expired message (`x-message-ttl` 200 ms) and a pushed-out one (`x-max-length: 1`) also go to the DLX; the reason is recorded in `x-death`.

```python
from rabbit_utils import channel, get, reset, show

reset("ttlq", "mlq", "dead", exchanges=["dlx"])
channel.exchange_declare("dlx", "direct")
channel.queue_declare("dead", durable=True)
channel.queue_bind("dead", "dlx", "dead")
to_dlx = {"x-dead-letter-exchange": "dlx", "x-dead-letter-routing-key": "dead"}

channel.queue_declare("ttlq", durable=True, arguments={**to_dlx, "x-message-ttl": 200})
channel.basic_publish("", "ttlq", b"old")
_, properties, body = get("dead")
print("expired:", body, show(properties))

channel.queue_declare("mlq", durable=True, arguments={**to_dlx, "x-max-length": 1})
channel.basic_publish("", "mlq", b"first")
channel.basic_publish("", "mlq", b"second")
_, properties, body = get("dead")
print("maxlen: ", body, show(properties))
reset("ttlq", "mlq", "dead", exchanges=["dlx"])
```

```text
expired: b'old' [{'count': 1, 'reason': 'expired', 'queue': 'ttlq', 'exchange': '', 'routing-keys': ['ttlq']}]
maxlen:  b'first' [{'count': 1, 'reason': 'maxlen', 'queue': 'mlq', 'exchange': '', 'routing-keys': ['mlq']}]
```

Walk-through:

- The message `old` died with the reason `expired`: nobody took it within 200 ms.
- In the second experiment the queue holds one message. When `second` was published, `first` was the oldest, and it became the "dead" one (`maxlen`), not the new one: by default overflow pushes out the head of the queue (`drop-head`).

## A retry with a delay

Task: an order failed because of a temporary error (the payment service is down). Retrying at once is useless, giving up after the first attempt is a pity. The scheme is built from the same bricks: the work queue `orders` sends rejected messages to a **wait queue** `orders.wait`; it has a TTL of 500 ms and its own DLX that returns the message back to `orders`. The number of laps is visible in `x-death`; after the third attempt the worker parks the order in `orders.failed` for manual review.

```mermaid
flowchart LR
    O[(orders)] -->|reject| R{{retry}}
    R --> WAIT[(orders.wait<br/>TTL 500 ms)]
    WAIT -->|TTL expired, default DLX| O
    O -->|3rd attempt| F[(orders.failed)]
```

`retry.py`:

```python
import time

from rabbit_utils import channel, connect, get, reset

MAX_ATTEMPTS = 3
reset("orders", "orders.wait", "orders.failed", exchanges=["retry"])
channel.exchange_declare("retry", "direct")
# A rejected order goes to the wait queue; when its TTL expires it returns to "orders"
channel.queue_declare("orders.wait", durable=True, arguments={
    "x-message-ttl": 500,
    "x-dead-letter-exchange": "",
    "x-dead-letter-routing-key": "orders",
})
channel.queue_bind("orders.wait", "retry", "wait")
channel.queue_declare("orders", durable=True, arguments={
    "x-dead-letter-exchange": "retry",
    "x-dead-letter-routing-key": "wait",
})
channel.queue_declare("orders.failed", durable=True)

attempts = []


def attempt_number(properties):
    """How many times the message was rejected from 'orders' so far."""
    for death in (properties.headers or {}).get("x-death", []):
        if death["queue"] == "orders" and death["reason"] == "rejected":
            return death["count"]
    return 0


def on_order(ch, method, properties, body):
    tries = attempt_number(properties) + 1
    attempts.append(tries)
    if tries < MAX_ATTEMPTS:
        ch.basic_reject(method.delivery_tag, requeue=False)  # fails: retry after the delay
    else:
        ch.basic_publish("", "orders.failed", body)  # give up: park for a human
        ch.basic_ack(method.delivery_tag)


worker = connect()
worker_channel = worker.channel()
worker_channel.basic_consume("orders", on_order)
started = time.monotonic()
channel.basic_publish("", "orders", b"order-7")
method, _, body = get("orders.failed", timeout=10)
print("attempts:", attempts, "| parked:", body, "| seconds:", round(time.monotonic() - started, 1))
worker.close()
reset("orders", "orders.wait", "orders.failed", exchanges=["retry"])
```

```text
attempts: [1, 2, 3] | parked: b'order-7' | seconds: 1.0
```

Walk-through:

- The order was processed three times: attempts 1 and 2 were rejected, on the third the worker gave up and put the order into `orders.failed`.
- The worker takes the attempt number from `x-death`: the record for the queue `orders` with the reason `rejected` carries a `count` that the broker increments on every lap.
- Two pauses of 500 ms gave about one second in total (`seconds: 1.0`).
- The wait queue stays empty: a message lives in it only until the TTL ends, then returns to `orders` without the publisher or the worker doing anything.

This is the basic scheme; variants with growing delays and the limits of TTL are in the [advanced theory](advanced.en.md).

## When to use

| Situation | Solution |
|---|---|
| A "poison" order message that always fails | a DLX and a queue for review |
| A temporary error of an external service | a retry with a delay (wait queue) |
| The message is stale | TTL with a DLX: expired ones go to review |
| A data error, a retry is pointless | straight to `failed` without retries |
| Loss is acceptable | `requeue=False` without a DLX |

| Criterion | DLX and a wait queue in RabbitMQ | [Kafka](../../../kafka/modules/03-consumers-and-groups/basics.en.md) | A jobs table in a database |
|---|---|---|---|
| A queue for "dead" ones | built in (DLX) | manual: a separate topic | a status field |
| A retry with a delay | a queue with TTL + DLX | separate retry topics or pauses | a "retry after" field |
| Reason and number of attempts | the `x-death` header | your own headers | your own fields |
| Manual review | read the `failed` queue | read the topic | a query on the table |

## Try it yourself

<details>
<summary>1. Remove <code>x-dead-letter-routing-key</code> from the queue <code>work</code> and bind <code>dead</code> to <code>dlx</code> with the key <code>work</code>. What changes?</summary>

The message arrives: without `x-dead-letter-routing-key` the broker keeps the original key (`work`), and the binding is exactly for it. In a verification run the `routing_key` in the queue `dead` was `work`.

</details>

<details>
<summary>2. What happens if the queue <code>dead</code> is unbound from <code>dlx</code> and a message is rejected?</summary>

The message disappears without an error: the DLX received it but found no matching binding. In a verification run, after unbinding, reading from `dead` returned `None`.

</details>

<details>
<summary>3. Set <code>MAX_ATTEMPTS = 5</code> in <code>retry.py</code>. How long does the experiment take and how many times does the wait fire?</summary>

Four rejections, four waits of 500 ms: about 2 seconds (in a verification run `seconds: 2.1`). The fifth attempt no longer rejects the order but parks it in `orders.failed`.

</details>

## Beginner mistakes

- ❌ A work queue without a DLX → ✅ messages vanish on `reject`; set up a DLX.
- ❌ `nack(requeue=True)` for an unfixable error → ✅ `requeue=False` and a DLX.
- ❌ A DLX with no bound queue → ✅ the message silently vanishes ([advanced theory](advanced.en.md#a-dlx-with-no-route)).
- ❌ Not looking at `x-death` → ✅ it holds the reason and the number of attempts.
- ❌ Expecting the DLX to retry processing by itself → ✅ build the retry: a wait queue with TTL and a return.
- ❌ Retrying without a limit on attempts → ✅ count attempts by `x-death` and park in `failed`.

## Summary

- A dead letter exchange receives messages a queue could not or should not keep: rejected, expired, pushed out.
- A DLX is set by queue arguments; without it `reject(requeue=False)` simply discards the message.
- The broker records the reason, queue and count in `x-death`; it shows what happened to a message.
- A retry with a delay is a wait queue with a TTL whose DLX returns the message to the work queue.
- The number of attempts is limited by the code itself from `x-death`; a message that used up its limit is parked for manual review.

**Next:** so far a single kind of queue was used. RabbitMQ has several more with different guarantees and cost: classic, quorum and stream. Which to choose and how they differ — in [module 07 · Queue types](../07-queue-types/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — retries with a delay, "poison" messages
- Before: [05 · Reliability](../05-reliability/basics.en.md), [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md)
- Next module: [07 · Queue types](../07-queue-types/basics.en.md)
- Recipe: [a task queue with retries](../../recipes/task-queue-with-retries/overview.en.md)

## Sources

- [Dead Letter Exchanges](https://www.rabbitmq.com/docs/dlx)
- [Time-To-Live and Expiration](https://www.rabbitmq.com/docs/ttl)
- [Queue Length Limits](https://www.rabbitmq.com/docs/maxlength)
