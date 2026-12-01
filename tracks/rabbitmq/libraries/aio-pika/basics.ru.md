---
title: "aio-pika: основы"
lang: ru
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

# aio-pika: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

```bash
pip install aio-pika
```

## Публикация и чтение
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

- Публикуют не в канал, а в объект обменника; `channel.default_exchange` — default exchange.
- `queue.iterator(timeout=1)` по истечении времени бросает `TimeoutError`.
- `message.process()` — контекстный менеджер подтверждения.
- Одиночное чтение — `await queue.get()`; на пустой очереди бросает `QueueEmpty`, с `fail=False` возвращает `None`.

## Связанные материалы

- [Подтверждения](../../modules/03-queues-and-delivery/basics.ru.md)
