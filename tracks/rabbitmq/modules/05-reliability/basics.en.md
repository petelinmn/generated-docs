---
title: "Reliability: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 05-reliability
part: 2
tags: [rabbitmq, publisher-confirms, mandatory, basic-return, persistence, at-least-once]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Reliability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md), [04 · Messaging patterns](../04-messaging-patterns/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 03](../03-queues-and-delivery/basics.en.md) the consumer learned not to lose an order: it acknowledges after the work, the queue is durable, the message is persistent. But only the second half of the path is protected. The publisher calls `basic_publish` and moves on without knowing whether the broker accepted the order, wrote it down and found a queue for it. The network dropped at an unlucky moment, the queue is full, there is no binding — the order vanished and the publisher will not learn about it.

The module answers:

1. **Where along the way a message can be lost** and what protects each stretch.
2. **How the publisher learns that the broker took the message** (publisher confirms).
3. **How to learn that no queue was found for a message** (`mandatory` and `Basic.Return`).

After the module you will be able to publish orders and check the result, and explain which guarantee you got. The next step is [dead-lettering and retries](../06-dead-lettering-and-retries/basics.en.md): what to do with messages that could not be processed.

## Where a message can be lost

An analogy: sending a registered letter. You can drop a letter into a mailbox and hope, or get a receipt from the postman. Delivery along the chain "publisher → broker → queue → disk → consumer" is exactly as reliable as its weakest link.

```mermaid
flowchart LR
    P[Publisher] -->|1. confirms| X{{Exchange}}
    X -->|2. mandatory| Q[(Queue)]
    Q -->|3. durable + persistent| D[(Disk)]
    Q -->|4. ack after the work| C[Consumer]
    C -->|5. idempotency| R[Result]
```

| Stretch | What protects it |
|---|---|
| publisher → broker | publisher confirms |
| broker, no matching route | `mandatory` + `Basic.Return` |
| broker → disk | durable queue + `delivery_mode=2` ([module 03](../03-queues-and-delivery/basics.en.md#durable-and-persistent)) |
| broker → consumer | manual ack after the work ([module 03](../03-queues-and-delivery/basics.en.md#ack-nack-reject)) |
| consumer processed it twice | idempotency |

The first two stretches belong to the publisher and are covered in this module. The rest have already been studied.

Key concepts:

- A **publisher confirm** is the broker's reply to the publisher for each publication: `ack` ("accepted") or `nack` ("could not").
- **`mandatory`** is a publishing flag: "if the message could not be put into any queue, return it to me".
- **`Basic.Return`** is the broker message that returns such a message to the publisher.

## Preparation

A broker and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. In `pika.Connection` publishing is **asynchronous**: `basic_publish` returns nothing and the confirmation arrives later in a callback. To get the verdict as a value in the examples, a small helper lives in the file `rabbit_utils.py`:

```python
import threading

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


class Confirmed:
    """Publish and wait for the broker's verdict: 'ack', 'nack' or 'timeout'.

    With pika.Connection, basic_publish returns nothing and confirmations arrive
    later in a callback; this helper turns the callback into a return value."""

    def __init__(self, ch):
        self.ch = ch
        self.events = {}   # delivery tag -> threading.Event
        self.verdict = {}  # delivery tag -> "ack" / "nack"
        self.returned = []  # (reply_code, reply_text) of messages the broker returned
        self.lock = threading.Lock()
        ch.confirm_delivery(self._on_confirm)
        ch.add_on_return_callback(
            lambda c, m, p, b: self.returned.append((m.reply_code, m.reply_text)))

    def _on_confirm(self, frame):
        method = frame.method
        kind = "ack" if isinstance(method, pika.spec.Basic.Ack) else "nack"
        with self.lock:
            if method.multiple:  # one frame may confirm every tag up to delivery_tag
                tags = [t for t in self.events if t <= method.delivery_tag]
            else:
                tags = [method.delivery_tag]
            for tag in tags:
                self.verdict[tag] = kind
                if tag in self.events:
                    self.events[tag].set()

    def publish(self, exchange, routing_key, body, properties=None, mandatory=False, timeout=5):
        tag_box, event = [], threading.Event()

        def on_publish(tag):  # called on the connection thread with the message's tag
            with self.lock:
                self.events[tag] = event
            tag_box.append(tag)

        self.ch.basic_publish(exchange, routing_key, body, properties, mandatory,
                              on_publish=on_publish)
        if not event.wait(timeout):
            return "timeout"
        verdict = self.verdict.pop(tag_box[0])
        del self.events[tag_box[0]]
        return verdict


publisher = Confirmed(channel)
```

- `confirm_delivery(callback)` turns on confirm mode on the channel: each publication gets a sequence number (the `delivery tag`) and the broker sends `ack` or `nack` with that number. One reply may cover several publications at once (`multiple=True`).
- `publish` publishes a message, waits for the reply and returns `"ack"`, `"nack"` or `"timeout"`.
- `publisher.returned` collects the messages the broker returned because of the `mandatory` flag.

## Publisher confirms

Once the mode is on, the broker confirms every publication: `ack` means "accepted" (for a persistent message in a durable queue — written to disk), `nack` means "could not".

`confirm.py`:

```python
import time

import pika

from rabbit_utils import channel, publisher

channel.queue_declare("reliable", durable=True)
started = time.perf_counter()
verdict = publisher.publish("", "reliable", b"order-1",
                            pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
print("confirmed publish:", verdict, "| ms:", round((time.perf_counter() - started) * 1000, 1))
print("queue holds:", channel.queue_declare("reliable", passive=True).method.message_count)
channel.queue_delete("reliable")
```

```text
confirmed publish: ack | ms: 9.3
queue holds: 1
```

Walk-through:

- The publisher received `ack` and afterwards the message really is in the queue (`queue holds: 1`).
- The confirmation time depends on the machine and Docker; for a persistent message the broker waits for the disk write, so this is the longest stage of publishing.
- `ack` means "the broker took responsibility", **not** "the consumer processed it".

A confirmation can also be negative. `nack.py`: the queue holds one message and rejects extra ones (`x-overflow: reject-publish`, more in the [advanced theory](../03-queues-and-delivery/advanced.en.md)).

```python
from rabbit_utils import channel, publisher

channel.queue_delete("tiny")
channel.queue_declare("tiny", durable=True,
                      arguments={"x-max-length": 1, "x-overflow": "reject-publish"})
for n in (1, 2):
    print(f"publish {n}:", publisher.publish("", "tiny", f"order-{n}".encode()))
channel.queue_delete("tiny")
```

```text
publish 1: ack
publish 2: nack
```

The second order did not fit and the broker reported it with `nack`. After a `nack` the publisher must retry later or report an error: the broker **did not accept** the message.

## Mandatory and Basic.Return

If no suitable queue exists for a message (an exchange without bindings, no such queue for the key), the broker by default silently drops it **and still confirms** the publication: the message was handled correctly, there is just no route for it. The flag `mandatory=True` changes that: the broker first returns the message to the publisher (`Basic.Return`, code 312 `NO_ROUTE`) and then still sends the `ack`.

`mandatory.py`:

```python
from rabbit_utils import channel, publisher

channel.exchange_declare("status", "direct")  # no queue is bound to it

verdict = publisher.publish("status", "paid", b"order-1", mandatory=True)
print("mandatory:      ", verdict, publisher.returned)
publisher.returned.clear()

verdict = publisher.publish("status", "paid", b"order-1")
print("not mandatory:  ", verdict, publisher.returned)
channel.exchange_delete("status")
```

```text
mandatory:       ack [(312, 'NO_ROUTE')]
not mandatory:   ack []
```

Walk-through:

- In both cases the publisher got `ack`: **`ack` does not prove that the message reached a queue.**
- Only with `mandatory=True` did `publisher.returned` receive the return `(312, 'NO_ROUTE')`: this is how the publisher learns about a lost route.
- If routing matters, use `mandatory` together with confirms and a return handler ([module 02](../02-exchanges-and-routing/basics.en.md#what-an-exchange-does)).

## What "at least once" guarantees

Publisher confirms and the consumer's ack together give **at-least-once** delivery: a message will not be lost but may arrive twice. A duplicate appears when the publisher repeats a publication without waiting for the confirmation (and the broker did accept it), or when a consumer crashes after the work but before the ack. Protection against duplicates is an idempotent consumer ([advanced theory](advanced.en.md#idempotent-consumer)). "Exactly once" delivery at the broker level is unattainable; it is built from "at least once" plus idempotency. A practical rule: every message should carry its own identifier (for example, the order number), by which the consumer recognizes what was already processed and skips it.

## The cost of confirms

A confirmation has to be waited for, and waiting takes time. `cost.py` publishes 200 persistent messages in two ways: waiting for the `ack` after each one, and without waiting.

```python
import time

import pika

from rabbit_utils import channel, publisher

channel.queue_declare("bulk", durable=True)
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

started = time.perf_counter()
for i in range(200):
    publisher.publish("", "bulk", b"order", persistent)  # wait for every confirmation
confirmed = time.perf_counter() - started

started = time.perf_counter()
for i in range(200):
    channel.basic_publish("", "bulk", b"order", persistent)  # fire and forget
time.sleep(0.5)
print(f"200 messages: one confirm each {confirmed * 1000:.0f} ms, no waiting (incl. 500 ms pause) "
      f"{(time.perf_counter() - started) * 1000:.0f} ms")
channel.queue_delete("bulk")
```

```text
200 messages: one confirm each 1955 ms, no waiting (incl. 500 ms pause) 739 ms
```

Walk-through: waiting for a confirmation after every message is noticeably slower than sending in a stream: across two runs the gap was 3 to 7 times (first run: 4183 ms and 585 ms). The figures depend on the machine and fluctuate a lot, but the order of magnitude is visible. That is why, with a large stream of messages, publishers do not wait for each confirmation separately: they send a batch and check the verdicts as a group. How — in the [advanced theory](advanced.en.md#throughput).

## When to use

| Situation | What to turn on |
|---|---|
| An order or a payment must not be lost | confirms + `mandatory` + durable + persistent + ack after the work |
| Loss is acceptable (metrics, progress) | plain publishing is enough |
| A routing error is critical | `mandatory` and a return handler |
| High publishing speed is needed | confirms in batches, not one by one ([advanced theory](advanced.en.md)) |
| Publishing and a DB write must be atomic | outbox (see the [recipe](../../recipes/outbox/overview.en.md)) |

| Criterion | RabbitMQ: confirms | [Kafka](../../../kafka/modules/02-producers/basics.en.md): `acks=all` | A database transaction |
|---|---|---|---|
| Write confirmation | `ack` per publication | confirmation from replicas (`acks`) | `COMMIT` |
| Reply when it cannot accept | `nack` | an error in the callback | an error |
| What is confirmed | accepted by the broker (and written, if persistent) | written to the required replicas | written |
| Route control | `mandatory` | not needed (one topic) | not needed |
| Duplicates on retry | possible | possible (without an idempotent producer) | depends on keys |

## Try it yourself

<details>
<summary>1. Publish with <code>mandatory=True</code> to the default exchange with the key of a non-existent queue. What comes back?</summary>

The same as in the example: `ack` and a return `(312, 'NO_ROUTE')` — the default exchange found no queue with that name.

</details>

<details>
<summary>2. Publish to a non-existent exchange. What verdict does the publisher get?</summary>

None: no `ack` arrives, the helper returns `timeout` after 5 seconds, and the broker closes the channel (`404 NOT_FOUND`; in a verification run `channel.is_open` became `False`). Routing to a **non-existent exchange** closes the channel instead of producing a return.

</details>

<details>
<summary>3. What if the broker is restarted right after the <code>ack</code> and the message was transient in a durable queue?</summary>

The message is lost although the publisher received `ack`: the confirmation means "accepted", and a transient message is not restored after a restart ([module 03](../03-queues-and-delivery/basics.en.md#durable-and-persistent)). Safety needs a durable queue, `delivery_mode=2` and confirms together.

</details>

## Beginner mistakes

- ❌ Treating `basic_publish` without confirms as reliable → ✅ turn on confirms.
- ❌ Treating `ack` as confirmation of the route → ✅ `mandatory`.
- ❌ A persistent message in a non-durable queue (on 4.4 such a queue cannot be created unless it is exclusive) → ✅ durable + persistent.
- ❌ Acknowledging in the consumer before the work → ✅ after.
- ❌ Assuming "exactly once" delivery → ✅ "at least once" and idempotency.
- ❌ Ignoring `nack` → ✅ retry the publication later or report an error.

## Summary

- Reliability is a chain: publisher → broker → queue → disk → consumer; every link needs protection.
- Publisher confirms tell the publisher `ack` (accepted) or `nack` (not accepted); without them the publisher does not know the fate of a message.
- `ack` does not mean the message reached a queue: if there is no route, the broker still confirms; learning about the loss takes `mandatory`.
- Publishing to a non-existent exchange closes the channel instead of returning an error in the verdict.
- Confirms and the consumer's ack together give "at least once"; an idempotent consumer absorbs duplicates.

**Next:** what to do with a message the consumer could not process — retrying forever is wrong, losing it is wrong too. That is the job of dead-letter queues and delayed retries: [module 06 · Dead-lettering and retries](../06-dead-lettering-and-retries/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — throughput, nack, transactions, idempotency
- Before: [04 · Messaging patterns](../04-messaging-patterns/basics.en.md), [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md)
- Next module: [06 · Dead-lettering and retries](../06-dead-lettering-and-retries/basics.en.md)
- Analogue: [Kafka: producers](../../../kafka/modules/02-producers/basics.en.md)

## Sources

- [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms)
- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
- [Publishers](https://www.rabbitmq.com/docs/publishers)
