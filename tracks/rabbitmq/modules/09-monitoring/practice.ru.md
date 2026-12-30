---
title: "Практикум: Мониторинг и эксплуатация"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 09-monitoring
part: 2
tags: [rabbitmq, monitoring, management-api, prometheus, alarms, health-check]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Мониторинг и эксплуатация

🌐 **Русский** · [English](practice.en.md)

Очередь с зависшим потребителем, HTTP API, команды проверки и растущая очередь. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
cat > monitor_utils.py <<'EOF'
import base64
import json
import urllib.error
import urllib.request

import pika

AUTH = {"Authorization": "Basic " + base64.b64encode(b"guest:guest").decode()}  # lab image only


def http_get(url):
    """Return (status, body) of an HTTP GET with the lab credentials."""
    try:
        request = urllib.request.Request(url, headers=AUTH)
        with urllib.request.urlopen(request, timeout=10) as response:
            return response.status, response.read().decode()
    except urllib.error.HTTPError as error:
        return error.code, error.read().decode()


def api(path):
    """Call the management HTTP API and parse the JSON answer."""
    return json.loads(http_get("http://localhost:15672/api" + path)[1])


def connect(name):
    """Open a connection that carries a readable name in the management UI."""
    return pika.Connection(pika.ConnectionParameters(
        "localhost", client_properties={"connection_name": name}))
EOF
```

```bash
cat > stuck_consumer.py <<'EOF'
import time

from monitor_utils import connect

connection = connect("monitor-demo")
channel = connection.channel()
channel.queue_declare("mon", durable=True)
channel.queue_purge("mon")
for i in range(10):
    channel.basic_publish("", "mon", f"m{i}".encode())

worker = connection.channel()  # takes 3 messages and never acknowledges them
worker.basic_qos(prefetch_count=3)
worker.basic_consume("mon", lambda *args: None)
print("holding the consumer open; press Ctrl+C to stop")
while True:
    time.sleep(1)
EOF
python stuck_consumer.py > stuck.log 2>&1 &
echo $! > stuck.pid
sleep 8
cat stuck.log
```

```text
holding the consumer open; press Ctrl+C to stop
```

**Проверка:** Потребитель работает в фоне и ничего не подтверждает.

## Часть 2. HTTP API управления

```bash
cat > api_queue.py <<'EOF'
from monitor_utils import api

queue = api("/queues/%2F/mon")  # %2F is the default virtual host "/"
print({key: queue.get(key) for key in
       ("messages", "messages_ready", "messages_unacknowledged", "consumers", "state", "type")})

totals = api("/vhosts/%2F")
print("vhost totals:", {key: totals[key] for key in ("messages", "messages_ready", "messages_unacknowledged")})
EOF
python api_queue.py
```

```text
{'messages': 10, 'messages_ready': 7, 'messages_unacknowledged': 3, 'consumers': 1, 'state': 'running', 'type': 'classic'}
vhost totals: {'messages': 10, 'messages_ready': 7, 'messages_unacknowledged': 3}
```

**Проверка:** 10 сообщений: 7 готовых и 3 неподтверждённых.

## Часть 3. Соединения, каналы, потребители

```bash
cat > api_clients.py <<'EOF'
from monitor_utils import api

print("connections:", [c["client_properties"].get("connection_name") for c in api("/connections")])
print("channels:", sorted((c["number"], c["prefetch_count"], c["messages_unacknowledged"])
                          for c in api("/channels")))
print("consumers:", [(c["queue"]["name"], c["prefetch_count"], c["ack_required"])
                     for c in api("/consumers")])
EOF
python api_clients.py
```

```text
connections: ['monitor-demo']
channels: [(1, 0, 0), (2, 3, 3)]
consumers: [('mon', 3, True)]
```

**Проверка:** Видны соединение, каналы и потребитель с его prefetch.

## Часть 4. Командная строка

```bash
docker exec rmq-practice rabbitmqctl list_queues name messages_ready messages_unacknowledged consumers
docker exec rmq-practice rabbitmq-diagnostics check_running
docker exec rmq-practice rabbitmqctl list_consumers
```

```text
Timeout: 60.0 seconds ...
Listing queues for vhost / ...
name	messages_ready	messages_unacknowledged	consumers
mon	7	3	1
Checking if RabbitMQ is running on node rabbit@rmq-practice ...
RabbitMQ on node rabbit@rmq-practice is fully booted and running
Listing consumers in vhost / ...
queue_name	channel_pid	consumer_tag	ack_required	prefetch_count	active	arguments
mon	<rabbit@rmq-practice.1798636764.1179.0>	ctag2.29923ab167a146be856d76f0a4e22d52	true	3	true	[]
```

**Проверка:** То же из командной строки.

## Часть 5. Проверка здоровья

```bash
cat > health.py <<'EOF'
import json

from monitor_utils import http_get

status, body = http_get("http://localhost:15672/api/health/checks/alarms")
print("health check:", status, json.loads(body)["status"])
EOF
python health.py
```

```text
health check: 200 ok
```

**Проверка:** Проверка здоровья отвечает 200.

## Часть 6. Что делать, когда очередь растёт

```bash
cat > growing.py <<'EOF'
import threading
import time

from monitor_utils import api, connect

publisher = connect("shop-publisher")
pub_channel = publisher.channel()
pub_channel.queue_declare("growing", durable=True)
pub_channel.queue_purge("growing")

consumer = connect("slow-consumer")
con_channel = consumer.channel()
con_channel.basic_qos(prefetch_count=5)


def on_message(ch, method, properties, body):
    time.sleep(0.1)  # about 10 messages per second
    ch.basic_ack(method.delivery_tag)


con_channel.basic_consume("growing", on_message)

for second in range(1, 21):  # about 50 messages per second
    for _ in range(50):
        pub_channel.basic_publish("", "growing", b"order")
    time.sleep(1)
    if second in (10, 20):  # read while the load is still running
        queue = api("/queues/%2F/growing")
        print(f"after {second:>2} s: ready={queue['messages_ready']:>4}, "
              f"unacked={queue['messages_unacknowledged']}, consumers={queue['consumers']}")

pub_channel.queue_delete("growing")
publisher.close()
consumer.close()
EOF
python growing.py
```

```text
after 10 s: ready= 196, unacked=5, consumers=1
after 20 s: ready= 596, unacked=5, consumers=1
```

**Проверка:** Число готовых растёт: потребитель не успевает.

## Убрать за собой

```bash
kill $(cat stuck.pid) 2>/dev/null      # stuck_consumer.py
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Мониторинг и эксплуатация](overview.ru.md)
