---
title: "Consumer with retries and a dead-letter topic: advanced"
lang: en
track: kafka
kind: recipe
doc: advanced
slug: consumer-with-retries
part: 2
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Consumer with retries and a dead-letter topic: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Delayed retries, idempotency and replay.

## Delayed retry topics

Instead of sleeping in the main flow, the message is moved to a retry topic (`orders.retry.5s`, `orders.retry.1m`, …) with a "not before" time. That topic's consumer pauses partitions until then:

```python
DELAY = 5.0
send("orders.retry.5s", '{"id": "b1", "total": 1}', headers={"not-before": str(time.time() + DELAY)})

consumer = make_consumer("billing-retry", "orders.retry.5s")
paused_until, started = None, time.time()
while True:
    msg = consumer.poll(0.5)                       # keep polling, even while paused
    if paused_until and time.time() >= paused_until:
        consumer.resume(consumer.assignment())
        paused_until = None
    if msg is None or msg.error():
        continue
    not_before = float(dict(msg.headers())["not-before"])
    if time.time() < not_before:
        consumer.pause(consumer.assignment())
        consumer.seek(TopicPartition(msg.topic(), msg.partition(), msg.offset()))   # read it again later
        paused_until = not_before
        print("paused")
        continue
    print("processed", handle(msg.value()), "after the delay:", time.time() - started >= DELAY - 0.5)
    consumer.commit(message=msg, asynchronous=False)
    break
consumer.close()
```

```text
paused
processed b1 after the delay: True
```

`pause` together with continued `poll` calls keeps group membership; a long `sleep` could exceed `max.poll.interval.ms`. All delays within one topic are equal, so the head of the queue always expires first.

## An idempotent handler

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE processed (event_id TEXT PRIMARY KEY)")
db.execute("CREATE TABLE balance (amount INTEGER)")
db.execute("INSERT INTO balance VALUES (0)")


def apply(event_id, amount):
    with db:                                     # one transaction: both writes or neither
        inserted = db.execute("INSERT OR IGNORE INTO processed VALUES (?)", (event_id,)).rowcount
        if inserted:
            db.execute("UPDATE balance SET amount = amount + ?", (amount,))
    return bool(inserted)


for event_id, amount in (("e1", 10), ("e2", 5), ("e1", 10)):
    print(event_id, "applied" if apply(event_id, amount) else "duplicate skipped")
print("balance:", db.execute("SELECT amount FROM balance").fetchone()[0])
```

```text
e1 applied
e2 applied
e1 duplicate skipped
balance: 15
```

The processed mark and the effect are written in one database transaction. The producer should assign the event id; the offset will not do, because a resent copy gets a different one.

## Replaying the DLT

```python
consumer = make_consumer("dlt-replay", "orders.dlt")
moved, skipped = 0, 0
for msg in read(consumer):
    headers = {name: value.decode() for name, value in msg.headers()}
    if headers["error"].startswith("exhausted"):          # the warehouse is back: replay these only
        send("orders", msg.value(), key=msg.key(), headers={"replayed": "1"})
        moved += 1
    else:
        skipped += 1
    consumer.commit(message=msg, asynchronous=False)
print("replayed:", moved, "left:", skipped)
consumer.close()
```

```text
replayed: 1 left: 2
```

Replay selectively and only after the cause is fixed. Ordering relative to newer messages is already lost: the handler must not overwrite fresh state with an old event (compare versions).

## Related materials

- [Expert theory](expert.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.en.md)
- [RabbitMQ: task queue with retries](../../../rabbitmq/recipes/task-queue-with-retries/overview.en.md)
- [System design: retries and timeouts](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [Consumer configuration](https://kafka.apache.org/43/documentation/#consumerconfigs)
- [confluent-kafka Consumer API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-consumer)
- [Kafka Connect error handling](https://kafka.apache.org/43/documentation/#sinkconnectorconfigs_errors.deadletterqueue.topic.name)
