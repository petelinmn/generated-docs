---
title: "confluent-kafka: advanced"
lang: en
track: kafka
kind: library
doc: advanced
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-08
---

# confluent-kafka: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Behaviour under load and failures.

## A full queue

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092", "queue.buffering.max.messages": 1000,
                     "linger.ms": 100})
waits = 0
for i in range(5000):
    while True:
        try:
            producer.produce("payments", value=str(i))
            break
        except BufferError:
            waits += 1
            producer.poll(0.1)      # serve callbacks and free queue space
    producer.poll(0)
print("remaining:", producer.flush(10), "had to wait:", waits > 0)
```

```text
remaining: 0 had to wait: True
```

The local queue is bounded (`queue.buffering.max.messages`, 100,000 by default). On overflow `produce` raises `BufferError`: call `poll` and retry. The `poll(0)` in the send loop is what lets callbacks run.

## Undelivered messages

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:1", "message.timeout.ms": 2000, "log_level": 0})
producer.produce("payments", value="x", on_delivery=lambda err, msg: print("delivery:", err.name() if err else "ok"))
print("left:", producer.flush(10))
```

```text
delivery: _MSG_TIMED_OUT
left: 0
```

The client retries by itself until `message.timeout.ms` (5 minutes by default) expires. Only then does the callback get an error. Without a callback the loss is silent.

## Committing offsets

```python
from confluent_kafka import Consumer, TopicPartition

conf = {"bootstrap.servers": "localhost:9092", "group.id": "manual", "auto.offset.reset": "earliest",
        "enable.auto.commit": False}
consumer = Consumer(conf)
consumer.assign([TopicPartition("payments", 0)])
batch = []
while len(batch) < 5:
    batch += consumer.consume(5 - len(batch), timeout=2.0)
print("read offsets", batch[0].offset(), "to", batch[-1].offset())
committed = consumer.commit(message=batch[2], asynchronous=False)
print("committed:", committed[0].offset)
consumer.close()
```

```text
read offsets 0 to 4
committed: 3
```

The committed offset is that of the **next** record: after `commit(message=…)` with message number 2 the group stores 3. Auto-commit every 5 seconds is on by default, and an offset counts as stored as soon as the message is handed to the application. For at-least-once processing turn it off, or use `enable.auto.offset.store=false` and call `store_offsets` after processing.

## Rebalancing

```python
from confluent_kafka import Consumer

conf = {"bootstrap.servers": "localhost:9092", "group.id": "workers",
        "partition.assignment.strategy": "cooperative-sticky"}


def callbacks(name):
    return {"on_assign": lambda c, p: print(name, "assigned", sorted(x.partition for x in p)),
            "on_revoke": lambda c, p: print(name, "revoked", sorted(x.partition for x in p))}


a, b = Consumer(conf), Consumer(conf)
a.subscribe(["payments"], **callbacks("A"))
while not a.assignment():
    a.poll(0.5)
b.subscribe(["payments"], **callbacks("B"))
while not (b.assignment() and len(a.assignment()) + len(b.assignment()) == 3):
    a.poll(0.2)
    b.poll(0.2)
b.close()
a.close()
```

```text
A assigned [0, 1, 2]
A revoked [0]
A assigned []
B assigned []
B assigned [0]
B revoked [0]
A assigned []
A revoked [1, 2]
```

With `cooperative-sticky` only the moving partitions are revoked and the rest keep flowing; the callbacks receive just the changes, hence the empty lists. Commit processed work in `on_revoke`. The callbacks run inside `poll`.

## Related materials

- [Expert theory](expert.en.md)
- [02 · Producers](../../modules/02-producers/overview.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [Kafka CLI](../../tools/kafka-cli/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [confluent-kafka-python API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html)
- [librdkafka configuration 2.16.0](https://github.com/confluentinc/librdkafka/blob/v2.16.0/CONFIGURATION.md)
- [confluent-kafka-python repository](https://github.com/confluentinc/confluent-kafka-python)
