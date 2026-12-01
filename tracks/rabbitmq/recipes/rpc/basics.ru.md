---
title: "RPC: решение"
lang: ru
track: rabbitmq
kind: recipe
doc: basics
slug: rpc
part: 2
tags: [rabbitmq,rpc,correlation-id,direct-reply-to,timeout]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# RPC: решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

> В модулях трека используется `pika.Connection` — новый потокобезопасный класс (то же самое, что `pika.adapters.thread_safe_connection.Connection`). Здесь взят `BlockingConnection`: он встречается в большинстве существующего кода и в нём удобны синхронные подтверждения, но объявлен устаревшим, поэтому ставьте `pika<2`.

```mermaid
sequenceDiagram
  Client->>rpc.square: request (reply_to, correlation_id)
  rpc.square->>Server: delivery
  Server->>Client: reply (same correlation_id)
```

Сервер и клиент в одном файле, сервер — в отдельном потоке со своим соединением. Сервер возводит число в квадрат, на отрицательное отвечает ошибкой, на `99` намеренно медлит.
```python
import threading
import time
import uuid

import pika

PARAMS = pika.ConnectionParameters("127.0.0.1")


def server(ready, stop):
    connection = pika.BlockingConnection(PARAMS)
    ch = connection.channel()
    ch.queue_declare("rpc.square", durable=True)
    ch.queue_purge("rpc.square")
    ch.basic_qos(prefetch_count=1)

    def on_request(ch, method, props, body):
        n = int(body)
        if n < 0:
            reply, headers = b"negative number", {"error": True}
        else:
            if n == 99:
                time.sleep(1.5)  # simulate a slow request
            reply, headers = str(n * n).encode(), {}
        ch.basic_publish("", props.reply_to, reply, pika.BasicProperties(
            correlation_id=props.correlation_id, headers=headers))
        ch.basic_ack(method.delivery_tag)

    ch.basic_consume("rpc.square", on_request)
    ready.set()
    while not stop.is_set():
        connection.process_data_events(time_limit=0.1)
    connection.close()


class Client:
    def __init__(self):
        self.connection = pika.BlockingConnection(PARAMS)
        self.ch = self.connection.channel()
        self.replies = {}
        # Direct reply-to: consume in no-ack mode before publishing, on the same channel.
        self.ch.basic_consume("amq.rabbitmq.reply-to", self._on_reply, auto_ack=True)

    def _on_reply(self, ch, method, props, body):
        self.replies[props.correlation_id] = (props, body)

    def call(self, n, timeout=1.0):
        correlation_id = str(uuid.uuid4())
        self.ch.basic_publish("", "rpc.square", str(n).encode(), pika.BasicProperties(
            reply_to="amq.rabbitmq.reply-to",
            correlation_id=correlation_id,
            expiration=str(int(timeout * 1000)),
        ))
        deadline = time.monotonic() + timeout
        while correlation_id not in self.replies:
            left = deadline - time.monotonic()
            if left <= 0:
                raise TimeoutError(f"no reply for {n}")
            self.connection.process_data_events(time_limit=left)
        props, body = self.replies.pop(correlation_id)
        if (props.headers or {}).get("error"):
            raise ValueError(body.decode())
        return int(body)


def main():
    ready, stop = threading.Event(), threading.Event()
    thread = threading.Thread(target=server, args=(ready, stop))
    thread.start()
    ready.wait(5)
    client = Client()
    print("square(7) =", client.call(7))
    for n in (-1, 99):
        try:
            client.call(n)
        except (ValueError, TimeoutError) as error:
            print(f"{type(error).__name__}: {error}")
    # The late reply for 99 is stored under its own id and cannot be mistaken for this one.
    print("square(3) =", client.call(3, timeout=3))
    stop.set()
    thread.join()
    client.connection.close()


if __name__ == "__main__":
    main()
```

```text
square(7) = 49
ValueError: negative number
TimeoutError: no reply for 99
square(3) = 9
```
