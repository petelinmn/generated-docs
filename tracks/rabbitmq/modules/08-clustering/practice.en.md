---
title: "Practicum: Clustering and high availability"
lang: en
track: rabbitmq
kind: module
doc: practice
slug: 08-clustering
part: 2
tags: [rabbitmq, cluster, high-availability, quorum, maintenance-mode, node-failure]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Practicum: Clustering and high availability

🌐 [Русский](practice.ru.md) · **English**

A three-node cluster, a node failure and losing the majority. Docker Compose is needed. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker with Compose and Python 3.12+ are needed. The brokers start from the `compose.yaml` created below.

```bash
mkdir rmq-practice && cd rmq-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install "pika==1.5.*"
export MSYS_NO_PATHCONV=1               # Git Bash on Windows: do not rewrite paths inside containers
```

## Part 1. Preparation

```bash
cat > compose.yaml <<'EOF'
services:
  rmq1:
    image: rabbitmq:4-management
    user: rabbitmq
    container_name: rmq1
    hostname: rmq1
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie   # all nodes of a cluster must share it
      RABBITMQ_NODENAME: rabbit@rmq1
    ports: ["5681:5672"]
  rmq2:
    image: rabbitmq:4-management
    user: rabbitmq
    container_name: rmq2
    hostname: rmq2
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie
      RABBITMQ_NODENAME: rabbit@rmq2
    ports: ["5682:5672"]
  rmq3:
    image: rabbitmq:4-management
    user: rabbitmq
    container_name: rmq3
    hostname: rmq3
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie
      RABBITMQ_NODENAME: rabbit@rmq3
    ports: ["5683:5672"]
EOF
```

```bash
docker compose -p learn-cluster up -d
until docker exec rmq1 rabbitmq-diagnostics -q check_running > /dev/null 2>&1; do sleep 2; done
until docker exec rmq2 rabbitmq-diagnostics -q check_running > /dev/null 2>&1; do sleep 2; done
until docker exec rmq3 rabbitmq-diagnostics -q check_running > /dev/null 2>&1; do sleep 2; done
echo ready
```

```text
ready
 Network learn-cluster_default  Created
 Container rmq1  Started
 Container rmq3  Started
 Container rmq2  Started
```

**Check:** Three separate nodes are running.

```bash
cat > cluster_utils.py <<'EOF'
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
EOF
```

## Part 2. What a cluster is in practice

```bash
docker exec rmq2 rabbitmqctl join_cluster rabbit@rmq1
docker exec rmq3 rabbitmqctl join_cluster rabbit@rmq1
```

```text
Clustering node rabbit@rmq2 with rabbit@rmq1
Clustering node rabbit@rmq3 with rabbit@rmq1
```

**Check:** Nodes 2 and 3 joined the cluster.

```bash
docker exec rmq1 rabbitmqctl cluster_status
```

```text
Cluster status of node rabbit@rmq1 ...
Basics

Cluster name: rabbit@rmq1
Total CPU cores available cluster-wide: 60

Cluster Tags

(none)

Disk Nodes

rabbit@rmq1
rabbit@rmq2
rabbit@rmq3

Running Nodes

rabbit@rmq1
rabbit@rmq2
rabbit@rmq3

…
```

**Check:** All three nodes are listed.

## Part 3. Where a queue lives

```bash
cat > queues.py <<'EOF'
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
EOF
python queues.py
```

```text
Timeout: 60.0 seconds ...
Listing queues for vhost / ...
name	type	leader	members
cl	classic	rabbit@rmq1	[rabbit@rmq1]
qu	quorum	rabbit@rmq1	[rabbit@rmq1, rabbit@rmq2, rabbit@rmq3]

classic depth seen through rmq2: 1
```

**Check:** The quorum queue has three members, the classic one has one.

## Part 4. A node failure

```bash
cat > node_failure.py <<'EOF'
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
EOF
python node_failure.py
```

```text
classic with rmq1 down: ChannelClosedByBroker (404, "NOT_FOUND - queue 'cl' in vhost '/' process is stopped by supervisor")
quorum depth with rmq1 down: 2
publish to quorum with rmq1 down: ack
consumed from quorum: ['q1', 'q2', 'q3']
```

**Check:** The classic queue is unavailable without its node, the quorum queue keeps working.

## Part 5. Majority and quorum

```bash
cat > majority.py <<'EOF'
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
EOF
python majority.py
```

```text
publish with 1 of 3 nodes: timeout
publish after recovery: ack
classic message back: 1
```

**Check:** Without a majority a publish is not confirmed.

```bash
docker compose -p learn-cluster down -v
```

```text
 Container rmq2  Stopped
 Container rmq2  Removed
 Container rmq1  Stopped
 Container rmq1  Removed
 Container rmq3  Stopped
 Container rmq3  Removed
 Network learn-cluster_default  Removed
```

**Check:** The cluster and its volumes are removed.

## Cleaning up

```bash
deactivate
cd .. && rm -r rmq-practice
```

## Related materials

- [Clustering and high availability](overview.en.md)
