---
title: "Queues and delivery: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 03-queues-and-delivery
part: 1
tags: [rabbitmq, queue, acknowledgement, prefetch, durability, redelivery, persistent-message]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Queues and delivery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Messaging basics and the AMQP model](../01-messaging-basics/basics.en.md), [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 02](../02-exchanges-and-routing/basics.en.md) an exchange sorted messages into queues. Now a message sits in the shop's `orders` queue, and the most important part begins: how it reaches a handler without being lost on the way. A handler may crash in the middle of its work, be slow, and the broker itself may restart.

The module answers:

1. **How the broker learns that a message was processed**, and what it does when the handler crashed (acknowledgements `ack`, `nack`, `reject`).
2. **How to distribute work fairly among several consumers** (prefetch).
3. **What survives a broker restart** and what disappears (durable queues and persistent messages).

After the module you will be able to write a consumer that does not lose orders on failure and to choose a prefetch value for the task speed. The next step is [messaging patterns](../04-messaging-patterns/basics.en.md), where these mechanisms are assembled into working schemes.

## How delivery works

An analogy: a restaurant kitchen. A waiter (producer) hangs order tickets on a rail (queue). A cook (consumer) takes a ticket and cooks, but **the ticket stays in the cook's hand instead of being thrown away**. Only when the dish is served does the cook mark "done" and the ticket is written off. If the cook left without marking it, the ticket returns to the rail and another cook makes the dish. If a slow cook is given one ticket at a time while a fast cook stands idle, work is distributed badly. That is what prefetch is about: how many tickets a cook may hold at once.

```mermaid
sequenceDiagram
    participant Q as Queue orders
    participant C as Consumer
    Q->>C: delivery (delivery_tag=1)
    Note over Q: message "in work":<br/>not ready, not deleted
    alt processed
        C->>Q: basic_ack(1)
        Note over Q: message deleted
    else failure
        C->>Q: basic_nack(1, requeue=True)
        Note over Q: message back in the queue
    else consumer died
        Note over Q: connection closed —<br/>the message returns by itself
    end
```

Key concepts:

- A **delivery** is the broker handing a message to a consumer. Each delivery gets a number on the channel, the `delivery_tag`; the result is reported by it.
- An **acknowledgement** (ack) is the consumer's reply "processed". Until it arrives the message is **not deleted**; it counts as unacknowledged.
- **Prefetch** is the maximum number of unacknowledged messages the broker hands a consumer in advance.
- A **durable queue** survives a broker restart. A **persistent message** is written to disk so that it can survive a restart.

## Preparation

A broker and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. A shared `rabbit_utils.py` for the experiments:

```python
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def count(queue_name):
    """Number of ready messages (not counting unacknowledged ones), after a short pause."""
    time.sleep(0.3)  # publishing is asynchronous: give the broker a moment
    return channel.queue_declare(queue_name, passive=True).method.message_count


def fresh(queue_name, **arguments):
    """Delete the queue and declare it again, durable and empty."""
    channel.queue_delete(queue_name)
    channel.queue_declare(queue_name, durable=True, arguments=arguments or None)
```

- `count` returns the number of **ready** messages: a passive declaration (`passive=True`) only reads the queue state. Unacknowledged messages are not included.
- `fresh` recreates a durable queue so that every experiment starts with an empty queue. The queues are durable because [RabbitMQ 4.4 does not create queues that are neither durable nor exclusive](../01-messaging-basics/basics.en.md#queues-must-be-durable-or-exclusive).

## Ack, nack, reject

For every delivery the consumer reports the result to the broker with one of three calls:

| Call | Meaning | What happens to the message |
|---|---|---|
| `basic_ack(tag)` | processed | deleted |
| `basic_nack(tag, requeue=…)` | failed; `multiple=True` for many at once | with `requeue=True` back to the queue, otherwise discarded |
| `basic_reject(tag, requeue=…)` | failed, one message | same as `nack` |

With `requeue=False` the message is discarded or, if the queue has a dead-letter exchange configured, goes there ([module 06](../06-dead-lettering-and-retries/basics.en.md)).

`ack_modes.py` takes three jobs and answers each differently:

```python
from rabbit_utils import channel, count, fresh

fresh("jobs")
for i in range(3):
    channel.basic_publish("", "jobs", f"job-{i}".encode())

first, _, _ = channel.basic_get("jobs")
second, _, _ = channel.basic_get("jobs")
third, _, _ = channel.basic_get("jobs")
print("ready while three are unacknowledged:", count("jobs"))

channel.basic_ack(first.delivery_tag)                       # done
channel.basic_nack(second.delivery_tag, requeue=True)       # failed, try again
channel.basic_reject(third.delivery_tag, requeue=False)     # failed, drop
print("ready after ack / nack+requeue / reject+drop:", count("jobs"))

method, _, body = channel.basic_get("jobs")
print("requeued message:", body, "redelivered:", method.redelivered)
channel.basic_ack(method.delivery_tag)
channel.queue_delete("jobs")
```

```text
ready while three are unacknowledged: 0
ready after ack / nack+requeue / reject+drop: 1
requeued message: b'job-1' redelivered: True
```

Walk-through:

- While three messages are received but unacknowledged, **0** are ready in the queue: the consumer owns them.
- After the replies the queue holds **1** message. `job-0` was acknowledged and deleted, `job-2` was discarded (`requeue=False`), `job-1` came back.
- The returned message arrives with `redelivered: True`: this is how a consumer learns that processing was attempted before and it must be ready for a duplicate.

## A dead consumer returns its messages

Acknowledgement also covers the failure of the consumer itself. If a connection closes while messages are unacknowledged, the broker returns them to the queue.

`crash.py`: a "worker" takes a message and closes the connection without acknowledging anything.

```python
import time

import pika

from rabbit_utils import channel, fresh

fresh("jobs")
channel.basic_publish("", "jobs", b"job-crash")

worker = pika.Connection(pika.ConnectionParameters("localhost"))
worker.channel().basic_get("jobs")  # takes the message and never acknowledges it
worker.close()                      # the "crash"
time.sleep(0.5)

method, _, body = channel.basic_get("jobs")
print("after the worker died:", body, "redelivered:", method.redelivered)
channel.basic_ack(method.delivery_tag)
channel.queue_delete("jobs")
```

```text
after the worker died: b'job-crash' redelivered: True
```

The message did not vanish: the broker returned it and the next consumer received it with `redelivered: True`. This is the basis of the **at-least-once** guarantee: a message cannot be lost but may arrive twice (if the worker finished the job but crashed before acknowledging). That is why handlers are written to be **idempotent**: processing again must not break the result. The rule: acknowledge **after** the work is done, not before.

## Prefetch and fairness

By default the broker gives a consumer as many messages as the queue has. If the consumer is slow or stuck, it holds a pile of unacknowledged messages while a second, idle consumer gets nothing. `basic_qos(prefetch_count=N)` limits the number of **unacknowledged** messages a consumer holds: until `N` are acknowledged, the broker sends no new ones.

`prefetch.py` starts two consumers on separate connections. A **never acknowledges** (imitating a hung one), B acknowledges at once. Six messages are already in the queue; the prefetch value is passed as an argument.

```python
import sys
import time

import pika

from rabbit_utils import channel, fresh


def consumer(name, prefetch, acknowledge, log):
    """Subscribe on a separate connection; `acknowledge` says whether it confirms messages."""
    connection = pika.Connection(pika.ConnectionParameters("localhost"))
    ch = connection.channel()
    ch.basic_qos(prefetch_count=prefetch)  # 0 means no limit

    def on_message(ch, method, properties, body):
        log.setdefault(name, []).append(body.decode())
        if acknowledge:
            ch.basic_ack(method.delivery_tag)

    ch.basic_consume("tasks", on_message)
    return connection


prefetch = int(sys.argv[1])
fresh("tasks")
for i in range(6):
    channel.basic_publish("", "tasks", f"t{i}".encode())
time.sleep(0.3)

log = {}
stuck = consumer("A", prefetch, False, log)   # never acknowledges
time.sleep(0.5)
healthy = consumer("B", prefetch, True, log)  # acknowledges at once
time.sleep(1)
print(f"prefetch={prefetch}:", log)
stuck.close()
healthy.close()
channel.queue_delete("tasks")
```

Running `py prefetch.py 1`, `py prefetch.py 0` and `py prefetch.py 2`:

```text
prefetch=1: {'A': ['t0'], 'B': ['t1', 't2', 't3', 't4', 't5']}
prefetch=0: {'A': ['t0', 't1', 't2', 't3', 't4', 't5']}
prefetch=2: {'A': ['t0', 't1'], 'B': ['t2', 't3', 't4', 't5']}
```

Walk-through:

- `prefetch=1`: A received `t0`, did not acknowledge and **received nothing more**: its quota is used up. B processed the other five messages.
- `prefetch=0` (no limit): A took **all six** messages and sits on them. B got nothing although it is free. The messages would stay stuck until A's connection closes.
- `prefetch=2`: A holds two, the rest go to B. The larger the prefetch, the more messages can get stuck at a hung consumer.

How to choose: for **long tasks** (seconds or more) use prefetch 1 so that work is handed out as consumers become free; for **fast** ones (milliseconds) use more (tens or hundreds), otherwise the consumer idles waiting for each message over the network. Start small and increase while throughput grows.

## Durable and persistent

A broker restart wipes everything that is not on disk:

| What | Survives a restart |
|---|---|
| non-durable queue | no (and RabbitMQ 4.4 creates one only if it is exclusive) |
| durable queue | the queue itself — yes |
| a message in it | only if persistent (`delivery_mode=2`) |

A durable queue alone is not enough: transient messages in it still disappear. An experiment of two scripts with a restart between them.

`durable_before.py`:

```python
import pika

from rabbit_utils import channel, count, fresh

fresh("persist-demo")
channel.basic_publish("", "persist-demo", b"transient")
channel.basic_publish("", "persist-demo", b"persistent",
                      pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
print("before restart:", count("persist-demo"))
```

Restart the broker and wait until it is ready:

```bash
docker restart learn-rabbit
docker exec learn-rabbit rabbitmq-diagnostics -q check_running   # repeat until the command succeeds
```

`durable_after.py`:

```python
from rabbit_utils import channel, count

print("after restart:", count("persist-demo"))
print([channel.basic_get("persist-demo", auto_ack=True)[2]])
channel.queue_delete("persist-demo")
```

```text
before restart: 2
after restart: 1
[b'persistent']
```

The queue survived (it is durable), and of the two messages only the one published with `delivery_mode=2` remained. "Persistent" alone does not guarantee safety: the broker does not write a message to disk instantly, and between publishing and writing it can still be lost. That gap is closed by publisher confirms — [module 05](../05-reliability/basics.en.md).

## When to use

| Scenario | Setup |
|---|---|
| An order must not be lost | ack after processing + durable queue + persistent messages |
| Long tasks on several workers | prefetch 1 |
| Many small fast messages | larger prefetch (tens) |
| Loss is acceptable (metrics, progress) | `auto_ack=True`, transient messages |
| A "poison" message that always fails | `requeue=False` and dead-lettering ([module 06](../06-dead-lettering-and-retries/basics.en.md)) |

| Criterion | RabbitMQ queue with ack | [Kafka](../../../kafka/modules/03-consumers-and-groups/basics.en.md) (offsets) | A jobs table in a database |
|---|---|---|---|
| What counts as "processed" | an acknowledged message is deleted | the offset moved on, the message stays in the log | the row is marked in a status |
| Return on failure | automatic when the connection drops | the consumer rereads from the last offset | needs manual logic |
| Rejecting one message | `nack` without blocking the others | needs a separate write to a "dead" topic | possible, manually |
| Rereading old data | no, after ack the message is gone | yes, until retention expires | yes |

## Try it yourself

<details>
<summary>1. Acknowledge the same message twice (<code>basic_ack</code> with the same <code>delivery_tag</code>). What happens?</summary>

The broker closes the channel with the error `406 PRECONDITION_FAILED - unknown delivery tag`: after the first `ack` the broker no longer has such a delivery. Acknowledge exactly once per delivery.

</details>

<details>
<summary>2. Run <code>prefetch.py</code> with <code>prefetch=3</code>. How many messages does the hung A get?</summary>

Three: `t0`, `t1`, `t2`. B gets the other three. The number of "stuck" messages always equals the prefetch (if the queue holds that many).

</details>

<details>
<summary>3. Publish a persistent message to a queue declared <code>exclusive</code> and restart the broker. Does the message survive?</summary>

No: an exclusive queue belongs to a connection and disappears with it, and a restart drops every connection. Persistent protects a message from a restart only in a **durable** queue.

</details>

## Beginner mistakes

- ❌ A durable queue but transient messages → ✅ also `delivery_mode=2`.
- ❌ No prefetch with slow tasks → ✅ `basic_qos(prefetch_count=1)`.
- ❌ Forgetting to acknowledge → ✅ unacknowledged messages pile up and return only when the connection drops.
- ❌ Requeueing a "poison" message forever (`requeue=True`) → ✅ `requeue=False` plus a DLX.
- ❌ Acknowledging before the work is done → ✅ acknowledge last.
- ❌ Acknowledging one delivery twice → ✅ `406 PRECONDITION_FAILED`.

## Summary

- A message leaves the queue only after an acknowledgement; until then it is "in work" at the consumer.
- `ack` means done, `nack` and `reject` mean failure; `requeue=True` returns the message, `requeue=False` discards it or sends it to dead-lettering.
- If a consumer dies without an ack, the broker returns the messages flagged `redelivered`: the at-least-once guarantee requires idempotent handlers.
- Prefetch limits the unacknowledged messages a consumer holds: 1 for long tasks, more for fast ones; with no limit a hung consumer takes everything.
- Only a durable queue and persistent messages in it survive a restart.
- Persistent does not protect against loss between publishing and writing: that needs publisher confirms.

**Next:** queues and acknowledgements are ready, and working schemes can be built from them — task distribution, publish-subscribe, request-reply. See [module 04 · Messaging patterns](../04-messaging-patterns/basics.en.md). Message lifetime and queue limits are in the [advanced theory](advanced.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — TTL, length limits, queue lifetime
- Before: [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md)
- Next module: [04 · Messaging patterns](../04-messaging-patterns/basics.en.md)
- Analogue: [Kafka: consumers and groups](../../../kafka/modules/03-consumers-and-groups/basics.en.md)

## Sources

- [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms)
- [Consumer Prefetch](https://www.rabbitmq.com/docs/consumer-prefetch)
- [Queues](https://www.rabbitmq.com/docs/queues)
- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
