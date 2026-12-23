---
title: "Monitoring and operations: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 09-monitoring
part: 2
tags: [rabbitmq, monitoring, management-api, rabbitmqctl, health-check, queue-depth]
versions: "RabbitMQ 4.4.2 (management plugin); Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Monitoring and operations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md), [08 · Clustering](../08-clustering/basics.en.md) · **Time:** ~2 h

## What this module is about

The order broker is configured, confirmations are on, the nodes are in a cluster. But one day the warehouse complains that invoices arrive an hour late. What happened: consumers fell behind, one of them hung, a queue is growing, or a node ran out of memory? Without looking at the broker there is no way to tell. Monitoring answers two questions: **is the broker healthy** and **do consumers keep up with publishers**.

The module answers:

1. **What to watch first**: which numbers of queues, connections and nodes signal a problem.
2. **What to watch with**: the management HTTP API, the `rabbitmqctl` command line, health checks.
3. **How to tell by the numbers** a slow consumer, a hung one and a missing one.

After the module you will be able to say from a queue's state what is wrong with it and to write a health check for automatic monitoring. The next step is [flow control and performance](../10-performance/basics.en.md).

## How monitoring is organized

An analogy: a car dashboard — speed, revs, temperature. One gauge says little, but their combination shows what is going on. RabbitMQ has several ways to read the gauges: the management plugin serves the numbers over HTTP and shows them in a web interface, `rabbitmqctl` and `rabbitmq-diagnostics` read a node's state from the command line, and the `rabbitmq_prometheus` plugin publishes metrics for Prometheus (set up in the [advanced theory](advanced.en.md)).

```mermaid
flowchart LR
    B[RabbitMQ broker] -->|HTTP :15672| API[API and web UI<br/>management]
    B -->|CLI on the node| CLI[rabbitmqctl<br/>rabbitmq-diagnostics]
    B -->|HTTP :15692| PR[rabbitmq_prometheus]
    API --> H[Health checks<br/>scripts, orchestrator]
    PR --> G[Prometheus and Grafana]
```

## Preparation

A broker with the management plugin (the `rabbitmq:4-management` image: web interface on port 15672) and `pika` as in [module 01](../01-messaging-basics/basics.en.md#preparation) are required. The account `guest`/`guest` is fine only for the lab image ([module 11](../11-security/basics.en.md)). A shared file `monitor_utils.py`:

```python
import base64
import json
import urllib.error
import urllib.request

import pika

AUTH = {"Authorization": "Basic " + base64.b64encode(b"guest:guest").decode()}  # lab image only


def http_get(url):
    """Return (status, body) of an HTTP GET with the lab credentials."""
    try:
        request = urllib.request.Request(url, headers=AUTH)
        with urllib.request.urlopen(request, timeout=10) as response:
            return response.status, response.read().decode()
    except urllib.error.HTTPError as error:
        return error.code, error.read().decode()


def api(path):
    """Call the management HTTP API and parse the JSON answer."""
    return json.loads(http_get("http://localhost:15672/api" + path)[1])


def connect(name):
    """Open a connection that carries a readable name in the management UI."""
    return pika.Connection(pika.ConnectionParameters(
        "localhost", client_properties={"connection_name": name}))
```

- `api` calls the management HTTP API and parses the JSON; `http_get` returns the status code and the body.
- `connect(name)` opens a connection with a readable name: it will appear in the interface and help find the application.
- In an API path the vhost `/` is written as `%2F` (URL encoding).

The experiments need a queue that has something to show. `stuck_consumer.py` publishes ten messages to the queue `mon` and starts a consumer with `prefetch_count=3` that takes three messages and never acknowledges them. Run it in a separate terminal and leave it running (stop with `Ctrl+C`), and run the examples below in another one.

```python
import time

from monitor_utils import connect

connection = connect("monitor-demo")
channel = connection.channel()
channel.queue_declare("mon", durable=True)
channel.queue_purge("mon")
for i in range(10):
    channel.basic_publish("", "mon", f"m{i}".encode())

worker = connection.channel()  # takes 3 messages and never acknowledges them
worker.basic_qos(prefetch_count=3)
worker.basic_consume("mon", lambda *args: None)
print("holding the consumer open; press Ctrl+C to stop")
while True:
    time.sleep(1)
```

Wait a few seconds: statistics in management refresh with a delay, and API numbers do not instantly match what you just did.

## What to watch first

| What | Why |
|---|---|
| queue depth (`messages_ready`) | is work piling up |
| unacknowledged (`messages_unacknowledged`) | how many messages are "in work" and whether a consumer hung |
| consumers (`consumers`) | whether anyone reads the queue at all |
| connections and channels | leaks, who is connected |
| alarms | memory and disk of the node |

The first two rows add up to the total depth: `messages = messages_ready + messages_unacknowledged`.

The number itself is not what worries; its dynamics is. A zero depth is normal for a fast consumer; a thousand messages that did not change within an hour may be ordinary accumulation before batch processing; and a hundred that grows every minute means consumers cannot keep up. That is why the numbers are kept over time (graphs, history) and compared with the usual level, not with a "magic" threshold.

## The management HTTP API

The management plugin gives a web interface on port 15672 and an HTTP API at the same address. `api_queue.py`:

```python
from monitor_utils import api

queue = api("/queues/%2F/mon")  # %2F is the default virtual host "/"
print({key: queue.get(key) for key in
       ("messages", "messages_ready", "messages_unacknowledged", "consumers", "state", "type")})

totals = api("/vhosts/%2F")
print("vhost totals:", {key: totals[key] for key in ("messages", "messages_ready", "messages_unacknowledged")})
```

```text
{'messages': 10, 'messages_ready': 7, 'messages_unacknowledged': 3, 'consumers': 1, 'state': 'running', 'type': 'classic'}
vhost totals: {'messages': 10, 'messages_ready': 7, 'messages_unacknowledged': 3}
```

Walk-through:

- The queue holds 10 messages: 7 are ready for delivery and 3 are at a consumer that has not acknowledged them (`messages_ready + messages_unacknowledged`).
- `consumers: 1` — the queue is being read; `state: running` — the queue works.
- The same numbers at the vhost level are the sum over all queues. In the queue's `message_stats` there are counters and rates (`ack`, `deliver_get`, `publish` and others).

## Connections, channels, consumers

`api_clients.py`:

```python
from monitor_utils import api

print("connections:", [c["client_properties"].get("connection_name") for c in api("/connections")])
print("channels:", sorted((c["number"], c["prefetch_count"], c["messages_unacknowledged"])
                          for c in api("/channels")))
print("consumers:", [(c["queue"]["name"], c["prefetch_count"], c["ack_required"])
                     for c in api("/consumers")])
```

```text
connections: ['monitor-demo']
channels: [(1, 0, 0), (2, 3, 3)]
consumers: [('mon', 3, True)]
```

- The connection was found by the name `monitor-demo` that was set: with readable names you can see which application is connected.
- There are two channels: the first (number 1) with no prefetch and nothing unacknowledged, the second (number 2) with `prefetch_count` 3 and three unacknowledged messages: the consumer holds three messages.
- The only consumer is on the queue `mon`, prefetch 3, `ack_required=True`.

## The command line

The same information without HTTP comes from `rabbitmqctl` and `rabbitmq-diagnostics` inside the container:

```bash
docker exec learn-rabbit rabbitmqctl list_queues name messages_ready messages_unacknowledged consumers
docker exec learn-rabbit rabbitmq-diagnostics check_running
docker exec learn-rabbit rabbitmqctl list_consumers
```

```text
name	messages_ready	messages_unacknowledged	consumers
mon	7	3	1
RabbitMQ on node rabbit@learn-rabbit is fully booted and running
queue_name	channel_pid	consumer_tag	ack_required	prefetch_count	active	arguments
mon	<rabbit@learn-rabbit.1798036980.7483.0>	ctag2.2b802085a36a476aa5ce0ce988663d82	true	3	true	[]
```

`list_queues` shows the same depth (7 and 3), and `check_running` reports that the node is fully booted. For connections and channels there are `list_connections` and `list_channels`. Values like `<rabbit@learn-rabbit.…>` and `ctag…` will differ on your machine. The CLI is handy on the server itself when the HTTP API is unavailable.

## Health check

Automatic monitoring needs a simple answer: "fine or not". `health.py`:

```python
import json

from monitor_utils import http_get

status, body = http_get("http://localhost:15672/api/health/checks/alarms")
print("health check:", status, json.loads(body)["status"])
```

```text
health check: 200 ok
```

`GET /api/health/checks/alarms` answers `200` and `ok` while the nodes have no alarms about low memory or disk; on an alarm it returns code 503 ([advanced theory](advanced.en.md#memory-and-disk-alarms)). Orchestrators and monitoring systems use this check: a status code is easier to parse than JSON.

## What to do when a queue grows

From a queue's depth three typical situations can be told apart.

| What you see | Diagnosis | What to do |
|---|---|---|
| `consumers: 0`, `messages_ready` grows | there are no consumers | start or restart consumers, check connections |
| `messages_ready` grows, `messages_unacknowledged` at the prefetch level | consumers work but cannot keep up | add consumers, speed up processing |
| `messages_unacknowledged` does not decrease, no acknowledgements | a consumer hung | find and restart the stuck one ([module 03](../03-queues-and-delivery/basics.en.md#ack-nack-reject)) |

`growing.py` reproduces the second situation: the publisher sends about 50 messages per second and the consumer with `prefetch_count=5` handles about 10.

```python
import threading
import time

from monitor_utils import api, connect

publisher = connect("shop-publisher")
pub_channel = publisher.channel()
pub_channel.queue_declare("growing", durable=True)
pub_channel.queue_purge("growing")

consumer = connect("slow-consumer")
con_channel = consumer.channel()
con_channel.basic_qos(prefetch_count=5)


def on_message(ch, method, properties, body):
    time.sleep(0.1)  # about 10 messages per second
    ch.basic_ack(method.delivery_tag)


con_channel.basic_consume("growing", on_message)

for second in range(1, 21):  # about 50 messages per second
    for _ in range(50):
        pub_channel.basic_publish("", "growing", b"order")
    time.sleep(1)
    if second in (10, 20):  # read while the load is still running
        queue = api("/queues/%2F/growing")
        print(f"after {second:>2} s: ready={queue['messages_ready']:>4}, "
              f"unacked={queue['messages_unacknowledged']}, consumers={queue['consumers']}")

pub_channel.queue_delete("growing")
publisher.close()
consumer.close()
```

```text
after 10 s: ready= 196, unacked=5, consumers=1
after 20 s: ready= 696, unacked=5, consumers=1
```

In 10 seconds the queue grew by 500 messages, the unacknowledged count stays at what the prefetch (5) allows, the consumer is in place (`consumers=1`): the consumer lacks speed and needs help. The numbers lag reality by a few seconds because of the statistics delay, but the trend is visible. With no consumers it would be `consumers=0`, and if a consumer hung, `unacked` would stand still while no acknowledgements arrive.

## When to use

| Task | What to look with |
|---|---|
| Look at the state, investigate by hand | the management web interface |
| A script or an automatic check | the HTTP API or `health/checks` |
| Access only to the server, HTTP closed | `rabbitmqctl`, `rabbitmq-diagnostics` |
| Graphs, history, alerts | Prometheus + Grafana ([advanced theory](advanced.en.md)) |
| A node check by an orchestrator (Kubernetes) | `rabbitmq-diagnostics check_running` and similar |

| Criterion | RabbitMQ: queue depth | [Kafka](../../../kafka/modules/09-monitoring/basics.en.md): lag | An HTTP service: request queue |
|---|---|---|---|
| What shows the backlog | `messages_ready` | lag = log end − group position | the thread pool queue length |
| How much is in work | `messages_unacknowledged` | none (the position moves on acknowledgement) | active requests |
| Source | management API, CLI, Prometheus | `kafka-consumer-groups`, JMX | application metrics |
| Alarm | growth of `messages_ready` | growth of lag | growth of response latency |

## Try it yourself

<details>
<summary>1. Stop <code>stuck_consumer.py</code> and run <code>api_queue.py</code> right away. What happens to the unacknowledged messages?</summary>

The broker returns the three unacknowledged messages to the queue: after a few seconds (when the statistics refresh) you will see `messages_ready: 10`, `messages_unacknowledged: 0`, `consumers: 0` (verified in a run). This is the same logic as in [module 03](../03-queues-and-delivery/basics.en.md): unacknowledged messages return when the connection drops.

</details>

<details>
<summary>2. Open a connection without passing <code>connection_name</code>. What does <code>api_clients.py</code> show?</summary>

`None` instead of a name (verified: the list was `['None', 'monitor-demo']`): `client_properties` without `connection_name` has no such field, and the application has to be found by address and port. Named connections avoid that.

</details>

<details>
<summary>3. When does <code>health.py</code> return something other than <code>200</code>?</summary>

When an alarm fires on a node: memory exceeded its threshold or free disk space fell below the allowed level. At that moment the broker blocks publishers and the check answers `503` ([advanced theory](advanced.en.md#memory-and-disk-alarms)).

</details>

## Beginner mistakes

- ❌ Looking only at `messages` → ✅ `messages_ready` and `messages_unacknowledged` separately.
- ❌ Not naming connections → ✅ `connection_name` in `client_properties`.
- ❌ Treating API numbers as instant → ✅ the statistics refresh with a delay.
- ❌ Leaving `guest`/`guest` → ✅ a separate user with minimal rights ([module 11](../11-security/basics.en.md)).
- ❌ Monitoring only queues → ✅ nodes too: memory, disk, alarms.
- ❌ Polling the API too often → ✅ an interval within the statistics refresh period.

## Summary

- First to watch: queue depth (`messages_ready`), unacknowledged messages, the number of consumers, alarms.
- These numbers come from the management HTTP API, the `rabbitmqctl` command line and Prometheus metrics.
- The combination of numbers tells apart no consumers, a slow consumer and a hung one.
- The `health/checks/alarms` check gives automation a simple "fine or not".
- Management statistics lag by a few seconds; connections need readable names.

**Next:** monitoring showed that a queue grows and the consumer cannot keep up. What to do to make the broker and applications faster and steadier under load — [module 10 · Flow control and performance](../10-performance/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — Prometheus, alarms
- Before: [08 · Clustering](../08-clustering/basics.en.md), [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md)
- Next module: [10 · Flow control and performance](../10-performance/basics.en.md)
- Analogue: [Kafka: monitoring](../../../kafka/modules/09-monitoring/basics.en.md), [observability](../../../observability/overview.en.md)

## Sources

- [Management Plugin](https://www.rabbitmq.com/docs/management)
- [Monitoring](https://www.rabbitmq.com/docs/monitoring)
- [rabbitmqctl](https://www.rabbitmq.com/docs/man/rabbitmqctl.8)
