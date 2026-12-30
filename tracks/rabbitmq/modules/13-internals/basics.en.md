---
title: "Internals: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 13-internals
part: 3
tags: [rabbitmq, erlang, khepri, raft, message-store, data-directory]
versions: "RabbitMQ 4.4.2 (Erlang 29.2); Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Queue types](../07-queue-types/basics.en.md), [08 · Clustering](../08-clustering/basics.en.md) · **Time:** ~2 h

## What this module is about

The shop grows and the questions change: "how many queues can be created without loading the broker?", "what happens if the server loses power?", "where do messages live and where did the data go after the container moved?". These questions cannot be answered without knowing how RabbitMQ is built inside: where the description of queues is stored, where the messages are, and what each queue costs.

The module answers:

1. **What the broker is made of**: Erlang processes, the metadata store, the message store.
2. **What a queue costs** and why thousands of queues are a load.
3. **Where metadata and messages lie on disk** and how to find them.

After the module you will be able to measure the cost of a queue, find the broker's data on disk and explain what remains after a restart. The next step is [RabbitMQ in Kubernetes](../14-kubernetes/basics.en.md), where this knowledge is needed to choose storage.

## How the broker is built inside

An analogy: a large warehouse with a card index. The index (metadata) records which shelves exist (queues), who may enter (users) and how shelves connect to the gates (bindings). The boxes themselves (messages) lie on the shelves. Each shelf has its own storekeeper on duty (a queue process) and each gate has its own gatekeeper (a channel process). The storekeepers work independently: if one makes a mistake, the others carry on.

```mermaid
flowchart LR
    CL[Client] --> CN[Connection process]
    CN --> CH[Channel process]
    CH --> Q[Queue process]
    Q --> MS[(Message store on disk)]
    CH -.-> MD[(Metadata: Khepri, Raft)]
```

Key concepts:

- **Erlang** is the language and virtual machine RabbitMQ is written in. Its **processes** are not OS processes: they are very light, share no memory and exchange messages. A failure in one process (for example, while serving one channel) does not affect the others.
- **Metadata** are the descriptions of virtual hosts, users, exchanges, queues, bindings and policies. They are stored in **Khepri**, a tree-structured store replicated by the Raft algorithm ([module 08](../08-clustering/basics.en.md#majority-and-quorum)). Since 4.3 it is the only metadata store (Mnesia was used before). Changing metadata in a cluster needs a majority of nodes.
- **The message store** is the files on disk where the broker writes persistent messages of classic queues; quorum queues and streams have their own logs ([module 07](../07-queue-types/basics.en.md)).

## Preparation

A broker in the container `learn-rabbit` and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. A shared file `internals_utils.py`:

```python
import json
import subprocess

import pika

CONTAINER = "learn-rabbit"


def run(*command):
    """Run a command inside the broker container and return its output."""
    result = subprocess.run(["docker", "exec", CONTAINER, *command], capture_output=True, text=True)
    return (result.stdout + result.stderr).strip()


def process_count():
    """Number of Erlang processes on the node."""
    return int(run("rabbitmqctl", "-q", "eval", "erlang:system_info(process_count)."))


def metadata_log_index():
    """Last Raft log index of the metadata store (it grows with every metadata change)."""
    status = json.loads(run("rabbitmq-diagnostics", "-q", "--formatter", "json", "metadata_store_status"))
    return status[0]["Last Log Index"]


connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()
```

- `run` executes a command inside the broker container.
- `process_count` returns the number of Erlang processes on the node.
- `metadata_log_index` reads the index of the last Raft log entry of the metadata store: it grows with every metadata change.

## Erlang processes

`cost_of_queues.py` declares 100 durable queues, shows how the number of processes and the metadata log changed, and then deletes the queues.

```python
from internals_utils import channel, metadata_log_index, process_count, run

before = process_count(), metadata_log_index()
for i in range(100):
    channel.queue_declare(f"cost.{i}", durable=True)
after = process_count(), metadata_log_index()
print("Erlang processes:", before[0], "->", after[0], f"(+{after[0] - before[0]})")
print("metadata log index:", before[1], "->", after[1], f"(+{after[1] - before[1]})")
for i in range(100):
    channel.queue_delete(f"cost.{i}")
print("after deleting:", process_count(), metadata_log_index())
```

```text
Erlang processes: 457 -> 657 (+200)
metadata log index: 805 -> 905 (+100)
after deleting: 457 1005
```

Walk-through:

- A hundred queues added 200 processes: two per queue. A queue costs processes and memory even when empty.
- The metadata log index grew by 100: every queue declaration is an entry in the Raft log that a majority of nodes confirm. In a cluster that is network traffic, so creating queues in bulk is relatively slow.
- Deleting brought the process count back, while the log index **did not fall**, it grew by another 100: the log only appends entries and is trimmed when snapshots are taken.
- A practical conclusion: queues are not free objects. Tens of thousands of queues (for example, a queue per user) load memory and metadata; such tasks are usually better served by shared queues with routing, or a stream.

## The metadata store

The state of the metadata store is shown by `rabbitmq-diagnostics metadata_store_status`:

```bash
docker exec learn-rabbit rabbitmq-diagnostics -q --formatter json metadata_store_status
```

```text
[
{"Node Name":"rabbit@learn-rabbit","Raft State":"leader","Membership":"voter","Last Log Index":805,"Last Written":805,"Last Applied":805,"Commit Index":805,"Snapshot Index":-1,"Term":2,"Machine Version":4}
]
```

On a single node the node is the only member and the leader (`leader`, `voter`). In a cluster there would be rows for all nodes, and `Last Log Index` of lagging nodes would differ. The index equals `Last Applied` and `Commit Index`: all entries are confirmed and applied. Your index values will differ.

## The data directory

A node's data lies in a directory whose name contains the **node name**: `/var/lib/rabbitmq/mnesia/rabbit@<host>/` (the parent name `mnesia` is historical). `data_dir.py` shows its contents.

```python
from internals_utils import run

DATA = "/var/lib/rabbitmq/mnesia/rabbit@learn-rabbit"  # the node name is part of the path


def shell(command):
    return run("sh", "-c", f"cd {DATA} && {command}")


print("top level:\n" + shell("ls"))
print("classic message stores:\n" + shell("ls msg_stores/vhosts/*"))
print("quorum queues:\n" + shell("ls quorum/*"))
print("Raft servers in coordination:\n" + shell("cd coordination/* && grep -h '^#{id' R*/config"))
```

```text
top level:
coordination
msg_stores
quorum
rabbit_serial
rabbitmq_metadata
stream
classic message stores:
msg_store_persistent
msg_store_transient
queues
recovery.dets
quorum queues:
0000000000000002.wal
meta.dets
names.dets
segment_name_upgrade_marker
writers.snapshot
Raft servers in coordination:
#{id => {rabbitmq_metadata,'rabbit@learn-rabbit'},
#{id => {rabbit_stream_coordinator,'rabbit@learn-rabbit'},
```

| Directory | What is inside |
|---|---|
| `coordination` | Raft logs of internal systems: the metadata store (`rabbitmq_metadata`) data and the stream coordinator live here |
| `msg_stores/vhosts/<id>` | messages of classic queues, separately per vhost |
| `quorum` | logs of quorum queues (the `.wal` file is the shared write-ahead log) |
| `stream` | data of stream queues |
| `rabbitmq_metadata` | empty in this version: the metadata data lies in `coordination` |

Because the directory name includes the node name, when a container moves under a different host name the broker will not find its earlier data and starts with an empty directory: the node name must be stable (in Kubernetes that means the stable pod names). Details are in the [advanced theory](advanced.en.md#node-name-and-data).

## Where messages live

`storage.py` publishes 5000 persistent messages of 1000 bytes each to a classic and a quorum queue and compares directory sizes and queue memory.

```python
import time

import pika

from internals_utils import channel, run

DATA = "/var/lib/rabbitmq/mnesia/rabbit@learn-rabbit"
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)


def sizes():
    """Disk usage in KB of the classic message stores, the quorum and the stream directories."""
    out = run("sh", "-c", f"cd {DATA} && mkdir -p stream && du -sk msg_stores quorum stream")
    return {line.split()[1]: int(line.split()[0]) for line in out.splitlines()}


def queue_info(name):
    out = run("rabbitmqctl", "-q", "list_queues", "name", "messages", "memory", "--formatter", "json")
    import json
    return next(q for q in json.loads(out) if q["name"] == name)


channel.queue_declare("store-classic", durable=True)
channel.queue_declare("store-quorum", durable=True, arguments={"x-queue-type": "quorum"})
before = sizes()
body = b"x" * 1000
for _ in range(5000):
    channel.basic_publish("", "store-classic", body, persistent)
    channel.basic_publish("", "store-quorum", body, persistent)
time.sleep(3)
after = sizes()
print("disk KB before:", before)
print("disk KB after: ", after)
print("classic:", queue_info("store-classic"))
print("quorum: ", queue_info("store-quorum"))
channel.queue_delete("store-classic")
channel.queue_delete("store-quorum")
```

```text
disk KB before: {'msg_stores': 11108, 'quorum': 56, 'stream': 4}
disk KB after:  {'msg_stores': 16992, 'quorum': 6196, 'stream': 4}
classic: {'memory': 690120, 'messages': 5000, 'name': 'store-classic'}
quorum:  {'memory': 689988, 'messages': 5000, 'name': 'store-quorum'}
```

Walk-through:

- 5000 messages of 1000 bytes make about 5 MB. The `msg_stores` directory grew by about 5.9 MB (classic) and `quorum` by 6.1 MB: both types wrote the messages to disk. The initial 11 MB in `msg_stores` are data of earlier experiments on this broker.
- The queue memory (`memory`, about 0.7 MB for 5000 messages) is much smaller than the data volume: the queue process holds bookkeeping data, while message bodies lie on disk.
- `stream` did not change: there were no stream queues in the experiment.
- Persistent and transient differ not in whether messages are written to disk but in what remains after a restart: a check with transient messages (below, in "Try it yourself") gave the same directory growth, but after a broker restart only persistent messages in durable queues survive ([module 03](../03-queues-and-delivery/basics.en.md#durable-and-persistent)).

## When to use

This knowledge helps in these situations:

| Situation | What matters about the internals |
|---|---|
| Many queues are planned | each has two processes and a metadata log entry: create shared queues, not one per entity |
| The broker runs in a container | mount the data directory as a volume and keep the node name stable |
| A backup is needed | metadata and messages are copied; exporting definitions is more useful ([advanced theory](advanced.en.md)) |
| The disk is filling up | look at `msg_stores`, `quorum` and the size of the Raft log |
| You need to understand what was lost after a failure | durable + persistent is on disk, the rest is in memory |

| Criterion | RabbitMQ | [Kafka](../../../kafka/modules/13-internals/basics.en.md) | A database |
|---|---|---|---|
| Unit of storage | a queue (a process + files) | a partition (a directory of segments) | a table |
| Metadata | Khepri (Raft) | the KRaft controller | the system catalogue |
| Cost of "one more" unit | two processes and a log entry | files and descriptors | a schema |
| Write log | WAL for quorum, store files for classic | the partition's log segments | WAL |

## Try it yourself

<details>
<summary>1. Declare 200 queues instead of 100. What happens to the process count and the log index?</summary>

There will be about 400 more processes (two per queue) and the log index grows by 200. The cost grows linearly with the number of queues.

</details>

<details>
<summary>2. Publish transient messages (without <code>delivery_mode=2</code>) to a classic queue and compare the growth of <code>msg_stores</code> with the persistent experiment. What does <code>du</code> show?</summary>

The directory grows the same: in a verification run `msg_stores` grew from 11108 to 17032 KB (+5.9 MB), as with persistent messages. A classic queue writes transient messages to disk too but deletes them on a broker restart; only persistent messages in a durable queue are restored.

</details>

<details>
<summary>3. Why did the process count return after deleting 100 queues, while the metadata log index did not?</summary>

Processes exist while the queue lives, whereas the Raft log is only appended to: deleting a queue is one more entry. The log shrinks when a snapshot is taken, not on deletion.

</details>

## Beginner mistakes

- ❌ Creating a queue per user or per request → ✅ shared queues with routing.
- ❌ Running a container without a volume for data → ✅ a volume and a stable node name.
- ❌ Changing the host name of a node that has data → ✅ the node name is part of the data path.
- ❌ Believing transient messages survive a restart → ✅ a durable queue and persistent messages.
- ❌ Looking for metadata in the `rabbitmq_metadata` directory → ✅ in 4.4 it lies in `coordination`.

## Summary

- The broker is written in Erlang: channels and queues are light isolated processes; a queue takes two processes.
- Metadata are stored in Khepri and replicated by Raft; every queue declaration is a log entry that a majority of nodes confirm.
- A node's data lies in a directory named after the node: metadata and internal Raft servers in `coordination`, classic messages in `msg_stores`, quorum ones in `quorum`.
- Messages of classic and quorum queues are written to disk, while a queue's memory holds bookkeeping data; persistent and durable decide what survives a restart.
- Queues cost resources even when empty: "a queue for everything" is a bad idea.

**Next:** in Kubernetes the node name and volumes are a matter of life and death for data. How to run RabbitMQ where pods restart and change addresses — [module 14 · RabbitMQ in Kubernetes](../14-kubernetes/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — where messages live, restart, memory
- Before: [08 · Clustering](../08-clustering/basics.en.md), [07 · Queue types](../07-queue-types/basics.en.md)
- Next module: [14 · RabbitMQ in Kubernetes](../14-kubernetes/basics.en.md)
- Analogue: [Kafka: internals](../../../kafka/modules/13-internals/basics.en.md)

## Sources

- [Clustering Guide](https://www.rabbitmq.com/docs/clustering)
- [Quorum Queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Production Checklist](https://www.rabbitmq.com/docs/production-checklist)
