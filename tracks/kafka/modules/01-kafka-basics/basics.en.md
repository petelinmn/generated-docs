---
title: "Kafka basics: basic level"
lang: en
track: kafka
kind: module
doc: basics
slug: 01-kafka-basics
part: 1
tags: [kafka, topic, partition, offset, producer, consumer, consumer-group, log, kraft]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Kafka basics: basic level

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [the Python track](../../../python/overview.en.md) (basic syntax is enough) · **Time:** ~2 h

## What this module is about

This module introduces Kafka from scratch: what problem it solves, what parts it consists of, and how an event travels — a topic is created, the orders of an online shop are written into it, and several independent services read them.

After this module you will be able to:

- explain how a Kafka log differs from an ordinary message queue;
- create a topic, write records into it and read them from Python;
- tell from a program's output which partition and offset a record landed on;
- find out where each group of readers stopped;
- decide whether Kafka fits your task or whether something else is a better choice.

One example runs through the whole track: **an online shop and its orders**. In this module the orders appear in Kafka for the first time, and the following modules develop the same example.

## The problem: many parties must learn about a new order

An order has been placed in the shop. The warehouse must know (to pack the parcel), billing (to charge the money), analytics (to update reports) and the mailing service (to send an email). The simplest solution is for the orders service to call each of them over HTTP in turn. It has three problems:

- **Coupling.** The orders service knows all the recipients. A new recipient (a loyalty program, say) means changing and redeploying the orders service.
- **Fragility.** If analytics is down, the call fails. Then the order has to be either rejected or stored somewhere and retried later.
- **No history.** Analytics was down for an hour, or a bug was found in its code, and the orders need to be recomputed. But the calls that already happened cannot be repeated.

Kafka solves all three like this: the orders service writes an **event** "an order was placed" into a shared log and stops thinking about anyone else. Each recipient reads the log at its own pace. A recipient that was unavailable continues from where it stopped. If it needs to recompute, it rereads the log from the beginning.

## A log instead of a queue

A **log** is a sequence of records that are only appended to the end. Records are not modified, and reading does not delete them. Each record gets a sequence number — an **offset**: 0, 1, 2, …

An analogy is a book read by several people. Everyone keeps their own bookmark and reads at their own speed, and the pages do not vanish after reading. A newcomer can start from the first page or from the last. Someone moves the bookmark back and rereads. An ordinary queue works differently: it is a stack of letters, and a letter you take leaves the stack.

| | Queue (for example, [RabbitMQ](../../../rabbitmq/overview.en.md)) | Kafka log |
|---|---|---|
| a message that was read | deleted after acknowledgement | stays until the retention period expires |
| reading again | needs a repeated publish | the reader goes back to the needed offset |
| several independent readers | each has its own queue, the broker copies the message into each | all read one log, each with its own position |
| read position | at the broker, for every message | one number per partition for each group of readers |

The retention period is set on the topic: for example, 7 days, after which old records are deleted. More in [module 04](../04-topics-and-retention/overview.en.md).

## What Kafka consists of

```mermaid
flowchart LR
    OS[Orders service<br/>producer] -->|write| T
    subgraph B[Kafka broker]
        subgraph T[Topic orders]
            P0[Partition 0: 0 1 2 …]
            P1[Partition 1: 0 1 …]
            P2[Partition 2: 0 1 2 3 …]
        end
    end
    T -->|read from its own position| W[Warehouse<br/>group warehouse]
    T -->|read from its own position| BL[Billing<br/>group billing]
    T -->|read from its own position| AN[Analytics<br/>group analytics]
```

- A **record** (also "message", "event") is what Kafka stores: a **key** (optional), a **value** and a timestamp. For Kafka the key and value are just bytes. In the examples the value is JSON.
- A **topic** is a named log of one kind of events, for example `orders`. Think of a table in a database or a folder of files.
- A **partition** is a part of a topic. A topic is split into several partitions, and each of them is a separate log with its own offset numbering. Partitions exist for scale: different partitions are written and read in parallel, by different machines and processes.
- A **broker** is a Kafka server that stores partitions on disk and serves clients. In production there are several brokers, and they form a **cluster**. In the examples there is one broker.
- A **producer** is a program that writes records into a topic.
- A **consumer** is a program that reads records.
- A **consumer group** is the name under which a consumer reads. Kafka stores the read position separately for each group. The warehouse and billing are different groups, so each gets all the orders. How several instances of one service share partitions inside a group is covered in [module 03](../03-consumers-and-groups/overview.en.md).

The producer decides which partition a record goes to. Records **with the same key** always land in the same partition, so their order is preserved. In the examples the key is the customer, so all orders of one customer go in order.

## Preparation

You need Docker and Python 3.12+. Start the broker:

```bash
docker run -d --name kafka -p 9092:9092 apache/kafka:4.3.1
```

This is a single broker in **KRaft** mode: Kafka stores cluster metadata itself and needs no separate ZooKeeper, as older versions did. A variant without manual commands is `python labs/lab.py up kafka` from the repository root ([the lab](../../../../labs/README.en.md)): there the container is called `learn-kafka`, so substitute that name in the `docker exec` commands.

Install the Python client:

```bash
pip install confluent-kafka==2.16.2
```

`confluent-kafka` is a wrapper over the librdkafka C library, so the client is fast and supports almost all protocol features. More in [confluent-kafka](../../libraries/confluent-kafka/overview.en.md).

> In Git Bash on Windows set `MSYS_NO_PATHCONV=1` before `docker exec … /opt/kafka/bin/…`: otherwise the path turns into `C:/Program Files/Git/…`.

Each program below is complete: it can be saved into a file and run with `python <file>`. The programs run in order: later ones use the data written by earlier ones.

## A topic and partitions

Let us create the topic `orders` with three partitions. Topics are created by the cluster administrator, and the client has an `AdminClient` for that.

`create_topic.py`:

```python
from confluent_kafka.admin import AdminClient, NewTopic

admin = AdminClient({"bootstrap.servers": "localhost:9092"})

# One broker, so one copy of each partition (replication is module 07)
futures = admin.create_topics([NewTopic("orders", num_partitions=3, replication_factor=1)])
for topic, future in futures.items():
    future.result()  # raises KafkaException if the topic was not created
    print(f"topic {topic!r} created")

metadata = admin.list_topics(timeout=10)
print("partitions:", sorted(metadata.topics["orders"].partitions))
```

```text
topic 'orders' created
partitions: [0, 1, 2]
```

Let us go through it:

- `bootstrap.servers` is the address through which the client finds the cluster. The client only needs to know one broker: it learns the addresses of the others from it.
- `create_topics` does not wait for the creation and immediately returns a **future** — a "promise of a result" — for each topic. `future.result()` waits for the result and raises an exception if the topic could not be created.
- `replication_factor=1` is how many copies of each partition to keep. There cannot be more copies than brokers, and the examples use one broker. In production it is usually 3 copies; how they protect from data loss is covered in [module 07](../07-replication-and-availability/overview.en.md).
- Partitions are numbered from zero: 0, 1, 2.

The same topic can be seen from the command line. Kafka scripts are in the container under `/opt/kafka/bin/`:

```bash
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --describe --topic orders
```

```text
Topic: orders	TopicId: 4DuHxL84S2KCOfKR8jt_Vg	PartitionCount: 3	ReplicationFactor: 1	Configs: min.insync.replicas=1
	Topic: orders	Partition: 0	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr: 
	Topic: orders	Partition: 1	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr: 
	Topic: orders	Partition: 2	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr: 
```

`Leader: 1` means the partition is served by the broker with number 1, that is, our only broker. The `Replicas` and `Isr` columns are about partition copies; they will be needed in module 07.

## Writing

The orders service publishes six orders from three customers. The key is the customer's name, the value is the order as JSON.

`produce_orders.py`:

```python
import json

from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092"})


def on_delivery(err, msg):
    # Called once per record, from inside flush() or poll()
    if err is not None:
        print("FAILED:", err)
    else:
        print(f"delivered key={msg.key().decode()} partition={msg.partition()} offset={msg.offset()}")


orders = [
    {"order_id": 1, "customer": "alice", "total": 30},
    {"order_id": 2, "customer": "boris", "total": 12},
    {"order_id": 3, "customer": "alice", "total": 7},
    {"order_id": 4, "customer": "erin", "total": 55},
    {"order_id": 5, "customer": "boris", "total": 20},
    {"order_id": 6, "customer": "alice", "total": 41},
]

for order in orders:
    producer.produce(
        "orders",
        key=order["customer"].encode(),
        value=json.dumps(order).encode(),
        on_delivery=on_delivery,
    )
print("6 records queued, waiting for the broker...")
producer.flush()  # blocks until every record is delivered or failed
```

```text
6 records queued, waiting for the broker...
delivered key=boris partition=1 offset=0
delivered key=boris partition=1 offset=1
delivered key=alice partition=2 offset=0
delivered key=alice partition=2 offset=1
delivered key=alice partition=2 offset=2
delivered key=erin partition=0 offset=0
```

What happened here:

1. **`produce` sends nothing by itself.** It puts the record into the client's buffer and returns immediately. That is why the line `6 records queued` was printed before all the reports. A background thread of the library does the sending, and records for one partition are collected into batches: fewer network requests.
2. **`flush()` waits** until every record in the buffer is delivered or has definitively failed. Without `flush()` a short program can exit before the records leave for the broker.
3. **`on_delivery` is the delivery report.** The broker acknowledged the record, and the client calls the function with the partition and offset. If a record could not be delivered, `err` is not `None`. Callbacks run inside `flush()` or `poll()`.
4. **One key — one partition.** All orders of `alice` landed in partition 2, `boris` in 1, `erin` in 0. The client computes a hash of the key (CRC32 by default in librdkafka) and takes the remainder of division by the number of partitions. For one topic with the same number of partitions the result is always the same.
5. **Offsets are counted inside a partition.** `alice` has 0, 1, 2; `boris` has 0, 1. Offset 0 exists in every partition: by itself it is not unique, the pair "partition and offset" is.
6. **The reports did not arrive in sending order.** `boris` first, then `alice`, although the order of `alice` was first. Records of different partitions travel in independent batches. The order is guaranteed only **inside a partition**: the orders of `alice` go as 1, 3, 6.

## Reading and offsets

The warehouse reads the orders. The group name is passed as an argument: `warehouse` by default.

`consume_orders.py`:

```python
import json
import sys

from confluent_kafka import Consumer

group = sys.argv[1] if len(sys.argv) > 1 else "warehouse"
consumer = Consumer({
    "bootstrap.servers": "localhost:9092",
    "group.id": group,                 # the group's position is stored in Kafka
    "auto.offset.reset": "earliest",   # a new group starts from the beginning
})
consumer.subscribe(["orders"])

idle = 0
try:
    while idle < 10:  # stop after ~10 s without new records
        msg = consumer.poll(1.0)
        if msg is None:
            idle += 1
            continue
        if msg.error():
            print("error:", msg.error())
            continue
        idle = 0
        order = json.loads(msg.value())
        print(f"[{group}] partition={msg.partition()} offset={msg.offset()} "
              f"order={order['order_id']} customer={order['customer']}")
finally:
    consumer.close()  # commits the position and leaves the group
print(f"[{group}] done")
```

`python consume_orders.py`:

```text
[warehouse] partition=2 offset=0 order=1 customer=alice
[warehouse] partition=2 offset=1 order=3 customer=alice
[warehouse] partition=2 offset=2 order=6 customer=alice
[warehouse] partition=1 offset=0 order=2 customer=boris
[warehouse] partition=1 offset=1 order=5 customer=boris
[warehouse] partition=0 offset=0 order=4 customer=erin
[warehouse] done
```

- `subscribe` subscribes the consumer to the topic. Kafka itself decides which partitions it will read. It is alone in the group, so it got all three.
- `poll(1.0)` waits for a record for up to one second and returns it or `None`. A real service runs such a loop forever. Ours stops after 10 empty seconds so that the program finishes.
- `msg.error()` must be checked: `poll` returns not only records but also errors through the same object.
- Inside each partition the orders go by offset, between partitions the order is arbitrary. The orders of `alice` are 1, 3, 6, as they were written.

Now billing reads, another group:

`python consume_orders.py billing`:

```text
[billing] partition=2 offset=0 order=1 customer=alice
[billing] partition=2 offset=1 order=3 customer=alice
[billing] partition=2 offset=2 order=6 customer=alice
[billing] partition=1 offset=0 order=2 customer=boris
[billing] partition=1 offset=1 order=5 customer=boris
[billing] partition=0 offset=0 order=4 customer=erin
[billing] done
```

Billing got **the same** six orders: the warehouse did not "take" them away. That is the log: reading deletes nothing.

Run the warehouse again — `python consume_orders.py`:

```text
[warehouse] done
```

Empty: the warehouse has already read everything. While reading, a consumer periodically saves its position in Kafka, and `close()` saves it at the end. This is called **committing an offset**. The position is the offset of the next record the group has not read yet. On restart the group continues from it. This is how the bookmark from the book analogy survives a service restart.

### Where each group's bookmark is

Group positions and log boundaries can be inspected with a program.

`positions.py`:

```python
from confluent_kafka import Consumer, TopicPartition

partitions = [TopicPartition("orders", p) for p in range(3)]

# Log boundaries do not depend on the group
probe = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "probe"})
for tp in partitions:
    low, high = probe.get_watermark_offsets(tp, timeout=10)
    print(f"partition {tp.partition}: low={low} high={high}")
probe.close()

# Each group has its own bookmark: the offset of the next record to read
for group in ["warehouse", "billing", "analytics"]:
    consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": group})
    committed = consumer.committed(partitions, timeout=10)
    print(group, [tp.offset for tp in committed])
    consumer.close()
```

```text
partition 0: low=0 high=1
partition 1: low=0 high=2
partition 2: low=0 high=3
warehouse [1, 2, 3]
billing [1, 2, 3]
analytics [-1001, -1001, -1001]
```

- **`low`** is the earliest offset that is still stored. While old records have not been deleted by retention, it is 0.
- **`high`** is the offset the next record will get, that is, the number of records in the partition if nothing was deleted. Partition 2 holds three orders of `alice`, so `high=3`.
- `warehouse` and `billing` have positions `[1, 2, 3]`, equal to `high`: both groups have read to the end.
- `analytics` has never read. `-1001` is the special value "no position" (`OFFSET_INVALID`).

The same, plus **lag** — how many records a group has not read yet — is shown by the `kafka-consumer-groups.sh` tool. Here is how it looks later, after one more order is added to partition 1 (the next section):

```bash
docker exec kafka /opt/kafka/bin/kafka-consumer-groups.sh --bootstrap-server localhost:9092 --describe --group billing
```

```text
Consumer group 'billing' has no active members.

GROUP           TOPIC           PARTITION  CURRENT-OFFSET  LOG-END-OFFSET  LAG             CONSUMER-ID     HOST            CLIENT-ID
billing         orders          0          1               1               0               -               -               -
billing         orders          1          2               3               1               -               -               -
billing         orders          2          3               3               0               -               -               -
```

`CURRENT-OFFSET` is the group's position, `LOG-END-OFFSET` is `high`, and `LAG` is the difference. Billing is one record behind in partition 1. Lag is the main health metric of a consumer: if it grows, the reader cannot keep up with the writer ([module 09](../09-monitoring/overview.en.md)).

## Where to read from when a group has no stored position

A new group has no bookmark. Where it starts is decided by the parameter `auto.offset.reset`:

- `earliest` — from the beginning of the log (from `low`). This is how it was read above.
- `latest` — from the end (from `high`): only records that appear after connecting. This is the **default**.

The mailing service does not need old orders: an email about a week-old order will delight nobody. Let us connect the group `email` with `latest` and write a new order after connecting.

`only_new.py`:

```python
import json
import time

from confluent_kafka import Consumer, Producer

consumer = Consumer({
    "bootstrap.servers": "localhost:9092",
    "group.id": "email",
    "auto.offset.reset": "latest",   # a new group sees only records written from now on
})
consumer.subscribe(["orders"])

# Wait until the group has joined and found its starting position
deadline = time.time() + 5
while time.time() < deadline:
    consumer.poll(0.5)

producer = Producer({"bootstrap.servers": "localhost:9092"})
order = {"order_id": 7, "customer": "boris", "total": 99}
producer.produce("orders", key=b"boris", value=json.dumps(order).encode())
producer.flush()
print("order 7 written")

seen = []
deadline = time.time() + 10
while time.time() < deadline and not seen:
    msg = consumer.poll(1.0)
    if msg is not None and not msg.error():
        seen.append(json.loads(msg.value())["order_id"])
consumer.close()
print("email group saw orders:", seen)
```

```text
order 7 written
email group saw orders: [7]
```

The mailing service did not see the six old orders but got the new, seventh one. For the first 5 seconds the consumer calls `poll` idly: at this time it joins the group and learns its partitions and starting position. If you write the order earlier, `latest` may point *after* it, and the order will be missed.

`auto.offset.reset` works **only while the group has no stored position**. The warehouse reread the log from the beginning only on its first run, and after that continued from the bookmark. Run it again, `python consume_orders.py`:

```text
[warehouse] partition=1 offset=2 order=7 customer=boris
[warehouse] done
```

The warehouse got exactly one new order: `boris` → partition 1, next offset 2.

## How it lies on disk

A partition on the broker is a directory `<topic>-<number>`. Let us find the topic's directories:

```bash
docker exec kafka sh -c 'find / -type d -name "orders-*" 2>/dev/null'
```

```text
/tmp/kafka-logs/orders-1
/tmp/kafka-logs/orders-2
/tmp/kafka-logs/orders-0
```

The root directory is set by the broker setting `log.dirs`, and the path depends on how the container was started (in the example it is `/tmp/kafka-logs`), so the directories are found with `find`. In the commands below substitute the path you found. Inside a partition directory:

```bash
docker exec kafka ls /tmp/kafka-logs/orders-1
```

```text
00000000000000000000.index
00000000000000000000.log
00000000000000000000.timeindex
leader-epoch-checkpoint
partition.metadata
```

Records are in the `.log` file. The log of a partition is split into **segments** — files whose name equals the offset of the first record in them (here 0). Segments exist so that old data can be deleted as whole files. `.index` and `.timeindex` help find a record quickly by offset or by time. The content of a segment can be viewed with the `kafka-dump-log.sh` tool (output shortened):

```bash
docker exec kafka /opt/kafka/bin/kafka-dump-log.sh --print-data-log --files /tmp/kafka-logs/orders-1/00000000000000000000.log
```

```text
offset: 0 CreateTime: 1797963499154 keySize: 5 valueSize: 49 sequence: -1 headerKeys: [] key: boris payload: {"order_id": 2, "customer": "boris", "total": 12}
offset: 1 CreateTime: 1797963499155 keySize: 5 valueSize: 49 sequence: -1 headerKeys: [] key: boris payload: {"order_id": 5, "customer": "boris", "total": 20}
offset: 2 CreateTime: 1797963539142 keySize: 5 valueSize: 49 sequence: -1 headerKeys: [] key: boris payload: {"order_id": 7, "customer": "boris", "total": 99}
```

This is the log: three orders of `boris` in order, offsets 0, 1, 2. The broker stores the very bytes the producer sent and knows nothing about JSON. Segments and indexes are covered in detail in the [expert theory](expert.en.md).

## When to use

**Kafka fits if:**

- **One event must reach many independent consumers.** Like our order: warehouse, billing, analytics, mailing. A new consumer connects with no changes on the producer side.
- **You need to reread history.** For example, to recompute a report after fixing a bug, to fill a new service with past events, or to restore state after a failure.
- **The stream is large.** Hundreds of thousands and millions of events per second: clicks, logs, metrics, telemetry. Partitions let you spread this stream over many machines.
- **You need order per key.** For example, all events of one order or one account are processed in order.
- **Data must be moved between systems.** From a database to search, analytics, a warehouse ([Kafka Connect](../08-kafka-connect/overview.en.md)).

**Kafka does not fit or is overkill if:**

- **You need a task queue with acknowledgement of every message**: retrying a single failed task, priorities, delayed delivery, complex rule-based routing. Better take [RabbitMQ](../../../rabbitmq/overview.en.md). Kafka 4 has share groups — a queue-like mode with acknowledgement of individual records. More on choosing between them is in the [retries recipe](../../recipes/consumer-with-retries/overview.en.md).
- **You need an answer to a request.** "Compute the price and return it" is an HTTP or [gRPC](../../../grpc-and-protobuf/overview.en.md) call, not an event.
- **There are few messages and you want less infrastructure.** A thousand events per day pass easily through a PostgreSQL table or Redis. A Kafka cluster has to be operated: watching disks, replication, upgrades.
- **You need arbitrary queries over the data.** "All orders of `alice` for May" is a database query. Kafka can only read sequentially, starting from an offset.

**Comparison with alternatives:**

| Criterion | Kafka | [RabbitMQ](../../../rabbitmq/overview.en.md) | [Redis Streams](../../../redis/modules/08-pubsub-and-streams/overview.en.md) | A DB table as a queue | Direct HTTP call |
|---|---|---|---|---|---|
| Model | a log with reader positions | queues and routing through exchanges | an in-memory log with consumer groups | rows with a "processed" flag | request and response |
| Rereading history | yes, within the retention period | no for classic queues (RabbitMQ Streams have it) | yes, until the stream is trimmed | if rows are not deleted | no |
| Acknowledging a single message | no, a position per partition is committed (except share groups) | yes | yes | yes, by updating the row | — |
| Order | inside a partition | inside a queue with one consumer | inside a stream | by the `ORDER BY` of the query | — |
| Stream scale | very large, horizontal via partitions | medium and large | limited by the node's memory | small and medium | depends on the receiver |
| The receiver is unavailable | events wait in the log | messages wait in the queue | events wait in the stream | rows wait in the table | the call fails |
| Operations | a cluster, disks, lag monitoring | a cluster, simpler for small loads | usually Redis already exists | the database already exists | nothing new |

Kafka itself also offers choices: one topic or several, how many partitions, which key. See modules [02](../02-producers/overview.en.md) and [04](../04-topics-and-retention/overview.en.md).

## Try it yourself

<details>
<summary>1. Run create_topic.py a second time. What happens?</summary>

The program fails with an exception:

```text
cimpl.KafkaException: KafkaError{code=TOPIC_ALREADY_EXISTS,val=36,str="Topic 'orders' already exists."}
```

The topic already exists, and `future.result()` turns the error into an exception. In real code this error is usually caught and treated as success: the topic is needed, and it is there.

</details>

<details>
<summary>2. In consume_orders.py change earliest to latest and run it with a new group analytics. What will it read?</summary>

Nothing:

```text
[analytics] done
```

A new group with `latest` starts from the end of the log, and no new records appeared while the program ran. The old orders do not exist for it, although they lie in the topic.

</details>

<details>
<summary>3. What will positions.py show if you run it after all the steps?</summary>

`high` of partition 1 becomes 3 because of the seventh order. The warehouse has read it and stands at 3, while billing has not and stands at 2. This is the same one-record lag that `kafka-consumer-groups.sh` showed. The group `email` read only the seventh order, and after `close()` it has a bookmark — but only for partition 1, where that order lies: `1 → 3`.

</details>

<details>
<summary>4. How to read all orders again with the same group warehouse?</summary>

The group's bookmark must be moved back. This is done when the group has no running consumers:

```bash
docker exec kafka /opt/kafka/bin/kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group warehouse --topic orders --reset-offsets --to-earliest --execute
```

After that `python consume_orders.py` prints all orders again. Moving positions and other ways are covered in [module 03](../03-consumers-and-groups/overview.en.md).

</details>

## Starting over

Delete the topic and the group positions to go through the module from the beginning:

```bash
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --delete --topic orders
docker exec kafka /opt/kafka/bin/kafka-consumer-groups.sh --bootstrap-server localhost:9092 --delete --group warehouse --group billing
```

```text
Deletion of requested consumer groups ('warehouse', 'billing') was successful.
```

Delete the broker together with all data: `docker rm -f kafka`.

## Beginner mistakes

- ❌ Thinking a message disappears after being read → ✅ records are kept until the retention period expires, and any number of groups read them.
- ❌ Expecting order across the whole topic → ✅ order is guaranteed only inside a partition, so related events get the same key.
- ❌ A new group with default settings "reads nothing" → ✅ the default is `auto.offset.reset=latest`; to read history you need `earliest`.
- ❌ Expecting `auto.offset.reset` to reread the topic on every start → ✅ it works only for a group without a stored position.
- ❌ Not calling `flush()` in a short program → ✅ the records stay in the client buffer and never reach the broker.
- ❌ Not checking `err` in the delivery report and `msg.error()` when reading → ✅ errors arrive through these fields, not as exceptions.
- ❌ Creating a topic with `replication_factor` greater than the number of brokers → ✅ there cannot be more copies than brokers.

## Summary

- Kafka stores events in a **log**: records are appended to the end and are not deleted on reading.
- A **topic** is split into **partitions**. A record is addressed by the pair "partition and offset", and order is guaranteed inside a partition.
- The producer chooses the partition by **key**: one key — one partition.
- Each **consumer group** keeps its own position, so independent services read the same data and continue after a restart.
- `auto.offset.reset` decides where a group without a position starts: `earliest` or `latest` (the default).
- Kafka is good for event streams with many consumers and history. For a task queue and request-response there are more suitable tools.

**Next:** here `produce` and `flush()` simply delivered the records. What if the broker is unavailable, the record is too large or there is no key? What does "the broker acknowledged" mean? That is [module 02 · Producers](../02-producers/overview.en.md). And what is inside a single broker — KRaft mode, configuration and storage of group positions — is covered in the [advanced theory](advanced.en.md) of this module.

## Related materials

- Next: [advanced theory](advanced.en.md) — the broker, KRaft, configuration, group positions
- Next module: [02 · Producers](../02-producers/overview.en.md)
- Analog in another track: [RabbitMQ: AMQP basics](../../../rabbitmq/modules/01-messaging-basics/overview.en.md)
- In-memory streams: [Redis: Pub/Sub and Streams](../../../redis/modules/08-pubsub-and-streams/overview.en.md)
- Tools: [Kafka CLI](../../tools/kafka-cli/overview.en.md), [confluent-kafka](../../libraries/confluent-kafka/overview.en.md)

## Sources

- [Apache Kafka: Introduction](https://kafka.apache.org/intro)
- [Apache Kafka: Design](https://kafka.apache.org/documentation/#design)
- [Apache Kafka: Consumer configs — auto.offset.reset](https://kafka.apache.org/documentation/#consumerconfigs_auto.offset.reset)
- [librdkafka: CONFIGURATION.md — partitioner](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
- [confluent-kafka-python: API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html)
