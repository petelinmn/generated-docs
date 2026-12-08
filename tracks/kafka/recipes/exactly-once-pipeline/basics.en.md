---
title: "Exactly-once pipeline: basics"
lang: en
track: kafka
kind: recipe
doc: basics
slug: exactly-once-pipeline
part: 3
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Exactly-once pipeline: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The task: write `booked:<payment>` to `ledger` exactly once for each record of `payments`.

## Shared code

```python
import sys
import time
from confluent_kafka import Consumer, Producer, KafkaException, TopicPartition

BOOTSTRAP = "localhost:9092"


def make(group, txid, source="payments"):
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": group, "auto.offset.reset": "earliest",
                         "enable.auto.commit": False, "isolation.level": "read_committed"})
    producer = Producer({"bootstrap.servers": BOOTSTRAP, "transactional.id": txid})
    producer.init_transactions(30)          # fences older producers with the same transactional.id
    consumer.subscribe([source])
    return consumer, producer


def next_batch(consumer, size, idle=8.0):
    deadline, batch = time.monotonic() + idle, []
    while len(batch) < size and time.monotonic() < deadline:
        msg = consumer.poll(0.5)
        if msg is not None and msg.error() is None:
            batch.append(msg)
    return batch


def read(topic, isolation="read_committed"):
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "reader", "isolation.level": isolation})
    consumer.assign([TopicPartition(topic, 0, 0)])
    values = []
    while True:
        msg = consumer.poll(3.0)
        if msg is None:
            break
        values.append(msg.value().decode())
    consumer.close()
    return values
```

```python
producer = Producer({"bootstrap.servers": BOOTSTRAP})
for value in ("p1", "p2", "p3", "p4"):
    producer.produce("payments", value=value)
    producer.produce("in2", value=value)
producer.flush()
print("sent")
```

```text
sent
```

## Why at-least-once is not enough

```python
def naive(crash):
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "naive", "auto.offset.reset": "earliest",
                         "enable.auto.commit": False})
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    consumer.subscribe(["payments"])
    while batch := next_batch(consumer, 2):
        for msg in batch:
            producer.produce("naive-out", value=f"booked:{msg.value().decode()}")
        producer.flush()
        if crash:
            break                      # died after writing results, before committing offsets
        consumer.commit(asynchronous=False)
    consumer.close()


naive(crash=True)
naive(crash=False)
print(read("naive-out"))
```

```text
['booked:p1', 'booked:p2', 'booked:p1', 'booked:p2', 'booked:p3', 'booked:p4']
```

The first batch's results were written twice: the process died between writing and committing the offset.

## The pipeline

```python
def process_batch(consumer, producer, batch, target="ledger", crash=False):
    producer.begin_transaction()
    for msg in batch:
        producer.produce(target, value=f"booked:{msg.value().decode()}")
    if crash:
        producer.flush()
        raise RuntimeError("crash before commit")
    positions = consumer.position(consumer.assignment())
    producer.send_offsets_to_transaction(positions, consumer.consumer_group_metadata())
    producer.commit_transaction()


def run(group, txid, crash_on_batch=None, source="payments", target="ledger"):
    consumer, producer = make(group, txid, source)
    number = 0
    try:
        while batch := next_batch(consumer, 2):
            number += 1
            process_batch(consumer, producer, batch, target, crash=number == crash_on_batch)
            print("committed", [m.value().decode() for m in batch])
    finally:
        consumer.close()
```

## A crash and a restart

```python
try:
    run("ledger-app", "ledger-0", crash_on_batch=2)
except RuntimeError as e:
    print(e)

print("--- restart")
run("ledger-app", "ledger-0")
print("read_committed:  ", read("ledger"))
print("read_uncommitted:", read("ledger", "read_uncommitted"))
```

```text
committed ['p1', 'p2']
crash before commit
--- restart
committed ['p3', 'p4']
read_committed:   ['booked:p1', 'booked:p2', 'booked:p3', 'booked:p4']
read_uncommitted: ['booked:p1', 'booked:p2', 'booked:p3', 'booked:p4', 'booked:p3', 'booked:p4']
```

The second batch was written but not committed: after the restart it was processed again. A `read_committed` reader sees every payment once, while `read_uncommitted` also sees the aborted records.

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [12 · Stream processing](../../modules/12-stream-processing/overview.en.md)
- [Consumer with retries and DLT](../../recipes/consumer-with-retries/overview.en.md)
- [Transactional outbox](../outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)

## Sources

- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
- [KIP-447: producer scalability for exactly once](https://cwiki.apache.org/confluence/display/KAFKA/KIP-447%3A+Producer+scalability+for+exactly+once+semantics)
- [confluent-kafka transactional API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-producer)
