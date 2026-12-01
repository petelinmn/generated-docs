---
title: "Queue types: advanced"
lang: en
track: rabbitmq
kind: module
doc: advanced
slug: 07-queue-types
part: 2
tags: [rabbitmq, quorum-queue, delivery-limit, poison-message, stream, stream-offset]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-01
---

# Queue types: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The code was run on RabbitMQ 4.4.1 (one node) with pika 1.5.0.

## Delivery limit

A quorum queue counts how many times a message has been returned to the queue and, once `x-delivery-limit` is exceeded, sends it to the DLX ([module 06](../06-dead-lettering-and-retries/basics.en.md)) or drops it. It is a guard against poison messages.

```python
def fresh():
    ch.queue_delete("qq")
    ch.queue_delete("qqd")
    ch.queue_declare("qqd", durable=True)
    ch.queue_declare("qq", durable=True, arguments={
        "x-queue-type": "quorum", "x-delivery-limit": 3,
        "x-dead-letter-exchange": "", "x-dead-letter-routing-key": "qqd"})
    ch.basic_publish("", "qq", b"poison")
    time.sleep(0.3)

def depth(q):
    return ch.queue_declare(q, passive=True).method.message_count

def by_get(nack, limit=8):
    x, seen = conn.channel(), []
    while len(seen) < limit:
        time.sleep(0.15)
        m, p, b = x.basic_get("qq")
        if m is None:
            break
        count = (p.headers or {}).get("x-delivery-count")
        seen.append((len(seen), count, m.redelivered))
        if nack:
            x.basic_nack(m.delivery_tag, requeue=True)
        else:
            x.basic_reject(m.delivery_tag, requeue=True)
    x.close()
    return seen

def by_consumer(nack, limit=30):
    x, counts = conn.channel(), []
    def cb(c, m, p, b):
        counts.append((p.headers or {}).get("x-delivery-count"))
        if len(counts) >= limit:
            return                                   # safety stop: leave it unacked
        if nack:
            c.basic_nack(m.delivery_tag, requeue=True)
        else:
            c.basic_reject(m.delivery_tag, requeue=True)
    x.basic_consume("qq", cb)
    time.sleep(2)
    x.close()
    time.sleep(0.3)
    return counts

fresh()
print("basic_get+reject(requeue):", by_get(nack=False))
time.sleep(0.5)
print("dead:", depth("qqd"), "qq:", depth("qq"))
m, p, b = ch.basic_get("qqd", auto_ack=True)
print("reason:", p.headers["x-first-death-reason"])

fresh()
rounds = 0
for _ in range(8):                                   # drop the connection before the ack
    c = P()
    m, p, b = c.channel().basic_get("qq")
    c.close()
    if m is None:
        break
    rounds += 1
    time.sleep(0.3)
print("crash rounds delivered:", rounds, "dead:", depth("qqd"), "qq:", depth("qq"))

fresh()
n = len(by_get(nack=True))
print("get+nack: deliveries", n, "dead", depth("qqd"))
fresh()
counts = by_consumer(nack=False)
print("consumer+reject: deliveries", len(counts), counts, "dead", depth("qqd"))
fresh()
counts = by_consumer(nack=True)
print("consumer+nack: deliveries", len(counts), "dead", depth("qqd"))
```

The same message was returned to the queue in several ways (limit 3):

| Way | Deliveries | In the DLX |
|---|---|---|
| `basic_get` + `basic_reject(requeue=True)` | 4 | yes |
| consumer + `basic_reject(requeue=True)` | 4 | yes |
| connection dropped before the ack | 4 | yes |
| `basic_get` + `basic_nack(requeue=True)` | 8 (we stopped) | no |
| consumer + `basic_nack(requeue=True)` | 30 (we stopped it) | no |

Output of the snippets:

```text
basic_get+reject(requeue): [(0, None, False), (1, 1, True), (2, 2, True), (3, 3, True)]
dead: 1 qq: 0
reason: delivery_limit
crash rounds delivered: 4 dead: 1 qq: 0
get+nack: deliveries 8 dead 0
consumer+reject: deliveries 4 [None, 1, 2, 3] dead 1
consumer+nack: deliveries 30 dead 0
```

What you can see:

- The header `x-delivery-count` appears on repeat deliveries and grows: `1, 2, 3`.
- Once the limit is exceeded (the fourth delivery means three returns) the message goes to the DLX with reason `delivery_limit`. Without an explicit value the limit is 20.

- **`basic_nack(requeue=True)` does not increase the count**, and the message goes round forever. This is by design: since RabbitMQ 4.3 the count grows only on failures (`basic.reject`, a lost channel or connection). It explains the result of module 06.

To protect against poison messages use `reject`, or `requeue=False` with a DLX.

## Stream offsets

The reading position is set by the `x-stream-offset` argument of `basic_consume`. The log is `e0…e5`.

| Value | Result (verified) |
|---|---|
| `"first"` | `e0…e5` |
| `"last"` | `e0…e5` (the last written **chunk**, not the last message) |
| `"next"` | empty until new messages arrive |
| the number `3` | `e3, e4, e5` |

```python
ch.queue_delete("st")
ch.queue_declare("st", durable=True, arguments={"x-queue-type": "stream"})
for i in range(6):
    ch.basic_publish("", "st", f"e{i}".encode())
time.sleep(1)

for offset in ("first", "last", "next", 3):
    x = conn.channel()
    x.basic_qos(prefetch_count=10)
    got = []
    def cb(c, m, p, body):
        got.append(body.decode())
        c.basic_ack(m.delivery_tag)
    x.basic_consume("st", cb, arguments={"x-stream-offset": offset})
    time.sleep(0.7)
    print("offset", repr(offset), got)
    x.close()
```

```text
offset 'first' ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
offset 'last' ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
offset 'next' []
offset 3 ['e3', 'e4', 'e5']
```

`last` starts at the last **chunk** — a block of messages written together; six messages published in a row ended up in one chunk, so everything was read.

A chunk is a batch of messages, the unit of storage and transfer in a stream; its size depends on how fast messages arrive. Besides the values in the table `x-stream-offset` accepts:

- **a timestamp** (arrival time at the broker): a `datetime` in pika; reading started at the first message after the mark (tested), though the consumer attaches at a chunk boundary;
- **an interval** as a string back from now, for example `"1h"` (in the test it read everything, while `"1s"` returned no old messages).

## A quorum queue and familiar features

In the test a quorum queue accepted `x-message-ttl` and a DLX, while `exclusive` is not supported ([basics](basics.en.md#limits-of-quorum-queues-and-streams)).

**Priorities** work in a quorum queue without any declaration: since RabbitMQ 4.3 there are 32 levels (0–31) with strict ordering, and a message without a priority gets level 4 (per the documentation). Test: messages with `priority` 0, 4, 5, 9 were delivered as 9, 5, 4, 0. The `x-max-priority` argument belongs to classic queues: declaring a quorum queue with it got `406`. The rest per type is in the [expert theory](expert.en.md#reference).

## Best practices

- For important tasks use a quorum queue with `x-delivery-limit` and a DLX; on an unfixable error the consumer should `reject(requeue=False)`, not `nack(requeue=True)`.
- Do not change the type on the fly: plan a migration (a new queue, move, switch).
- Use a stream for events that different consumers read from different positions; messages are removed by retention policy, not by ack.
- Watch a stream's size (a retention policy by time or size).

## Common mistakes

- ❌ Relying on the delivery limit with `nack(requeue=True)` → ✅ `reject` or a DLX.
- ❌ Reading a stream with `auto_ack` → ✅ prefetch and ack.
- ❌ Assuming `last` returns one message → ✅ it is the last chunk.
- ❌ Declaring a quorum queue without `durable` → ✅ `durable=True`.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- [06 · Dead-lettering and retries](../06-dead-lettering-and-retries/advanced.en.md) — the `delivery_limit` reason
- Next module: [08 · Clustering and high availability](../08-clustering/overview.en.md)

## Sources

- [Quorum Queues: Poison Message Handling](https://www.rabbitmq.com/docs/quorum-queues)
- [Streams and Super Streams](https://www.rabbitmq.com/docs/streams)
- [Dead Letter Exchanges](https://www.rabbitmq.com/docs/dlx)
