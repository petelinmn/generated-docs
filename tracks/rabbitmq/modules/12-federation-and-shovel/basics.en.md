---
title: "Federation and Shovel: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, upstream, downstream, multi-datacenter]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Federation and Shovel: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Clustering](../08-clustering/basics.en.md), [11 · Security](../11-security/basics.en.md) · **Time:** ~1.5 h

## How the code was verified

Two **independent** (not clustered) RabbitMQ 4.4.1 brokers in Docker: `rmqa` (port 5691) and `rmqb` (port 5692) on one network; both have the Shovel and Federation plugins enabled. The client is pika 1.5.0. The outputs are copied from the runs; **this is a single-machine teaching rig**: a real wide-area network with latency and breaks was not reproduced.

```bash
docker network create rmqnet
docker run -d --name rmqa --hostname rmqa --network rmqnet -p 5691:5672 rabbitmq:4-management
docker run -d --name rmqb --hostname rmqb --network rmqnet -p 5692:5672 rabbitmq:4-management
docker exec rmqa rabbitmq-plugins enable rabbitmq_shovel rabbitmq_shovel_management rabbitmq_federation rabbitmq_federation_management
docker exec rmqb rabbitmq-plugins enable rabbitmq_shovel rabbitmq_shovel_management rabbitmq_federation rabbitmq_federation_management
```

The credentials in the URIs are explicit: a URI without them uses `guest`, which is allowed only from `localhost` (per the documentation). In the image `guest` is reachable over the network, but in production create a separate user with minimal permissions and TLS ([module 11](../11-security/basics.en.md)). The common setup with helpers:

```python
import json, subprocess, time
import pika

def run(node, *cmd):                             # run a command inside a broker container
    r = subprocess.run(["docker", "exec", node, *cmd], capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def conn(port):
    return pika.Connection(pika.ConnectionParameters("localhost", port))

def depth(port, queue):
    c = conn(port)
    try:
        return c.channel().queue_declare(queue, passive=True).method.message_count
    finally:
        c.close()

def drain(port, queue):
    c = conn(port); ch = c.channel(); got = []
    while True:
        m, p, b = ch.basic_get(queue, auto_ack=True)
        if m is None:
            break
        got.append(b.decode())
    c.close()
    return got

def publish(port, exchange, key, *bodies):
    c = conn(port); ch = c.channel()
    for body in bodies:
        ch.basic_publish(exchange, key, body.encode(), pika.BasicProperties(delivery_mode=2))
    time.sleep(0.3)
    c.close()

A, B = 5691, 5692                                # rmqa and rmqb are NOT clustered
```

## Why link brokers

A cluster ([module 08](../08-clustering/basics.en.md)) is designed for a fast reliable network inside one data centre. When brokers sit in different data centres, belong to different teams, or messages must move between systems, they are linked by plugins:

| Plugin | What it does |
|---|---|
| **Shovel** | reads messages from a source (a queue or an exchange) and writes them to a destination on another broker |
| **Federation** | a downstream exchange or queue receives copies of messages from an upstream broker |

Both plugins work between **independent** brokers: each has its own users, vhosts and queues.

## Shovel: queue to queue

A dynamic shovel is defined by a runtime parameter. On the broker `rmqb` it moves messages from the queue `q.src` of `rmqa` to the queue `q.dst` of `rmqb`:

```python
for port in (A, B):                              # topology on both sides, created in advance
    c = conn(port); ch = c.channel()
    ch.queue_declare("q.src", durable=True); ch.queue_declare("q.dst", durable=True)
    c.close()
publish(A, "", "q.src", *[f"m{i}" for i in range(5)])      # five messages wait before the shovel exists

shovel = {"src-protocol": "amqp091", "src-uri": "amqp://guest:guest@rmqa", "src-queue": "q.src",
          "dest-protocol": "amqp091", "dest-uri": "amqp://guest:guest@rmqb", "dest-queue": "q.dst"}
print(run("rmqb", "rabbitmqctl", "set_parameter", "shovel", "s1", json.dumps(shovel)))
time.sleep(5)
print("A q.src:", depth(A, "q.src"), "B q.dst:", depth(B, "q.dst"))
print(run("rmqb", "rabbitmqctl", "shovel_status"))
```

```text
Setting runtime parameter "s1" for component "shovel" to "{"src-protocol": "amqp091", "src-uri": "amqp://rmqa", "src-queue": "q.src", "dest-protocol": "amqp091", "dest-uri": "amqp://rmqb", "dest-queue": "q.dst"}" in vhost "/" ...
A q.src: 0 B q.dst: 5
Shovel status on node rabbit@rmqb
name	pending	type	state	source	destination	vhost	last_changed	termination_reason	destination_protocol	source_protocol	source_queue	destination_queue	remaining	remaining_unacked	forwarded
s1	0	dynamic	running	amqp://rmqa	amqp://rmqb	/	2026-12-02 11:58:35		amqp091	amqp091	q.src	q.dst	unlimited	unlimited	5
```

In the broker's output the credentials in the URI are hidden. All five messages went from `q.src` to `q.dst`, and the shovel reached the state `running` (`forwarded` 5).

All five left `q.src` for `q.dst` and the shovel entered the `running` state. New messages are moved continuously:

```python
publish(A, "", "q.src", "m5", "m6", "m7")
time.sleep(2)
print("after 3 more: A q.src:", depth(A, "q.src"), "B q.dst:", depth(B, "q.dst"))
print("B received in order:", drain(B, "q.dst"))
```

```text
after 3 more: A q.src: 0 B q.dst: 8
B received in order: ['m0', 'm1', 'm2', 'm3', 'm4', 'm5', 'm6', 'm7']
```

Order is preserved. Messages are **moved**, not copied: they are removed from the source after the destination acknowledges.

## Federation: a shared exchange

Federation makes a downstream exchange receive messages published to the upstream one. Setup on the downstream broker `rmqb`: the upstream broker and a policy that applies federation to exchanges by name pattern:


The exchange `fed.ex` is declared on both brokers; on `rmqb` a queue `fed.q` is bound to it. Publishing on `rmqa`:

```python
for port in (A, B):
    c = conn(port); ch = c.channel()
    ch.exchange_declare("fed.ex", "fanout", durable=True)
    c.close()
c = conn(B); ch = c.channel()
ch.queue_declare("fed.q", durable=True); ch.queue_bind("fed.q", "fed.ex")
c.close()

run("rmqb", "rabbitmqctl", "set_parameter", "federation-upstream", "up-a", json.dumps({"uri": "amqp://guest:guest@rmqa"}))
run("rmqb", "rabbitmqctl", "set_policy", "fed", r"^fed\.", json.dumps({"federation-upstream-set": "all"}), "--apply-to", "exchanges")
time.sleep(5)
publish(A, "fed.ex", "", "from-a")
time.sleep(2)
print("B fed.q after publishing on A:", depth(B, "fed.q"))
print(run("rmqb", "rabbitmqctl", "federation_status"))
```

```text
B fed.q after publishing on A: 1
Listing federation links on node rabbit@rmqb...
[#{error => <<>>,id => <<"945470fc">>,status => running,type => exchange,
   exchange => <<"fed.ex">>,queue => <<>>,uri => <<"amqp://rmqa">>,
   vhost => <<"/">>,last_changed => <<"2026-12-02 11:59:03">>,
   local_connection => <<"<rabbit@rmqb.1796212702.1475.0>">>,
   upstream_exchange => <<"fed.ex">>,upstream_queue => <<>>,
   upstream => <<"up-a">>}]
```

A message published on `rmqa` ended up in a queue on `rmqb`. The link state is visible in `federation_status` (in the check — `status => running`, `type => exchange`).

## Shovel or federation

| Need | Choice |
|---|---|
| Move messages from a queue to a queue (including between different systems or protocols) | Shovel |
| Propagate published messages between brokers via an exchange | Federation |
| One logical system inside a data centre | a cluster ([module 08](../08-clustering/basics.en.md)) |

## Common beginner mistakes

- ❌ Stretching a cluster across data centres → ✅ separate brokers and Shovel/Federation.
- ❌ Keeping the link's credentials in the open and using `guest` → ✅ a separate user, TLS.
- ❌ Expecting a Shovel to copy messages → ✅ it moves them: they are removed from the source.
- ❌ Forgetting to declare the exchange/queue at both ends → ✅ create the topology in advance.
- ❌ Not watching the link state → ✅ `shovel_status`, `federation_status`.

## Related materials

- Next: [advanced theory](advanced.en.md) — link failure, policy and limits
- Before: [11 · Security](../11-security/basics.en.md), [08 · Clustering](../08-clustering/basics.en.md)
- Next module: [13 · Internals](../13-internals/overview.en.md)

## Sources

- [Shovel Plugin](https://www.rabbitmq.com/docs/shovel)
- [Federation Plugin](https://www.rabbitmq.com/docs/federation)
- [Dynamic Shovels](https://www.rabbitmq.com/docs/shovel-dynamic)
