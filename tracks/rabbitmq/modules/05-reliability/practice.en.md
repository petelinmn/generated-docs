---
title: "Practicum: Reliability"
lang: en
track: rabbitmq
kind: module
doc: practice
slug: 05-reliability
part: 2
tags: [rabbitmq, publisher-confirms, mandatory, transactions, at-least-once, idempotency]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Practicum: Reliability

🌐 [Русский](practice.ru.md) · **English**

Publisher confirms and what happens when a message has nowhere to go. Theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, tasks in the [exercises](exercises.en.md).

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
import threading

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


class Confirmed:
    """Publish and wait for the broker's verdict: 'ack', 'nack' or 'timeout'.

    With pika.Connection, basic_publish returns nothing and confirmations arrive
    later in a callback; this helper turns the callback into a return value."""

    def __init__(self, ch):
        self.ch = ch
        self.events = {}   # delivery tag -> threading.Event
        self.verdict = {}  # delivery tag -> "ack" / "nack"
        self.returned = []  # (reply_code, reply_text) of messages the broker returned
        self.lock = threading.Lock()
        ch.confirm_delivery(self._on_confirm)
        ch.add_on_return_callback(
            lambda c, m, p, b: self.returned.append((m.reply_code, m.reply_text)))

    def _on_confirm(self, frame):
        method = frame.method
        kind = "ack" if isinstance(method, pika.spec.Basic.Ack) else "nack"
        with self.lock:
            if method.multiple:  # one frame may confirm every tag up to delivery_tag
                tags = [t for t in self.events if t <= method.delivery_tag]
            else:
                tags = [method.delivery_tag]
            for tag in tags:
                self.verdict[tag] = kind
                if tag in self.events:
                    self.events[tag].set()

    def publish(self, exchange, routing_key, body, properties=None, mandatory=False, timeout=5):
        tag_box, event = [], threading.Event()

        def on_publish(tag):  # called on the connection thread with the message's tag
            with self.lock:
                self.events[tag] = event
            tag_box.append(tag)

        self.ch.basic_publish(exchange, routing_key, body, properties, mandatory,
                              on_publish=on_publish)
        if not event.wait(timeout):
            return "timeout"
        verdict = self.verdict.pop(tag_box[0])
        del self.events[tag_box[0]]
        return verdict


publisher = Confirmed(channel)
EOF
```

## Part 2. Publisher confirms

```bash
cat > confirm.py <<'EOF'
import time

import pika

from rabbit_utils import channel, publisher

channel.queue_declare("reliable", durable=True)
started = time.perf_counter()
verdict = publisher.publish("", "reliable", b"order-1",
                            pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
print("confirmed publish:", verdict, "| ms:", round((time.perf_counter() - started) * 1000, 1))
print("queue holds:", channel.queue_declare("reliable", passive=True).method.message_count)
channel.queue_delete("reliable")
EOF
undefined
```

```text
confirmed publish: ack | ms: 4.9
queue holds: 1
```

**Check:** The broker confirmed the publish.

```bash
cat > nack.py <<'EOF'
from rabbit_utils import channel, publisher

channel.queue_delete("tiny")
channel.queue_declare("tiny", durable=True,
                      arguments={"x-max-length": 1, "x-overflow": "reject-publish"})
for n in (1, 2):
    print(f"publish {n}:", publisher.publish("", "tiny", f"order-{n}".encode()))
channel.queue_delete("tiny")
EOF
undefined
```

```text
publish 1: ack
publish 2: nack
```

**Check:** A full queue answered with `nack`.

## Part 3. Mandatory and Basic.Return

```bash
cat > mandatory.py <<'EOF'
from rabbit_utils import channel, publisher

channel.exchange_declare("status", "direct")  # no queue is bound to it

verdict = publisher.publish("status", "paid", b"order-1", mandatory=True)
print("mandatory:      ", verdict, publisher.returned)
publisher.returned.clear()

verdict = publisher.publish("status", "paid", b"order-1")
print("not mandatory:  ", verdict, publisher.returned)
channel.exchange_delete("status")
EOF
undefined
```

```text
mandatory:       ack [(312, 'NO_ROUTE')]
not mandatory:   ack []
```

**Check:** Without `mandatory` an unroutable message is confirmed and lost.

## Part 4. The cost of confirms

```bash
cat > cost.py <<'EOF'
import time

import pika

from rabbit_utils import channel, publisher

channel.queue_declare("bulk", durable=True)
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

started = time.perf_counter()
for i in range(200):
    publisher.publish("", "bulk", b"order", persistent)  # wait for every confirmation
confirmed = time.perf_counter() - started

started = time.perf_counter()
for i in range(200):
    channel.basic_publish("", "bulk", b"order", persistent)  # fire and forget
time.sleep(0.5)
print(f"200 messages: one confirm each {confirmed * 1000:.0f} ms, no waiting (incl. 500 ms pause) "
      f"{(time.perf_counter() - started) * 1000:.0f} ms")
channel.queue_delete("bulk")
EOF
undefined
```

```text
200 messages: one confirm each 767 ms, no waiting (incl. 500 ms pause) 531 ms
```

**Check:** Waiting for every confirm is slower than not waiting; the numbers depend on the machine.

## Cleaning up

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Related materials

- [Reliability](overview.en.md)
