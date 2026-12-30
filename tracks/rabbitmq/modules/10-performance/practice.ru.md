---
title: "Практикум: Управление потоком и производительность"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 10-performance
part: 3
tags: [rabbitmq, performance, flow-control, credit-flow, prefetch, disk-alarm, benchmark]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Управление потоком и производительность

🌐 **Русский** · [English](practice.en.md)

Замеры публикации и чтения. Абсолютные числа зависят от машины, важны отношения. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
cat > perf_utils.py <<'EOF'
import threading
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def fresh(queue_name):
    """Delete the queue and declare it again, durable and empty."""
    channel.queue_delete(queue_name)
    channel.queue_declare(queue_name, durable=True)


def rate(count, seconds):
    return f"{count / seconds:,.0f} msg/s"


def publish_pipelined(ch, queue_name, count, properties=None, body=b"x" * 100):
    """Publish `count` messages without waiting for each confirm; return the elapsed seconds."""
    confirmed, done, lock = [0], threading.Event(), threading.Lock()

    def on_confirm(frame):
        with lock:
            if isinstance(frame.method, pika.spec.Basic.Ack):
                # one frame may confirm many messages at once (multiple=True)
                confirmed[0] += (frame.method.delivery_tag - confirmed[0]) if frame.method.multiple else 1
            if confirmed[0] >= count:
                done.set()

    ch.confirm_delivery(on_confirm)
    started = time.perf_counter()
    for _ in range(count):
        ch.basic_publish("", queue_name, body, properties)
    done.wait(60)
    return time.perf_counter() - started


def publish_one_by_one(ch, queue_name, count, properties=None, body=b"x" * 100):
    """Publish and wait for each confirm before sending the next message."""
    waiting = threading.Event()
    ch.confirm_delivery(lambda frame: waiting.set())
    started = time.perf_counter()
    for _ in range(count):
        waiting.clear()
        ch.basic_publish("", queue_name, body, properties)
        waiting.wait(10)
    return time.perf_counter() - started
EOF
```

## Часть 2. Публикация

```bash
cat > publish_speed.py <<'EOF'
import time

import pika

from perf_utils import channel, connection, fresh, publish_one_by_one, publish_pipelined, rate

COUNT = 20000
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

for label, properties in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    plain = connection.channel()  # no confirms on this channel
    started = time.perf_counter()
    for _ in range(COUNT):
        plain.basic_publish("", "bench", b"x" * 100, properties)
    seconds = time.perf_counter() - started
    time.sleep(1)
    queued = channel.queue_declare("bench", passive=True).method.message_count
    print(f"{label:<10} no confirms:        {rate(COUNT, seconds):>14} (client side, queued {queued})")

for label, properties in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    seconds = publish_pipelined(connection.channel(), "bench", COUNT, properties)
    print(f"{label:<10} pipelined confirms: {rate(COUNT, seconds):>14}")

fresh("bench")
seconds = publish_one_by_one(connection.channel(), "bench", 1000, persistent)
print(f"{'persistent':<10} one confirm each:    {rate(1000, seconds):>14}")
channel.queue_delete("bench")
EOF
undefined
```

```text
transient  no confirms:          10,225 msg/s (client side, queued 20000)
persistent no confirms:           8,081 msg/s (client side, queued 20000)
transient  pipelined confirms:    6,486 msg/s
persistent pipelined confirms:    7,276 msg/s
persistent one confirm each:         261 msg/s
```

**Проверка:** Подтверждение по одному на порядки медленнее конвейерного.

## Часть 3. Размер сообщения

```bash
cat > message_size.py <<'EOF'
import pika

from perf_utils import channel, connection, fresh, publish_pipelined, rate

COUNT = 3000
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

for size in (100, 10_000, 100_000):
    fresh("bench")
    seconds = publish_pipelined(connection.channel(), "bench", COUNT, persistent, b"x" * size)
    print(f"{size:>7} B: {rate(COUNT, seconds):>13} = {COUNT * size / seconds / 1e6:6.1f} MB/s")
channel.queue_delete("bench")
EOF
undefined
```

```text
    100 B:   7,882 msg/s =    0.8 MB/s
  10000 B:   5,431 msg/s =   54.3 MB/s
 100000 B:   2,025 msg/s =  202.5 MB/s
```

**Проверка:** Крупные сообщения: меньше штук в секунду, больше мегабайт.

## Часть 4. Чтение: prefetch и подтверждения

```bash
cat > consume_speed.py <<'EOF'
import threading
import time

from perf_utils import channel, connection, fresh, publish_pipelined, rate

COUNT = 10000


def consume(prefetch, ack_every=1):
    ch = connection.channel()
    ch.basic_qos(prefetch_count=prefetch)
    done, seen = threading.Event(), [0]

    def on_message(ch, method, properties, body):
        seen[0] += 1
        if ack_every == 1:
            ch.basic_ack(method.delivery_tag)
        elif seen[0] % ack_every == 0 or seen[0] == COUNT:
            ch.basic_ack(method.delivery_tag, multiple=True)  # one frame acknowledges all up to the tag
        if seen[0] == COUNT:
            done.set()

    started = time.perf_counter()
    ch.basic_consume("bench", on_message)
    done.wait(60)
    seconds = time.perf_counter() - started
    ch.close()
    return seconds


for prefetch, ack_every in ((1, 1), (10, 1), (100, 1), (1000, 1), (1000, 100)):
    fresh("bench")
    publish_pipelined(connection.channel(), "bench", COUNT)
    label = "ack each" if ack_every == 1 else f"ack every {ack_every}"
    print(f"prefetch {prefetch:>4}, {label:<13}: {rate(COUNT, consume(prefetch, ack_every))}")
channel.queue_delete("bench")
EOF
undefined
```

```text
prefetch    1, ack each     : 527 msg/s
prefetch   10, ack each     : 2,206 msg/s
prefetch  100, ack each     : 5,082 msg/s
prefetch 1000, ack each     : 6,644 msg/s
prefetch 1000, ack every 100: 19,236 msg/s
```

**Проверка:** Больший prefetch и групповые подтверждения ускоряют чтение.

## Убрать за собой

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Управление потоком и производительность](overview.ru.md)
