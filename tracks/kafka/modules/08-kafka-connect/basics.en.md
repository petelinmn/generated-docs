---
title: "Kafka Connect: basic level"
lang: en
track: kafka
kind: module
doc: basics
slug: 08-kafka-connect
part: 2
tags: [kafka-connect, connector, source-connector, sink-connector, rest-api, distributed-mode]
versions: "Apache Kafka 4.3.1 (Kafka Connect, distributed mode); Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Kafka Connect: basic level

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [01 · Kafka basics](../01-kafka-basics/basics.en.md), [07 · Replication and availability](../07-replication-and-availability/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The shop's orders reach Kafka from an application that writes a producer ([module 02](../02-producers/basics.en.md)). But some data does not originate in the application: lines in a log file, rows in a database, exports from a partner. They also need to be loaded into Kafka, and data from topics must go back out to storage or files. Writing a producer or consumer for every such link takes long, and each one has to learn retries, position tracking and failure handling all over again.

This module answers:

1. **What is Kafka Connect**, and why is it better than custom integration code?
2. **How are sources and sinks organized**, and what is a connector made of?
3. **How do you start, inspect, pause and delete a connector** through the REST API?

The three-broker cluster comes from [module 07](../07-replication-and-availability/basics.en.md#preparation). After this module you can move the lines of a file into a topic and back and manage connectors.

## What Kafka Connect is

**Kafka Connect** is part of Apache Kafka: a ready-made runtime for moving data between Kafka and external systems without writing code. The work is done by **connectors** — pluggable modules for a particular system: a database, object storage, a search engine, files.

An analogy: sockets and adapters. Kafka is a common bus, and a connector is an adapter for a specific device. The producer from module 02 is a wire you solder yourself for each device; a connector is a ready-made plug.

Connectors come in two kinds:

| Kind | Direction | Example |
|---|---|---|
| **Source** | external system → Kafka | `FileStreamSourceConnector`: lines of a file → topic records |
| **Sink** | Kafka → external system | `FileStreamSinkConnector`: topic records → lines of a file |

```mermaid
flowchart LR
    F1[(Orders file)] -->|source| C1[Connect worker]
    C1 --> T[Topic orders-raw]
    T --> C2[Connect worker]
    C2 -->|sink| F2[(File copy)]
    C1 -. state .-> I[(Internal topics<br/>connect-offsets, -configs, -status)]
    C2 -. state .-> I
```

What Connect consists of:

- A **worker** is a Connect process. It accepts commands over REST and runs connectors.
- A **connector** is the configuration of a transfer: "which file to read, which topic to write to".
- A **task** is a unit of a connector's work. A connector is split into tasks that run in parallel; `tasks.max` limits their number.
- A **converter** turns Connect data into the bytes of a Kafka record and back (like the serializer from [module 06](../06-schemas-and-serialization/basics.en.md)).
- In **distributed** mode workers form a group: they share tasks and keep configurations, positions and statuses **in Kafka topics** (`connect-configs`, `connect-offsets`, `connect-status`). That is why a worker without its own state can be replaced, and when it fails its tasks move to another worker.

## Preparation

A three-broker cluster is needed: the file `compose.yaml` from [module 07](../07-replication-and-availability/basics.en.md#preparation) and `cluster.py` from the same place, in the same folder. Add the worker settings file `worker.properties`:

```properties
bootstrap.servers=kafka1:19092,kafka2:19092,kafka3:19092
group.id=connect-cluster
key.converter=org.apache.kafka.connect.json.JsonConverter
value.converter=org.apache.kafka.connect.json.JsonConverter
key.converter.schemas.enable=false
value.converter.schemas.enable=false
offset.storage.topic=connect-offsets
config.storage.topic=connect-configs
status.storage.topic=connect-status
offset.storage.replication.factor=3
config.storage.replication.factor=3
status.storage.replication.factor=3
plugin.path=/tmp/plugins
rest.port=8083
```

- `group.id` — the worker group; workers with the same `group.id` form one Connect cluster.
- `JsonConverter` without schemas: values are written as JSON.
- The three `*.storage.topic` topics keep the state; RF=3 survives a broker failure ([module 07](../07-replication-and-availability/basics.en.md#acks-and-mininsyncreplicas)).
- `plugin.path` — the folder with connectors.

And `connect.yaml` — an additional service for the cluster:

```yaml
services:
  connect:
    image: apache/kafka:4.3.1
    container_name: connect
    ports: ["8083:8083"]
    volumes:
      - ./worker.properties:/etc/worker.properties:ro
    depends_on: [kafka1, kafka2, kafka3]
    command:
      - sh
      - -c
      - mkdir -p /tmp/plugins && cp /opt/kafka/libs/connect-file-*.jar /tmp/plugins/ && exec /opt/kafka/bin/connect-distributed.sh /etc/worker.properties
```

The command copies the teaching file connectors shipped with Kafka into `plugin.path` and starts the worker. Start it:

```bash
docker compose -f compose.yaml -f connect.yaml up -d
```

After half a minute the worker answers REST requests. The helpers for the experiments, file `connect_utils.py`:

```python
import json
import subprocess
import time
import urllib.error
import urllib.request

from confluent_kafka import Consumer, TopicPartition

from cluster import BOOTSTRAP

CONNECT = "http://localhost:8083"


def rest(method, path, body=None):
    """Call the Connect REST API; return (HTTP status, parsed JSON or None)."""
    data = json.dumps(body).encode() if body is not None else None
    request = urllib.request.Request(CONNECT + path, data=data, method=method,
                                     headers={"Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(request) as response:
            text = response.read().decode()
            return response.status, (json.loads(text) if text else None)
    except urllib.error.HTTPError as e:
        return e.code, json.loads(e.read().decode())


def sh(command):
    """Run a shell command inside the connect container and return its output."""
    result = subprocess.run(["docker", "exec", "connect", "sh", "-c", command],
                            capture_output=True, text=True, check=True)
    return result.stdout


def wait_running(name, timeout=30):
    """Wait until the connector and all its tasks are RUNNING."""
    deadline = time.time() + timeout
    while time.time() < deadline:
        code, status = rest("GET", f"/connectors/{name}/status")
        if code == 200 and status["connector"]["state"] == "RUNNING" and status["tasks"] \
                and all(t["state"] == "RUNNING" for t in status["tasks"]):
            return status
        time.sleep(0.5)
    raise TimeoutError(name)


def read(topic, expected, timeout=20):
    """Read the topic from the beginning until `expected` records are seen."""
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": f"reader-{time.time()}",
                         "auto.offset.reset": "earliest"})
    consumer.assign([TopicPartition(topic, 0, 0)])
    values = []
    deadline = time.time() + timeout
    while len(values) < expected and time.time() < deadline:
        msg = consumer.poll(0.5)
        if msg is not None and msg.error() is None:
            values.append(msg.value().decode())
    consumer.close()
    return values
```

- `rest` calls the REST API and returns the response code and JSON.
- `sh` runs a command inside the `connect` container (it holds the files the connector reads and writes).
- `wait_running` waits until the connector and its tasks reach the `RUNNING` state.
- `read` reads a topic from the beginning.

## The REST API

The worker is managed over HTTP on port 8083. The main requests:

| Request | What it does |
|---|---|
| `GET /` | worker version and cluster id |
| `GET /connector-plugins` | available connector classes |
| `POST /connectors` | create a connector |
| `GET /connectors` | list connectors |
| `GET /connectors/<name>/status` | state of the connector and its tasks |
| `PUT /connectors/<name>/pause`, `/resume` | pause and continue |
| `DELETE /connectors/<name>` | delete a connector |

Checking the worker and plugins:

```bash
curl -s localhost:8083/
curl -s localhost:8083/connector-plugins
```

```text
{"version":"4.3.1","commit":"26b251a451ce941d","kafka_cluster_id":"MkU3OEVBNTcwNTJENDM2Qk"}
[{"class":"org.apache.kafka.connect.file.FileStreamSinkConnector","type":"sink","version":"4.3.1"},{"class":"org.apache.kafka.connect.file.FileStreamSourceConnector","type":"source","version":"4.3.1"},{"class":"org.apache.kafka.connect.mirror.MirrorCheckpointConnector","type":"source","version":"4.3.1"},...]
```

`kafka_cluster_id` equals the cluster's `CLUSTER_ID`: the worker is connected to it. Among the plugins are two file connectors and three `Mirror*` connectors (replication between clusters, built into Kafka). The file connectors are **teaching examples shipped with Kafka**, not a solution for production data (per the documentation): for databases and storage, specialized connectors are used.

## A source: a file → a topic

The source reads the file `/tmp/orders.txt` inside the `connect` container and writes each line to the topic `orders-raw`. The file holds orders as lines "number customer amount".

`source.py`:

```python
from cluster import fresh_topic
from connect_utils import read, rest, sh, wait_running

fresh_topic("orders-raw", partitions=1)
sh("printf 'order-1 alice 30\\norder-2 boris 12\\n' > /tmp/orders.txt")

code, created = rest("POST", "/connectors", {"name": "orders-source", "config": {
    "connector.class": "org.apache.kafka.connect.file.FileStreamSourceConnector",
    "tasks.max": "1",
    "file": "/tmp/orders.txt",
    "topic": "orders-raw",
}})
print("create:", code, created["name"], created["type"])
print("status:", wait_running("orders-source"))
print("topic:", read("orders-raw", 2))

sh("echo 'order-3 erin 7' >> /tmp/orders.txt")
print("after append:", read("orders-raw", 3))
```

```text
create: 201 orders-source source
status: {'name': 'orders-source', 'connector': {'state': 'RUNNING', 'worker_id': '172.20.0.5:8083', 'version': '4.3.1'}, 'tasks': [{'id': 0, 'state': 'RUNNING', 'worker_id': '172.20.0.5:8083', 'version': '4.3.1'}], 'type': 'source'}
topic: ['"order-1 alice 30"', '"order-2 boris 12"']
after append: ['"order-1 alice 30"', '"order-2 boris 12"', '"order-3 erin 7"']
```

Walkthrough:

- `create: 201` — the connector was created. The configuration holds the connector class, `tasks.max`, the file and the topic. For a source the parameter is called `topic`.
- In `status` both the connector and its task (`id: 0`) are `RUNNING`; `worker_id` is the worker that runs them.
- The topic has two records: the lines of the file. Values in quotes are JSON strings: `JsonConverter` writes a string as JSON.
- After the line `order-3 erin 7` was appended to the file, it showed up in the topic by itself: the source keeps watching the file, and the position stored in `connect-offsets` guarantees that old lines are not read again (the first two stayed single copies).

## A sink: a topic → a file

The sink reads the topic and writes the values to a file.

`sink.py`:

```python
import time

from connect_utils import rest, sh, wait_running

code, created = rest("POST", "/connectors", {"name": "orders-sink", "config": {
    "connector.class": "org.apache.kafka.connect.file.FileStreamSinkConnector",
    "tasks.max": "1",
    "file": "/tmp/orders-copy.txt",
    "topics": "orders-raw",
}})
print("create:", code, created["name"], created["type"])
wait_running("orders-sink")
time.sleep(3)
print("sink file:", sh("cat /tmp/orders-copy.txt").splitlines())
```

```text
create: 201 orders-sink sink
sink file: ['order-1 alice 30', 'order-2 boris 12', 'order-3 erin 7']
```

The copy file holds all three lines, already without quotes: the sink turned JSON strings back into text. For a sink the parameter is called `topics` (a comma-separated list of topics), for a source `topic` (one topic). Internally the sink works as an ordinary consumer in the group `connect-orders-sink`, so it reads the topic at its own pace and remembers its position.

## Managing connectors

`manage.py`:

```python
import time

from connect_utils import read, rest, sh

print("list:", rest("GET", "/connectors")[1])

print("pause:", rest("PUT", "/connectors/orders-sink/pause")[0])
time.sleep(2)
print("state:", rest("GET", "/connectors/orders-sink/status")[1]["connector"]["state"])
sh("echo 'order-4 alice 5' >> /tmp/orders.txt")
time.sleep(3)
print("file while paused:", sh("wc -l < /tmp/orders-copy.txt").strip(), "lines")
print("resume:", rest("PUT", "/connectors/orders-sink/resume")[0])
time.sleep(3)
print("file after resume:", sh("wc -l < /tmp/orders-copy.txt").strip(), "lines")

code, error = rest("POST", "/connectors", {"name": "bad", "config": {"connector.class": "no.such.Connector"}})
print("bad class:", code, error["message"][:90])

print("delete:", rest("DELETE", "/connectors/orders-source")[0])
print("list after delete:", rest("GET", "/connectors")[1])
print("topic still has:", len(read("orders-raw", 4)), "records")
```

```text
list: ['orders-sink', 'orders-source']
pause: 202
state: PAUSED
file while paused: 3 lines
resume: 202
file after resume: 4 lines
bad class: 400 Failed to find any class that implements Connector and which name matches no.such.Connecto
delete: 204
list after delete: ['orders-sink']
topic still has: 4 records
```

- `pause` and `resume` return `202` (accepted for execution); in the `PAUSED` state the sink stopped writing (the file kept 3 lines although the topic already had 4), and after `resume` it wrote the missing one — **nothing was lost**.
- A wrong connector class is rejected at once with code `400` and a clear message; the connector is not created.
- `delete` returns `204`; the connector disappears from the list, while the **topic with the data stays** (4 records): the transfer configuration is deleted, not its result.

## When to use

| Scenario | Is Connect suitable |
|---|---|
| Load database tables or changes from them into Kafka | yes: ready-made database connectors |
| Export topics to object storage, a search index, a data warehouse | yes: sink connectors |
| Move data between Kafka clusters | yes: the built-in `Mirror*` |
| Business logic over each record (validation, enrichment) | no: write a consumer or [stream processing](../12-stream-processing/overview.en.md) |
| The needed system has no connector and the transfer is nontrivial | no: write your own producer or consumer (or your own connector if many need the system) |

| Criterion | Kafka Connect | Custom producer/consumer | General-purpose ETL systems |
|---|---|---|---|
| Code | configuration, no code | you write and maintain it | configuration, often visual |
| Position, retries, failures | built in | you implement them | their own mechanisms |
| Scaling | tasks and workers | on your own | depends on the system |
| Logic flexibility | limited (simple transformations) | any | medium |
| Tie to Kafka | yes, part of Kafka | yes | not required |

## Try it yourself

<details>
<summary>1. Create the connector <code>orders-source</code> again with <code>tasks.max=3</code>: how many tasks will there be, and are records in the topic duplicated?</summary>

There is one task (`tasks: 1`): the source reads a single file, there is nothing to split, and `tasks.max` is only an upper limit. The topic still has 4 records, no duplicates: the read position is stored in `connect-offsets` under the connector's name, and the new configuration is applied over the old one (`PUT /connectors/<name>/config` returned `201`).

</details>

<details>
<summary>2. What remains after a connector's <code>DELETE</code>: the topic, the file, the position?</summary>

The topic and the files remain. Data is removed only by hand. The saved position is picked up when a connector with the same name is created again (see answer 1).

</details>

<details>
<summary>3. What happens if a connector with a nonexistent class is created?</summary>

The worker returns `400` with the message "Failed to find any class that implements Connector…", and the connector is not created. The list of available classes is `GET /connector-plugins`.

</details>

## Common beginner mistakes

- ❌ Writing code for a simple integration → ✅ first check whether a ready-made connector exists.
- ❌ Using `FileStream*` in production → ✅ they are teaching examples; for files and databases use specialized connectors.
- ❌ Mixing up `topic` of a source and `topics` of a sink → ✅ different parameters.
- ❌ Not watching the state → ✅ `GET /connectors/<name>/status`: a connector may exist while its task has failed (`FAILED`).
- ❌ A single worker and RF=1 for internal topics in production → ✅ several workers and RF=3.
- ❌ Expecting that deleting a connector deletes the topic → ✅ the topic stays.

## Summary

- Kafka Connect moves data between Kafka and external systems using connectors, without integration code.
- A source writes data into Kafka (parameter `topic`), a sink reads from Kafka (parameter `topics`).
- A connector is split into tasks; workers in distributed mode share tasks and keep state in the `connect-*` topics.
- The position is kept: after a pause, a restart or re-creation of a connector records are neither lost nor read again.
- Management goes through the REST API: create, check state, pause, delete.
- The file connectors are for teaching; in production use connectors for your own system.

**Next:** the transfer works, but how do you know it (and the whole system) is healthy: is there lag, failed tasks, overloaded brokers? The answer is in [module 09 · Monitoring and operations](../09-monitoring/overview.en.md). The connector lifecycle, transformations and configuration validation are in the [advanced theory](advanced.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — lifecycle, transformations, configuration validation
- Earlier: [07 · Replication and availability](../07-replication-and-availability/basics.en.md), [06 · Schemas and serialization](../06-schemas-and-serialization/basics.en.md)
- Next module: [09 · Monitoring and operations](../09-monitoring/overview.en.md)

## Sources

- [Apache Kafka: Kafka Connect](https://kafka.apache.org/documentation/#connect)
- [Apache Kafka: Connect REST API](https://kafka.apache.org/documentation/#connect_rest)
- [Apache Kafka: Connect configs](https://kafka.apache.org/documentation/#connectconfigs)
