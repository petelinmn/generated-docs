---
title: "aio-pika: basics"
lang: en
track: rabbitmq
kind: library
doc: basics
slug: aio-pika
part: 2
tags: [rabbitmq,aio-pika,asyncio,python,connect-robust,publisher-confirms]
versions: "aio-pika 10.2.3 (aiormq 7.2.6); RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# aio-pika: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

```bash
pip install aio-pika
```

## Publishing and reading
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

```text
received b'hi'
no more messages
```

- You publish to an exchange object, not to the channel; `channel.default_exchange` is the default exchange.
- `queue.iterator(timeout=1)` raises `TimeoutError` when the time passes.
- `message.process()` is an acknowledging context manager.
- A single read is `await queue.get()`; on an empty queue it raises `QueueEmpty`, with `fail=False` it returns `None`.

## Related materials

- [Acknowledgements](../../modules/03-queues-and-delivery/basics.en.md)
