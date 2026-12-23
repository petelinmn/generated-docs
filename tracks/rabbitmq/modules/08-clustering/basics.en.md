---
title: "Clustering and high availability: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 08-clustering
part: 2
tags: [rabbitmq, cluster, high-availability, quorum-queue, raft, node-failure]
versions: "RabbitMQ 4.4.2 (Erlang 29.2); AMQP 0-9-1; Python pika 1.5.2; Docker Compose"
status: draft
updated: 2026-12-23
---

# Clustering and high availability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Queue types](../07-queue-types/basics.en.md) · **Time:** ~2.5 h

## What this module is about

[Module 07](../07-queue-types/basics.en.md) introduced quorum queues, which keep data on several nodes, but the experiments ran on one broker. A single node is a single point of failure: a server reboot, an upgrade or a broken disk stops the shop's order exchange entirely. A broker trusted with payments runs on several nodes, and then the failure of one must not stop the work.

The module answers:

1. **What a RabbitMQ cluster is** and how nodes join.
2. **Where a queue physically lives** if the metadata is shared.
3. **What happens when a node fails** for classic and quorum queues.
4. **Why a majority of nodes is needed** and how many nodes provide fault tolerance.

After the module you will bring up a three-node cluster, stop nodes and explain from the queues' behaviour what stayed available and why. The next step is [monitoring and operations](../09-monitoring/basics.en.md): how to learn about a problem before a failure.

## What a cluster is

An analogy: a network of pickup points of one company. A customer walks into any point and sees the same catalogue (shared metadata), but a particular parcel lies in the storeroom of one point. If that point is closed, parcels stored only there are unavailable, while parcels duplicated in several points are handed out by neighbours.

A **cluster** is several RabbitMQ nodes joined into one logical system. They share the **metadata**: users, virtual hosts, exchanges, queues (their definitions), bindings. A client connects to any node and works with the cluster as with a single broker. The **messages** of a queue are not stored everywhere: that depends on the queue type.

```mermaid
flowchart TB
    CL[Client] --> N2
    subgraph K[Cluster]
        N1[rmq1<br/>classic cl<br/>quorum qu: leader]
        N2[rmq2<br/>quorum qu: replica]
        N3[rmq3<br/>quorum qu: replica]
    end
    N2 -. forwards operations to the node holding the queue .-> N1
```

The nodes of a cluster must use the same **Erlang cookie** — a shared secret by which nodes trust each other: whoever knows it can control a node, so in a real system it is secret, and in this lab bench the value is just a placeholder.

## Preparation

Docker with Compose, Python with `pika` from [module 01](../01-messaging-basics/basics.en.md#preparation) and free ports 5681–5683 are required. The experiments run on a single-machine lab bench: it shows the logic of failures but not real network failures between machines. The three nodes are described in `compose.yaml`:

```yaml
services:
  rmq1:
    image: rabbitmq:4-management
    container_name: rmq1
    hostname: rmq1
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie   # all nodes of a cluster must share it
      RABBITMQ_NODENAME: rabbit@rmq1
    ports: ["5681:5672"]
  rmq2:
    image: rabbitmq:4-management
    container_name: rmq2
    hostname: rmq2
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie
      RABBITMQ_NODENAME: rabbit@rmq2
    ports: ["5682:5672"]
  rmq3:
    image: rabbitmq:4-management
    container_name: rmq3
    hostname: rmq3
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie
      RABBITMQ_NODENAME: rabbit@rmq3
    ports: ["5683:5672"]
```

Start the nodes and wait until they are ready (the first start downloads the image):

```bash
docker compose -p learn-cluster up -d
docker exec rmq1 rabbitmq-diagnostics -q check_running   # повторяйте, пока не завершится без ошибки; то же для rmq2 и rmq3
```

If a node exits at once (`docker ps -a` shows `Exited`) and the logs mention `eacces` on `.erlang.cookie`, data from an earlier run is left over: run `docker compose -p learn-cluster down -v` and start again.

A shared file `cluster_utils.py` for the scenarios:

```python
import subprocess
import threading
import time

import pika

PORTS = {"rmq1": 5681, "rmq2": 5682, "rmq3": 5683}


def docker(*args):
    """Run a docker command and return its output; fail loudly on errors."""
    return subprocess.run(["docker", *args], check=True, capture_output=True, text=True).stdout


def wait_ready(node):
    """Wait until RabbitMQ inside the container answers the health check."""
    for _ in range(40):
        if subprocess.run(["docker", "exec", node, "rabbitmq-diagnostics", "-q", "check_running"],
                          capture_output=True).returncode == 0:
            return
        time.sleep(2)
    raise TimeoutError(node)


def connect(node):
    return pika.Connection(pika.ConnectionParameters("localhost", PORTS[node]))


def publish(node, queue, body, timeout=6):
    """Publish a persistent message through `node` and return the broker's verdict."""
    connection = connect(node)
    try:
        channel = connection.channel()
        verdict, done = [], threading.Event()
        channel.confirm_delivery(lambda frame: (verdict.append(type(frame.method).__name__.lower()),
                                                done.set()))
        channel.basic_publish("", queue, body, pika.BasicProperties(delivery_mode=2))
        return verdict[0] if done.wait(timeout) else "timeout"
    finally:
        connection.close()


def depth(node, queue):
    """Number of ready messages, or the broker's error text if the queue is unavailable."""
    connection = connect(node)
    try:
        return connection.channel().queue_declare(queue, passive=True).method.message_count
    except Exception as error:
        return f"{type(error).__name__} {error}"
    finally:
        if connection.is_open:
            connection.close()
```

- `docker` runs a Docker command (stopping and starting nodes), `wait_ready` waits for a node to be ready.
- `publish` publishes a persistent message through the given node and returns the broker's verdict (`ack` or `timeout`) — like the publisher confirms of [module 05](../05-reliability/basics.en.md).
- `depth` returns the number of ready messages in a queue, or the error text if the queue is unavailable.

## What a cluster is in practice

Nodes join with the command `join_cluster`: the second and third join the first.

```bash
docker exec rmq2 rabbitmqctl join_cluster rabbit@rmq1
docker exec rmq3 rabbitmqctl join_cluster rabbit@rmq1
```

```text
Clustering node rabbit@rmq2 with rabbit@rmq1
Clustering node rabbit@rmq3 with rabbit@rmq1
```

Since RabbitMQ 4.1 there is no need to stop the application (`stop_app`) before joining: the command prepares everything itself. **Joining destroys the node's earlier data.** Manual joining suits development and recovery; in production nodes find each other automatically (peer discovery).

The cluster membership is shown by `rabbitmqctl cluster_status`:

```bash
docker exec rmq1 rabbitmqctl cluster_status
```

```text
Disk Nodes

rabbit@rmq1
rabbit@rmq2
rabbit@rmq3

Running Nodes

rabbit@rmq1
rabbit@rmq2
rabbit@rmq3
```

(the output has other sections too; the two needed are shown). "Disk Nodes" are the nodes that belong to the cluster, "Running Nodes" are those that work now: if a node is stopped, it stays in the first list and disappears from the second (verified by stopping `rmq3`).

## Where a queue lives

The metadata is shared, but **the queue itself** lives on specific nodes. A classic queue lives on one, where it was declared; a quorum queue on several (in this bench on all three nodes), with one **leader** that accepts writes and replicas. `queues.py` declares a queue of each type through `rmq1` and shows where they live.

```python
from cluster_utils import connect, depth, docker, publish

connection = connect("rmq1")
channel = connection.channel()
channel.queue_declare("cl", durable=True)  # classic: lives only on the node that declared it
channel.queue_declare("qu", durable=True, arguments={"x-queue-type": "quorum"})
connection.close()

publish("rmq1", "cl", b"c1")
publish("rmq1", "qu", b"q1")
publish("rmq1", "qu", b"q2")
print(docker("exec", "rmq1", "rabbitmqctl", "list_queues", "name", "type", "leader", "members"))
print("classic depth seen through rmq2:", depth("rmq2", "cl"))
```

```text
Timeout: 60.0 seconds ...
Listing queues for vhost / ...
name	type	leader	members
cl	classic	rabbit@rmq1	[rabbit@rmq1]
qu	quorum	rabbit@rmq1	[rabbit@rmq1, rabbit@rmq2, rabbit@rmq3]

classic depth seen through rmq2: 1
```

Walk-through:

- `cl` (classic) is only on `rmq1`; `qu` (quorum) is on all three, with the leader `rmq1`.
- A client connected to `rmq2` saw one message in `cl` (`depth: 1`): the intermediary node forwards operations to the node where the queue lives.
- Connecting to any node gives access to all queues, but does not mean the queue is stored on that node.

## A node failure

Stop `rmq1` — the node where the classic queue and the quorum queue's leader live. `node_failure.py`:

```python
import time

from cluster_utils import connect, depth, docker, publish

docker("stop", "rmq1")  # the node where the classic queue lives
time.sleep(5)
print("classic with rmq1 down:", depth("rmq3", "cl"))
print("quorum depth with rmq1 down:", depth("rmq3", "qu"))
print("publish to quorum with rmq1 down:", publish("rmq3", "qu", b"q3"))

connection = connect("rmq3")
channel = connection.channel()
consumed = []
while (message := channel.basic_get("qu", auto_ack=True))[0]:
    consumed.append(message[2].decode())
print("consumed from quorum:", consumed)
connection.close()
```

```text
classic with rmq1 down: ChannelClosedByBroker (404, "NOT_FOUND - queue 'cl' in vhost '/' process is stopped by supervisor")
quorum depth with rmq1 down: 2
publish to quorum with rmq1 down: ack
consumed from quorum: ['q1', 'q2', 'q3']
```

Walk-through:

- **Classic:** the queue `cl` is unavailable while its node is stopped: `404`. The persistent message is not lost; it returns after `rmq1` starts (below: `classic message back: 1`).
- **Quorum:** the queue kept working on the two remaining nodes: the depth is visible (2), the publication is confirmed (`ack`), `q1`, `q2` and the new `q3` were read. No messages are lost.
- That is the point of quorum queues: they survive a node failure, and an ordinary queue does not.

## Majority and quorum

A quorum queue works while a **majority** of replicas is available: 2 of 3 (3 of 5, 4 of 7). The consensus algorithm (Raft) accepts a write when the majority confirmed it; without a majority it cannot safely elect a leader or accept a write, because otherwise two parts of a split cluster would accept different writes. `majority.py` stops `rmq2` as well (`rmq1` is already stopped), leaving one node of three, then starts the stopped nodes.

```python
import time

from cluster_utils import depth, docker, publish, wait_ready

docker("stop", "rmq2")  # rmq1 is already stopped: one node of three is left
time.sleep(5)
print("publish with 1 of 3 nodes:", publish("rmq3", "qu", b"q4"))

docker("start", "rmq1", "rmq2")
for node in ("rmq1", "rmq2"):
    wait_ready(node)
time.sleep(10)  # let the quorum queue elect a leader
print("publish after recovery:", publish("rmq3", "qu", b"q5"))
print("classic message back:", depth("rmq3", "cl"))
```

```text
publish with 1 of 3 nodes: timeout
publish after recovery: ack
classic message back: 1
```

Walk-through:

- With one node of three there is no confirmation (`timeout`): without a majority the queue does not accept writes, so as not to break consistency.
- After the nodes start and a leader is elected, publishing is confirmed again, and the persistent message in `cl` is back.
- That is why a cluster of **two** nodes gives no fault tolerance for quorum queues: when either of the two fails, there is no majority. Three or more nodes (an odd number) are needed.

Remove the bench:

```bash
docker compose -p learn-cluster down -v
```

## When to use

| Situation | Solution |
|---|---|
| Data must not be lost, the broker must survive a node failure | a cluster of 3 nodes and quorum queues |
| Unavailability of a queue during a failure is acceptable | one node and classic |
| A log for many readers | stream (replicated between nodes) |
| Two nodes "for reliability" | does not help: three are needed |
| Several data centres | do not stretch a cluster: [federation and shovel](../12-federation-and-shovel/basics.en.md) |

| Criterion | RabbitMQ cluster + quorum | A single RabbitMQ node | [Kafka](../../../kafka/modules/07-replication-and-availability/basics.en.md) |
|---|---|---|---|
| Failure of one node | work continues (3 nodes) | a stop | work continues (RF=3) |
| Replication model | Raft, majority of replicas | none | ISR, partition leader |
| What is replicated | quorum and stream queues | nothing | all partitions |
| Minimum nodes | 3 | 1 | 3 (RF=3) |
| Metadata | shared by the whole cluster | local | in the controller (KRaft) |

## Try it yourself

<details>
<summary>1. Stop only <code>rmq3</code> and run <code>cluster_status</code> on <code>rmq1</code>. What changes?</summary>

`rmq3` stays in the "Disk Nodes" list (it is still a member of the cluster) but disappears from "Running Nodes". After `docker start rmq3` it returns to both lists without joining again.

</details>

<details>
<summary>2. Stop <code>rmq2</code> and <code>rmq3</code>, leaving only <code>rmq1</code>. Does the classic queue <code>cl</code> on <code>rmq1</code> keep working?</summary>

Yes: a classic queue does not depend on other nodes, it lives on `rmq1` (in a verification run the depth was 1 and publishing was confirmed). The quorum queue stops: publishing to `qu` returned `timeout` (one node of three — no majority). A classic queue is unavailable only together with its own node.

</details>

<details>
<summary>3. How many nodes of a five-node cluster may fail while a quorum queue keeps accepting writes?</summary>

Two: a majority is needed, that is three nodes of five. If three fail, writes stop.

</details>

## Beginner mistakes

- ❌ Assuming a cluster replicates all queues automatically → ✅ classic stays on one node, quorum and stream queues are replicated.
- ❌ A two-node cluster "for reliability" → ✅ if one of two fails there is no majority; three or more are needed.
- ❌ Connecting clients to only one node → ✅ a list of nodes or a load balancer, reconnects.
- ❌ Keeping the lab Erlang cookie → ✅ a secret, the same on all cluster nodes.
- ❌ Believing a cluster protects against data loss when messages are not persistent → ✅ durable + persistent + quorum.
- ❌ Stretching a cluster between remote data centres → ✅ federation or shovel.

## Summary

- A cluster joins nodes: metadata is shared, a client connects to any node.
- Messages are stored on the queue's nodes: classic on one, quorum on several with a leader.
- When a node fails, a classic queue is unavailable and a quorum queue keeps working while a majority of replicas exists.
- Without a majority a quorum queue accepts no writes: fault tolerance needs three or more nodes.
- Joining a cluster erases the data of the joining node.

**Next:** the cluster works, but how do you learn that one node is overloaded and a queue is growing? What to measure and when to react — [module 09 · Monitoring and operations](../09-monitoring/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — node maintenance, quorum criticality
- Before: [07 · Queue types](../07-queue-types/basics.en.md)
- Next module: [09 · Monitoring and operations](../09-monitoring/basics.en.md)
- Analogue in another track: [Kafka: replication and availability](../../../kafka/modules/07-replication-and-availability/basics.en.md), [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Clustering Guide](https://www.rabbitmq.com/docs/clustering)
- [Quorum Queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
