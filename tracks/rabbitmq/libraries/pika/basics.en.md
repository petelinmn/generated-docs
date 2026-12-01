---
title: "pika: basics"
lang: en
track: rabbitmq
kind: library
doc: basics
slug: pika
part: 2
tags: [rabbitmq,pika,python,publisher-confirms,heartbeat,thread-safety]
versions: "pika 1.5.0; RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# pika: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

```bash
pip install "pika<2"
```

Creating a `BlockingConnection` in 1.5.0 warns that it will be removed in 2.0, hence the version bound.

## Connect, publish, consume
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

```text
received b'hi'
```

What matters here:

- an empty exchange name is the default exchange, the routing key equals the queue name;
- `delivery_mode=Persistent` and `durable=True` are both needed for a message to survive a restart;
- `mandatory=True` with confirms reports a message that matched no queue;
- `basic_qos` limits the number of unacknowledged messages;
- `consume(..., inactivity_timeout=1)` yields `(None, None, None)` when there are no messages.

## Address

`pika.URLParameters("amqp://guest:guest@127.0.0.1:5672/%2F?heartbeat=30")` is the same as a string; `%2F` is the `/` virtual host.

## Related materials

- [Acknowledgements and prefetch](../../modules/03-queues-and-delivery/basics.en.md)
