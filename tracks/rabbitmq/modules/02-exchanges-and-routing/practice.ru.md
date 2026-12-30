---
title: "Практикум: Обменники и маршрутизация"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 02-exchanges-and-routing
part: 1
tags: [rabbitmq, exchange, routing-key, binding, topic-exchange, fanout, direct-exchange, headers-exchange, alternate-exchange]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Обменники и маршрутизация

🌐 **Русский** · [English](practice.en.md)

Четыре типа обменников на одном брокере. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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


def drain(queue_name):
    """Read everything from a queue and return the bodies as strings."""
    time.sleep(0.3)  # publishing is asynchronous: give the broker a moment
    bodies = []
    while True:
        method, _, body = channel.basic_get(queue_name, auto_ack=True)
        if method is None:
            return bodies
        bodies.append(body.decode())


def setup(exchange, exchange_type, bindings):
    """Declare an exchange and one exclusive queue per entry of `bindings`.

    `bindings` maps a queue name to a list of binding keys (strings) or to a
    list of header tables (dicts, for a headers exchange)."""
    channel.exchange_declare(exchange, exchange_type=exchange_type)
    for queue_name, keys in bindings.items():
        channel.queue_declare(queue_name, exclusive=True)
        for key in keys:
            if isinstance(key, str):
                channel.queue_bind(queue_name, exchange, routing_key=key)
            else:
                channel.queue_bind(queue_name, exchange, arguments=key)
EOF
```

## Часть 2. Direct

```bash
cat > default_direct.py <<'EOF'
from rabbit_utils import channel, drain, setup

# The default exchange routes by queue name
channel.queue_declare("orders", durable=True)
channel.basic_publish("", "orders", b"order-1")
print("default exchange:", drain("orders"))

# A direct exchange: a message goes to queues whose binding key equals the routing key
setup("order-status", "direct", {
    "accounting": ["paid"],
    "delivery": ["shipped"],
    "support": ["shipped", "cancelled"],
})
for status in ("paid", "shipped", "cancelled", "refunded"):
    channel.basic_publish("order-status", status, f"order-1 {status}".encode())
for queue_name in ("accounting", "delivery", "support"):
    print(f"{queue_name:<11}", drain(queue_name))
EOF
undefined
```

```text
default exchange: ['order-1']
accounting  ['order-1 paid']
delivery    ['order-1 shipped']
support     ['order-1 shipped', 'order-1 cancelled']
```

**Проверка:** Очередь получает сообщение, только если ключ совпал с ключом привязки.

## Часть 3. Fanout

```bash
cat > fanout.py <<'EOF'
from rabbit_utils import channel, drain, setup

setup("order-created", "fanout", {"warehouse": ["x"], "mailer": ["y"], "analytics": ["z"]})
channel.basic_publish("order-created", "ignored-key", b"order-2 created")
for queue_name in ("warehouse", "mailer", "analytics"):
    print(f"{queue_name:<10}", drain(queue_name))
EOF
undefined
```

```text
warehouse  ['order-2 created']
mailer     ['order-2 created']
analytics  ['order-2 created']
```

**Проверка:** Fanout раздал копию каждой очереди.

## Часть 4. Topic

```bash
cat > topic.py <<'EOF'
from rabbit_utils import channel, drain, setup

setup("order-events", "topic", {
    "eu-team": ["orders.eu.*"],
    "accounting": ["orders.*.paid"],
    "audit": ["orders.#"],
    "support": ["#.cancelled"],
})
for key in ("orders.eu.created", "orders.us.paid", "orders.eu.paid", "orders.us.cancelled", "orders"):
    channel.basic_publish("order-events", key, key.encode())
for queue_name in ("eu-team", "accounting", "audit", "support"):
    print(f"{queue_name:<11}", drain(queue_name))
EOF
undefined
```

```text
eu-team     ['orders.eu.created', 'orders.eu.paid']
accounting  ['orders.us.paid', 'orders.eu.paid']
audit       ['orders.eu.created', 'orders.us.paid', 'orders.eu.paid', 'orders.us.cancelled', 'orders']
support     ['orders.us.cancelled']
```

**Проверка:** `*` — ровно одно слово, `#` — любое число слов.

## Часть 5. Headers

```bash
cat > headers.py <<'EOF'
import pika

from rabbit_utils import channel, drain, setup

setup("documents", "headers", {
    "all-match": [{"x-match": "all", "format": "pdf", "type": "invoice"}],
    "any-match": [{"x-match": "any", "format": "pdf", "type": "invoice"}],
})
documents = ({"format": "pdf", "type": "invoice"}, {"format": "pdf"}, {"format": "zip"})
for headers in documents:
    channel.basic_publish("documents", "", str(headers).encode(), pika.BasicProperties(headers=headers))
print("all:", drain("all-match"))
print("any:", drain("any-match"))
EOF
undefined
```

```text
all: ["{'format': 'pdf', 'type': 'invoice'}"]
any: ["{'format': 'pdf', 'type': 'invoice'}", "{'format': 'pdf'}"]
```

**Проверка:** `all` требует все заголовки, `any` — хотя бы один.

## Убрать за собой

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Обменники и маршрутизация](overview.ru.md)
