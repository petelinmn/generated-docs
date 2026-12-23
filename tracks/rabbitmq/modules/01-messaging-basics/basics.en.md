---
title: "Messaging and the AMQP model: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 01-messaging-basics
part: 1
tags: [rabbitmq, amqp, message-broker, queue, exchange, binding, channel, acknowledgement]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Messaging and the AMQP model: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** the basics of [Python](../../../python/overview.en.md) · **Time:** ~2 h

## What this module is about

An online shop accepts an order. After that, stock must be written off at the warehouse, an email sent to the customer, the delivery service informed. If the web application calls each service directly, it waits for them one by one, and when one of them is unavailable the order is either lost or placed with an error. It would be better to hand the order to "one place" and not wait until the others get to it.

That is what a **message broker** is for — an intermediary that accepts messages from some programs and passes them to others. The module answers:

1. **Why is a broker needed**, and when is it better than a direct call?
2. **How is the AMQP model in RabbitMQ organized**: producer, exchange, queue, binding, consumer?
3. **How do you send and receive the first message**, what is an acknowledgement, and why do errors close channels?

After this module you can start a broker, send an order into a queue, receive it in two ways, see the broker return an unacknowledged message, and explain how this differs from writing to a database or an HTTP call. The rest of the track covers [routing](../02-exchanges-and-routing/basics.en.md), [queues and delivery](../03-queues-and-delivery/basics.en.md) and [reliability](../05-reliability/basics.en.md).

## Why a broker

When service A calls service B directly, both must be alive at the same time, and A waits for B. A broker stands between them: A hands the message to the broker and moves on; B picks it up when ready.

An analogy: a post office. You drop a letter into the box and leave; the letter waits until the postman collects it, and the recipient need not be at home at that moment.

What this gives the shop:

- **Decoupling in time.** The delivery service may be unavailable or slow; orders wait in the queue.
- **Smoothing spikes.** On a sale day ten times more orders arrive; the queue absorbs the peak and the warehouse handles it at its own pace.
- **Fan-out.** One "order created" event can reach the warehouse, the email sender and analytics, and the application need not know who reads it.
- **Retries and routing** in one place instead of in every service.

The price is one more component to operate, eventual consistency (data in different services matches not instantly) and the need to think about duplicates and losses ([module 05](../05-reliability/basics.en.md)).

## The AMQP model

RabbitMQ mainly speaks **AMQP 0-9-1** (Advanced Message Queuing Protocol): that is how clients in any language talk to the broker. Its model consists of several parts:

```mermaid
flowchart LR
    P[Producer<br/>web application] -->|publish| E[Exchange]
    E -->|binding + routing key| Q1[Warehouse queue]
    E -->|binding| Q2[Email queue]
    Q1 --> C1[Consumer:<br/>warehouse]
    Q2 --> C2[Consumer:<br/>mailer]
```

- A **producer** publishes a message to an **exchange**, not directly to a queue. An exchange is a "sorting center".
- The exchange decides where to send the message by its **type** and **bindings**: rules that link the exchange to a queue, usually with a binding key. The message carries a **routing key** — the "address" by which the exchange chooses bindings.
- A **queue** stores messages until a **consumer** picks them up.
- A message is a body (bytes) plus properties: content type, headers, delivery mode and others.

The model is the same for any AMQP 0-9-1 client. At first the **default exchange** is used: it is nameless (`""`), and it feels like writing straight into a queue because it routes by the queue name. Other exchange types are in [module 02](../02-exchanges-and-routing/basics.en.md).

## Preparation

Docker and Python 3.12+ are needed. Start the broker together with the management web interface and install the client library **pika**:

```bash
docker run -d --name rabbit -p 5672:5672 -p 15672:15672 rabbitmq:4-management
pip install pika
```

Port 5672 is the AMQP protocol, 15672 the web interface (`http://localhost:15672`, user `guest`, password `guest`; it works from the local computer only). Check that the broker has started:

```bash
docker exec rabbit rabbitmqctl version
```

```text
4.4.2
```

The examples are written for RabbitMQ 4.4 and pika 1.5. In pika 1.5 the class `BlockingConnection` is deprecated; the replacement is `pika.Connection`: it runs its own I/O loop in a background thread and offers a blocking thread-safe interface. The examples use it. To stop and remove the broker afterwards: `docker rm -f rabbit`.

## Connection and channel

A **connection** is one long-lived TCP connection to the broker. A **channel** is a lightweight virtual connection inside it; almost all operations are performed on a channel. Opening a TCP connection is expensive, a channel is cheap, so an application keeps one connection and opens channels from it.

## The first order

`first_order.py` declares the queue `orders`, publishes an order to it and receives it back:

```python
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
```

```text
channel 1
declare: orders messages: 0 consumers: 0
get: b'order-1: 2 x book' tag: 1 redelivered: False exchange: '' routing_key: 'orders'
empty get: (None, None, None)
```

Walkthrough:

- `channel 1` — the first channel of the connection got the number 1.
- `queue_declare` is **idempotent**: it creates the queue if it does not exist and does nothing if it exists with the same arguments. The reply holds the queue name, the number of ready messages (0) and of consumers (0). `durable=True` makes the queue durable: it survives a broker restart (more [below](#queues-must-be-durable-or-exclusive)).
- Publishing to the default exchange with `routing_key="orders"` puts the message into the queue `orders`.
- `basic_get` took the message: `delivery_tag` (the delivery number, used for acknowledging), `redelivered: False` (delivered for the first time), `exchange: ''` and `routing_key: 'orders'` (where it came from).
- After `basic_ack` the queue is empty: the repeated `basic_get` returned `(None, None, None)`.

## Receiving: get and consume

There are two ways to receive messages:

- **`basic_get`** requests one message; if the queue is empty it returns `(None, None, None)`. Simple but inefficient: you have to poll the broker.
- **`basic_consume`** is a subscription: the broker itself **pushes** messages into the handler as soon as they appear. Most consumers work this way.

`consume.py` publishes two orders and receives them with a handler (it runs in the connection's worker thread):

```python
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
```

```text
consumed: [b'order-2', b'order-3']
```

Both orders reached the handler in the order they were sent. `basic_consume` returns a subscription tag; `basic_cancel` cancels the subscription.

## Acknowledgements

After handing a message over, the broker waits for an **acknowledgement** (ack) from the consumer — a `basic_ack` call. Until then the message counts as unacknowledged. If the consumer died or its connection closed without acknowledging, the broker **returns the message to the queue** and marks it `redelivered`. This is what at-least-once processing rests on: the message will not be lost, but may arrive again.

`redelivery.py` shows the return: the first consumer takes an order and "crashes" (closes the connection without an ack), the second gets the same order.

```python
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
```

```text
first consumer got: b'order-4' redelivered: False
second consumer got: b'order-4' redelivered: True
```

The first consumer got the order with `redelivered: False`. It did not acknowledge it, and the broker gave the same order to the second, now with `redelivered: True`: that is how a consumer learns the message may have been partly processed and must be ready for a duplicate. The mode `auto_ack=True` skips the wait for acknowledgement: the broker considers the message delivered at once, and a consumer failure loses it (see "Try it yourself"). More in [module 03](../03-queues-and-delivery/basics.en.md).

## Errors close channels

An invalid operation does not raise a polite exception in the middle of a call: the broker replies with an error and **closes the channel**, and sometimes the whole connection. `errors.py`:

```python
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
```

```text
passive declare of a missing queue: 404 NOT_FOUND - no queue 'nobody' in vhost '/'
connection open: True | channel closed: True
transient queue: 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
```

- `queue_declare(passive=True)` only checks existence. The queue `nobody` does not exist, the broker returned `404 NOT_FOUND` and closed the **channel**; the connection is alive, the channel is dead and has to be replaced. That is why one channel should not be shared between unrelated tasks.
- Publishing to a nonexistent queue name through the default exchange does **not** fail: the message is silently dropped (see "Try it yourself"). This is the case of an "unroutable" message ([module 02](../02-exchanges-and-routing/basics.en.md)).

## Queues must be durable or exclusive

The second part of the output: RabbitMQ 4.4 **refuses to create a queue that is neither durable nor exclusive** and closes the whole connection (code `541`). Many old tutorials declare `queue_declare("hello")` without `durable=True`; on this version such code fails.

- `durable=True` — the queue survives a broker restart (the queue itself; for messages to survive too, they must be published as persistent — [module 05](../05-reliability/basics.en.md)).
- `exclusive=True` — a private queue of one connection, deleted together with it.

## Looking inside the broker

- The web interface `http://localhost:15672` shows queues, connections and channels.
- In the console: `docker exec rabbit rabbitmqctl list_queues name messages`.
- The HTTP API, for example `GET /api/overview`.

Message counters right after publishing may lag: publishing is asynchronous, and the queue process updates the counter a little later.

## When to use

| Scenario | Is a broker suitable |
|---|---|
| Background jobs (emails, reports, image processing) | yes |
| An event must reach several services | yes |
| Load spikes must be smoothed | yes |
| The answer is needed immediately, in the same request | no: a direct call (HTTP, gRPC); if needed, request-reply over a queue ([module 04](../04-messaging-patterns/basics.en.md)) |
| Event history must be stored and re-read | no: better a log, such as [Kafka](../../../kafka/overview.en.md) or RabbitMQ streams ([module 07](../07-queue-types/basics.en.md)) |
| A queue of a dozen jobs a day | maybe a database table is enough |

| Criterion | RabbitMQ | [Kafka](../../../kafka/overview.en.md) | A queue in a database | A direct HTTP call |
|---|---|---|---|---|
| Model | a queue with routing | a log read by many | a table with a status | request and reply |
| A message after reading | removed after acknowledgement | stays for the retention period | you delete it yourself | no |
| Flexible routing | yes (exchanges) | no (topic and key) | no | no |
| Re-reading | no (except streams) | yes | up to you | no |
| Complexity | medium | higher | low | low |

For small systems [Redis](../../../redis/overview.en.md) or a table in a database is sometimes enough; a broker pays off when you need routing, acknowledgements and retries out of the box.

## Try it yourself

<details>
<summary>1. Publish a message to the queue <code>ghost</code>, which does not exist (through the default exchange), then declare the queue <code>ghost</code>. How many messages does it hold?</summary>

Zero: a message that the exchange could not direct to any queue is silently dropped. In the experiment `message_count` after declaring the queue is 0. Ways to find out about this are the `mandatory` flag and publisher confirms ([module 05](../05-reliability/basics.en.md)).

</details>

<details>
<summary>2. Receive a message with <code>auto_ack=True</code> and close the connection at once. Does the message return to the queue?</summary>

No. With `auto_ack=True` the broker considers the message delivered at the moment of sending. In the experiment, after the "crash" a new connection got `(None, None, None)`: the order `order-5` was gone. For work that must not be lost, acknowledge manually after processing.

</details>

<details>
<summary>3. What happens if <code>basic_ack</code> is called with an unknown delivery tag?</summary>

The broker closes the channel with the error `406 PRECONDITION_FAILED - unknown delivery tag` (as written in the broker log), and any following operation on that channel raises `ChannelWrongStateError: Channel is closed` in pika. Only messages received on this channel can be acknowledged, once.

</details>

## Common beginner mistakes

- ❌ Declaring a non-durable queue on RabbitMQ 4.4 → ✅ `durable=True` or `exclusive=True`.
- ❌ Reading `message_count` right after publishing and trusting it → ✅ wait, or use publisher confirms ([module 05](../05-reliability/basics.en.md)).
- ❌ `auto_ack=True` for work that must not be lost → ✅ acknowledge after processing.
- ❌ One shared channel for everything → ✅ a connection per process, channels per task or thread.
- ❌ Sending to a nonexistent queue and expecting an error → ✅ declare the queue first or use `mandatory` ([module 02](../02-exchanges-and-routing/basics.en.md)).
- ❌ Leaving `guest/guest` in production → ✅ your own users ([module 11](../11-security/basics.en.md)).

## Summary

- A message broker decouples services in time and speed and lets events be fanned out to many recipients.
- A producer publishes a message to an exchange; the exchange puts it into queues by bindings and the routing key; a consumer takes it from the queue.
- One connection, many channels; errors close a channel (sometimes the connection too), and it has to be recreated.
- A message is removed after acknowledgement; an unacknowledged one returns to the queue marked `redelivered`, so a consumer must tolerate duplicates.
- RabbitMQ 4.4 requires a queue to be durable or exclusive.
- `auto_ack=True` and publishing to a nonexistent queue silently lose data.

**Next:** so far messages went through the default exchange straight into one queue. How do you send one event into several queues or choose a queue by content? Exchange types solve this — [module 02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md). Message properties, connection parameters and publishing errors are in the [advanced theory](advanced.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — properties, connection parameters, publishing errors
- Next module: [02 · Exchanges and routing](../02-exchanges-and-routing/basics.en.md)
- Analog: [Kafka: basics](../../../kafka/modules/01-kafka-basics/basics.en.md)
- Parallels: [Python asyncio queues](../../../python/overview.en.md), [background jobs in C#](../../../csharp/recipes/background-jobs/overview.en.md)

## Sources

- [AMQP 0-9-1 Model Explained](https://www.rabbitmq.com/tutorials/amqp-concepts)
- [Queues](https://www.rabbitmq.com/docs/queues)
- [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms)
- [pika: thread-safe connection](https://pika.github.io/pika/latest/modules/adapters/thread_safe/)
