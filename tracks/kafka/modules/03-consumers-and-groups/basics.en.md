---
title: "Consumers and groups: basic level"
lang: en
track: kafka
kind: module
doc: basics
slug: 03-consumers-and-groups
part: 1
tags: [kafka, consumer, consumer-group, offset-commit, rebalance, poll]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Consumers and groups: basic level

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [01 · Kafka basics](../01-kafka-basics/basics.en.md), [02 · Producers](../02-producers/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-kafka-basics/basics.en.md#reading-and-offsets) the orders were read by one instance of each service, and a consumer group was just the name under which a position is stored. A real warehouse service runs in several instances: one cannot keep up with the stream, and when it fails another must replace it. Questions arise:

1. **How do several instances share the work**, so that each order is processed by only one of them?
2. **What happens when an instance appears or disappears?**
3. **When to commit progress**, so that after a failure an order is neither lost nor processed twice?

After this module you will be able to run several consumers in a group and explain which partitions each one got. You will also be able to choose the moment of an offset commit and read a topic from a given position.

## How a consumer reads: the `poll` loop

A consumer is a loop: ask the broker for records, process them, repeat. The request is made by the `poll` call:

```mermaid
flowchart LR
    S[subscribe: topic and group] --> J[Joining the group:<br/>Kafka assigns partitions]
    J --> P[poll: get a record]
    P --> H[Process the record]
    H --> C[Commit the offset]
    C --> P
```

- `subscribe` names the topic, and `group.id` names the group. The consumer does not choose partitions itself: the broker **assigns** them to it.
- `poll(timeout)` waits for a record for up to `timeout` seconds and returns one record or `None`. It also keeps the connection to the broker alive: if `poll` is not called for long, the broker decides the consumer is dead and gives its partitions to another ([advanced theory](advanced.en.md)).
- A **commit** tells Kafka: "in this partition I have processed everything up to such an offset". It is the group's bookmark discussed in module 01.

## Preparation

You need the broker and the `confluent-kafka` package (see [module 01](../01-kafka-basics/basics.en.md#preparation)) and the `kafka_utils.py` file from [module 02](../02-producers/basics.en.md#preparation) with the `fresh_topic` and `send` functions. Append helpers for consumers to the end of this file:

```python
from confluent_kafka import Consumer, Producer


def fill(topic, count):
    """Write `count` records m0, m1, ... spread evenly over three partitions."""
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for i in range(count):
        producer.produce(topic, value=f"m{i}".encode(), partition=i % 3)
    producer.flush()


def make_consumer(group, **overrides):
    """A consumer that starts from the beginning and does not commit by itself."""
    config = {
        "bootstrap.servers": BOOTSTRAP,
        "group.id": group,
        "auto.offset.reset": "earliest",
        "enable.auto.commit": False,
    }
    config.update(overrides)
    return Consumer(config)


def pump(consumers, seconds):
    """Poll every consumer for `seconds` seconds; return the records each one received."""
    received = {id(c): [] for c in consumers}
    end = time.time() + seconds
    while time.time() < end:
        for c in consumers:
            msg = c.poll(0.1)
            if msg is not None and not msg.error():
                received[id(c)].append(msg)
    return [received[id(c)] for c in consumers]


def assigned(consumer):
    """Sorted partition numbers currently assigned to the consumer."""
    return sorted(tp.partition for tp in consumer.assignment())
```

- `fill` writes test records `m0`, `m1`, … evenly over three partitions: record `i` goes to partition `i % 3`.
- `make_consumer` creates a consumer that starts from the beginning of the log and **does not commit its position by itself** (`enable.auto.commit=False`): this way the moment of the commit is visible in the code.
- `pump` calls `poll` on all consumers in turn in one thread. This is needed because joining a group and redistributing partitions happen **inside `poll`**: a consumer whose `poll` is not called does not take part in the group.
- `assigned` returns the numbers of the assigned partitions.

## A consumer group

A **consumer group** is a set of processes with one `group.id` that read a topic together. The rule: **each partition is assigned to exactly one member of the group**. So inside a group a record is processed by one consumer, and the partitions are divided among the members.

An analogy is a shop's checkout. Partitions are queues of customers, group members are cashiers. One cashier is attached to each queue, and one cashier may serve several queues. Add a cashier — the queues are redistributed.

`group.py`:

```python
from kafka_utils import assigned, fill, fresh_topic, make_consumer, pump

fresh_topic("group-demo")
fill("group-demo", 9)

a = make_consumer("warehouse")
a.subscribe(["group-demo"])
pump([a], 6)
print("one member:", assigned(a))

b = make_consumer("warehouse")
b.subscribe(["group-demo"])
pump([a, b], 10)
print("two members:", assigned(a), assigned(b))

c = make_consumer("warehouse")
c.subscribe(["group-demo"])
d = make_consumer("warehouse")
d.subscribe(["group-demo"])
pump([a, b, c, d], 12)
print("four members:", [assigned(x) for x in (a, b, c, d)])

c.close()
d.close()
pump([a, b], 10)
print("after two leave:", assigned(a), assigned(b))
a.close()
b.close()
```

```text
one member: [0, 1, 2]
two members: [0, 1] [2]
four members: [[2], [], [1], [0]]
after two leave: [0, 1] [2]
```

Line by line:

- **One member** got all three partitions: there is nobody else to read.
- **Two members:** the partitions split into `[0, 1]` and `[2]`. This is **read scaling**: an instance of the service was added, and the load divided with no changes in code.
- **Four members on three partitions:** each partition has one owner, and the fourth member is left with an empty list `[]`. A partition is not shared between the consumers of a group, so the number of active readers is no more than the number of partitions. Which member is left without partitions depends on the run. The extra consumer is not useless: it is a spare and takes over the partitions if one of its neighbours fails.
- **After two members leave**, `a` and `b` divided the three partitions again.

### More consumers than partitions

The example shows the main limit: **the number of partitions limits the group's parallelism**. To read a topic in ten threads, there must be at least ten partitions. That is why the number of partitions is chosen in advance with a margin ([module 04](../04-topics-and-retention/overview.en.md)).

### A member leaving

When a consumer calls `close()` (or disappears), its partitions go to the remaining ones. Such a redistribution of partitions is called a **rebalance**; details are in the [advanced theory](advanced.en.md#rebalancing). During a rebalance reading in the group is briefly suspended, so frequent joins and leaves of group members slow processing down.

### One group shares records, different groups read all of them

How do two warehouse instances in one group differ from analytics in another? The topic is empty, two `warehouse` instances and one `analytics` connect to it, and then nine records are written.

`split.py`:

```python
from kafka_utils import assigned, fill, fresh_topic, make_consumer, pump

fresh_topic("split-demo")

# Two instances of the warehouse (one group) and one analytics instance (another group)
w1 = make_consumer("warehouse")
w2 = make_consumer("warehouse")
an = make_consumer("analytics")
members = [w1, w2, an]
for c in members:
    c.subscribe(["split-demo"])
pump(members, 10)  # let everyone join the group before any record exists
print("assignments:", [assigned(c) for c in members])

fill("split-demo", 9)
w1_msgs, w2_msgs, an_msgs = pump(members, 6)
print("warehouse-1 got:", sorted(m.value().decode() for m in w1_msgs))
print("warehouse-2 got:", sorted(m.value().decode() for m in w2_msgs))
print("analytics got:  ", sorted(m.value().decode() for m in an_msgs))
for c in members:
    c.close()
```

```text
assignments: [[0, 1], [2], [0, 1, 2]]
warehouse-1 got: ['m0', 'm1', 'm3', 'm4', 'm6', 'm7']
warehouse-2 got: ['m2', 'm5', 'm8']
analytics got:   ['m0', 'm1', 'm2', 'm3', 'm4', 'm5', 'm6', 'm7', 'm8']
```

The two warehouse instances divided the nine records without overlap (6 and 3), while the single analytics instance got **all nine**. The rule is simple: inside a group a record goes to one member, and each group gets its own copy of the stream. So different services take different `group.id` values, and instances of one service take the same one. If two different services accidentally have the same group name, they share records with each other.

## Committing offsets

To continue from where it stopped after a restart, a group **commits** its position. Until a commit happened, there is no stored position.

`commit.py`:

```python
from confluent_kafka import TopicPartition

from kafka_utils import fill, fresh_topic, make_consumer, pump

fresh_topic("commit-demo")
fill("commit-demo", 9)

partitions = [TopicPartition("commit-demo", p) for p in range(3)]
c = make_consumer("billing")
c.subscribe(["commit-demo"])
records = pump([c], 8)[0]
print("read:", len(records))
print("committed before commit:", [(tp.partition, tp.offset) for tp in c.committed(partitions)])
c.commit(asynchronous=False)
print("committed after commit: ", [(tp.partition, tp.offset) for tp in c.committed(partitions)])
c.close()
```

```text
read: 9
committed before commit: [(0, -1001), (1, -1001), (2, -1001)]
committed after commit:  [(0, 3), (1, 3), (2, 3)]
```

- The consumer read nine records, three from each partition, but **nothing is committed yet**: `-1001` is the "position not set" value (`OFFSET_INVALID`).
- `commit(asynchronous=False)` commits the current position and waits for the broker's reply. After it each partition has offset 3 recorded.
- Three, not two: the records with offsets 0, 1, 2 were read, and the bookmark stores the number of the **next** record the group has not read yet.

### The committed offset is the next one to read

If you commit one record at a time by hand, the arithmetic matters.

`next_offset.py`:

```python
from confluent_kafka import TopicPartition

from kafka_utils import fill, fresh_topic, make_consumer

fresh_topic("next-offset")
fill("next-offset", 9)

c = make_consumer("audit")
c.subscribe(["next-offset"])
msg = None
while msg is None or msg.error():
    msg = c.poll(1.0)

c.commit(message=msg, asynchronous=False)  # commits msg.offset() + 1
committed = c.committed([TopicPartition("next-offset", msg.partition())])
print(f"read offset {msg.offset()} of partition {msg.partition()} -> committed {[(tp.partition, tp.offset) for tp in committed]}")
c.close()
```

```text
read offset 0 of partition 2 -> committed [(2, 1)]
```

The record with offset 0 is processed — offset 1 is committed. The `commit(message=msg)` method adds one itself. If you commit with an explicit offset (`TopicPartition(..., offset)`), add one yourself, or after a restart the last record will be read again.

## What happens without a commit

Back to the question from the beginning: what happens if a consumer read records but did not manage to commit?

`no_commit.py`:

```python
from kafka_utils import fill, fresh_topic, make_consumer, pump

fresh_topic("no-commit")
fill("no-commit", 6)

first = make_consumer("mailer")
first.subscribe(["no-commit"])
before = pump([first], 8)[0]
first.close()  # auto-commit is off, so nothing was committed

second = make_consumer("mailer")
second.subscribe(["no-commit"])
after = pump([second], 8)[0]
second.close()

print("first run read:", len(before), "| after restart read:", len(after),
      "| same records:", sorted(m.value() for m in before) == sorted(m.value() for m in after))
```

```text
first run read: 6 | after restart read: 6 | same records: True
```

After the restart the same six records were read again: there was no bookmark, and the group began anew (with `earliest`). From this follows the rule on which processing reliability stands:

- **commit after processing.** If the service crashes between processing and the commit, the record comes again — it is not lost. This is how "at least once" delivery works (at-least-once, [module 05](../05-delivery-semantics/overview.en.md));
- **do not commit before processing.** Otherwise on a failure the record is "read" but unprocessed and gets lost;
- **make the handler idempotent**, that is, safe to repeat: an email about an order must not go out twice if the record came again.

### Automatic commit

Manual committing is not always needed. By default the client enables **auto-commit** (`enable.auto.commit=true`): every `auto.commit.interval.ms` (5 seconds by default) it commits the position of the latest records returned by `poll`, and on `close()` it commits once more.

`autocommit.py`:

```python
from confluent_kafka import TopicPartition

from kafka_utils import fill, fresh_topic, make_consumer, pump

fresh_topic("auto-demo")
fill("auto-demo", 9)

partitions = [TopicPartition("auto-demo", p) for p in range(3)]
# enable.auto.commit=True is the client's default
c = make_consumer("auto-group", **{"enable.auto.commit": True})
c.subscribe(["auto-demo"])
pump([c], 8)
print("committed while running:", [(tp.partition, tp.offset) for tp in c.committed(partitions)])
c.close()

probe = make_consumer("auto-group")
print("committed after close:  ", [(tp.partition, tp.offset) for tp in probe.committed(partitions)])
probe.close()
```

```text
committed while running: [(0, 3), (1, 3), (2, 3)]
committed after close:   [(0, 3), (1, 3), (2, 3)]
```

The position was saved without a single `commit` call. The price of convenience is precision: auto-commit does not know whether you processed a record. It commits what `poll` returned, so on a failure in the middle of processing a record can be lost. For data that must not be lost, auto-commit is turned off and committing is done by hand after processing. Which guarantees this gives is covered in [module 05](../05-delivery-semantics/overview.en.md).

## Reading from a given position

You can do without a group and the broker's position and assign the partition and offset yourself: `assign` instead of `subscribe`.

`seek.py`:

```python
from confluent_kafka import TopicPartition

from kafka_utils import fill, fresh_topic, make_consumer

fresh_topic("seek-demo")
fill("seek-demo", 9)  # partition 0 holds m0, m3, m6

c = make_consumer("replay")
c.assign([TopicPartition("seek-demo", 0, 2)])  # start at offset 2 of partition 0
msg = c.poll(5.0)
print("assign at offset 2:", (msg.offset(), msg.value().decode()))

c.seek(TopicPartition("seek-demo", 0, 0))  # go back to offset 0
msg = c.poll(5.0)
print("after seek(0):", (msg.offset(), msg.value().decode()))
c.close()
```

```text
assign at offset 2: (2, 'm6')
after seek(0): (0, 'm0')
```

Partition 0 holds `m0`, `m3`, `m6` with offsets 0, 1, 2. Offset 2 is the record `m6`, and after `seek` to 0 `m0` is read. This is how data is reread after an error or a problem stretch is skipped. A consumer using `assign` does not take part in rebalances: it chose the partitions itself.

## When to use

**Several consumers in one group — when:**

- one instance cannot keep up with the stream of records (lag grows, see [module 09](../09-monitoring/overview.en.md));
- fault tolerance is needed: when an instance fails, the others take over its partitions;
- records are processed independently of each other, and order is needed only within a key.

**A separate group — when** a new service wants to get all records of the topic without disturbing the others (analytics, mailing, audit).

**`assign` and `seek` instead of a group — when** deterministic reading is needed: debugging, rereading a range, a utility for a one-off migration. For a permanent service a group is more convenient, since the position is stored in Kafka.

**Choosing the moment of the commit:**

| Situation | What to do |
|---|---|
| losing a record is unacceptable, a repeat is safe | turn auto-commit off, commit after processing |
| losing part of the records is acceptable (metrics, logs) | default auto-commit |
| processing is long, and a record must not be repeated | idempotence or transactions, [module 05](../05-delivery-semantics/overview.en.md) |

**Comparison with alternatives:**

| Criterion | Kafka consumer group | Competing consumers of [RabbitMQ](../../../rabbitmq/overview.en.md) | Several workers polling a DB table |
|---|---|---|---|
| How work is divided | by partitions: a partition goes to one member | by messages: the broker hands them out in turn | workers grab rows themselves (`SELECT … FOR UPDATE SKIP LOCKED`) |
| Maximum parallel readers | the number of partitions | no hard limit | depends on DB locking |
| Order | kept inside a partition | broken with several consumers | not guaranteed |
| Acknowledgement | commit of the partition position | acknowledgement of each message | updating the row |
| Several independent readers | separate groups, data is not copied | separate queues, the broker copies messages | separate tables or flags are needed |
| Rereading history | yes, by moving the position | no | if records are not deleted |

## Try it yourself

<details>
<summary>1. In group.py remove the `pump` call after `b.subscribe`: print the assignments of a and b right away. What will `assigned(b)` show?</summary>

An empty list `[]`. Joining the group happens inside `poll`, while `subscribe` only remembers the intention. Until `poll` is called (here `pump` does it), there is no assignment.

</details>

<details>
<summary>2. In commit.py replace `commit(asynchronous=False)` with `c.close()` while `enable.auto.commit=False`. What will be committed?</summary>

Nothing: `close()` commits nothing when auto-commit is off, and `committed` in a new check again shows `-1001`. This is exactly what happens in `no_commit.py`.

</details>

<details>
<summary>3. How to make analytics in split.py share records with the warehouse too?</summary>

Give it the same `group.id`, `warehouse`. Then the three consumers are in one group, the three partitions are divided one for each, and analytics stops getting all records. This is the typical mistake "the same `group.id` for different services".

</details>

<details>
<summary>4. How to process all records of the group warehouse again without changing the service's code?</summary>

Move the group's position back while there are no running consumers in it:

```bash
docker exec kafka /opt/kafka/bin/kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group warehouse --topic group-demo --reset-offsets --to-earliest --execute
```

After the service starts it reads the topic from the beginning. More about the tool — [Kafka CLI](../../tools/kafka-cli/overview.en.md).

</details>

## Common beginner mistakes

- ❌ Expecting two consumers of one group to get the same record → ✅ inside a group a record goes to one; for a copy, use a separate group.
- ❌ Running more consumers than partitions for speed → ✅ the extra ones sit idle; the number of partitions sets the parallelism limit.
- ❌ Committing the position before processing → ✅ after processing; otherwise a record is lost on a failure.
- ❌ Forgetting that the committed offset is the next one to read → ✅ when committing by offset by hand add 1 (`commit(message=...)` does it itself).
- ❌ Giving different applications one `group.id` → ✅ they will start sharing records among themselves.
- ❌ Not calling `poll` for long (heavy processing in one thread) → ✅ the broker will consider the consumer dead and give the partitions to another ([advanced theory](advanced.en.md)).

## Summary

- A consumer is a `poll` loop; the broker assigns partitions to it when it joins the group.
- A consumer group divides partitions: each goes to exactly one member. The number of partitions limits parallelism.
- Different groups read a topic independently and get all records; inside a group a record goes to one member.
- When group members come or go, a rebalance happens.
- The group's bookmark is the committed offset, and it points to the **next** record to read.
- Commit after processing: then a failure leads to a repeat, not to a loss. The handler must tolerate repeats.
- `assign` and `seek` read from a given position, bypassing the group.

**Next:** so far the number of partitions and the lifetime of records were taken as given. [Module 04 · Topics, retention and compaction](../04-topics-and-retention/overview.en.md) shows how to choose the number of partitions, how long to keep records and what compaction does. How exactly a rebalance goes and which settings (`max.poll.interval.ms`, assignment strategies) affect it is in the [advanced theory](advanced.en.md) of this module.

## Related materials

- Next: [advanced theory](advanced.en.md) — rebalancing, `max.poll.interval.ms`, strategies
- Earlier: [02 · Producers](../02-producers/basics.en.md)
- Next module: [04 · Topics, retention and compaction](../04-topics-and-retention/overview.en.md)
- Analog in another track: [RabbitMQ: acknowledgements and prefetch](../../../rabbitmq/modules/03-queues-and-delivery/basics.en.md)

## Sources

- [Apache Kafka: Consumer configs](https://kafka.apache.org/documentation/#consumerconfigs)
- [Apache Kafka: Design — the consumer](https://kafka.apache.org/documentation/#design_consumer)
- [librdkafka: CONFIGURATION.md — enable.auto.commit, auto.commit.interval.ms](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
- [confluent-kafka-python: Consumer](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-consumer)
