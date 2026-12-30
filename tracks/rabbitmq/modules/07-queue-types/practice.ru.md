---
title: "Практикум: Типы очередей"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 07-queue-types
part: 2
tags: [rabbitmq, queue-types, classic-queue, quorum-queue, stream, delivery-limit]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Типы очередей

🌐 **Русский** · [English](practice.en.md)

Classic, quorum и stream: объявление, ограничения и чтение журнала. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
    """Open a new connection; every experiment that may be rejected needs its own."""
    return pika.Connection(pika.ConnectionParameters("localhost"))


connection = connect()
channel = connection.channel()
EOF
```

```bash
cat > declare_types.py <<'EOF'
from rabbit_utils import channel

channel.queue_declare("orders-classic", durable=True)  # no x-queue-type: classic
channel.queue_declare("orders-quorum", durable=True, arguments={"x-queue-type": "quorum"})
channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})
for name in ("orders-classic", "orders-quorum", "orders-stream"):
    print("declared", name, "ready:", channel.queue_declare(name, passive=True).method.message_count)
EOF
undefined
```

```text
declared orders-classic ready: 0
declared orders-quorum ready: 0
declared orders-stream ready: 0
```

**Проверка:** Объявлены три очереди разных типов.

```bash
docker exec rmq-practice rabbitmqctl list_queues name type
```

```text
Timeout: 60.0 seconds ...
Listing queues for vhost / ...
name	type
orders-quorum	quorum
orders-stream	stream
orders-classic	classic
```

**Проверка:** Тип виден в `list_queues`.

## Часть 2. Ограничения quorum-очередей и stream

```bash
cat > restrictions.py <<'EOF'
import time

from rabbit_utils import connect

attempts = {
    "quorum + exclusive": lambda ch: ch.queue_declare(
        "r-q1", exclusive=True, arguments={"x-queue-type": "quorum"}),
    "quorum, not durable": lambda ch: ch.queue_declare(
        "r-q2", durable=False, arguments={"x-queue-type": "quorum"}),
    "stream, not durable": lambda ch: ch.queue_declare(
        "r-s1", durable=False, arguments={"x-queue-type": "stream"}),
    "quorum + x-max-priority": lambda ch: ch.queue_declare(
        "r-q3", durable=True, arguments={"x-queue-type": "quorum", "x-max-priority": 5}),
    "unknown type": lambda ch: ch.queue_declare(
        "r-u1", durable=True, arguments={"x-queue-type": "magic"}),
    "same name, other type": lambda ch: ch.queue_declare(
        "orders-classic", durable=True, arguments={"x-queue-type": "quorum"}),
    "quorum + x-message-ttl": lambda ch: ch.queue_declare(
        "r-q4", durable=True, arguments={"x-queue-type": "quorum", "x-message-ttl": 60000}),
}
for label, attempt in attempts.items():
    connection = connect()  # a rejected declaration closes the channel or even the connection
    try:
        attempt(connection.channel())
        time.sleep(0.3)
        print(f"{label:<24} -> accepted")
    except Exception as error:  # pika raises a different class for every kind of failure
        code, text = error.args  # (reply code, reply text) from the broker
        print(f"{label:<24} -> {code} {text.split(chr(10))[0].split(' in vhost')[0]}")
    finally:
        if connection.is_open:
            connection.close()
EOF
undefined
```

```text
quorum + exclusive       -> 406 PRECONDITION_FAILED - invalid property 'exclusive-owner' for queue 'r-q1'
quorum, not durable      -> 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
stream, not durable      -> 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
quorum + x-max-priority  -> 406 PRECONDITION_FAILED - invalid arg 'x-max-priority' for queue 'r-q3'
unknown type             -> 406 PRECONDITION_FAILED - invalid arg 'x-queue-type' for queue 'r-u1'
same name, other type    -> 406 PRECONDITION_FAILED - inequivalent arg 'x-queue-type' for queue 'orders-classic'
quorum + x-message-ttl   -> accepted
```

**Проверка:** Что quorum и stream не принимают.

## Часть 3. Stream: журнал вместо очереди

```bash
cat > stream.py <<'EOF'
import time

from rabbit_utils import channel, connection

channel.queue_delete("orders-stream")
channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})


def publish(*bodies):
    for body in bodies:
        channel.basic_publish("", "orders-stream", body.encode())
    time.sleep(0.5)


def reader(offset):
    ch = connection.channel()
    ch.basic_qos(prefetch_count=10)  # mandatory for stream consumers
    received = []

    def on_message(ch, method, properties, body):
        received.append(body.decode())
        ch.basic_ack(method.delivery_tag)  # moves this consumer's position, deletes nothing

    ch.basic_consume("orders-stream", on_message, arguments={"x-stream-offset": offset})
    time.sleep(0.7)
    return ch, received


publish("e0", "e1", "e2", "e3", "e4")
a, first = reader("first")
print("offset 'first':", first)
b, following = reader("next")
publish("e5")
print("offset 'next': ", following, "| first reader now:", first)
c, again = reader("first")
print("re-read:       ", again)
for ch in (a, b, c):
    ch.close()
for name in ("orders-classic", "orders-quorum", "orders-stream"):
    channel.queue_delete(name)  # clean up the queues of this module
EOF
undefined
```

```text
offset 'first': ['e0', 'e1', 'e2', 'e3', 'e4']
offset 'next':  ['e5'] | first reader now: ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
re-read:        ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
```

**Проверка:** Stream читается повторно с любого смещения.

```bash
cat > retention.py <<'EOF'
from rabbit_utils import channel

channel.queue_delete("orders-stream")
declared = channel.queue_declare("orders-stream", durable=True, arguments={
    "x-queue-type": "stream",
    "x-max-age": "7D",                 # drop segments older than seven days
    "x-max-length-bytes": 2_000_000_000,  # or when the log exceeds about 2 GB
})
print("stream with retention declared:", declared.method.queue)
channel.queue_delete("orders-stream")
EOF
undefined
```

```text
stream with retention declared: orders-stream
```

**Проверка:** Для stream задано хранение по объёму.

```bash
cat > stream_errors.py <<'EOF'
import time

from rabbit_utils import channel, connect

channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})
for label, options in (("no prefetch", {}), ("auto_ack", {"auto_ack": True})):
    connection = connect()
    ch = connection.channel()
    try:
        if label == "no prefetch":
            ch.basic_consume("orders-stream", lambda *a: None)
        else:
            ch.basic_qos(prefetch_count=10)
            ch.basic_consume("orders-stream", lambda *a: None, auto_ack=True)
        time.sleep(0.5)
        print(label, "->", "channel open:", ch.is_open)
    except Exception as error:
        print(label, "->", type(error).__name__, str(error)[:100])
    time.sleep(0.2)
    print("   channel open after the call:", ch.is_open)
    if connection.is_open:
        connection.close()
channel.queue_delete("orders-stream")
EOF
undefined
```

```text
no prefetch -> ChannelClosedByBroker (406, "PRECONDITION_FAILED - consumer prefetch count is not set for stream queue 'orders-stream' in
   channel open after the call: False
auto_ack -> ConnectionClosedByBroker (540, "NOT_IMPLEMENTED - automatic acknowledgement not supported by stream queue 'orders-stream' in
   channel open after the call: False
```

**Проверка:** Потребителю stream нужны prefetch и ручные подтверждения.

## Убрать за собой

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Типы очередей](overview.ru.md)
