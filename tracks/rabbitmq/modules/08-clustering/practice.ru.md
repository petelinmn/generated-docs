---
title: "Практикум: Кластеризация и высокая доступность"
lang: ru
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

# Практикум: Кластеризация и высокая доступность

🌐 **Русский** · [English](practice.en.md)

Кластер из трёх узлов, отказ узла и потеря большинства. Нужен Docker Compose. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker с Compose и Python 3.12+. Брокеры запускаются из `compose.yaml`, созданного ниже.

```bash
mkdir rmq-practice && cd rmq-practice   # папка для файлов практикума
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install "pika==1.5.*"
export MSYS_NO_PATHCONV=1               # Git Bash на Windows: не переписывать пути внутри контейнеров
```

## Часть 1. Подготовка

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

**Проверка:** Три отдельных узла запущены.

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

## Часть 2. Что такое кластер на деле

```bash
docker exec rmq2 rabbitmqctl join_cluster rabbit@rmq1
docker exec rmq3 rabbitmqctl join_cluster rabbit@rmq1
```

```text
Clustering node rabbit@rmq2 with rabbit@rmq1
Clustering node rabbit@rmq3 with rabbit@rmq1
```

**Проверка:** Узлы 2 и 3 вошли в кластер.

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

**Проверка:** Все три узла в списке.

## Часть 3. Где живёт очередь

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

**Проверка:** У quorum-очереди три участника, у classic — один.

## Часть 4. Отказ узла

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

**Проверка:** Classic-очередь недоступна без своего узла, quorum продолжает работать.

## Часть 5. Большинство и кворум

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

**Проверка:** Без большинства публикация не подтверждается.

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

**Проверка:** Кластер и его тома удалены.

## Убрать за собой

```bash
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Кластеризация и высокая доступность](overview.ru.md)
