---
title: "Упражнения: pika"
lang: ru
track: rabbitmq
kind: library
doc: exercises
slug: pika
part: 2
tags: [rabbitmq,pika,python,publisher-confirms,heartbeat,thread-safety]
versions: "pika 1.5.0; RabbitMQ 4.4.1; Python 3.15"
status: draft
updated: 2026-12-01
---

# Упражнения: pika

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Отправить и получить

**Задача:** отправьте три сообщения и получите их с подтверждением.

<details><summary>Решение</summary>

Пример из [основ](basics.ru.md#подключение-публикация-потребление) с циклом из трёх публикаций.

</details>

## 2. 🟡 Заметить потерю

**Задача:** опубликуйте в несуществующую очередь так, чтобы программа это увидела.

<details><summary>Решение</summary>

`confirm_delivery()` и `mandatory=True`, перехватить `UnroutableError`.

</details>

## 3. 🟡 Долгая задача

**Задача:** воспроизведите `StreamLostError` при `heartbeat=2`, затем исправьте.

<details><summary>Решение</summary>

Перейдите на потокобезопасный `Connection` из [продвинутой теории](advanced.ru.md#долгий-обработчик).

</details>

## 4. 🔴 Переподключение

**Задача:** напишите потребителя, переживающего `docker restart rabbit`.

<details><summary>Подсказка</summary>

Цикл вокруг создания соединения, перехват `AMQPConnectionError`, растущая пауза.

</details>

<details><summary>Решение</summary>

```python
import time
import pika
import pika.exceptions


def run(handle):
    delay = 1
    while True:
        try:
            connection = pika.BlockingConnection(pika.ConnectionParameters("127.0.0.1"))
            channel = connection.channel()
            channel.queue_declare("jobs", durable=True)
            channel.basic_qos(prefetch_count=10)
            delay = 1
            for method, properties, body in channel.consume("jobs"):
                handle(body)
                channel.basic_ack(method.delivery_tag)
        except pika.exceptions.AMQPConnectionError:
            time.sleep(delay)
            delay = min(delay * 2, 30)
```

</details>
