---
title: "Практикум: Шаблоны обмена сообщениями"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 04-messaging-patterns
part: 1
tags: [rabbitmq, work-queue, publish-subscribe, routing, rpc, direct-reply-to, correlation-id]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Шаблоны обмена сообщениями

🌐 **Русский** · [English](practice.en.md)

Очередь задач, publish/subscribe, маршрутизация и RPC. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
import pika


def connect():
    """Open a new connection and return it; each worker or subscriber uses its own."""
    return pika.Connection(pika.ConnectionParameters("localhost"))


connection = connect()
channel = connection.channel()  # the main channel used by the publisher side


def fib(n):
    a, b = 0, 1
    for _ in range(n):
        a, b = b, a + b
    return a
EOF
```

## Часть 2. Work queue

```bash
cat > work_queue.py <<'EOF'
import time

import pika

from rabbit_utils import channel, connect

channel.queue_declare("tasks", durable=True)
channel.queue_purge("tasks")
done = {"w1": [], "w2": []}


def start_worker(name, delay):
    conn = connect()
    ch = conn.channel()
    ch.basic_qos(prefetch_count=1)  # one unacknowledged task at a time

    def on_task(ch, method, properties, body):
        time.sleep(delay)  # pretend to work
        done[name].append(body.decode())
        ch.basic_ack(method.delivery_tag)  # acknowledge after the work

    ch.basic_consume("tasks", on_task)
    return conn


slow = start_worker("w1", 0.5)
fast = start_worker("w2", 0.05)
for i in range(10):
    channel.basic_publish("", "tasks", f"job{i}".encode(),
                          pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
time.sleep(2)
counts = {name: len(jobs) for name, jobs in done.items()}
print("work queue:", counts, "total", sum(counts.values()))
slow.close()
fast.close()
channel.queue_delete("tasks")
EOF
undefined
```

```text
work queue: {'w1': 1, 'w2': 9} total 10
```

**Проверка:** Медленный обработчик взял меньше задач.

## Часть 3. Publish/subscribe

```bash
cat > pubsub.py <<'EOF'
import time

from rabbit_utils import channel, connect

channel.exchange_declare("logs", "fanout")
received = {"A": [], "B": [], "C": []}


def subscribe(name):
    conn = connect()
    ch = conn.channel()
    queue_name = ch.queue_declare("", exclusive=True).method.queue  # the broker picks the name
    ch.queue_bind(queue_name, "logs")
    ch.basic_consume(queue_name, lambda ch, m, p, body: received[name].append(body.decode()),
                     auto_ack=True)
    return conn, queue_name


conn_a, queue_a = subscribe("A")
conn_b, _ = subscribe("B")
print("server-named queue:", queue_a.startswith("amq.gen-"))
for i in range(3):
    channel.basic_publish("logs", "", f"log{i}".encode())
time.sleep(0.5)
print("pub/sub:", {name: received[name] for name in ("A", "B")})

conn_c, _ = subscribe("C")  # joins after the first three messages
channel.basic_publish("logs", "", b"log3")
time.sleep(0.5)
print("late subscriber:", received["C"])
for conn in (conn_a, conn_b, conn_c):
    conn.close()
channel.exchange_delete("logs")
EOF
undefined
```

```text
server-named queue: True
pub/sub: {'A': ['log0', 'log1', 'log2'], 'B': ['log0', 'log1', 'log2']}
late subscriber: ['log3']
```

**Проверка:** Опоздавший подписчик не видит прошлых событий.

## Часть 4. Маршрутизация по ключам

```bash
cat > routing.py <<'EOF'
import time

from rabbit_utils import channel, connect

channel.exchange_declare("severity", "direct")
received = {"errors": [], "all": []}


def subscribe(name, keys):
    conn = connect()
    ch = conn.channel()
    queue_name = ch.queue_declare("", exclusive=True).method.queue
    for key in keys:
        ch.queue_bind(queue_name, "severity", routing_key=key)  # one binding per key
    ch.basic_consume(queue_name,
                     lambda ch, m, p, body: received[name].append((m.routing_key, body.decode())),
                     auto_ack=True)
    return conn


errors_only = subscribe("errors", ["error"])
everything = subscribe("all", ["info", "warning", "error"])
for key in ("info", "warning", "error"):
    channel.basic_publish("severity", key, f"{key}-msg".encode())
time.sleep(0.5)
print("routing:", received)
errors_only.close()
everything.close()
channel.exchange_delete("severity")
EOF
undefined
```

```text
routing: {'errors': [('error', 'error-msg')], 'all': [('info', 'info-msg'), ('warning', 'warning-msg'), ('error', 'error-msg')]}
```

**Проверка:** Очередь `errors` получила только ошибки.

## Часть 5. RPC

```bash
cat > rpc.py <<'EOF'
import time
import uuid

import pika

from rabbit_utils import channel, connect, fib

channel.queue_declare("rpc", durable=True)
channel.queue_purge("rpc")


def on_request(ch, method, properties, body):  # the server side
    result = str(fib(int(body))).encode()
    ch.basic_publish("", properties.reply_to, result,
                     pika.BasicProperties(correlation_id=properties.correlation_id))
    ch.basic_ack(method.delivery_tag)


server = connect()
server.channel().basic_consume("rpc", on_request)

client = connect()  # the client side
client_channel = client.channel()
replies = {}
reply_queue = client_channel.queue_declare("", exclusive=True).method.queue
client_channel.basic_consume(
    reply_queue, lambda ch, m, p, body: replies.__setitem__(p.correlation_id, body.decode()),
    auto_ack=True)

sent = []
for n in (10, 20, 5):
    correlation_id = str(uuid.uuid4())
    sent.append((n, correlation_id))
    client_channel.basic_publish("", "rpc", str(n).encode(),
                                 pika.BasicProperties(reply_to=reply_queue,
                                                      correlation_id=correlation_id))
time.sleep(0.5)
print("rpc:", [(n, replies.get(cid)) for n, cid in sent])
server.close()
client.close()
channel.queue_delete("rpc")
EOF
undefined
```

```text
rpc: [(10, '55'), (20, '6765'), (5, '5')]
```

**Проверка:** Ответы сопоставлены с запросами по `correlation_id`.

```bash
cat > rpc_no_server.py <<'EOF'
import time

import pika

from rabbit_utils import channel, connect

channel.queue_declare("rpc", durable=True)
channel.queue_purge("rpc")

client = connect()
client_channel = client.channel()
replies = []
reply_queue = client_channel.queue_declare("", exclusive=True).method.queue
client_channel.basic_consume(reply_queue, lambda ch, m, p, body: replies.append(body), auto_ack=True)
client_channel.basic_publish("", "rpc", b"1",
                             pika.BasicProperties(reply_to=reply_queue, correlation_id="x"))
time.sleep(0.5)
print("reply received:", bool(replies), "| requests waiting:",
      channel.queue_declare("rpc", passive=True).method.message_count)
client.close()
channel.queue_delete("rpc")
EOF
undefined
```

```text
reply received: False | requests waiting: 1
```

**Проверка:** Без сервера ответа нет, запрос ждёт в очереди: клиенту нужен тайм-аут.

## Убрать за собой

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Шаблоны обмена сообщениями](overview.ru.md)
