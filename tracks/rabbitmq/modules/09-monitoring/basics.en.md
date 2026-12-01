---
title: "Monitoring and operations: basics"
lang: en
track: rabbitmq
kind: module
doc: basics
slug: 09-monitoring
part: 2
tags: [rabbitmq, monitoring, management-api, rabbitmqctl, queue-depth, unacked-messages]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-01
---

# Monitoring and operations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md), [08 · Clustering](../08-clustering/basics.en.md) · **Time:** ~1.5 h

## How the code was verified

One RabbitMQ 4.4.1 node in Docker (`rabbitmq:4-management`, container name `rabbit`, ports 5672, 15672 and 15692) and pika 1.5.0; the outputs are copied from the runs. The `guest`/`guest` user is for the teaching image only. The common setup: helpers and an experiment where 10 messages are published to the queue `mon` and a consumer with `prefetch_count=3` took three without acknowledging:

```python
import base64, json, subprocess, time, urllib.error, urllib.request
import pika

CONTAINER = "rabbit"
AUTH = {"Authorization": "Basic " + base64.b64encode(b"guest:guest").decode()}

def get(url):                                    # (status, body) of an HTTP GET
    try:
        with urllib.request.urlopen(urllib.request.Request(url, headers=AUTH), timeout=10) as r:
            return r.status, r.read().decode()
    except urllib.error.HTTPError as e:
        return e.code, e.read().decode()

def api(path):                                   # management HTTP API
    return json.loads(get("http://localhost:15672/api" + path)[1])

def sh(*cmd):                                    # run a command inside the container
    r = subprocess.run(["docker", "exec", CONTAINER, *cmd], capture_output=True, text=True)
    return r.stdout.strip()

conn = pika.Connection(pika.ConnectionParameters(
    "localhost", client_properties={"connection_name": "monitor-demo"}))
ch = conn.channel()
ch.queue_declare("mon", durable=True)
ch.queue_purge("mon")
for i in range(10):
    ch.basic_publish("", "mon", f"m{i}".encode())

worker = conn.channel()                          # takes 3 messages and never acks them
worker.basic_qos(prefetch_count=3)
worker.basic_consume("mon", lambda *a: None)
time.sleep(7)                                    # management statistics lag behind
```

## What to watch first

| What | Why |
|---|---|
| queue depth (`messages_ready`) | whether work is piling up |
| unacknowledged (`messages_unacknowledged`) | how many messages are "in progress" and whether a consumer is stuck |
| consumers (`consumers`) | whether anyone reads the queue at all |
| connections and channels | leaks, who is connected |
| alarms | memory and disk |

## The management HTTP API

The management plugin gives a web UI on port 15672 and an HTTP API at the same address:

```python
q = api("/queues/%2F/mon")        # %2F is the default vhost "/"
print({k: q.get(k) for k in ("messages", "messages_ready", "messages_unacknowledged", "consumers", "state", "type")})
```

```text
{'messages': 10, 'messages_ready': 7, 'messages_unacknowledged': 3, 'consumers': 1, 'state': 'running', 'type': 'classic'}
```

`messages = messages_ready + messages_unacknowledged`: 7 ready plus 3 held by the consumer. The same numbers at vhost level:

```python
totals = api("/vhosts/%2F")
print("vhost totals:", {k: totals[k] for k in ("messages", "messages_ready", "messages_unacknowledged")})
```

```text
vhost totals: {'messages': 10, 'messages_ready': 7, 'messages_unacknowledged': 3}
```

A queue's `message_stats` holds counters and rates (`ack`, `deliver`, `deliver_get`, `get` …).

> Management statistics are updated with a delay: in the experiment we had to wait a few seconds before reading. Do not compare API numbers with numbers you just obtained another way.

## Connections, channels, consumers

```python
print("connections:", [c["client_properties"].get("connection_name") for c in api("/connections")])
print("channels:", sorted((c["number"], c["prefetch_count"], c["messages_unacknowledged"]) for c in api("/channels")))
print("consumers:", [(c["queue"]["name"], c["prefetch_count"], c["ack_required"]) for c in api("/consumers")])
```

```text
connections: ['monitor-demo']
channels: [(1, 0, 0), (2, 3, 3)]
consumers: [('mon', 3, True)]
```

- A connection can carry a readable name (`client_properties={"connection_name": "monitor-demo"}`): it makes the application easy to find.
- A channel shows `prefetch_count` (3) and the unacknowledged count (3): the consumer holds three messages.
- The consumer is on queue `mon`, prefetch 3, `ack_required=True`.

## The command line

```text
$ rabbitmqctl list_queues name messages_ready messages_unacknowledged consumers
name  messages_ready  messages_unacknowledged  consumers
mon   7               3                        1

$ rabbitmq-diagnostics check_running
RabbitMQ on node rabbit@4ff649c7c4dc is fully booted and running
```

`rabbitmqctl list_queues` and `list_connections`/`list_channels`/`list_consumers` work without HTTP; `rabbitmq-diagnostics` checks the node's state.

## Health check

```python
status, body = get("http://localhost:15672/api/health/checks/alarms")
print("healthcheck:", status, json.loads(body)["status"])
```

```text
healthcheck: 200 ok
```

`GET /api/health/checks/alarms` returned `ok` with no alarms; during an alarm it answers with code 503 ([advanced theory](advanced.en.md#memory-and-disk-alarms)).

## Common beginner mistakes

- ❌ Looking only at `messages` → ✅ `messages_ready` and `messages_unacknowledged` separately.
- ❌ Leaving connections unnamed → ✅ `connection_name` in `client_properties`.
- ❌ Treating API numbers as instantaneous → ✅ statistics update with a delay.
- ❌ Leaving `guest`/`guest` → ✅ a separate user with minimal permissions ([module 11](../11-security/overview.en.md)).
- ❌ Monitoring only queues → ✅ nodes too: memory, disk, alarms.

## Related materials

- Next: [advanced theory](advanced.en.md) — Prometheus, alarms
- Before: [08 · Clustering](../08-clustering/basics.en.md), [03 · Queues and delivery](../03-queues-and-delivery/basics.en.md)
- Next module: [10 · Flow control and performance](../10-performance/overview.en.md)

## Sources

- [Management Plugin](https://www.rabbitmq.com/docs/management)
- [Monitoring](https://www.rabbitmq.com/docs/monitoring)
- [rabbitmqctl](https://www.rabbitmq.com/docs/man/rabbitmqctl.8)
