---
title: "Очередь задач с повторами: продакшен"
lang: ru
track: rabbitmq
kind: recipe
doc: advanced
slug: task-queue-with-retries
part: 2
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Очередь задач с повторами: продакшен

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Почему порядок «публикация, потом ack»

Если процесс упадёт между ними, оригинал вернётся и копия уже есть: задача выполнится дважды. Обратный порядок терял бы задачу. Значит обработчик должен быть идемпотентным ([надёжность](../../modules/05-reliability/advanced.ru.md#идемпотентный-потребитель)).

## Почему одна задержка на очередь

TTL истекает у головы очереди. Если класть в одну retry-очередь сообщения с разными TTL, долгое сообщение в начале задержит короткие за ним. Для растущей паузы заведите несколько очередей: `tasks.retry.1s`, `tasks.retry.10s`, `tasks.retry.60s`.

## Встроенный отложенный повтор (4.3+)

Quorum-очередь может сама задерживать возвращённые сообщения: `x-delayed-retry-type`, `x-delayed-retry-min`, `x-delayed-retry-max`. Лишние очереди не нужны.
```python
import time
import pika

connection = pika.BlockingConnection(pika.ConnectionParameters("127.0.0.1"))
ch = connection.channel()
ch.queue_delete("delayed")
ch.queue_declare("delayed", durable=True, arguments={
    "x-queue-type": "quorum",
    "x-delivery-limit": 3,
    "x-delayed-retry-type": "all",
    "x-delayed-retry-min": 1000,
})
ch.basic_publish("", "delayed", b"job")
start = time.monotonic()
for method, props, body in ch.consume("delayed", inactivity_timeout=6):
    if method is None:
        break
    count = (props.headers or {}).get("x-delivery-count", 0)
    print(f"{time.monotonic() - start:.0f}s delivery-count={count}")
    ch.basic_reject(method.delivery_tag, requeue=True)
ch.cancel()
print("left:", ch.queue_declare("delayed", passive=True).method.message_count)
connection.close()
```

```text
0s delivery-count=0
1s delivery-count=1
2s delivery-count=2
3s delivery-count=3
left: 0
```

Здесь задан только `x-delayed-retry-min`, и паузы равны секунде. С добавленным `"x-delayed-retry-max": 10000` те же четыре доставки пришли на 0, 1, 3 и 6 секундах — пауза растёт с числом доставок. После превышения `x-delivery-limit` сообщение удалено (`left: 0`): без dead-letter-обменника оно потеряно.
