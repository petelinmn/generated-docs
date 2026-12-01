---
title: "Dead-lettering and retries: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 06-dead-lettering-and-retries
part: 2
tags: [rabbitmq, dead-letter-exchange, dlx, x-death, poison-message, message-ttl]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-01
---

# Dead-lettering and retries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md), [05 · Reliability](../05-reliability/basics.en.md) · **Time:** ~1.5 h

## How the code was verified

All snippets ran against a real RabbitMQ 4.4.1 in Docker with pika 1.5.0; the outputs are copied from the runs. The common setup with the helpers `get(q)` and `show(p)`: run it before the module's examples:

```python
import time
import pika

conn = pika.Connection(pika.ConnectionParameters("localhost"))
ch = conn.channel()

def get(q, timeout=2.0):           # first message of a queue, or (None, None, None)
    end = time.monotonic() + timeout
    while True:
        m, p, b = ch.basic_get(q, auto_ack=True)
        if m is not None or time.monotonic() > end:
            return m, p, b
        time.sleep(0.05)

def show(p):                       # the x-death header, shortened
    keys = ("count", "reason", "queue", "exchange", "routing-keys")
    return [{k: d[k] for k in keys} for d in (p.headers or {}).get("x-death", [])]
```

## Why dead-lettering

A message that cannot be processed must neither loop (`requeue=True`, [module 03](../03-queues-and-delivery/expert.en.md#7-requeue-loops)) nor vanish. A **dead letter exchange (DLX)** is an exchange to which the broker redirects a queue's "dead" messages. From there they land in an ordinary queue for inspection.

A message becomes dead-lettered when:

| Reason (`reason`) | When |
|---|---|
| `rejected` | a consumer did `reject`/`nack` with `requeue=False` |
| `expired` | the message TTL ran out (`expiration` or the queue's `x-message-ttl`); deleting the queue itself by `x-expires` does not dead-letter |
| `maxlen` | the message was evicted from the queue by `x-max-length` (`drop-head`) |

> A fourth reason, `delivery_limit`, belongs to quorum queues ([module 07](../07-queue-types/overview.en.md)); verified in the [advanced theory](advanced.en.md#delivery-limit-of-quorum-queues).

## Setup

A DLX is set by queue arguments: `x-dead-letter-exchange` and optionally `x-dead-letter-routing-key` (otherwise the original key is kept):

```python
ch.exchange_declare("dlx", "direct")
ch.queue_declare("dead", durable=True)
ch.queue_bind("dead", "dlx", "dead")
ch.queue_declare("work", durable=True, arguments={
    "x-dead-letter-exchange": "dlx",
    "x-dead-letter-routing-key": "dead",
})
```

## A rejected message

```python
ch.basic_publish("", "work", b"bad")
m, _, _ = ch.basic_get("work")
ch.basic_reject(m.delivery_tag, requeue=False)
m, p, b = get("dead")
print("rejected:", b, show(p))
print("first-death:", p.headers.get("x-first-death-reason"), p.headers.get("x-first-death-queue"), p.headers.get("x-last-death-reason"))
print("routing key now:", m.routing_key)
```

```text
rejected: b'bad' [{'count': 1, 'reason': 'rejected', 'queue': 'work', 'exchange': '', 'routing-keys': ['work']}]
first-death: rejected work rejected
routing key now: dead
```

The broker added an `x-death` header — a list of "who, why and how many times" records — and the summary fields `x-first-death-*` and `x-last-death-*`. The routing key became `dead` (from `x-dead-letter-routing-key`).

## Without a DLX the message vanishes

If a queue has no DLX, a `reject` with `requeue=False` simply drops the message:

```python
ch.queue_declare("plain", durable=True)
ch.basic_publish("", "plain", b"x")
m, _, _ = ch.basic_get("plain")
ch.basic_reject(m.delivery_tag, requeue=False)
time.sleep(0.3)
print("plain queue depth:", ch.queue_declare("plain", passive=True).method.message_count)
```

```text
plain queue depth: 0
```

So every work queue gets a DLX and a queue for inspection.

## Other reasons

An expired (`x-message-ttl` 200 ms) and an evicted (`x-max-length: 1`) message also go to the DLX; the reason is recorded in `x-death`:

```python
to_dlx = {"x-dead-letter-exchange": "dlx", "x-dead-letter-routing-key": "dead"}
ch.queue_declare("ttlq", durable=True, arguments={**to_dlx, "x-message-ttl": 200})
ch.basic_publish("", "ttlq", b"old")
m, p, b = get("dead")
print("expired:", b, show(p))

ch.queue_declare("mlq", durable=True, arguments={**to_dlx, "x-max-length": 1})
ch.basic_publish("", "mlq", b"first")
ch.basic_publish("", "mlq", b"second")
m, p, b = get("dead")
print("maxlen:", b, show(p))
```

```text
expired: b'old' [{'count': 1, 'reason': 'expired', 'queue': 'ttlq', 'exchange': '', 'routing-keys': ['ttlq']}]
maxlen: b'first' [{'count': 1, 'reason': 'maxlen', 'queue': 'mlq', 'exchange': '', 'routing-keys': ['mlq']}]
```

With `maxlen` and `drop-head` the **oldest** message (`first`) becomes dead, not the new one.

## Common beginner mistakes

- ❌ A work queue without a DLX → ✅ messages vanish on `reject`; set up a DLX.
- ❌ `nack(requeue=True)` for an unfixable error → ✅ `requeue=False` and a DLX.
- ❌ A DLX with no bound queue → ✅ the message silently disappears ([advanced theory](advanced.en.md#a-dlx-with-no-route)).
- ❌ Ignoring `x-death` → ✅ it holds the reason and the number of attempts.
- ❌ Expecting the DLX to retry by itself → ✅ a retry must be built (delay + return), see the [advanced theory](advanced.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — delayed retries, poison messages
- Before: [05 · Reliability](../05-reliability/basics.en.md), [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md)
- Next modules: [07 · Queue types](../07-queue-types/overview.en.md)

## Sources

- [Dead Letter Exchanges](https://www.rabbitmq.com/docs/dlx)
- [Time-To-Live and Expiration](https://www.rabbitmq.com/docs/ttl)
- [Queue Length Limits](https://www.rabbitmq.com/docs/maxlength)
