---
title: "Exercises: pika"
lang: en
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

# Exercises: pika

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Send and receive

**Task:** send three messages and receive them with acknowledgements.

<details><summary>Solution</summary>

The example from [basics](basics.en.md#connect-publish-consume) with a loop of three publishes.

</details>

## 2. 🟡 Notice a loss

**Task:** publish to a missing queue so that the program notices.

<details><summary>Solution</summary>

`confirm_delivery()` and `mandatory=True`, catch `UnroutableError`.

</details>

## 3. 🟡 A long task

**Task:** reproduce `StreamLostError` with `heartbeat=2`, then fix it.

<details><summary>Solution</summary>

Switch to the thread-safe `Connection` from [advanced theory](advanced.en.md#a-slow-handler).

</details>

## 4. 🔴 Reconnection

**Task:** write a consumer that survives `docker restart rabbit`.

<details><summary>Hint</summary>

A loop around connection creation, catching `AMQPConnectionError`, with a growing delay.

</details>

<details><summary>Solution</summary>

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
