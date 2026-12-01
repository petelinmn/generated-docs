---
title: "pika: продвинутый уровень"
lang: ru
track: rabbitmq
kind: library
doc: advanced
slug: pika
part: 2
tags: [rabbitmq,pika,python,publisher-confirms,heartbeat,thread-safety]
versions: "pika 1.5.0; RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# pika: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ошибки
```python
import pika
import pika.exceptions

connection = pika.BlockingConnection(pika.ConnectionParameters("127.0.0.1"))
channel = connection.channel()
channel.confirm_delivery()
try:
    channel.basic_publish("", "no.such.queue", b"x", mandatory=True)
except pika.exceptions.UnroutableError as error:
    print("unroutable:", error.messages[0].method.reply_text)

channel.queue_declare("hello", durable=True)
try:
    channel.queue_declare("hello", durable=False)  # different arguments
except pika.exceptions.ChannelClosedByBroker as error:
    print("channel closed:", error.reply_code)
print("channel open:", channel.is_open, "| connection open:", connection.is_open)
channel = connection.channel()  # open a new one and carry on
print("new channel open:", channel.is_open)
connection.close()
```

```text
unroutable: NO_ROUTE
channel closed: 406
channel open: False | connection open: True
new channel open: True
```

После ошибки канала откройте новый: закрытый переиспользовать нельзя (`ChannelWrongStateError`).

## Долгий обработчик

С `BlockingConnection` и `heartbeat=2` обработчик, спавший 9 секунд, закончился исключением `StreamLostError`: пока поток занят, heartbeat не отправляется, и брокер рвёт соединение. Неподтверждённое сообщение вернётся в очередь.

Два решения. Первое — выносить работу в поток и подтверждать через `connection.add_callback_threadsafe`, пока основной поток крутит `start_consuming`. Второе — новый потокобезопасный `Connection`:
```python
import threading
import time

import pika
from pika.adapters.thread_safe_connection import Connection

done = threading.Event()


def on_message(channel, method, properties, body):
    time.sleep(9)  # longer than the heartbeat timeout below
    channel.basic_ack(method.delivery_tag)
    print("acked", body)
    done.set()


with Connection(pika.ConnectionParameters("127.0.0.1", heartbeat=2)) as connection:
    channel = connection.channel()
    channel.queue_declare("slow", durable=True)
    channel.queue_purge("slow")
    channel.basic_qos(prefetch_count=1)
    channel.basic_publish("", "slow", b"job")
    channel.basic_consume("slow", on_message)
    print("finished:", done.wait(20), "| open:", connection.is_open)
```

```text
acked b'job'
finished: True | open: True
```

У него обработчики выполняются в рабочем потоке канала, по одному на канал, а методы канала можно вызывать из любого потока.
