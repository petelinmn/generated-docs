---
title: "Exactly-once pipeline: advanced"
lang: en
track: kafka
kind: recipe
doc: advanced
slug: exactly-once-pipeline
part: 3
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Exactly-once pipeline: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Zombie instances and transaction errors.

## Fencing an old instance

```python
old_consumer, old = make("zombie-app", "pipe-7", "in2")
batch = next_batch(old_consumer, 2)
old.begin_transaction()
old.produce("out2", value="from the old instance")
old.flush()

new_consumer, new = make("zombie-app-2", "pipe-7", "in2")      # a replacement with the same transactional.id

try:
    old.commit_transaction()
except KafkaException as e:
    error = e.args[0]
    print(error.name(), "fatal:", error.fatal())
print("visible:", read("out2"))
```

```text
_FENCED fatal: True
visible: []
```

The new producer's `init_transactions` with the same `transactional.id` bumped the epoch: the old one can commit nothing and its records were aborted. So the id must be stable for an instance's "role" and distinct among concurrently running instances.

## Error handling

```python
try:
    process_batch(consumer, producer, batch)
except KafkaException as e:
    error = e.args[0]
    if error.fatal():
        raise                                   # fenced or unrecoverable: stop this instance
    if error.txn_requires_abort():
        producer.abort_transaction()
        for tp in consumer.committed(consumer.assignment()):
            if tp.offset < 0:
                tp.offset = OFFSET_BEGINNING
            consumer.seek(tp)                   # read the batch again
    elif error.retriable():
        ...                                     # retry the same call, e.g. commit_transaction()
    else:
        raise
```

`KafkaError`s come in three kinds: fatal, requiring an abort, and retriable.

> ⚠️ Check: the fragment shows the handling scheme and was not run as a whole; abort and rewind are verified below.

## Rewinding after an abort

```python
consumer, producer = make("abort-app", "abort-0", "in2")
batch = next_batch(consumer, 2)
producer.begin_transaction()
producer.abort_transaction()
print("position after abort:", consumer.position(consumer.assignment())[0].offset)

for tp in consumer.committed(consumer.assignment()):
    consumer.seek(TopicPartition(tp.topic, tp.partition, max(tp.offset, 0)))
print("after seek:", [m.value().decode() for m in next_batch(consumer, 2)])
consumer.close()
```

```text
position after abort: 2
after seek: ['p1', 'p2']
```

Aborting a transaction does not move the consumer back: the position stayed at 2. Without `seek` the aborted batch is simply skipped — data loss.

## Related materials

- [Expert theory](expert.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [12 · Stream processing](../../modules/12-stream-processing/overview.en.md)
- [Consumer with retries and DLT](../../recipes/consumer-with-retries/overview.en.md)
- [Transactional outbox](../outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)

## Sources

- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
- [KIP-447: producer scalability for exactly once](https://cwiki.apache.org/confluence/display/KAFKA/KIP-447%3A+Producer+scalability+for+exactly+once+semantics)
- [confluent-kafka transactional API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-producer)
