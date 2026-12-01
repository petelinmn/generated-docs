---
title: "Очередь задач с повторами: решение"
lang: ru
track: rabbitmq
kind: recipe
doc: basics
slug: task-queue-with-retries
part: 2
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Очередь задач с повторами: решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

> В модулях трека используется `pika.Connection` — новый потокобезопасный класс (то же самое, что `pika.adapters.thread_safe_connection.Connection`). Здесь взят `BlockingConnection`: он встречается в большинстве существующего кода и в нём удобны синхронные подтверждения, но объявлен устаревшим, поэтому ставьте `pika<2`.

```mermaid
flowchart LR
  P[producer] --> T[tasks]
  T --> W[worker]
  W -- "failed, attempts left" --> R["tasks.retry (TTL 1 s)"]
  R -- "dead-letter" --> T
  W -- "attempts exhausted" --> K[tasks.parking]
```

`handle` имитирует задачи: `good` проходит, `flaky` падает один раз, `broken` — всегда.
```python
import pika

MAX_ATTEMPTS = 3
DELAY_MS = 1000


def declare(ch):
    quorum = {"x-queue-type": "quorum"}
    ch.queue_declare("tasks", durable=True, arguments=quorum)
    # No consumers here: messages wait for the TTL and are dead-lettered back to "tasks".
    ch.queue_declare("tasks.retry", durable=True, arguments={
        **quorum,
        "x-message-ttl": DELAY_MS,
        "x-dead-letter-exchange": "",
        "x-dead-letter-routing-key": "tasks",
    })
    ch.queue_declare("tasks.parking", durable=True, arguments=quorum)


def handle(body):
    if body == b"broken" or (body == b"flaky" and handle.calls.setdefault(body, 0) < 1):
        handle.calls[body] = handle.calls.get(body, 0) + 1
        raise RuntimeError("failed")


handle.calls = {}


def on_message(ch, method, props, body):
    attempt = (props.headers or {}).get("x-attempt", 1)
    try:
        handle(body)
        print(f"{body.decode()}: ok on attempt {attempt}")
    except Exception:
        target = "tasks.retry" if attempt < MAX_ATTEMPTS else "tasks.parking"
        print(f"{body.decode()}: attempt {attempt} failed -> {target}")
        # Publish the copy first (confirmed), ack the original second: a crash duplicates, never loses.
        ch.basic_publish("", target, body, pika.BasicProperties(
            delivery_mode=pika.DeliveryMode.Persistent,
            headers={"x-attempt": attempt + 1},
        ), mandatory=True)
    ch.basic_ack(method.delivery_tag)


def main():
    connection = pika.BlockingConnection(pika.ConnectionParameters("127.0.0.1"))
    ch = connection.channel()
    declare(ch)
    ch.confirm_delivery()
    ch.basic_qos(prefetch_count=10)
    for body in (b"good", b"flaky", b"broken"):
        ch.basic_publish("", "tasks", body, pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
    ch.basic_consume("tasks", on_message)
    connection.call_later(5, ch.stop_consuming)
    ch.start_consuming()
    for name in ("tasks", "tasks.retry", "tasks.parking"):
        print(name, ch.queue_declare(name, passive=True).method.message_count)
    connection.close()


if __name__ == "__main__":
    main()
```

```text
good: ok on attempt 1
flaky: attempt 1 failed -> tasks.retry
broken: attempt 1 failed -> tasks.retry
flaky: ok on attempt 2
broken: attempt 2 failed -> tasks.retry
broken: attempt 3 failed -> tasks.parking
tasks 0
tasks.retry 0
tasks.parking 1
```
