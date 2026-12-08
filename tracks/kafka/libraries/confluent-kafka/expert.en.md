---
title: "confluent-kafka: expert"
lang: en
track: kafka
kind: library
doc: expert
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-08
---

# confluent-kafka: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Differences from Java, transactions, asyncio and observability.

## Defaults

| Setting | librdkafka | Java client |
|---|---|---|
| `enable.idempotence` | `false` | `true` |
| `partitioner` | `consistent_random` (CRC32) | murmur2 |
| `linger.ms` | 5 | 5 |
| `auto.offset.reset` | `latest` | `latest` |
| `enable.auto.commit` | `true` | `true` |
| `partition.assignment.strategy` | `range,roundrobin` | range and cooperative-sticky |

```python
from confluent_kafka import Producer


def partitions(partitioner):
    producer = Producer({"bootstrap.servers": "localhost:9092", **({"partitioner": partitioner} if partitioner else {})})
    result = {}
    for key in ("ann", "bob", "carol", "dave", "erin"):
        producer.produce("payments", key=key, value="p",
                         on_delivery=lambda e, m: result.__setitem__(m.key().decode(), m.partition()))
    producer.flush(10)
    return [result[k] for k in sorted(result)]


print("default       ", partitions(None))
print("murmur2_random", partitions("murmur2_random"))
```

```text
default        [0, 2, 2, 2, 0]
murmur2_random [2, 0, 2, 1, 2]
```

If both Java and Python write one topic, set `partitioner: murmur2_random`, or records of one key land in different partitions and ordering breaks.

> ⚠️ Check: the Java client values come from the Kafka documentation and were not verified by running here.

## Transactions

```python
from confluent_kafka import Consumer, Producer, TopicPartition

producer = Producer({"bootstrap.servers": "localhost:9092", "transactional.id": "ledger-1"})
producer.init_transactions(10)
for outcome in ("abort", "commit"):
    producer.begin_transaction()
    producer.produce("audit", value=outcome)
    producer.flush()
    getattr(producer, outcome + "_transaction")()

for level in ("read_committed", "read_uncommitted"):
    consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": level, "isolation.level": level})
    consumer.assign([TopicPartition("audit", 0, 0)])
    values = []
    while True:
        msg = consumer.poll(3.0)
        if msg is None:
            break
        values.append(msg.value().decode())
    consumer.close()
    print(level, values)
```

```text
read_committed ['commit']
read_uncommitted ['abort', 'commit']
```

A `read_committed` reader does not see the aborted transaction; it is librdkafka's default `isolation.level`. Transaction errors are told apart with the `KafkaError` methods `retriable()`, `txn_requires_abort()` and `fatal()`.

## asyncio

```python
import asyncio
from confluent_kafka.aio import AIOProducer


async def main():
    producer = AIOProducer({"bootstrap.servers": "localhost:9092"})
    try:
        futures = [await producer.produce("payments", value=str(i)) for i in range(3)]
        await producer.flush()
        messages = await asyncio.gather(*futures)
        print(len(messages), "delivered")
    finally:
        await producer.close()


asyncio.run(main())
```

```text
3 delivered
```

Awaiting the async producer's `produce` yields a delivery future, which is awaited separately. Do not call the blocking `flush` and `poll` of the synchronous client from an event loop.

## Statistics and gotchas

```python
import json
from confluent_kafka import Producer

seen = []
producer = Producer({"bootstrap.servers": "localhost:9092", "statistics.interval.ms": 200,
                     "stats_cb": lambda text: seen.append(json.loads(text))})
for i in range(100):
    producer.produce("payments", value=str(i))
producer.flush()
while not seen or seen[-1]["txmsgs"] < 100:
    producer.poll(0.2)
print("sent:", seen[-1]["txmsgs"], "in queue:", seen[-1]["msg_cnt"])
```

```text
sent: 100 in queue: 0
```

- `stats_cb` delivers librdkafka's detailed JSON: queues, brokers, lag.
- A consumer that does not call `poll` for `max.poll.interval.ms` (5 minutes) is removed from the group.
- A `Message` returns bytes: decode them yourself.
- The `debug` setting (`consumer,cgrp`, `broker`) helps analyse connectivity.
- Schema Registry and the Avro/Protobuf/JSON Schema serializers come as extras.

## Interview questions

<details><summary>1. What does `produce` return?</summary>

Nothing; the outcome comes in a callback.

→ [basics](basics.en.md#the-producer)

</details>

<details><summary>2. What does `poll() is None` mean?</summary>

No messages yet.

→ [basics](basics.en.md#the-consumer)

</details>

<details><summary>3. When is `BufferError` raised?</summary>

The local queue is full.

→ [advanced](advanced.en.md#a-full-queue)

</details>

<details><summary>4. When does the callback report an unreachable broker?</summary>

After `message.timeout.ms`.

→ [advanced](advanced.en.md#undelivered-messages)

</details>

<details><summary>5. Which offset does `commit(message=m)` store?</summary>

`m.offset() + 1`.

→ [advanced](advanced.en.md#committing-offsets)

</details>

<details><summary>6. Where does `on_assign` run?</summary>

Inside `poll`.

→ [advanced](advanced.en.md#rebalancing)

</details>

<details><summary>7. Why are different partitioners dangerous?</summary>

One key in different partitions.

→ [expert](expert.en.md#defaults)

</details>

<details><summary>8. What does `txn_requires_abort()` tell?</summary>

The transaction must be aborted.

→ [expert](expert.en.md#transactions)

</details>

<details><summary>9. Why was a consumer removed from the group?</summary>

It did not call `poll` in time.

→ [expert](expert.en.md#statistics-and-gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Producers](../../modules/02-producers/overview.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [Kafka CLI](../../tools/kafka-cli/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [confluent-kafka-python API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html)
- [librdkafka configuration 2.16.0](https://github.com/confluentinc/librdkafka/blob/v2.16.0/CONFIGURATION.md)
- [confluent-kafka-python repository](https://github.com/confluentinc/confluent-kafka-python)
