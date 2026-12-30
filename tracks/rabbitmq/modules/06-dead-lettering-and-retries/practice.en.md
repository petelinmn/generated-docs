---
title: "Practicum: Dead-lettering and retries"
lang: en
track: rabbitmq
kind: module
doc: practice
slug: 06-dead-lettering-and-retries
part: 2
tags: [rabbitmq, dead-letter-exchange, dlx, x-death, retry, poison-message]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Practicum: Dead-lettering and retries

🌐 [Русский](practice.ru.md) · **English**

Dead-letter exchange, the reasons a message gets there and delayed retry. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and Python 3.12+ are needed. The broker runs in its own `rmq-practice` container; ports 5672 and 15672 must be free. The `--user rabbitmq` flag is not needed everywhere: without it, on some Docker installations the broker exits with `.erlang.cookie: eacces`.

```bash
mkdir rmq-practice && cd rmq-practice   # a folder for the practicum files
python -m venv .venv                    # Windows: py -m venv .venv
source .venv/Scripts/activate           # Linux, WSL, macOS: source .venv/bin/activate
pip install "pika==1.5.*"
export MSYS_NO_PATHCONV=1               # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name rmq-practice --user rabbitmq --hostname rmq-practice -p 5672:5672 -p 15672:15672 rabbitmq:4-management > /dev/null
until docker exec rmq-practice rabbitmq-diagnostics -q check_port_connectivity > /dev/null 2>&1; do sleep 2; done; echo "broker is ready"
```

```text
broker is ready
```

## Part 1. Preparation

```bash
cat > rabbit_utils.py <<'EOF'
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def get(queue_name, timeout=2.0):
    """First message of a queue as (method, properties, body); (None, None, None) after the timeout."""
    deadline = time.monotonic() + timeout
    while True:
        method, properties, body = channel.basic_get(queue_name, auto_ack=True)
        if method is not None or time.monotonic() > deadline:
            return method, properties, body
        time.sleep(0.05)


def show(properties):
    """The x-death header, shortened to the interesting keys."""
    keys = ("count", "reason", "queue", "exchange", "routing-keys")
    return [{k: death[k] for k in keys} for death in (properties.headers or {}).get("x-death", [])]


def reset(*queues, exchanges=()):
    """Delete the named queues and exchanges so every script starts clean."""
    for name in queues:
        channel.queue_delete(name)
    for name in exchanges:
        channel.exchange_delete(name)


def connect():
    """Open one more connection (a worker needs its own)."""
    return pika.Connection(pika.ConnectionParameters("localhost"))
EOF
```

## Part 2. A rejected message

```bash
cat > dlx_reject.py <<'EOF'
from rabbit_utils import channel, get, reset, show

reset("work", "dead", exchanges=["dlx"])
channel.exchange_declare("dlx", "direct")
channel.queue_declare("dead", durable=True)
channel.queue_bind("dead", "dlx", "dead")
channel.queue_declare("work", durable=True, arguments={
    "x-dead-letter-exchange": "dlx",
    "x-dead-letter-routing-key": "dead",
})

channel.basic_publish("", "work", b"bad-order")
method, _, _ = channel.basic_get("work")
channel.basic_reject(method.delivery_tag, requeue=False)  # the consumer gives up on the message

method, properties, body = get("dead")
print("rejected:", body, show(properties))
print("first/last death reason:", properties.headers.get("x-first-death-reason"),
      properties.headers.get("x-last-death-reason"))
print("routing key now:", method.routing_key)
reset("work", "dead", exchanges=["dlx"])
EOF
undefined
```

```text
rejected: b'bad-order' [{'count': 1, 'reason': 'rejected', 'queue': 'work', 'exchange': '', 'routing-keys': ['work']}]
first/last death reason: rejected rejected
routing key now: dead
```

**Check:** The `x-death` header keeps the reason and the original queue.

## Part 3. Without a DLX the message vanishes

```bash
cat > step1.py <<'EOF'
import time

from rabbit_utils import channel, reset

reset("plain")
channel.queue_declare("plain", durable=True)  # no dead-letter exchange
channel.basic_publish("", "plain", b"bad-order")
method, _, _ = channel.basic_get("plain")
channel.basic_reject(method.delivery_tag, requeue=False)
time.sleep(0.3)
print("plain queue depth:", channel.queue_declare("plain", passive=True).method.message_count)
reset("plain")
EOF
undefined
```

```text
plain queue depth: 0
```

**Check:** Without a DLX a rejected message disappears.

## Part 4. Other reasons

```bash
cat > step2.py <<'EOF'
from rabbit_utils import channel, get, reset, show

reset("ttlq", "mlq", "dead", exchanges=["dlx"])
channel.exchange_declare("dlx", "direct")
channel.queue_declare("dead", durable=True)
channel.queue_bind("dead", "dlx", "dead")
to_dlx = {"x-dead-letter-exchange": "dlx", "x-dead-letter-routing-key": "dead"}

channel.queue_declare("ttlq", durable=True, arguments={**to_dlx, "x-message-ttl": 200})
channel.basic_publish("", "ttlq", b"old")
_, properties, body = get("dead")
print("expired:", body, show(properties))

channel.queue_declare("mlq", durable=True, arguments={**to_dlx, "x-max-length": 1})
channel.basic_publish("", "mlq", b"first")
channel.basic_publish("", "mlq", b"second")
_, properties, body = get("dead")
print("maxlen: ", body, show(properties))
reset("ttlq", "mlq", "dead", exchanges=["dlx"])
EOF
undefined
```

```text
expired: b'old' [{'count': 1, 'reason': 'expired', 'queue': 'ttlq', 'exchange': '', 'routing-keys': ['ttlq']}]
maxlen:  b'first' [{'count': 1, 'reason': 'maxlen', 'queue': 'mlq', 'exchange': '', 'routing-keys': ['mlq']}]
```

**Check:** Two more reasons: `expired` and `maxlen`.

## Part 5. A retry with a delay

```bash
cat > retry.py <<'EOF'
import time

from rabbit_utils import channel, connect, get, reset

MAX_ATTEMPTS = 3
reset("orders", "orders.wait", "orders.failed", exchanges=["retry"])
channel.exchange_declare("retry", "direct")
# A rejected order goes to the wait queue; when its TTL expires it returns to "orders"
channel.queue_declare("orders.wait", durable=True, arguments={
    "x-message-ttl": 500,
    "x-dead-letter-exchange": "",
    "x-dead-letter-routing-key": "orders",
})
channel.queue_bind("orders.wait", "retry", "wait")
channel.queue_declare("orders", durable=True, arguments={
    "x-dead-letter-exchange": "retry",
    "x-dead-letter-routing-key": "wait",
})
channel.queue_declare("orders.failed", durable=True)

attempts = []


def attempt_number(properties):
    """How many times the message was rejected from 'orders' so far."""
    for death in (properties.headers or {}).get("x-death", []):
        if death["queue"] == "orders" and death["reason"] == "rejected":
            return death["count"]
    return 0


def on_order(ch, method, properties, body):
    tries = attempt_number(properties) + 1
    attempts.append(tries)
    if tries < MAX_ATTEMPTS:
        ch.basic_reject(method.delivery_tag, requeue=False)  # fails: retry after the delay
    else:
        ch.basic_publish("", "orders.failed", body)  # give up: park for a human
        ch.basic_ack(method.delivery_tag)


worker = connect()
worker_channel = worker.channel()
worker_channel.basic_consume("orders", on_order)
started = time.monotonic()
channel.basic_publish("", "orders", b"order-7")
method, _, body = get("orders.failed", timeout=10)
print("attempts:", attempts, "| parked:", body, "| seconds:", round(time.monotonic() - started, 1))
worker.close()
reset("orders", "orders.wait", "orders.failed", exchanges=["retry"])
EOF
undefined
```

```text
attempts: [1, 2, 3] | parked: b'order-7' | seconds: 1.0
```

**Check:** Three attempts, then the message is parked.

## Cleaning up

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Related materials

- [Dead-lettering and retries](overview.en.md)
