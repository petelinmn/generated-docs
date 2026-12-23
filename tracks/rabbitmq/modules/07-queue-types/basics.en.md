---
title: "Queue types: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 07-queue-types
part: 2
tags: [rabbitmq, classic-queue, quorum-queue, stream, raft, queue-type]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Queue types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md), [06 · Dead-lettering and retries](../06-dead-lettering-and-retries/basics.en.md) · **Time:** ~2 h

## What this module is about

So far all queues have been of one kind: ordinary, on a single broker node. If the node fails, such queues are unavailable and the messages in them may be lost. For paid orders a shop needs more. And the event log "order created", read by ten services, needs other properties: messages must not disappear after being read, and a new service must be able to read the history from the beginning. One kind of queue cannot solve both cases.

The module answers:

1. **Which queue types RabbitMQ has** and how they differ (classic, quorum, stream).
2. **Which restrictions** each type imposes and how they show up.
3. **How a stream works**: a log that does not delete what was read.

After the module you will be able to choose a queue type for a task and declare it. Properties visible only across several nodes (replication, node failure) are covered in [module 08](../08-clustering/basics.en.md): here all experiments run on one node.

## Three queue types

An analogy: three ways to keep papers. Classic is a tray on one desk: fast and simple, but if the desk breaks, the papers are unreachable. Quorum is a set of copies in several offices: a paper counts as accepted when the majority of copies recorded it. Stream is a bound ledger: records are only appended, and each reader leafs through it from their own place, tearing nothing out.

```mermaid
flowchart LR
    subgraph C[classic]
        C1[One node] --> CQ[(Queue)]
    end
    subgraph Q[quorum]
        Q1[Leader] --- Q2[Replica] --- Q3[Replica]
    end
    subgraph S[stream]
        S1[Log: e0 e1 e2 e3 ...]
        R1[Reader A: from e0]
        R2[Reader B: from e3]
        S1 --> R1
        S1 --> R2
    end
```

The type is chosen at queue declaration by the argument `x-queue-type`; without it the queue is `classic`.

| Type | Design | What for |
|---|---|---|
| `classic` | an ordinary queue on one node | fast simple queues where loss on a node failure is acceptable |
| `quorum` | a replicated queue based on consensus (Raft): a write is accepted once the majority of replicas wrote it | important data: survival of a node failure |
| `stream` | a non-destructive append-only log | many consumers, rereading, large volumes |

**Consensus (Raft)** is an algorithm by which several nodes agree on one order of records; more in [distributed systems](../../../distributed-systems/overview.en.md).

## Preparation

A broker and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. A shared `rabbit_utils.py`:

```python
import pika


def connect():
    """Open a new connection; every experiment that may be rejected needs its own."""
    return pika.Connection(pika.ConnectionParameters("localhost"))


connection = connect()
channel = connection.channel()
```

`connect()` is needed because the broker closes the channel, and sometimes the whole connection, on an invalid declaration: each such experiment runs on its own connection.

`declare_types.py` declares one queue of each type:

```python
from rabbit_utils import channel

channel.queue_declare("orders-classic", durable=True)  # no x-queue-type: classic
channel.queue_declare("orders-quorum", durable=True, arguments={"x-queue-type": "quorum"})
channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})
for name in ("orders-classic", "orders-quorum", "orders-stream"):
    print("declared", name, "ready:", channel.queue_declare(name, passive=True).method.message_count)
```

```text
declared orders-classic ready: 0
declared orders-quorum ready: 0
declared orders-stream ready: 0
```

`rabbitmqctl` shows the queue types:

```bash
docker exec learn-rabbit rabbitmqctl list_queues name type
```

```text
orders-quorum	quorum
orders-stream	stream
orders-classic	classic
```

The command `rabbitmqctl list_queues name type` shows the name and type of every queue on the node; its output shows that the type is assigned at creation and stored with the queue, not inferred from usage. The same column is in the management web interface (port 15672), in the queue table.

All three queues are declared durable: [RabbitMQ 4.4 does not create queues that are neither durable nor exclusive](../01-messaging-basics/basics.en.md#queues-must-be-durable-or-exclusive), and quorum and stream queues must be durable.

## Limits of quorum queues and streams

The new types have rules the broker checks at declaration. `restrictions.py` tries invalid variants, each on a new connection.

```python
import time

from rabbit_utils import connect

attempts = {
    "quorum + exclusive": lambda ch: ch.queue_declare(
        "r-q1", exclusive=True, arguments={"x-queue-type": "quorum"}),
    "quorum, not durable": lambda ch: ch.queue_declare(
        "r-q2", durable=False, arguments={"x-queue-type": "quorum"}),
    "stream, not durable": lambda ch: ch.queue_declare(
        "r-s1", durable=False, arguments={"x-queue-type": "stream"}),
    "quorum + x-max-priority": lambda ch: ch.queue_declare(
        "r-q3", durable=True, arguments={"x-queue-type": "quorum", "x-max-priority": 5}),
    "unknown type": lambda ch: ch.queue_declare(
        "r-u1", durable=True, arguments={"x-queue-type": "magic"}),
    "same name, other type": lambda ch: ch.queue_declare(
        "orders-classic", durable=True, arguments={"x-queue-type": "quorum"}),
    "quorum + x-message-ttl": lambda ch: ch.queue_declare(
        "r-q4", durable=True, arguments={"x-queue-type": "quorum", "x-message-ttl": 60000}),
}
for label, attempt in attempts.items():
    connection = connect()  # a rejected declaration closes the channel or even the connection
    try:
        attempt(connection.channel())
        time.sleep(0.3)
        print(f"{label:<24} -> accepted")
    except Exception as error:  # pika raises a different class for every kind of failure
        code, text = error.args  # (reply code, reply text) from the broker
        print(f"{label:<24} -> {code} {text.split(chr(10))[0].split(' in vhost')[0]}")
    finally:
        if connection.is_open:
            connection.close()
```

```text
quorum + exclusive       -> 406 PRECONDITION_FAILED - invalid property 'exclusive-owner' for queue 'r-q1'
quorum, not durable      -> 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
stream, not durable      -> 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
quorum + x-max-priority  -> 406 PRECONDITION_FAILED - invalid arg 'x-max-priority' for queue 'r-q3'
unknown type             -> 406 PRECONDITION_FAILED - invalid arg 'x-queue-type' for queue 'r-u1'
same name, other type    -> 406 PRECONDITION_FAILED - inequivalent arg 'x-queue-type' for queue 'orders-classic'
quorum + x-message-ttl   -> accepted
```

Walk-through:

- A quorum queue cannot be made `exclusive`: its replicas live on several nodes, while exclusive ties a queue to one connection.
- Quorum and stream queues without `durable` are not created (code `541` closes the whole connection, not just the channel).
- `x-max-priority` on a quorum queue is rejected, while TTL (`x-message-ttl`) is allowed.
- **A queue's type cannot be changed**: redeclaring with another `x-queue-type` gives `406 inequivalent arg`. A new queue has to be created and the messages moved.

## Stream: a log instead of a queue

In an ordinary queue an acknowledgement deletes the message. In a stream messages are **not deleted** by reading: the consumer reads the log from a chosen position (**offset** — the sequence number of a record), and an acknowledgement only moves its own position. Deletion follows a retention policy (by age or size), not by reading. The position is set by the consumer argument `x-stream-offset`: `first` (from the start), `last`, `next` (only new ones) or a number.

`stream.py`: five events are published, then three consumers read.

```python
import time

from rabbit_utils import channel, connection

channel.queue_delete("orders-stream")
channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})


def publish(*bodies):
    for body in bodies:
        channel.basic_publish("", "orders-stream", body.encode())
    time.sleep(0.5)


def reader(offset):
    ch = connection.channel()
    ch.basic_qos(prefetch_count=10)  # mandatory for stream consumers
    received = []

    def on_message(ch, method, properties, body):
        received.append(body.decode())
        ch.basic_ack(method.delivery_tag)  # moves this consumer's position, deletes nothing

    ch.basic_consume("orders-stream", on_message, arguments={"x-stream-offset": offset})
    time.sleep(0.7)
    return ch, received


publish("e0", "e1", "e2", "e3", "e4")
a, first = reader("first")
print("offset 'first':", first)
b, following = reader("next")
publish("e5")
print("offset 'next': ", following, "| first reader now:", first)
c, again = reader("first")
print("re-read:       ", again)
for ch in (a, b, c):
    ch.close()
for name in ("orders-classic", "orders-quorum", "orders-stream"):
    channel.queue_delete(name)  # clean up the queues of this module
```

```text
offset 'first': ['e0', 'e1', 'e2', 'e3', 'e4']
offset 'next':  ['e5'] | first reader now: ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
re-read:        ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
```

Walk-through:

- `first` read the log from the beginning; `next` received only the new message `e5`, published after it subscribed.
- The first consumer, still subscribed, saw `e5` too.
- The third consumer, arriving later, read **everything** again: what was read did not go anywhere. An ordinary queue has no rereading.
- A number works as a record number: `x-stream-offset: 3` on a log of six records gives `e3`, `e4`, `e5` (verified in a separate run).

Records a stream has read are not removed by themselves, so a log needs a **retention policy**: `x-max-age` (the age of records) and `x-max-length-bytes` (the size of the log). Old records are deleted in whole segments (log files), so the boundary is approximate. `retention.py`:

```python
from rabbit_utils import channel

channel.queue_delete("orders-stream")
declared = channel.queue_declare("orders-stream", durable=True, arguments={
    "x-queue-type": "stream",
    "x-max-age": "7D",                 # drop segments older than seven days
    "x-max-length-bytes": 2_000_000_000,  # or when the log exceeds about 2 GB
})
print("stream with retention declared:", declared.method.queue)
channel.queue_delete("orders-stream")
```

```text
stream with retention declared: orders-stream
```

The queue is declared with both limits; without them the log grows until the disk is full. The size and the retention period are chosen from how far back the latest consumers must be able to read.

A stream consumer has mandatory requirements. `stream_errors.py`:

```python
import time

from rabbit_utils import channel, connect

channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})
for label, options in (("no prefetch", {}), ("auto_ack", {"auto_ack": True})):
    connection = connect()
    ch = connection.channel()
    try:
        if label == "no prefetch":
            ch.basic_consume("orders-stream", lambda *a: None)
        else:
            ch.basic_qos(prefetch_count=10)
            ch.basic_consume("orders-stream", lambda *a: None, auto_ack=True)
        time.sleep(0.5)
        print(label, "->", "channel open:", ch.is_open)
    except Exception as error:
        print(label, "->", type(error).__name__, str(error)[:100])
    time.sleep(0.2)
    print("   channel open after the call:", ch.is_open)
    if connection.is_open:
        connection.close()
channel.queue_delete("orders-stream")
```

```text
no prefetch -> ChannelClosedByBroker (406, "PRECONDITION_FAILED - consumer prefetch count is not set for stream queue 'orders-stream' in
   channel open after the call: False
auto_ack -> ConnectionClosedByBroker (540, "NOT_IMPLEMENTED - automatic acknowledgement not supported by stream queue 'orders-stream' in
   channel open after the call: False
```

Without `basic_qos(prefetch_count=…)` consuming is forbidden (`406`), and `auto_ack=True` is not supported at all (`540`): the acknowledgement is needed to advance the position. That is why `stream.py` sets `prefetch_count=10` and calls `basic_ack`.

## What to choose

| Need | Type |
|---|---|
| A task queue without fault-tolerance requirements | classic |
| Tasks that must not be lost on a node failure | quorum |
| Broadcasting to many consumers with rereading, events "as a log" | stream |

A practical rule: start with classic while losing messages on a node failure is acceptable. Choose quorum when the queue holds valuable data and runs on a cluster of three or more nodes: a write is accepted once the majority of replicas wrote it (two of three, three of five), so the failure of one node loses no data. Choose stream not instead of a task queue but for an event log with many independent readers.

## When to use

| Scenario | Type |
|---|---|
| Background tasks on one node, loss on failure is acceptable | classic |
| Paid orders that must not be lost on a node failure | quorum |
| An event log read by many services, new services read from the start | stream |
| Message priorities are needed | classic |
| A queue "for the life of the connection" (`exclusive`) is needed | classic |

| Criterion | classic | quorum | stream | [Kafka](../../../kafka/modules/01-kafka-basics/basics.en.md) |
|---|---|---|---|---|
| What was read | deleted | deleted | stays | stays |
| Rereading | no | no | yes, from any offset | yes |
| Fault tolerance | no (one node) | yes (majority of replicas) | yes (replicas) | yes (replicas) |
| Priorities (`x-max-priority`) | yes | no | no | no |
| Consumption model | competing consumers | competing consumers | each reads on its own | consumer groups |

## Try it yourself

<details>
<summary>1. Declare <code>orders-classic</code> again with <code>x-queue-type: quorum</code>. What happens?</summary>

`406 PRECONDITION_FAILED - inequivalent arg 'x-queue-type'`: the type of an existing queue cannot be changed. Create a new queue and move the messages.

</details>

<details>
<summary>2. Subscribe to a stream with <code>x-stream-offset: 3</code>. Which messages arrive?</summary>

Records starting from the fourth: on a log of six records (`e0`…`e5`) `e3`, `e4`, `e5` arrive; each record's position is visible in the `x-stream-offset` header.

</details>

<details>
<summary>3. Declare a quorum queue with <code>exclusive=True</code>. What happens to the channel?</summary>

The broker closes the channel with `406 PRECONDITION_FAILED - invalid property 'exclusive-owner'`. The connection stays open — unlike `541` for a non-durable queue.

</details>

## Beginner mistakes

- ❌ Assuming all queues are replicated → ✅ by default it is a classic queue on one node.
- ❌ Trying to change the type of an existing queue → ✅ create a new one (`406`).
- ❌ Expecting a read from a stream to delete the message → ✅ the log keeps messages by the retention policy.
- ❌ Reading a stream without `prefetch_count` or with `auto_ack` → ✅ set prefetch and acknowledge.
- ❌ Declaring a quorum queue with `x-max-priority` → ✅ the argument is not supported, the declaration is rejected (`406`).
- ❌ Declaring a quorum or stream queue without `durable` → ✅ `durable=True`.

## Summary

- The queue type is set at declaration by the argument `x-queue-type`: `classic` (default), `quorum`, `stream`.
- Classic is a simple fast queue on one node; quorum is a replicated queue with consensus for data that must not be lost; stream is a log that is not deleted by reading.
- Quorum and stream queues must be durable; a quorum queue cannot be exclusive or take `x-max-priority`.
- The type of an existing queue cannot be changed.
- A stream consumer needs `prefetch_count` and acknowledgements; the reading position is set by `x-stream-offset`.

**Next:** quorum queues and streams replicate between nodes, but every experiment ran on one. How nodes join a cluster, what happens when a node fails and how clients connect to a cluster — in [module 08 · Clustering and high availability](../08-clustering/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — delivery limit, stream offsets
- Before: [06 · Dead-lettering and retries](../06-dead-lettering-and-retries/basics.en.md)
- Next module: [08 · Clustering and high availability](../08-clustering/basics.en.md)
- Analogue: [Kafka: basics](../../../kafka/modules/01-kafka-basics/basics.en.md)

## Sources

- [Classic Queues](https://www.rabbitmq.com/docs/classic-queues)
- [Quorum Queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Streams and Super Streams](https://www.rabbitmq.com/docs/streams)
