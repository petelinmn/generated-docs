---
title: "pika: основы"
lang: ru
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

# pika: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

```bash
pip install "pika<2"
```

Предупреждение при импорте-использовании 1.5.0 говорит, что `BlockingConnection` удалят в 2.0, поэтому версия ограничена.

## Подключение, публикация, потребление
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

Что здесь важно:

- пустая строка вместо обменника — default exchange, ключ маршрутизации равен имени очереди;
- `delivery_mode=Persistent` и `durable=True` нужны вместе, чтобы сообщение пережило перезапуск;
- `mandatory=True` с подтверждениями сообщает о сообщении, которому не нашлось очереди;
- `basic_qos` ограничивает число неподтверждённых сообщений;
- `consume(..., inactivity_timeout=1)` возвращает `(None, None, None)`, когда сообщений нет.

## Адрес

`pika.URLParameters("amqp://guest:guest@127.0.0.1:5672/%2F?heartbeat=30")` — то же самое строкой; `%2F` — виртуальный хост `/`.

## Связанные материалы

- [Подтверждения и prefetch](../../modules/03-queues-and-delivery/basics.ru.md)
