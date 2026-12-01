---
title: "aio-pika: RabbitMQ with asyncio"
lang: en
track: rabbitmq
kind: library
doc: overview
slug: aio-pika
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,aio-pika,asyncio,python,connect-robust,publisher-confirms]
versions: "aio-pika 10.2.3 (aiormq 7.2.6); RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# aio-pika: RabbitMQ with asyncio

🌐 [Русский](overview.ru.md) · **English**

> An asynchronous client on top of aiormq with an object API and automatic reconnection.

## Key ideas

- `connect_robust` restores the connection, channels and declared objects.
- Publisher confirms and `mandatory` are on by default.
- `message.process()` acknowledges on success and rejects on an exception.
- Handler concurrency is limited by prefetch.

## Minimal example
```python
import asyncio

import aio_pika


async def main():
    connection = await aio_pika.connect_robust("amqp://guest:guest@127.0.0.1/")
    async with connection:
        channel = await connection.channel()  # publisher confirms are on by default
        await channel.set_qos(prefetch_count=10)
        queue = await channel.declare_queue("hello.aio", durable=True)
        await queue.purge()

        await channel.default_exchange.publish(
            aio_pika.Message(b"hi", delivery_mode=aio_pika.DeliveryMode.PERSISTENT),
            routing_key=queue.name)

        try:
            async with queue.iterator(timeout=1) as messages:
                async for message in messages:
                    async with message.process():  # ack on success, reject on exception
                        print("received", message.body)
        except TimeoutError:
            print("no more messages")


asyncio.run(main())
```

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | connecting, publishing, reading |
| [2. Advanced theory](advanced.en.md) | concurrency, rejection, reconnection |
| [3. Expert theory](expert.en.md) | reference, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rabbitmq aio-pika level 5` |
| 6. Tests | not created yet — `/learn rabbitmq aio-pika level 6` |

## Related materials

- [pika](../pika/overview.en.md) — the synchronous client
- [asyncio](../../../python/overview.en.md)
- [05 · Reliability](../../modules/05-reliability/overview.en.md)
