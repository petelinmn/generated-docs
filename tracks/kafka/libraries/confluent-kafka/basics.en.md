---
title: "confluent-kafka: basics"
lang: en
track: kafka
kind: library
doc: basics
slug: confluent-kafka
part: 2
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-08
---

# confluent-kafka: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Install: `pip install confluent-kafka`. Wheels for the main platforms already bundle librdkafka.

## The admin client

```python
from confluent_kafka.admin import AdminClient, NewTopic

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
futures = admin.create_topics([NewTopic("payments", num_partitions=3, replication_factor=1)])
futures["payments"].result()          # raises on failure
print(sorted(admin.list_topics("payments", timeout=10).topics["payments"].partitions))
```

```text
[0, 1, 2]
```

Admin operations return a dictionary of futures: call `result()` or an error goes unnoticed.

## The producer

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092"})


def report(err, msg):
    print("error" if err else "ok", msg.key().decode(), "partition", msg.partition(), "offset", msg.offset())


for key, value in (("ann", "10"), ("bob", "20"), ("ann", "30")):
    producer.produce("payments", key=key, value=value, on_delivery=report)
print("queued:", len(producer))
print("left after flush:", producer.flush(10))
```

```text
queued: 3
ok bob partition 2 offset 0
ok ann partition 0 offset 0
ok ann partition 0 offset 1
left after flush: 0
```

`produce` does not block and returns nothing. `flush` waits for delivery and returns the number of undelivered messages.

## The consumer

```python
from confluent_kafka import Consumer

consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "ledger",
                     "auto.offset.reset": "earliest"})
consumer.subscribe(["payments"])
seen = []
while len(seen) < 3:
    msg = consumer.poll(1.0)
    if msg is None:
        continue
    if msg.error():
        raise RuntimeError(msg.error())
    seen.append((msg.partition(), msg.offset(), msg.key().decode(), msg.value().decode()))
consumer.close()
print(sorted(seen))
```

```text
[(0, 0, 'ann', '10'), (0, 1, 'ann', '30'), (2, 0, 'bob', '20')]
```

`poll` returns `None` when there is nothing; an error is delivered as a message too, so check `error()`. `close` commits positions and leaves the group.

## Configuration errors

```python
from confluent_kafka import Consumer, KafkaException

for conf in ({"bootstrap.servers": "localhost:9092"},
             {"bootstrap.servers": "localhost:9092", "group.id": "g", "no.such.option": 1}):
    try:
        Consumer(conf)
    except (KafkaException, ValueError) as e:
        print(type(e).__name__, str(e)[:110])
```

```text
ValueError Failed to create consumer: group.id must be set
KafkaException KafkaError{code=_INVALID_ARG,val=-186,str="No such configuration property: "no.such.option""}
```

Unknown keys and a missing `group.id` are detected when the object is created.

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Producers](../../modules/02-producers/overview.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [Kafka CLI](../../tools/kafka-cli/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [confluent-kafka-python API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html)
- [librdkafka configuration 2.16.0](https://github.com/confluentinc/librdkafka/blob/v2.16.0/CONFIGURATION.md)
- [confluent-kafka-python repository](https://github.com/confluentinc/confluent-kafka-python)
