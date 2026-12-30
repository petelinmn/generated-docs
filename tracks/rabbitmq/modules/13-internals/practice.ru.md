---
title: "Практикум: Внутреннее устройство RabbitMQ"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Внутреннее устройство RabbitMQ

🌐 **Русский** · [English](practice.en.md)

Процессы Erlang, хранилище метаданных и файлы на диске. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker и Python 3.12+. Брокер запускается в отдельном контейнере `rmq-practice`, порты 5672 и 15672 должны быть свободны. Ключ `--user rabbitmq` нужен не везде: без него на некоторых установках Docker брокер завершается с ошибкой `.erlang.cookie: eacces`.

```bash
mkdir rmq-practice && cd rmq-practice   # папка для файлов практикума
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install "pika==1.5.*"
export MSYS_NO_PATHCONV=1               # Git Bash на Windows: не переписывать пути внутри контейнеров
docker run -d --name rmq-practice --user rabbitmq --hostname rmq-practice -p 5672:5672 -p 15672:15672 rabbitmq:4-management > /dev/null
until docker exec rmq-practice rabbitmq-diagnostics -q check_port_connectivity > /dev/null 2>&1; do sleep 2; done; echo "broker is ready"
```

```text
broker is ready
```

## Часть 1. Подготовка

```bash
cat > internals_utils.py <<'EOF'
import json
import subprocess

import pika

CONTAINER = "rmq-practice"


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
EOF
```

## Часть 2. Процессы Erlang

```bash
cat > cost_of_queues.py <<'EOF'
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
EOF
python cost_of_queues.py
```

```text
Erlang processes: 452 -> 652 (+200)
metadata log index: 58 -> 158 (+100)
after deleting: 452 258
```

**Проверка:** Каждая очередь добавляет процессы и записи в журнал метаданных.

## Часть 3. Хранилище метаданных

```bash
docker exec rmq-practice rabbitmq-diagnostics -q --formatter json metadata_store_status
```

```text
[
{"Node Name":"rabbit@rmq-practice","Raft State":"leader","Membership":"voter","Last Log Index":258,"Last Written":258,"Last Applied":258,"Commit Index":258,"Snapshot Index":-1,"Term":1,"Machine Versio…
]
```

**Проверка:** Узел — лидер Raft для метаданных.

## Часть 4. Каталог данных

```bash
cat > data_dir.py <<'EOF'
from internals_utils import run

DATA = "/var/lib/rabbitmq/mnesia/rabbit@rmq-practice"  # the node name is part of the path


def shell(command):
    return run("sh", "-c", f"cd {DATA} && {command}")


print("top level:\n" + shell("ls"))
print("classic message stores:\n" + shell("ls msg_stores/vhosts/*"))
print("quorum queues:\n" + shell("ls quorum/*"))
print("Raft servers in coordination:\n" + shell("cd coordination/* && grep -h '^#{id' R*/config"))
EOF
python data_dir.py
```

```text
top level:
coordination
msg_stores
quorum
rabbit_serial
rabbitmq_metadata
classic message stores:
msg_store_persistent
msg_store_transient
queues
recovery.dets
quorum queues:
0000000000000001.wal
meta.dets
names.dets
segment_name_upgrade_marker
writers.snapshot
Raft servers in coordination:
#{id => {rabbitmq_metadata,'rabbit@rmq-practice'},
```

**Проверка:** Каталоги хранилищ сообщений и quorum-очередей.

## Часть 5. Где лежат сообщения

```bash
cat > storage.py <<'EOF'
import time

import pika

from internals_utils import channel, run

DATA = "/var/lib/rabbitmq/mnesia/rabbit@rmq-practice"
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
EOF
python storage.py
```

```text
disk KB before: {'msg_stores': 56, 'quorum': 52, 'stream': 4}
disk KB after:  {'msg_stores': 5940, 'quorum': 6192, 'stream': 4}
classic: {'memory': 690120, 'messages': 5000, 'name': 'store-classic'}
quorum:  {'memory': 694156, 'messages': 5000, 'name': 'store-quorum'}
```

**Проверка:** Оба типа очередей записали сообщения на диск.

## Убрать за собой

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Внутреннее устройство RabbitMQ](overview.ru.md)
