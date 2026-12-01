---
title: "aio-pika: RabbitMQ на asyncio"
lang: ru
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

# aio-pika: RabbitMQ на asyncio

🌐 **Русский** · [English](overview.en.md)

> Асинхронный клиент поверх aiormq с объектным API и автоматическим переподключением.

## Ключевые идеи

- `connect_robust` восстанавливает соединение, каналы и объявленные объекты.
- Подтверждения издателя и `mandatory` включены по умолчанию.
- `message.process()` подтверждает при успехе и отклоняет при исключении.
- Одновременность обработчиков ограничивается prefetch.

## Минимальный пример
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

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | соединение, публикация, чтение |
| [2. Продвинутая теория](advanced.ru.md) | параллельность, отклонение, переподключение |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq aio-pika level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq aio-pika level 6` |

## Связанные материалы

- [pika](../pika/overview.ru.md) — синхронный клиент
- [asyncio](../../../python/overview.ru.md)
- [05 · Надёжность](../../modules/05-reliability/overview.ru.md)
