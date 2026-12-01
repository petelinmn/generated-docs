---
title: "aio-pika: продвинутый уровень"
lang: ru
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

# aio-pika: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Параллельные обработчики

`queue.consume` запускает обработчики одновременно; их число ограничивает prefetch.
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

## Что делать при ошибке

`message.process(requeue=False)` (по умолчанию) отклоняет сообщение без возврата: без dead-letter-обменника оно пропадает. С `requeue=True` сообщение вернулось в очередь и пришло с `redelivered=True`. Бесконечный возврат ломаного сообщения — частая ошибка; настройте [dead-lettering](../../modules/06-dead-lettering-and-retries/overview.ru.md).

## Переподключение

После `rabbitmqctl close_all_connections` объект `connect_robust` восстановился сам: временная эксклюзивная очередь объявилась снова, и публикация в неё прошла. Восстанавливается топология, а не потерянные публикации: операция, прерванная обрывом, должна быть повторена приложением.
