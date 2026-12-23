---
title: "Flow control and performance: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 10-performance
part: 2
tags: [rabbitmq, performance, throughput, prefetch, publisher-confirms, flow-control]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Flow control and performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Reliability](../05-reliability/basics.en.md), [09 · Monitoring](../09-monitoring/basics.en.md) · **Time:** ~2 h

## What this module is about

The monitoring from [module 09](../09-monitoring/basics.en.md) showed that the orders queue is growing and consumers cannot keep up. What can be done? Adding consumers is not always possible, so it helps to know **what speed consists of** and which settings affect it. The most noticeable: the publisher waiting for confirmations, `prefetch` and the way a consumer acknowledges, message size, storage reliability.

The module answers:

1. **What determines the speed** of publishing and reading in RabbitMQ.
2. **What reliability costs**: publisher confirms and persistent messages.
3. **How to choose prefetch** and to acknowledge in batches.

After the module you will be able to measure speed on your own system, see what it is bound by and choose settings for a task. The next step is [security](../11-security/basics.en.md).

## What determines the speed

An analogy: a delivery conveyor. The speed is set by the slowest link: the courier (network), waiting for the recipient's signature (confirmations), the weight of the parcel (message size), the warehouse (disk). Only the link that is currently the bottleneck is worth speeding up, so first you measure.

```mermaid
flowchart LR
    P[Publisher] -->|network, confirms| B[Broker]
    B -->|disk: persistent, durable| Q[(Queue)]
    Q -->|prefetch, acknowledgements| C[Consumer]
```

| Factor | Effect |
|---|---|
| publisher confirms | one by one — very slow, pipelined — fast |
| consumer acknowledgements and prefetch | prefetch 1 — the slowest reading; a batch of acknowledgements — faster |
| message size | throughput in MB/s grows, in messages/s falls |
| queue type | classic, quorum and stream differ ([module 07](../07-queue-types/basics.en.md)) |
| persistent and durable | an extra write to disk |

> A benchmark you did not measure on your system proves nothing. **The absolute figures below do not carry over to your hardware:** the broker in Docker and a Python client share one machine, and between repeated runs the numbers varied by 10–40%. The **ratios** between variants are useful. The typical order of actions when speed is low: first turn on pipelined confirms and raise prefetch, then move to batch acknowledgement, and only then add consumers or change the queue type. In these experiments the speed is bound mostly by the client (one Python process), not the broker; this does not prevent comparing variants with one another.

## Preparation

A broker and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. A shared file `perf_utils.py`:

```python
import threading
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def fresh(queue_name):
    """Delete the queue and declare it again, durable and empty."""
    channel.queue_delete(queue_name)
    channel.queue_declare(queue_name, durable=True)


def rate(count, seconds):
    return f"{count / seconds:,.0f} msg/s"


def publish_pipelined(ch, queue_name, count, properties=None, body=b"x" * 100):
    """Publish `count` messages without waiting for each confirm; return the elapsed seconds."""
    confirmed, done, lock = [0], threading.Event(), threading.Lock()

    def on_confirm(frame):
        with lock:
            if isinstance(frame.method, pika.spec.Basic.Ack):
                # one frame may confirm many messages at once (multiple=True)
                confirmed[0] += (frame.method.delivery_tag - confirmed[0]) if frame.method.multiple else 1
            if confirmed[0] >= count:
                done.set()

    ch.confirm_delivery(on_confirm)
    started = time.perf_counter()
    for _ in range(count):
        ch.basic_publish("", queue_name, body, properties)
    done.wait(60)
    return time.perf_counter() - started


def publish_one_by_one(ch, queue_name, count, properties=None, body=b"x" * 100):
    """Publish and wait for each confirm before sending the next message."""
    waiting = threading.Event()
    ch.confirm_delivery(lambda frame: waiting.set())
    started = time.perf_counter()
    for _ in range(count):
        waiting.clear()
        ch.basic_publish("", queue_name, body, properties)
        waiting.wait(10)
    return time.perf_counter() - started
```

- `publish_pipelined` publishes messages in a **pipeline**: it does not wait for each confirmation but sends everything and waits until the broker confirms the last one. Confirmations arrive in a callback; one reply with `multiple=True` covers several messages.
- `publish_one_by_one` waits for a confirmation after every message — the slowest way, needed for comparison.
- `fresh` recreates a queue, `rate` formats the speed.


How to measure properly: run each variant several times, discard the first run (warm-up), compare medians rather than best values, and make sure nothing else is running on the machine during the measurement. Speed is counted by confirmed and read messages, not by the number of `basic_publish` calls.

## Publishing

`publish_speed.py` measures 20,000 messages of 100 bytes into a durable queue in three ways: with no confirms, with pipelined confirms and with a confirmation per message (the last on 1000 messages so as not to wait long).

```python
import time

import pika

from perf_utils import channel, connection, fresh, publish_one_by_one, publish_pipelined, rate

COUNT = 20000
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

for label, properties in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    plain = connection.channel()  # no confirms on this channel
    started = time.perf_counter()
    for _ in range(COUNT):
        plain.basic_publish("", "bench", b"x" * 100, properties)
    seconds = time.perf_counter() - started
    time.sleep(1)
    queued = channel.queue_declare("bench", passive=True).method.message_count
    print(f"{label:<10} no confirms:        {rate(COUNT, seconds):>14} (client side, queued {queued})")

for label, properties in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    seconds = publish_pipelined(connection.channel(), "bench", COUNT, properties)
    print(f"{label:<10} pipelined confirms: {rate(COUNT, seconds):>14}")

fresh("bench")
seconds = publish_one_by_one(connection.channel(), "bench", 1000, persistent)
print(f"{'persistent':<10} one confirm each:    {rate(1000, seconds):>14}")
channel.queue_delete("bench")
```

```text
transient  no confirms:           4,442 msg/s (client side, queued 20000)
persistent no confirms:           4,806 msg/s (client side, queued 20000)
transient  pipelined confirms:    4,557 msg/s
persistent pipelined confirms:    4,678 msg/s
persistent one confirm each:         274 msg/s
```

Walk-through:

- Without confirms the client merely puts data into the socket: this speed is the client's, not the broker's. All 20,000 messages did arrive (`queued 20000`).
- Pipelined confirms barely slowed publishing: the broker confirms in batches and the client does not wait.
- **A confirmation per message is about 17 times slower** (274 against 4678 msg/s): every message pays the full network delay. For a stream of messages you cannot wait for confirmations one by one ([module 05](../05-reliability/basics.en.md)).
- Persistent and transient barely differ in this test: on a fast disk the broker writes in batches too. On a slow disk the difference can be noticeable.

## Message size

`message_size.py`: 3000 persistent messages with pipelined confirms, different sizes.

```python
import pika

from perf_utils import channel, connection, fresh, publish_pipelined, rate

COUNT = 3000
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

for size in (100, 10_000, 100_000):
    fresh("bench")
    seconds = publish_pipelined(connection.channel(), "bench", COUNT, persistent, b"x" * size)
    print(f"{size:>7} B: {rate(COUNT, seconds):>13} = {COUNT * size / seconds / 1e6:6.1f} MB/s")
channel.queue_delete("bench")
```

```text
    100 B:   3,513 msg/s =    0.4 MB/s
  10000 B:   4,316 msg/s =   43.2 MB/s
 100000 B:     648 msg/s =   64.8 MB/s
```

As the message size grows, fewer messages per second arrive but more MB/s: for small messages the bottleneck is the per-message overhead, for large ones the bandwidth and the disk. Very large messages are better not sent through a broker: put the data into storage and a link into the message.

## Reading: prefetch and acks

`consume_speed.py` reads 10,000 messages at different `prefetch_count` values. The last variant acknowledges in a **batch**: one `basic_ack(multiple=True)` per 100 messages.

```python
import threading
import time

from perf_utils import channel, connection, fresh, publish_pipelined, rate

COUNT = 10000


def consume(prefetch, ack_every=1):
    ch = connection.channel()
    ch.basic_qos(prefetch_count=prefetch)
    done, seen = threading.Event(), [0]

    def on_message(ch, method, properties, body):
        seen[0] += 1
        if ack_every == 1:
            ch.basic_ack(method.delivery_tag)
        elif seen[0] % ack_every == 0 or seen[0] == COUNT:
            ch.basic_ack(method.delivery_tag, multiple=True)  # one frame acknowledges all up to the tag
        if seen[0] == COUNT:
            done.set()

    started = time.perf_counter()
    ch.basic_consume("bench", on_message)
    done.wait(60)
    seconds = time.perf_counter() - started
    ch.close()
    return seconds


for prefetch, ack_every in ((1, 1), (10, 1), (100, 1), (1000, 1), (1000, 100)):
    fresh("bench")
    publish_pipelined(connection.channel(), "bench", COUNT)
    label = "ack each" if ack_every == 1 else f"ack every {ack_every}"
    print(f"prefetch {prefetch:>4}, {label:<13}: {rate(COUNT, consume(prefetch, ack_every))}")
channel.queue_delete("bench")
```

```text
prefetch    1, ack each     : 342 msg/s
prefetch   10, ack each     : 2,525 msg/s
prefetch  100, ack each     : 3,824 msg/s
prefetch 1000, ack each     : 4,267 msg/s
prefetch 1000, ack every 100: 19,344 msg/s
```

Walk-through:

- `prefetch_count=1` is the slowest: the broker waits for an acknowledgement before sending the next message, and each message pays the network delay.
- Raising prefetch to tens and hundreds speeds reading up sharply (342 → 3824 msg/s), after that the gain is small.
- Acknowledging in a batch (`multiple=True`) sped reading up another 4–5 times: one frame acknowledges all messages up to the given number. This is the cheapest way to speed up a consumer if you can acknowledge with a margin (on a failure the whole unacknowledged batch returns to the queue and is processed again).
- Fair distribution of slow tasks ([module 03](../03-queues-and-delivery/basics.en.md#prefetch-and-fairness)) requires a small prefetch: this is a trade-off between speed and fairness.

## What happens under overload

If publishers send faster than the broker can accept and write, the broker slows them down itself: **flow control** throttles the connection, and when memory or disk runs short the broker **blocks** publishing connections (alarms are in [module 09](../09-monitoring/basics.en.md#health-check)). A publisher notices it as publishing slowing down or the connection going into the `blocked` state. Details and an experiment with the disk alarm are in the [advanced theory](advanced.en.md#flow-control).

## When to use

| Task | Setting |
|---|---|
| Many messages, loss is unacceptable | pipelined confirms + persistent |
| Fast short tasks | prefetch of tens to hundreds, batch acknowledgement |
| Long tasks, fair distribution | prefetch 1–5 |
| Large files | storage + a link in the message |
| Maximum speed, loss acceptable | transient, no confirms, `auto_ack` |

| Criterion | RabbitMQ | [Kafka](../../../kafka/modules/10-performance/basics.en.md) | A direct HTTP call |
|---|---|---|---|
| The main publishing lever | pipelined confirms | batching (`linger.ms`, `batch.size`) | a connection pool |
| The main reading lever | prefetch and batch acknowledgement | fetch size, number of consumers | parallelism |
| The price of reliability | disk writes, confirmations | `acks=all`, replication | repeated requests |
| Large messages | not recommended | configurable, but not recommended | streaming transfer |

## Try it yourself

<details>
<summary>1. Raise the count for "one confirmation per message" in <code>publish_speed.py</code> from 1000 to 5000. Does the speed change?</summary>

The speed (in messages per second) stays about the same, while the time grows in proportion: each message pays the same delay, so throughput does not depend on the count (in a verification run 270 msg/s for 1000 and 305 msg/s for 3000).

</details>

<details>
<summary>2. Set <code>ack_every=1000</code> with <code>prefetch=100</code> in <code>consume_speed.py</code>. What happens?</summary>

The consumer stalls: the broker will not send more than 100 unacknowledged messages, and the next acknowledgement is only after the 1000th. In a verification run exactly 100 messages were received. Batch acknowledgement must be at least as frequent as the prefetch.

</details>

<details>
<summary>3. Why is the speed "with no confirms" meaningless?</summary>

The client only puts messages into a network buffer and does not know whether they arrived: this is the client's speed, not the broker's. Measure the speed by confirmed messages.

</details>

## Beginner mistakes

- ❌ Trusting other people's benchmarks → ✅ measure on your own system.
- ❌ Publishing without confirms for speed when messages matter → ✅ pipelined confirms.
- ❌ Waiting for a confirmation after every message → ✅ a pipeline or a batch.
- ❌ `prefetch_count=1` for fast short tasks → ✅ prefetch of tens or hundreds.
- ❌ Pushing multi-megabyte messages through the broker → ✅ a link to an object in storage.
- ❌ Measuring the client's speed instead of the broker's → ✅ count confirmed and read messages.
- ❌ Acknowledging in batches less often than `prefetch` → ✅ an interval no larger than `prefetch`.

## Summary

- Speed is set by the narrowest link: network, confirmations, message size, disk, prefetch.
- A confirmation per message is tens of times slower than pipelined: for a stream of messages you cannot wait one by one.
- `prefetch_count=1` is the slowest reading; tens to hundreds speed it up sharply; batch acknowledgement (`multiple=True`) speeds it up further.
- Small messages hit per-message overhead, large ones hit bandwidth and disk; very large ones are better kept outside the broker.
- Absolute figures do not carry between systems: compare variants on your own.

**Next:** the broker is fast, but people and applications talk to it, and not all of them should do everything. Who may read and write what, and how to protect the connection — [module 11 · Security](../11-security/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — multiple acknowledgements, queue types, flow control
- Before: [09 · Monitoring and operations](../09-monitoring/basics.en.md), [05 · Reliability](../05-reliability/basics.en.md)
- Next module: [11 · Security](../11-security/basics.en.md)
- Analogue: [Kafka: performance](../../../kafka/modules/10-performance/basics.en.md)

## Sources

- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
- [Consumer Prefetch](https://www.rabbitmq.com/docs/consumer-prefetch)
- [Publishers](https://www.rabbitmq.com/docs/publishers)
