---
title: "Delivery semantics: basic level"
lang: en
track: kafka
kind: module
doc: basics
slug: 05-delivery-semantics
part: 2
tags: [kafka, delivery-semantics, at-least-once, exactly-once, transactions, idempotence]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Delivery semantics: basic level

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [02 · Producers](../02-producers/basics.en.md), [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md) · **Time:** ~2 h

## What this module is about

Services crash, networks drop, brokers restart. Between "the order is written to Kafka" and "the email to the customer is sent" there are always moments when a failure leaves the system in an undefined state: the email went out but the position was not saved; the position was saved but the email did not go out. In modules [02](../02-producers/basics.en.md#broker-acknowledgements-acks) and [03](../03-consumers-and-groups/basics.en.md#what-happens-without-a-commit) two halves of this task already appeared: write acknowledgements and committing the read position. Here they are brought together. The questions are:

1. **What does the system guarantee on a failure:** can a record be lost, can it come twice, or neither?
2. **How to choose the needed guarantee** for a particular service?
3. **What does "exactly once" give** and where is the boundary of this guarantee?

After this module you will be able to choose the order of "processing and commit", explain how Kafka transactions differ from an idempotent producer, and read a transactional topic so as not to see aborted records.

## Three delivery semantics

Consider a mailing service: it reads orders and sends emails. Two operations — "send the email" and "commit the position" — cannot be performed as one indivisible action, and the process can crash between them. What happens on a failure depends on the order of these two steps:

```mermaid
flowchart TB
    subgraph A[Commit first]
        A1[read a record] --> A2[commit the position] --> A3[send the email]
        A2 -. crash .-> AX[the record is lost: the position has already moved]
    end
    subgraph B[Work first]
        B1[read a record] --> B2[send the email] --> B3[commit the position]
        B2 -. crash .-> BX[the email arrives twice: the position has not moved]
    end
```

| Semantics | Meaning | How to get it |
|---|---|---|
| at most once | a record is not duplicated, but can be lost | commit the position **before** processing |
| at least once | a record is not lost, but can come again | commit the position **after** processing |
| exactly once | one effect, without losses and duplicates | idempotent producer + transactions |

## Preparation

You need the broker and the `kafka_utils.py` file from modules [02](../02-producers/basics.en.md#preparation) and [03](../03-consumers-and-groups/basics.en.md#preparation). In it replace the line `from confluent_kafka import Consumer, Producer` with the following one and append the new functions to the end of the file:

```python
from confluent_kafka import Consumer, Producer, TopicPartition


def fill_one(topic, values):
    """Write the values to partition 0 of the topic, in order."""
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for value in values:
        producer.produce(topic, value=value.encode(), partition=0)
    producer.flush()


def read_topic(topic, isolation="read_uncommitted", idle_seconds=3):
    """Read partition 0 from the beginning: [(offset, value)]. Stops after `idle_seconds` of silence."""
    reader = Consumer({
        "bootstrap.servers": BOOTSTRAP,
        "group.id": "reader",
        "enable.auto.commit": False,
        "isolation.level": isolation,
    })
    reader.assign([TopicPartition(topic, 0, 0)])
    records, idle = [], 0
    while idle < idle_seconds:
        msg = reader.poll(1.0)
        if msg is None:
            idle += 1
        elif not msg.error():
            idle = 0
            records.append((msg.offset(), msg.value().decode()))
    reader.close()
    return records


def end_offsets(topic):
    """Return (low, high) of partition 0."""
    probe = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "probe"})
    try:
        return probe.get_watermark_offsets(TopicPartition(topic, 0), timeout=10)
    finally:
        probe.close()
```

- `fill_one` writes the values to partition 0 in order: a topic of one partition makes the experiments deterministic.
- `read_topic` reads the partition from the beginning without groups and stops when there have been no new records for `idle_seconds` seconds. The `isolation` parameter will be needed in the section on transactions.
- `end_offsets` returns the log boundaries `(low, high)` ([module 01](../01-kafka-basics/basics.en.md#where-each-groups-bookmark-is)).

## Loss and duplicates in practice

Let us simulate a failure of the mailing service on the record `m2`: the process "crashes" once, then restarts and continues from the saved position. The `run` function can work in two orders.

`crash.py`:

```python
from kafka_utils import fill_one, fresh_topic, make_consumer


class Crash(Exception):
    """Simulated process crash."""


def run(group, topic, commit_first, crash_on):
    """Process records until the topic is exhausted; crash once at `crash_on`. Returns what was 'sent'."""
    sent = []
    crashed = False
    consumer = make_consumer(group)
    consumer.subscribe([topic])
    idle = 0
    while idle < 6:
        msg = consumer.poll(1.0)
        if msg is None or msg.error():
            idle += 1
            continue
        idle = 0
        value = msg.value().decode()
        try:
            if commit_first:
                consumer.commit(message=msg, asynchronous=False)  # mark as done...
                if value == crash_on and not crashed:
                    crashed = True
                    raise Crash(value)  # ...then die before doing the work
                sent.append(value)
            else:
                sent.append(value)  # do the work (send the email)...
                if value == crash_on and not crashed:
                    crashed = True
                    raise Crash(value)  # ...then die before the commit
                consumer.commit(message=msg, asynchronous=False)
        except Crash:
            consumer.close()  # the process is gone; the group keeps the last commit
            consumer = make_consumer(group)  # the service is restarted
            consumer.subscribe([topic])
    consumer.close()
    return sent


for name, commit_first in [("at-most-once  (commit, then work)", True), ("at-least-once (work, then commit)", False)]:
    topic = "mails-" + ("most" if commit_first else "least")
    fresh_topic(topic, partitions=1)
    fill_one(topic, ["m0", "m1", "m2", "m3", "m4"])
    sent = run("mailer-" + topic, topic, commit_first, crash_on="m2")
    print(f"{name}: sent {sent}")
```

```text
at-most-once  (commit, then work): sent ['m0', 'm1', 'm3', 'm4']
at-least-once (work, then commit): sent ['m0', 'm1', 'm2', 'm2', 'm3', 'm4']
```

Line by line:

- **Commit first (at-most-once):** the position is moved past `m2` before the email is sent. The service crashes, restarts, continues from `m3`, and the email for `m2` **was never sent**. The record is lost.
- **Work first (at-least-once):** the email for `m2` is sent, but the position is not saved. After the restart the service reads `m2` again, and the customer gets **two emails**. The record is duplicated, but not lost.

For orders, payments and any data that must not be lost, "at least once" is usually chosen, and the handler is made **idempotent**: processing a record again does not change the result (for example, an email with an order number is not sent if it has already been sent). "At most once" fits when a loss is acceptable and a duplicate does more harm: sensor readings, where freshness matters more than completeness.

## The idempotent producer — the first step

Duplicates arise on writing too: the producer did not receive an acknowledgement, sent the record again, and the first one had actually arrived ([module 02](../02-producers/basics.en.md#errors)). The `enable.idempotence=true` setting protects against this: the broker notices a repeat of a record of the same producer into the same partition and does not write it a second time. The internals are in the [advanced theory of module 02](../02-producers/advanced.en.md#the-idempotent-producer).

But idempotence has limits: it does not make a write to **several** partitions or topics atomic and does not tie the write to committing the consumer's position. Transactions are needed for that.

## Producer transactions

A **transaction** groups records into several partitions and topics so that consumers see all the records or none. The producer is given a stable name `transactional.id` for this: with it the broker recognizes the same logical service after a restart.

`txn.py`:

```python
from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, end_offsets, fresh_topic, read_topic

fresh_topic("tx", partitions=1)
producer = Producer({"bootstrap.servers": BOOTSTRAP, "transactional.id": "orders-tx-1"})
producer.init_transactions()

producer.begin_transaction()
producer.produce("tx", value=b"committed-0", partition=0)
producer.produce("tx", value=b"committed-1", partition=0)
producer.commit_transaction()

producer.begin_transaction()
producer.produce("tx", value=b"aborted-0", partition=0)
producer.produce("tx", value=b"aborted-1", partition=0)
producer.flush()  # make sure the records reach the broker before aborting
producer.abort_transaction()

producer.begin_transaction()
producer.produce("tx", value=b"committed-2", partition=0)
producer.commit_transaction()

print("(low, high):     ", end_offsets("tx"))
print("read_committed:  ", read_topic("tx", "read_committed"))
print("read_uncommitted:", read_topic("tx", "read_uncommitted"))
```

```text
(low, high):      (0, 8)
read_committed:   [(0, 'committed-0'), (1, 'committed-1'), (6, 'committed-2')]
read_uncommitted: [(0, 'committed-0'), (1, 'committed-1'), (3, 'aborted-0'), (4, 'aborted-1'), (6, 'committed-2')]
```

Line by line:

- `init_transactions()` is called once after the producer is created. After that a cycle repeats: `begin_transaction()` → `produce(...)` → `commit_transaction()` (the records become visible) or `abort_transaction()` (the records are cancelled).
- The experiment contains three transactions: a committed one with two records, an aborted one with two, and a committed one with one.
- **`isolation.level=read_committed`** shows only the records of committed transactions: the `aborted-*` ones are hidden. A reader with **`read_uncommitted`** (the default) sees the aborted ones too.
- **Transaction markers occupy offsets.** When a transaction ends, the broker appends a service **marker** to the partition: "committed" or "aborted". Here the records of the first transaction are offsets 0 and 1, its marker is 2, the aborted records are 3 and 4, the abort marker is 5, the record `committed-2` is 6, its marker is 7. So `high` equals 8: five records and three markers, and in the reader's lists the offsets go with gaps (2, 5, 7 are markers). The client does not show markers.
- `flush()` before `abort_transaction()` is needed only in this experiment: it guarantees the records being aborted reached the broker, and `read_uncommitted` will show them. In ordinary code `flush()` is not needed before an abort.

## An open transaction

While a transaction is not finished, a `read_committed` reader does not see its records. Worse, it **does not see later records of other transactions either**: the reader does not go beyond the oldest open transaction.

`txn_block.py`:

```python
from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, read_topic

fresh_topic("tx-block", partitions=1)
slow = Producer({"bootstrap.servers": BOOTSTRAP, "transactional.id": "slow-writer"})
fast = Producer({"bootstrap.servers": BOOTSTRAP, "transactional.id": "fast-writer"})
slow.init_transactions()
fast.init_transactions()

slow.begin_transaction()
slow.produce("tx-block", value=b"slow-record", partition=0)
slow.flush()  # the slow transaction stays open

fast.begin_transaction()
fast.produce("tx-block", value=b"fast-record", partition=0)
fast.commit_transaction()  # a different transaction, fully committed

print("slow open, read_committed:", [v for _, v in read_topic("tx-block", "read_committed")])

slow.commit_transaction()
print("slow committed, read_committed:", [v for _, v in read_topic("tx-block", "read_committed")])
```

```text
slow open, read_committed: []
slow committed, read_committed: ['slow-record', 'fast-record']
```

The record `fast-record` is committed, but while the `slow` transaction is open, a `read_committed` reader does not get it: the order of records in a partition is fixed, and an open transaction cannot be skipped. After `commit_transaction()` of `slow` the reader gets both records in offset order. The practical conclusion: **transactions must be short**. A forgotten or stuck open transaction stops all `read_committed` readers of the partition (until `transaction.timeout.ms`, after which the broker aborts the transaction itself).

## What "exactly once" is and where its boundary lies

"Exactly once" in Kafka means an atomic cycle of **reading from Kafka → processing → writing to Kafka**: the result of the write and the commit of the read position are confirmed by one transaction. Either the position moved and the results appeared, or neither happened. This cycle is covered in detail in the [advanced theory](advanced.en.md).

The boundary: the guarantee works **inside Kafka**. An email to a customer, a request to a payment system, a write to a database do not take part in a Kafka transaction, and it cannot roll them back. Two techniques remain for external effects: an idempotent handler (a "was it already done?" check by the order identifier) and the [outbox pattern](../../recipes/outbox/overview.en.md), which ties a database write to publishing an event.

## When to use

| Service | Semantics | What to do |
|---|---|---|
| sending emails, payments, updating stock | at least once | commit after processing, an idempotent handler |
| metrics, sensors, logs | at most once or at least once | default auto-commit ([module 03](../03-consumers-and-groups/basics.en.md#automatic-commit)) |
| a "Kafka → transformation → Kafka" pipeline (counting, enrichment) | exactly once | transactions, `read_committed` for readers |
| writing to a database, external services | at least once + idempotence | outbox, unique keys in the database |

**Transactions are not needed if** you simply write to one topic from one place and duplicates are acceptable or removed by idempotence. They add latency and complexity: service markers, readers' dependence on transactions finishing.

**Comparison with alternatives:**

| Criterion | Kafka: at least once | Kafka: transactions | [RabbitMQ](../../../rabbitmq/overview.en.md): acknowledgements | A DB transaction |
|---|---|---|---|---|
| What is confirmed | committing the position after the work | writing results and the position atomically | `ack` of each message | `COMMIT` of changes |
| Duplicates possible | yes | no, inside Kafka | yes, on redelivery | no |
| Loss possible | no | no | no with `ack` after processing | no |
| Covers external systems | no | no | no | only this DB |
| Price | the handler must be idempotent | latency, short transactions | the same as Kafka | locks |

## Try it yourself

<details>
<summary>1. In crash.py replace crash_on="m2" with "m0". What changes in both output lines?</summary>

The principle is the same, but for the first record: in the "commit first" variant `m0` is lost, in the "work first" variant `m0` is sent twice. The position moves one record at a time, so a failure on any record affects exactly that record.

</details>

<details>
<summary>2. In txn.py replace `abort_transaction()` with `commit_transaction()`. What will read_committed show?</summary>

All five records: `committed-0`, `committed-1`, `aborted-0`, `aborted-1`, `committed-2`. The name of a record means nothing: visibility is determined by the outcome of the transaction.

</details>

<details>
<summary>3. What happens if in txn_block.py `slow.commit_transaction()` is not called?</summary>

A `read_committed` reader sees neither `slow-record` nor `fast-record` until the broker aborts the stuck transaction after `transaction.timeout.ms`. After the abort `slow-record` stays hidden, and `fast-record` becomes visible.

</details>

<details>
<summary>4. Why can topics with transactions not be used "as is" with `read_uncommitted`?</summary>

The reader will see the records of aborted transactions and of transactions not yet finished. Consumers of transactional topics need `isolation.level=read_committed`.

</details>

## Common beginner mistakes

- ❌ Thinking idempotence gives "exactly once" everywhere → ✅ it protects only repeats of one producer inside a partition.
- ❌ Reading a transactional topic with `read_uncommitted` and seeing the aborted → ✅ set `isolation.level=read_committed`.
- ❌ Expecting "exactly once" to cover an email or a database write → ✅ the guarantee works only inside Kafka; external effects need idempotence and an outbox.
- ❌ Being surprised by gaps in offsets → ✅ transaction markers occupy offsets.
- ❌ Keeping transactions open for long → ✅ short transactions: an open one stops `read_committed` readers.
- ❌ Not setting a stable `transactional.id` → ✅ after a restart the broker cannot connect the new producer with the old one.

## Summary

- The order "processing → commit" gives "at least once" (duplicates possible), "commit → processing" gives "at most once" (loss possible).
- For data that must not be lost, "at least once" and an idempotent handler are chosen.
- An idempotent producer removes duplicates of retried writes into one partition.
- Transactions make a write to several partitions and topics atomic; `read_committed` readers do not see the aborted and the unfinished.
- Transaction markers occupy offsets, and an open transaction holds back `read_committed` reading.
- "Exactly once" works in the Kafka → Kafka cycle; external effects need idempotence or an outbox.

**Next:** so far the values of records were just strings. [Module 06 · Schemas and serialization](../06-schemas-and-serialization/overview.en.md) shows how to describe the structure of data so that producers and consumers agree on the format and can change it. How to assemble an atomic read-process-write cycle and what "zombie" producers are is in the [advanced theory](advanced.en.md) of this module.

## Related materials

- Next: [advanced theory](advanced.en.md) — read-process-write, "zombies"
- Earlier: [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md), [02 · Producers](../02-producers/basics.en.md)
- Next module: [06 · Schemas and serialization](../06-schemas-and-serialization/overview.en.md)
- Analog in another track: [RabbitMQ: reliability and idempotence](../../../rabbitmq/modules/05-reliability/advanced.en.md)
- Recipes: [exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md), [transactional outbox](../../recipes/outbox/overview.en.md)

## Sources

- [Apache Kafka: Message delivery semantics](https://kafka.apache.org/documentation/#semantics)
- [Apache Kafka: Transactions](https://kafka.apache.org/documentation/#design_transactions)
- [Apache Kafka: Producer configs — transaction.timeout.ms](https://kafka.apache.org/documentation/#producerconfigs_transaction.timeout.ms)
- [confluent-kafka-python: Producer transactions](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#confluent_kafka.Producer.init_transactions)
