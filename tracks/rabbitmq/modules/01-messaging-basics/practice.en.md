---
title: "Practicum: Messaging and the AMQP model"
lang: en
track: rabbitmq
kind: module
doc: practice
slug: 01-messaging-basics
part: 1
tags: [rabbitmq, amqp, message-broker, queue, exchange, binding, channel, acknowledgement]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Practicum: Messaging and the AMQP model

🌐 [Русский](practice.ru.md) · **English**

The first message exchange: a queue, a subscription, redelivery and channel errors. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and Python 3.12+ are needed. The broker runs in its own `rmq-practice` container; ports 5672 and 15672 must be free. The `--user rabbitmq` flag is not needed everywhere: without it, on some Docker installations the broker exits with `.erlang.cookie: eacces`.

```bash
mkdir rmq-practice && cd rmq-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install "pika==1.5.*"
export MSYS_NO_PATHCONV=1               # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name rmq-practice --user rabbitmq --hostname rmq-practice -p 5672:5672 -p 15672:15672 rabbitmq:4-management > /dev/null
until docker exec rmq-practice rabbitmq-diagnostics -q check_port_connectivity > /dev/null 2>&1; do sleep 2; done; echo "broker is ready"
```

```text
broker is ready
```

## Part 1. Preparation

```bash
docker exec rmq-practice rabbitmqctl version
```

```text
4.4.2
```

**Check:** The broker answers and names its version.

## Part 2. The first order

```bash
cat > first_order.py <<'EOF'
import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()
print("channel", channel.channel_number)

declared = channel.queue_declare(queue="orders", durable=True)
print("declare:", declared.method.queue, "messages:", declared.method.message_count,
      "consumers:", declared.method.consumer_count)

# The default exchange ("") routes by queue name: routing_key is the queue name
channel.basic_publish(exchange="", routing_key="orders", body=b"order-1: 2 x book")

method, properties, body = channel.basic_get("orders", auto_ack=False)
print("get:", body, "tag:", method.delivery_tag, "redelivered:", method.redelivered,
      "exchange:", repr(method.exchange), "routing_key:", repr(method.routing_key))
channel.basic_ack(method.delivery_tag)
print("empty get:", channel.basic_get("orders"))
connection.close()
EOF
undefined
```

```text
channel 1
declare: orders messages: 0 consumers: 0
get: b'order-1: 2 x book' tag: 1 redelivered: False exchange: '' routing_key: 'orders'
empty get: (None, None, None)
```

**Check:** The message went through the default exchange; after `ack` the queue is empty.

## Part 3. Receiving: get and consume

```bash
cat > consume.py <<'EOF'
import queue

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()
channel.queue_declare(queue="orders", durable=True)

received = queue.Queue()


def on_message(ch, method, properties, body):
    received.put(body)
    ch.basic_ack(method.delivery_tag)  # confirm only after the work is done


for body in (b"order-2", b"order-3"):
    channel.basic_publish("", "orders", body)

tag = channel.basic_consume("orders", on_message)
print("consumed:", [received.get(timeout=5), received.get(timeout=5)])
channel.basic_cancel(tag)
connection.close()
EOF
undefined
```

```text
consumed: [b'order-2', b'order-3']
```

**Check:** The callback received both orders in publishing order.

## Part 4. Acknowledgements

```bash
cat > redelivery.py <<'EOF'
import pika

params = pika.ConnectionParameters("localhost")

# First consumer: takes the message and "crashes" (closes the connection) without an ack
first = pika.Connection(params)
channel = first.channel()
channel.queue_declare(queue="orders", durable=True)
channel.basic_publish("", "orders", b"order-4")
method, _, body = channel.basic_get("orders", auto_ack=False)
print("first consumer got:", body, "redelivered:", method.redelivered)
first.close()  # no ack: the broker returns the message to the queue

# Second consumer: the same message arrives again, flagged as redelivered
second = pika.Connection(params)
channel = second.channel()
method, _, body = channel.basic_get("orders", auto_ack=False)
print("second consumer got:", body, "redelivered:", method.redelivered)
channel.basic_ack(method.delivery_tag)
second.close()
EOF
undefined
```

```text
first consumer got: b'order-4' redelivered: False
second consumer got: b'order-4' redelivered: True
```

**Check:** Without an `ack` the broker gave the same order to the second consumer with `redelivered: True`.

## Part 5. Errors close channels

```bash
cat > errors.py <<'EOF'
import pika

params = pika.ConnectionParameters("localhost")
connection = pika.Connection(params)

channel = connection.channel()
try:
    channel.queue_declare(queue="nobody", passive=True)  # passive: only check that it exists
except pika.exceptions.ChannelClosedByBroker as e:
    print("passive declare of a missing queue:", e.reply_code, e.reply_text)
print("connection open:", connection.is_open, "| channel closed:", channel.is_closed)

# A non-durable, non-exclusive queue is refused by RabbitMQ 4.4, and the whole connection is closed
other = pika.Connection(params)
try:
    other.channel().queue_declare("tmp-queue")
except pika.exceptions.ConnectionClosedByBroker as e:
    print("transient queue:", e.reply_code, e.reply_text.splitlines()[0])
connection.close()
EOF
undefined
```

```text
passive declare of a missing queue: 404 NOT_FOUND - no queue 'nobody' in vhost '/'
connection open: True | channel closed: True
transient queue: 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
```

**Check:** The first error closed only the channel, the second the whole connection.

## Cleaning up

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Related materials

- [Messaging and the AMQP model](overview.en.md)
