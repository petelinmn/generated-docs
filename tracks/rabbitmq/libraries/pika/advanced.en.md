---
title: "pika: advanced"
lang: en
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

# pika: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Errors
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

After a channel error open a new channel: a closed one cannot be reused (`ChannelWrongStateError`).

## A slow handler

With `BlockingConnection` and `heartbeat=2` a handler that slept 9 seconds ended in `StreamLostError`: while the thread is busy no heartbeat is sent, and the broker drops the connection. The unacknowledged message goes back to the queue.

Two solutions. First, move the work to a thread and acknowledge through `connection.add_callback_threadsafe` while the main thread runs `start_consuming`. Second, the new thread-safe `Connection`:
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

Its handlers run on the channel's worker thread, one at a time per channel, and channel methods may be called from any thread.
