---
title: "aio-pika: advanced"
lang: en
track: rabbitmq
kind: library
doc: advanced
slug: aio-pika
part: 2
tags: [rabbitmq,aio-pika,asyncio,python,connect-robust,publisher-confirms]
versions: "aio-pika 10.2.3 (aiormq 7.2.6); RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# aio-pika: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Concurrent handlers

`queue.consume` runs handlers concurrently; prefetch limits their number.
```python
import asyncio

import aio_pika


async def main():
    connection = await aio_pika.connect_robust("amqp://guest:guest@127.0.0.1/")
    async with connection:
        channel = await connection.channel()
        await channel.set_qos(prefetch_count=5)  # at most 5 handlers run at once
        queue = await channel.declare_queue("jobs.aio", durable=True)
        await queue.purge()

        active = peak = handled = 0
        done = asyncio.Event()

        async def on_message(message):
            nonlocal active, peak, handled
            async with message.process():
                active += 1
                peak = max(peak, active)
                await asyncio.sleep(0.2)
                active -= 1
            handled += 1
            if handled == 20:
                done.set()

        for i in range(20):
            await channel.default_exchange.publish(aio_pika.Message(b"job"), routing_key=queue.name)
        tag = await queue.consume(on_message)
        await done.wait()
        await queue.cancel(tag)
        print("handled:", handled, "| peak concurrency:", peak)


asyncio.run(main())
```

```text
handled: 20 | peak concurrency: 5
```

## What to do on an error

`message.process(requeue=False)` (the default) rejects without requeueing: without a dead letter exchange the message is gone. With `requeue=True` it returned to the queue and arrived with `redelivered=True`. Endlessly requeueing a broken message is a common mistake; set up [dead-lettering](../../modules/06-dead-lettering-and-retries/overview.en.md).

## Reconnection

After `rabbitmqctl close_all_connections` the `connect_robust` object recovered by itself: a temporary exclusive queue was declared again and publishing to it worked. Topology is restored, lost publishes are not: an operation interrupted by a break must be repeated by the application.
