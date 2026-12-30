---
title: "Практикум: Очереди и доставка"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 03-queues-and-delivery
part: 1
tags: [rabbitmq, queue, acknowledgement, prefetch, durability, message-ttl, queue-length-limit, redelivery]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Очереди и доставка

🌐 **Русский** · [English](practice.en.md)

Подтверждения, возврат сообщений, prefetch и переживание перезапуска. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
cat > rabbit_utils.py <<'EOF'
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def count(queue_name):
    """Number of ready messages (not counting unacknowledged ones), after a short pause."""
    time.sleep(0.3)  # publishing is asynchronous: give the broker a moment
    return channel.queue_declare(queue_name, passive=True).method.message_count


def fresh(queue_name, **arguments):
    """Delete the queue and declare it again, durable and empty."""
    channel.queue_delete(queue_name)
    channel.queue_declare(queue_name, durable=True, arguments=arguments or None)
EOF
```

## Часть 2. Ack, nack, reject

```bash
cat > ack_modes.py <<'EOF'
from rabbit_utils import channel, count, fresh

fresh("jobs")
for i in range(3):
    channel.basic_publish("", "jobs", f"job-{i}".encode())

first, _, _ = channel.basic_get("jobs")
second, _, _ = channel.basic_get("jobs")
third, _, _ = channel.basic_get("jobs")
print("ready while three are unacknowledged:", count("jobs"))

channel.basic_ack(first.delivery_tag)                       # done
channel.basic_nack(second.delivery_tag, requeue=True)       # failed, try again
channel.basic_reject(third.delivery_tag, requeue=False)     # failed, drop
print("ready after ack / nack+requeue / reject+drop:", count("jobs"))

method, _, body = channel.basic_get("jobs")
print("requeued message:", body, "redelivered:", method.redelivered)
channel.basic_ack(method.delivery_tag)
channel.queue_delete("jobs")
EOF
python ack_modes.py
```

```text
ready while three are unacknowledged: 0
ready after ack / nack+requeue / reject+drop: 1
requeued message: b'job-1' redelivered: True
```

**Проверка:** Неподтверждённые сообщения не считаются готовыми; вернулось только отклонённое с `requeue`.

## Часть 3. Умерший потребитель возвращает сообщения

```bash
cat > crash.py <<'EOF'
import time

import pika

from rabbit_utils import channel, fresh

fresh("jobs")
channel.basic_publish("", "jobs", b"job-crash")

worker = pika.Connection(pika.ConnectionParameters("localhost"))
worker.channel().basic_get("jobs")  # takes the message and never acknowledges it
worker.close()                      # the "crash"
time.sleep(0.5)

method, _, body = channel.basic_get("jobs")
print("after the worker died:", body, "redelivered:", method.redelivered)
channel.basic_ack(method.delivery_tag)
channel.queue_delete("jobs")
EOF
python crash.py
```

```text
after the worker died: b'job-crash' redelivered: True
```

**Проверка:** Сообщение умершего потребителя доставлено заново.

## Часть 4. Prefetch и справедливость

```bash
cat > prefetch.py <<'EOF'
import sys
import time

import pika

from rabbit_utils import channel, fresh


def consumer(name, prefetch, acknowledge, log):
    """Subscribe on a separate connection; `acknowledge` says whether it confirms messages."""
    connection = pika.Connection(pika.ConnectionParameters("localhost"))
    ch = connection.channel()
    ch.basic_qos(prefetch_count=prefetch)  # 0 means no limit

    def on_message(ch, method, properties, body):
        log.setdefault(name, []).append(body.decode())
        if acknowledge:
            ch.basic_ack(method.delivery_tag)

    ch.basic_consume("tasks", on_message)
    return connection


prefetch = int(sys.argv[1])
fresh("tasks")
for i in range(6):
    channel.basic_publish("", "tasks", f"t{i}".encode())
time.sleep(0.3)

log = {}
stuck = consumer("A", prefetch, False, log)   # never acknowledges
time.sleep(0.5)
healthy = consumer("B", prefetch, True, log)  # acknowledges at once
time.sleep(1)
print(f"prefetch={prefetch}:", log)
stuck.close()
healthy.close()
channel.queue_delete("tasks")
EOF
for p in 1 0 2; do python prefetch.py $p; done
```

```text
prefetch=1: {'A': ['t0'], 'B': ['t1', 't2', 't3', 't4', 't5']}
prefetch=0: {'A': ['t0', 't1', 't2', 't3', 't4', 't5']}
prefetch=2: {'A': ['t0', 't1'], 'B': ['t2', 't3', 't4', 't5']}
```

**Проверка:** Зависший A удерживает ровно столько сообщений, сколько равен prefetch; 0 — без ограничения.

## Часть 5. Durable и persistent

```bash
cat > durable_before.py <<'EOF'
import pika

from rabbit_utils import channel, count, fresh

fresh("persist-demo")
channel.basic_publish("", "persist-demo", b"transient")
channel.basic_publish("", "persist-demo", b"persistent",
                      pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
print("before restart:", count("persist-demo"))
EOF
python durable_before.py
```

```text
before restart: 2
```

**Проверка:** В очереди два сообщения: persistent и transient.

```bash
docker restart rmq-practice
until docker exec rmq-practice rabbitmq-diagnostics -q check_running > /dev/null 2>&1; do sleep 2; done
echo ready
```

```text
rmq-practice
ready
```

**Проверка:** Брокер перезапущен.

```bash
cat > durable_after.py <<'EOF'
from rabbit_utils import channel, count

print("after restart:", count("persist-demo"))
print([channel.basic_get("persist-demo", auto_ack=True)[2]])
channel.queue_delete("persist-demo")
EOF
python durable_after.py
```

```text
after restart: 1
[b'persistent']
```

**Проверка:** Уцелело только persistent-сообщение.

## Убрать за собой

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Очереди и доставка](overview.ru.md)
