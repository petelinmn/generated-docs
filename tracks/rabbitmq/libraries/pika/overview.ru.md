---
title: "pika: клиент RabbitMQ для Python"
lang: ru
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

# pika: клиент RabbitMQ для Python

🌐 **Русский** · [English](overview.en.md)

> Клиент AMQP 0-9-1 для Python. В версии 1.5.0 `BlockingConnection` объявлен устаревшим: рядом появился потокобезопасный `Connection`.

> В модулях трека используется `pika.Connection` — новый потокобезопасный класс (то же самое, что `pika.adapters.thread_safe_connection.Connection`). Здесь взят `BlockingConnection`: он встречается в большинстве существующего кода и в нём удобны синхронные подтверждения, но объявлен устаревшим, поэтому ставьте `pika<2`.

## Ключевые идеи

- `BlockingConnection` прост, но выполняет всё в вашем потоке: долгий обработчик останавливает heartbeat.
- `confirm_delivery()` превращает публикацию в ожидание подтверждения.
- Ошибка уровня канала закрывает канал, а не соединение.
- Новый `adapters.thread_safe_connection.Connection` ведёт ввод-вывод в отдельном потоке.

## Минимальный пример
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

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | соединение, публикация, потребление |
| [2. Продвинутая теория](advanced.ru.md) | ошибки, долгие обработчики, потоки |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq pika level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq pika level 6` |

## Связанные материалы

- [01 · Модель AMQP](../../modules/01-messaging-basics/overview.ru.md), [05 · Надёжность](../../modules/05-reliability/overview.ru.md)
- [aio-pika](../aio-pika/overview.ru.md) — вариант для asyncio
