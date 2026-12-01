---
title: "Outbox: решение"
lang: ru
track: rabbitmq
kind: recipe
doc: basics
slug: outbox
part: 2
tags: [rabbitmq,outbox,publisher-confirms,idempotent-consumer,transactions]
versions: "RabbitMQ 4.4.1; pika 1.5.0; SQLite"
status: draft
updated: 2026-12-01
---

# Outbox: решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

> В модулях трека используется `pika.Connection` — новый потокобезопасный класс (то же самое, что `pika.adapters.thread_safe_connection.Connection`). Здесь взят `BlockingConnection`: он встречается в большинстве существующего кода и в нём удобны синхронные подтверждения, но объявлен устаревшим, поэтому ставьте `pika<2`.

```mermaid
flowchart LR
  A[service] -->|one transaction| D[("orders + outbox")]
  R[relay] -->|reads unsent| D
  R -->|publish + confirm| E[orders exchange]
  E --> Q[billing] --> C[consumer: dedup by message_id]
```

Вместо серверной базы взят SQLite в памяти, чтобы пример запускался без установки. Программа показывает три ситуации: нет очереди, падение relay после публикации, повторная отправка.
```python
import json
import sqlite3
import uuid

import pika

SCHEMA = """
CREATE TABLE orders (id INTEGER PRIMARY KEY, total INTEGER NOT NULL);
CREATE TABLE outbox (
    id INTEGER PRIMARY KEY,
    message_id TEXT NOT NULL UNIQUE,
    routing_key TEXT NOT NULL,
    payload TEXT NOT NULL,
    sent INTEGER NOT NULL DEFAULT 0
);
"""


def create_order(db, total):
    with db:  # one transaction: the order and its event appear together or not at all
        order_id = db.execute("INSERT INTO orders (total) VALUES (?)", (total,)).lastrowid
        db.execute("INSERT INTO outbox (message_id, routing_key, payload) VALUES (?, ?, ?)",
                   (str(uuid.uuid4()), "order.created", json.dumps({"id": order_id, "total": total})))


def relay(db, ch, crash_before_mark=False):
    rows = db.execute("SELECT id, message_id, routing_key, payload FROM outbox "
                      "WHERE sent = 0 ORDER BY id LIMIT 100").fetchall()
    for row_id, message_id, routing_key, payload in rows:
        # Returns only after the broker confirms; raises UnroutableError or NackError otherwise.
        ch.basic_publish("orders", routing_key, payload.encode(), pika.BasicProperties(
            delivery_mode=pika.DeliveryMode.Persistent, message_id=message_id), mandatory=True)
        if crash_before_mark:
            raise SystemExit("relay crashed")
        with db:
            db.execute("UPDATE outbox SET sent = 1 WHERE id = ?", (row_id,))
    return len(rows)


def consume(ch, seen):
    while True:
        method, props, body = ch.basic_get("billing")
        if method is None:
            return
        duplicate = props.message_id in seen
        seen.add(props.message_id)
        print("duplicate, skipped:" if duplicate else "processed:", body.decode())
        ch.basic_ack(method.delivery_tag)


def main():
    db = sqlite3.connect(":memory:")
    db.executescript(SCHEMA)
    connection = pika.BlockingConnection(pika.ConnectionParameters("127.0.0.1"))
    ch = connection.channel()
    ch.exchange_declare("orders", "topic", durable=True)
    ch.confirm_delivery()

    create_order(db, 100)
    try:
        relay(db, ch)
    except pika.exceptions.UnroutableError:
        print("no queue bound yet: the row stays unsent")

    ch.queue_declare("billing", durable=True, arguments={"x-queue-type": "quorum"})
    ch.queue_bind("billing", "orders", "order.*")
    try:
        relay(db, ch, crash_before_mark=True)
    except SystemExit as crash:
        print(crash)
    print("relayed after restart:", relay(db, ch))
    consume(ch, seen=set())  # a real service keeps processed ids in its database
    connection.close()


if __name__ == "__main__":
    main()
```

```text
no queue bound yet: the row stays unsent
relay crashed
relayed after restart: 1
processed: {"id": 1, "total": 100}
duplicate, skipped: {"id": 1, "total": 100}
```
