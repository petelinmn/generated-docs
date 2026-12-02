---
title: "Flow control and performance: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 10-performance
part: 3
tags: [rabbitmq, performance, throughput, publisher-confirms, prefetch, message-size, benchmark]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Flow control and performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Reliability](../05-reliability/basics.en.md), [09 · Monitoring](../09-monitoring/basics.en.md) · **Time:** ~1.5 h

## How the code was verified

One RabbitMQ 4.4.1 node in Docker (Docker Desktop on Windows, container `learn-rmq`) and pika 1.5.0 on the same machine; the outputs are copied from the runs. **Absolute numbers do not carry over to your hardware and network:** the broker and the client share one machine, there is one Python client process, and repeated runs differed by 10–40 %. The **ratios** between variants are what is useful. The common setup with helpers (`publish_confirmed_pipeline` publishes with pipelined confirms, as in [module 05](../05-reliability/advanced.en.md#throughput), and returns the elapsed time):

```python
import subprocess, threading, time
import pika

conn = pika.Connection(pika.ConnectionParameters("localhost"))
ch = conn.channel()

def fresh(q, **args):
    ch.queue_delete(q)
    ch.queue_declare(q, durable=True, arguments=args)

def rate(n, seconds):
    return f"{n / seconds:,.0f} msg/s"

def publish_confirmed_pipeline(channel, q, n, props=None, body=b"x" * 100):
    """Publish n messages without waiting for each confirm; return the elapsed seconds."""
    acked, done, lock = [0], threading.Event(), threading.Lock()
    def on_confirm(frame):
        with lock:
            if isinstance(frame.method, pika.spec.Basic.Ack):
                acked[0] += (frame.method.delivery_tag - acked[0]) if frame.method.multiple else 1
            if acked[0] >= n:
                done.set()
    channel.confirm_delivery(on_confirm)
    start = time.perf_counter()
    for _ in range(n):
        channel.basic_publish("", q, body, props)
    done.wait(60)
    return time.perf_counter() - start
```

> A benchmark that was not measured on your system proves nothing. Measure under your own load: message size, number of publishers and consumers, queue type, disk, network.

## What determines speed

| Factor | Effect |
|---|---|
| publisher confirms | one by one — very slow, pipelined — fast |
| consumer acks and prefetch | prefetch 1 — the slowest reading |
| message size | MB/s rises, messages/s falls |
| queue type | classic, quorum and stream differ |
| persistent and durable | extra disk writes |

## Publishing

20,000 messages of 100 bytes into a durable queue, no confirms (measured on the client side):

```python
N = 20000
persistent = pika.BasicProperties(delivery_mode=2)
for label, props in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    x = conn.channel()                                   # no confirms on this channel
    start = time.perf_counter()
    for _ in range(N):
        x.basic_publish("", "bench", b"x" * 100, props)
    seconds = time.perf_counter() - start
    time.sleep(1)
    print(f"publish {label} no confirms: {rate(N, seconds)} (client side)")
    print("   queued:", ch.queue_declare("bench", passive=True).method.message_count)
```

```text
publish transient no confirms: 46,927 msg/s (client side)
   queued: 20000
publish persistent no confirms: 46,130 msg/s (client side)
   queued: 20000
```

Without confirms the client merely pushes data into a socket: that rate is not the broker's rate. With pipelined confirms:

```python
for label, props in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    seconds = publish_confirmed_pipeline(conn.channel(), "bench", N, props)
    print(f"publish {label} pipelined confirms: {rate(N, seconds)}")
```

```text
publish transient pipelined confirms: 26,205 msg/s
publish persistent pipelined confirms: 27,323 msg/s
```

- Confirms cost throughput (≈26k against ≈47k messages/s) but give certainty of delivery ([module 05](../05-reliability/basics.en.md)).
- Persistent and transient barely differed in this test: the disk is fast and the broker writes to disk in batches. On a slow disk the difference can be larger.

## Message size

3000 persistent messages with confirms:

```python
N = 3000
persistent = pika.BasicProperties(delivery_mode=2)
for size in (100, 10_000, 100_000):
    fresh("bench")
    seconds = publish_confirmed_pipeline(conn.channel(), "bench", N, persistent, b"x" * size)
    print(f"size {size:>7} B persistent confirmed: {rate(N, seconds)} = {N * size / seconds / 1e6:.1f} MB/s")
```

```text
size     100 B persistent confirmed: 24,849 msg/s = 2.5 MB/s
size   10000 B persistent confirmed: 13,550 msg/s = 135.5 MB/s
size  100000 B persistent confirmed: 1,701 msg/s = 170.1 MB/s
```

As size grows there are fewer messages per second but more MB/s: for small messages the bottleneck is per-message overhead, for large ones bandwidth and disk. Very large messages are better kept out of the broker: put the data in storage and a reference in the message.

## Reading: prefetch and acks

10,000 messages, the consumer acks each:

```python
N = 10000
fresh("bench")
publish_confirmed_pipeline(conn.channel(), "bench", N)

def consume(prefetch, ack_every=1):
    x = conn.channel()
    x.basic_qos(prefetch_count=prefetch)
    done, count = threading.Event(), [0]
    def cb(c, m, p, b):
        count[0] += 1
        if ack_every == 1:
            c.basic_ack(m.delivery_tag)
        elif count[0] % ack_every == 0 or count[0] == N:
            c.basic_ack(m.delivery_tag, multiple=True)   # one frame acks everything up to the tag
        if count[0] == N:
            done.set()
    start = time.perf_counter()
    tag = x.basic_consume("bench", cb)
    done.wait(60)
    seconds = time.perf_counter() - start
    x.close()
    return seconds

for prefetch in (1, 10, 100, 1000):
    ch.queue_purge("bench")
    publish_confirmed_pipeline(conn.channel(), "bench", N)
    print(f"consume prefetch {prefetch:>4}, ack each: {rate(N, consume(prefetch))}")
```

```text
consume prefetch    1, ack each: 1,251 msg/s
consume prefetch   10, ack each: 8,550 msg/s
consume prefetch  100, ack each: 21,794 msg/s
consume prefetch 1000, ack each: 31,525 msg/s
```

`prefetch_count=1` is the slowest: the broker waits for an ack before sending the next message, so every message pays a network round trip. Raising prefetch to a hundred speeds reading up sharply, beyond that the gain is small. Fair distribution of slow tasks ([module 03](../03-queues-and-delivery/basics.en.md#prefetch-and-fairness)) needs a small prefetch: that is the trade-off.

## Common beginner mistakes

- ❌ Believing other people's benchmarks → ✅ measure on your own system.
- ❌ Publishing without confirms for speed when messages matter → ✅ pipelined confirms.
- ❌ `prefetch_count=1` for fast short tasks → ✅ prefetch of tens or hundreds.
- ❌ Pushing multi-megabyte messages through the broker → ✅ a reference to an object in storage.
- ❌ Measuring the client's speed instead of the broker's → ✅ count confirmed and consumed messages.

## Related materials

- Next: [advanced theory](advanced.en.md) — multiple acks, queue types, flow control
- Before: [09 · Monitoring and operations](../09-monitoring/basics.en.md), [05 · Reliability](../05-reliability/basics.en.md)
- Next module: [11 · Security](../11-security/overview.en.md)

## Sources

- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
- [Consumer Prefetch](https://www.rabbitmq.com/docs/consumer-prefetch)
- [Publishers](https://www.rabbitmq.com/docs/publishers)
