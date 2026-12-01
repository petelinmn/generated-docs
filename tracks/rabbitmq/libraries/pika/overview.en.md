---
title: "pika: the RabbitMQ client for Python"
lang: en
track: rabbitmq
kind: library
doc: overview
slug: pika
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,pika,python,publisher-confirms,heartbeat,thread-safety]
versions: "pika 1.5.0; RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# pika: the RabbitMQ client for Python

🌐 [Русский](overview.ru.md) · **English**

> An AMQP 0-9-1 client for Python. In version 1.5.0 `BlockingConnection` is deprecated: a thread-safe `Connection` has appeared next to it.

> The track modules use `pika.Connection`, the new thread-safe class (the same as `pika.adapters.thread_safe_connection.Connection`). This page uses `BlockingConnection`: most existing code has it and its synchronous confirms are convenient, but it is deprecated, so install `pika<2`.

## Key ideas

- `BlockingConnection` is simple but does everything on your thread: a slow handler stops heartbeats.
- `confirm_delivery()` makes publishing wait for the broker's confirmation.
- A channel-level error closes the channel, not the connection.
- The new `adapters.thread_safe_connection.Connection` does I/O on a separate thread.

## Minimal example
```python
import pika

connection = pika.BlockingConnection(pika.ConnectionParameters("127.0.0.1"))
channel = connection.channel()
channel.queue_declare("hello", durable=True)
channel.queue_purge("hello")
channel.confirm_delivery()  # basic_publish now waits for the broker

channel.basic_publish("", "hello", b"hi", pika.BasicProperties(
    delivery_mode=pika.DeliveryMode.Persistent), mandatory=True)

channel.basic_qos(prefetch_count=10)
for method, properties, body in channel.consume("hello", inactivity_timeout=1):
    if method is None:
        break
    print("received", body)
    channel.basic_ack(method.delivery_tag)
channel.cancel()
connection.close()
```

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | connecting, publishing, consuming |
| [2. Advanced theory](advanced.en.md) | errors, slow handlers, threads |
| [3. Expert theory](expert.en.md) | reference, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rabbitmq pika level 5` |
| 6. Tests | not created yet — `/learn rabbitmq pika level 6` |

## Related materials

- [01 · The AMQP model](../../modules/01-messaging-basics/overview.en.md), [05 · Reliability](../../modules/05-reliability/overview.en.md)
- [aio-pika](../aio-pika/overview.en.md) — the asyncio option
