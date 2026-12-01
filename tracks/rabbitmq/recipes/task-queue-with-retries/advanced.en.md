---
title: "Task queue with retries: production"
lang: en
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

# Task queue with retries: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Why "publish, then ack"

If the process dies between them, the original comes back and the copy already exists: the task runs twice. The opposite order would lose it. So the handler must be idempotent ([reliability](../../modules/05-reliability/advanced.en.md)).

## Why one delay per queue

TTL expires at the head of the queue. If one retry queue holds messages with different TTLs, a long one at the front delays the short ones behind it. For a growing pause use several queues: `tasks.retry.1s`, `tasks.retry.10s`, `tasks.retry.60s`.

## Built-in delayed retry (4.3+)

A quorum queue can delay returned messages itself: `x-delayed-retry-type`, `x-delayed-retry-min`, `x-delayed-retry-max`. No extra queues needed.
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

Only `x-delayed-retry-min` is set here, and the pauses are one second. With `"x-delayed-retry-max": 10000` added, the same four deliveries arrived at 0, 1, 3 and 6 seconds — the pause grows with the delivery count. After `x-delivery-limit` was exceeded the message was removed (`left: 0`): without a dead letter exchange it is lost.
