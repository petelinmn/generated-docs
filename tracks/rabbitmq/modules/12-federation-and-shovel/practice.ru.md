---
title: "Практикум: Federation и Shovel"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, upstream, multi-datacenter]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Federation и Shovel

🌐 **Русский** · [English](practice.en.md)

Два независимых брокера, shovel и federation. Нужен Docker Compose. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
# Two independent brokers (NOT a cluster) with the shovel and federation plugins enabled
x-broker: &broker
  image: rabbitmq:4-management
  user: rabbitmq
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
EOF
```

```bash
docker compose -p learn-links up -d
until docker exec rmqa rabbitmq-diagnostics -q check_running > /dev/null 2>&1; do sleep 2; done
until docker exec rmqb rabbitmq-diagnostics -q check_running > /dev/null 2>&1; do sleep 2; done
echo ready
```

```text
ready
 Network learn-links_default  Created
 Container rmqb  Started
 Container rmqa  Started
```

**Проверка:** Оба брокера запущены, плагины включены.

```bash
cat > link_utils.py <<'EOF'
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
EOF
```

## Часть 2. Shovel: из очереди в очередь

```bash
cat > shovel.py <<'EOF'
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
EOF
python shovel.py
```

```text
rmqa q.src: 0 | rmqb q.dst: 5
{'name': 's1', 'type': 'dynamic', 'state': 'running', 'forwarded': 5}
after 3 more: rmqa q.src: 0 | rmqb q.dst: 8
rmqb received in order: ['m0', 'm1', 'm2', 'm3', 'm4', 'm5', 'm6', 'm7']
```

**Проверка:** Shovel перенёс сообщения из очереди на `rmqa` в очередь на `rmqb`.

## Часть 3. Federation: общий обменник

```bash
cat > federation.py <<'EOF'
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
EOF
python federation.py
```

```text
rmqb fed.q after publishing on rmqa: 1
{'type': 'exchange', 'exchange': 'fed.ex', 'upstream': 'up-a', 'status': 'running'}
```

**Проверка:** Опубликованное на `rmqa` появилось на `rmqb`.

## Часть 4. Shovel или federation

```bash
docker compose -p learn-links down -v
```

```text
 Container rmqa  Stopped
 Container rmqa  Removed
 Container rmqb  Stopped
 Container rmqb  Removed
 Network learn-links_default  Removed
```

**Проверка:** Брокеры и тома удалены.

## Убрать за собой

```bash
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Federation и Shovel](overview.ru.md)
