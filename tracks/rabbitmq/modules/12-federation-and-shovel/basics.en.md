---
title: "Federation and Shovel: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, multi-datacenter, upstream, downstream]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2; Docker Compose"
status: draft
updated: 2026-12-23
---

# Federation and Shovel: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Clustering](../08-clustering/basics.en.md), [11 · Security](../11-security/basics.en.md) · **Time:** ~2 h

## What this module is about

The shop has grown: it has two warehouses in different cities and a broker in each. The main broker accepts orders, and the warehouse broker must receive its own orders. Two brokers cannot be joined into a cluster ([module 08](../08-clustering/basics.en.md)): a cluster is meant for a fast reliable network inside one data centre, while between cities the link is slow and sometimes drops. A way is needed to **pass messages between independent brokers**.

The module answers:

1. **Why link brokers** if there is a cluster.
2. **How Shovel works**: moving from a queue of one broker to a queue of another.
3. **How Federation works**: a shared exchange that receives foreign messages.
4. **Which of the two plugins to choose**.

After the module you will be able to bring up two brokers, link them and explain which link moves messages and which copies them. The next step is [internals](../13-internals/basics.en.md).

## How links between brokers are organized

An analogy: postal links between branches. Shovel is a courier who keeps taking letters from the mailbox of one branch and carries them to the mailbox of another: letters move, and they are no longer in the first box. Federation is a subscription: a branch that needs letters from another city signs up and receives copies of letters sent there to a certain mailing list; the originals stay with the sender.

```mermaid
flowchart LR
    subgraph RA[Broker rmqa]
        QS[(q.src)]
        FA{{fed.ex}}
    end
    subgraph RB[Broker rmqb]
        QD[(q.dst)]
        FB{{fed.ex}} --> FQ[(fed.q)]
    end
    QS -->|shovel: moves| QD
    FA -->|federation: copies| FB
```

Both plugins work between **independent** brokers: each has its own users, vhosts and queues. Federation terms: **upstream** is the source broker, **downstream** is the broker that receives messages; the link is configured on the downstream one.

## Preparation

Docker with Compose, Python with `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) and free ports 5691 and 5692 are required. Two **independent** brokers (not joined in a cluster) are described in `compose.yaml`; the Shovel and Federation plugins are enabled at start. The experiments run on one machine: a real wide-area network with delays and drops is not reproduced here.

```yaml
# Two independent brokers (NOT a cluster) with the shovel and federation plugins enabled
x-broker: &broker
  image: rabbitmq:4-management
  command: >
    bash -c "rabbitmq-plugins enable --offline rabbitmq_shovel rabbitmq_shovel_management
    rabbitmq_federation rabbitmq_federation_management && exec docker-entrypoint.sh rabbitmq-server"

services:
  rmqa:
    <<: *broker
    container_name: rmqa
    hostname: rmqa
    ports: ["5691:5672"]
  rmqb:
    <<: *broker
    container_name: rmqb
    hostname: rmqb
    ports: ["5692:5672"]
```

Start the brokers and wait until they are ready (the first start downloads the image):

```bash
docker compose -p learn-links up -d
docker exec rmqa rabbitmq-diagnostics -q check_running   # повторяйте, пока не завершится без ошибки; то же для rmqb
```

If a container exits at once (`docker ps -a` shows `Exited` and the log has `eacces` on `.erlang.cookie`), start it again: `docker start rmqa`.

The connection addresses (URIs) carry credentials explicitly: a URI without them uses `guest`, which by default is allowed only from `localhost`. In the image `guest` is reachable over the network, but in a production system create a separate user with minimal rights and TLS ([module 11](../11-security/basics.en.md)). A shared file `link_utils.py`:

```python
import subprocess
import time

import pika

A, B = 5691, 5692  # rmqa and rmqb are independent brokers, NOT a cluster


def run(node, *command):
    """Run a command inside a broker container and return its output."""
    result = subprocess.run(["docker", "exec", node, *command], capture_output=True, text=True)
    return (result.stdout + result.stderr).strip()


def connect(port):
    return pika.Connection(pika.ConnectionParameters("localhost", port))


def depth(port, queue):
    connection = connect(port)
    try:
        return connection.channel().queue_declare(queue, passive=True).method.message_count
    finally:
        connection.close()


def drain(port, queue):
    """Read all messages from a queue and return their bodies."""
    connection = connect(port)
    channel = connection.channel()
    bodies = []
    while True:
        method, _, body = channel.basic_get(queue, auto_ack=True)
        if method is None:
            break
        bodies.append(body.decode())
    connection.close()
    return bodies


def publish(port, exchange, key, *bodies):
    connection = connect(port)
    channel = connection.channel()
    for body in bodies:
        channel.basic_publish(exchange, key, body.encode(), pika.BasicProperties(delivery_mode=2))
    time.sleep(0.3)
    connection.close()
```

- `run` executes a command inside a broker container, `connect` opens a connection to a broker by port.
- `depth`, `drain`, `publish` count, read and publish messages.
- `A` and `B` are the ports of the brokers `rmqa` and `rmqb`.

## Why link brokers

A cluster ([module 08](../08-clustering/basics.en.md)) is meant for a fast reliable network inside one data centre. When brokers sit in different data centres, belong to different teams or messages must move between systems, they are linked by plugins:

| Plugin | What it does |
|---|---|
| **Shovel** | a "shovel": reads messages from a source (a queue or an exchange) and writes them to a destination on another broker |
| **Federation** | a "federation": a downstream exchange or queue receives copies of the upstream broker's messages |

## Shovel: queue to queue

A dynamic shovel is set as a runtime parameter on the broker `rmqb`: it moves messages from the queue `q.src` of the broker `rmqa` to the queue `q.dst` of the broker `rmqb`. `shovel.py`:

```python
import json
import time

from link_utils import A, B, connect, depth, drain, publish, run

for port in (A, B):  # the topology exists on both sides in advance
    channel = connect(port).channel()
    channel.queue_declare("q.src", durable=True)
    channel.queue_declare("q.dst", durable=True)
publish(A, "", "q.src", *[f"m{i}" for i in range(5)])  # five messages wait before the shovel exists

shovel = {"src-protocol": "amqp091", "src-uri": "amqp://guest:guest@rmqa", "src-queue": "q.src",
          "dest-protocol": "amqp091", "dest-uri": "amqp://guest:guest@rmqb", "dest-queue": "q.dst"}
run("rmqb", "rabbitmqctl", "set_parameter", "shovel", "s1", json.dumps(shovel))
time.sleep(5)
print("rmqa q.src:", depth(A, "q.src"), "| rmqb q.dst:", depth(B, "q.dst"))
status = run("rmqb", "rabbitmqctl", "shovel_status", "--formatter", "json")
print({key: json.loads(status)[0][key] for key in ("name", "type", "state", "forwarded")})

publish(A, "", "q.src", "m5", "m6", "m7")  # new messages move continuously
time.sleep(2)
print("after 3 more: rmqa q.src:", depth(A, "q.src"), "| rmqb q.dst:", depth(B, "q.dst"))
print("rmqb received in order:", drain(B, "q.dst"))
```

```text
rmqa q.src: 0 | rmqb q.dst: 5
{'name': 's1', 'type': 'dynamic', 'state': 'running', 'forwarded': 5}
after 3 more: rmqa q.src: 0 | rmqb q.dst: 8
rmqb received in order: ['m0', 'm1', 'm2', 'm3', 'm4', 'm5', 'm6', 'm7']
```

Walk-through:

- Five messages waited in `q.src` until the shovel was created. After it was created they went to `q.dst` (`rmqa q.src: 0`, `rmqb q.dst: 5`), and the link state is `running`, `forwarded: 5`.
- New messages are moved continuously: three more also arrived on `rmqb`.
- The order is preserved (`m0` … `m7`).
- Messages are **moved**, not copied: they are deleted from the source after the destination acknowledges them (`q.src: 0`).
- The link state is shown by `rabbitmqctl shovel_status`; the broker's output hides the credentials from the URI.

## Federation: a shared exchange

Federation makes a downstream exchange receive messages published to the upstream one. On the downstream broker `rmqb` two things are set: an **upstream** (where to take from) and a **policy** that applies federation to exchanges by a name pattern. `federation.py`: the exchange `fed.ex` is declared on both brokers, and on `rmqb` the queue `fed.q` is bound to it.

```python
import json
import time

from link_utils import A, B, connect, depth, publish, run

for port in (A, B):
    connect(port).channel().exchange_declare("fed.ex", "fanout", durable=True)
channel = connect(B).channel()
channel.queue_declare("fed.q", durable=True)
channel.queue_bind("fed.q", "fed.ex")

# on the downstream broker: where to take messages from, and which exchanges are federated
run("rmqb", "rabbitmqctl", "set_parameter", "federation-upstream", "up-a",
    json.dumps({"uri": "amqp://guest:guest@rmqa"}))
run("rmqb", "rabbitmqctl", "set_policy", "fed", r"^fed\.",
    json.dumps({"federation-upstream-set": "all"}), "--apply-to", "exchanges")
time.sleep(5)

publish(A, "fed.ex", "", "from-a")  # published on rmqa ...
time.sleep(2)
print("rmqb fed.q after publishing on rmqa:", depth(B, "fed.q"))  # ... arrives on rmqb
status = run("rmqb", "rabbitmqctl", "federation_status", "--formatter", "json")
link = json.loads(status)[0]
print({key: link[key] for key in ("type", "exchange", "upstream", "status")})
```

```text
rmqb fed.q after publishing on rmqa: 1
{'type': 'exchange', 'exchange': 'fed.ex', 'upstream': 'up-a', 'status': 'running'}
```

Walk-through:

- A message published to `fed.ex` on `rmqa` ended up in the queue `fed.q` on `rmqb`: federation forwarded it.
- The link is visible in `federation_status`: type `exchange`, exchange `fed.ex`, upstream `up-a`, state `running`.
- The policy `^fed\.` applies federation to all exchanges whose names start with `fed.`; other exchanges stay ordinary.
- For comparison: Shovel works with a whole queue and takes **all** of its messages, while Federation attaches to an exchange and passes only what is published to it after the link is created.
- Federation **copies** messages: the original stays with the publisher on `rmqa` (its queues receive the message as usual).

## Shovel or federation

| Need | Choice |
|---|---|
| Move messages from queue to queue (including between different systems or protocols) | Shovel |
| Spread published messages between brokers by an exchange | Federation |
| One logical system inside a data centre | a cluster ([module 08](../08-clustering/basics.en.md)) |

Remove the bench:

```bash
docker compose -p learn-links down -v
```

## When to use

| Scenario | Solution |
|---|---|
| The main broker's data is needed by a regional one (events, reference data) | Federation of an exchange |
| A task queue has to move to another broker (migration, merging systems) | Shovel |
| A bridge between protocols (AMQP 0-9-1 ↔ AMQP 1.0) | Shovel |
| All nodes in one network, fault tolerance needed | a cluster, not plugins |
| One direction, many recipients | Federation on each downstream broker |

| Criterion | Shovel | Federation | Cluster | [Kafka](../../../kafka/modules/08-kafka-connect/basics.en.md) MirrorMaker |
|---|---|---|---|---|
| Messages | moved | copied | replicated (quorum) | copied |
| Unit of the link | a queue or an exchange | an exchange or a queue | the whole system | a topic |
| Brokers | independent | independent | one cluster | independent clusters |
| Resilience to a link drop | reconnects | reconnects | needs a fast network | reconnects |
| Configuration | on either of the two | on the downstream one | joining nodes | on the MirrorMaker side |

## Try it yourself

<details>
<summary>1. Publish to <code>fed.ex</code> on <code>rmqb</code>. Does the message reach a queue bound to <code>fed.ex</code> on <code>rmqa</code>?</summary>

No: the link is one-way, from upstream to downstream. In a verification run the queue `fed.qa` on `rmqa` stayed empty (0). For messages to flow both ways, federation is configured on both brokers.

</details>

<details>
<summary>2. What happens to the messages in <code>q.src</code> if the shovel is deleted?</summary>

The messages the shovel already moved stay in `q.dst`; new ones stay in `q.src` on `rmqa`. A shovel is only a transfer process, it stores no data.

</details>

<details>
<summary>3. Why do the URIs in <code>shovel.py</code> contain <code>guest:guest@</code>?</summary>

Without explicit credentials the broker uses `guest`, which by default is allowed only from `localhost`, and the link between two containers would be refused. In a production system a separate user with minimal rights is created for the link ([module 11](../11-security/basics.en.md)).

</details>

## Beginner mistakes

- ❌ Stretching a cluster between data centres → ✅ separate brokers and Shovel/Federation.
- ❌ Keeping link credentials in plain form and using `guest` → ✅ a separate user, TLS.
- ❌ Expecting Shovel to copy messages → ✅ it moves: they are deleted from the source.
- ❌ Forgetting to declare an exchange or queue on both ends → ✅ create the topology in advance.
- ❌ Not watching the link state → ✅ `shovel_status`, `federation_status`.
- ❌ Expecting two-way federation from one setting → ✅ the link is one-way, a pair of settings is needed.

## Summary

- A cluster is meant for one data centre; between data centres brokers stay independent and are linked by plugins.
- Shovel moves messages from a source to a destination: they are moved and the order is preserved.
- Federation copies messages of the upstream exchange to the downstream one; the link is one-way and set on the downstream broker.
- The link state is watched with `shovel_status` and `federation_status`.
- Link credentials: a separate user with minimal rights and TLS.

**Next:** all these features rely on how the broker works inside: how a queue is stored, how memory and disk work, what Erlang and Mnesia are. See [module 13 · Internals](../13-internals/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — link failure, policy and limitations
- Before: [11 · Security](../11-security/basics.en.md), [08 · Clustering](../08-clustering/basics.en.md)
- Next module: [13 · Internals](../13-internals/basics.en.md)
- Analogue: [Kafka Connect](../../../kafka/modules/08-kafka-connect/basics.en.md)

## Sources

- [Shovel Plugin](https://www.rabbitmq.com/docs/shovel)
- [Federation Plugin](https://www.rabbitmq.com/docs/federation)
- [Dynamic Shovels](https://www.rabbitmq.com/docs/shovel-dynamic)
