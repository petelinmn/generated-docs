---
title: "Практикум: Безопасность"
lang: ru
track: rabbitmq
kind: module
doc: practice
slug: 11-security
part: 3
tags: [rabbitmq, security, vhost, permissions, tls, user-tags, access-control]
versions: "RabbitMQ 4.4.2; pika 1.5.2"
status: draft
updated: 2026-12-30
---

# Практикум: Безопасность

🌐 **Русский** · [English](practice.en.md)

Виртуальный хост, пользователи, права и теги. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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
cat > sec_utils.py <<'EOF'
import subprocess

import pika

CONTAINER = "rmq-practice"


def sh(*command):
    """Run a command inside the broker container and return its output."""
    result = subprocess.run(["docker", "exec", CONTAINER, *command], capture_output=True, text=True)
    return (result.stdout + result.stderr).strip()


def connect(user, password, vhost="shop"):
    return pika.Connection(pika.ConnectionParameters(
        "localhost", 5672, vhost, pika.PlainCredentials(user, password)))


def attempt(label, action):
    """Run `action` and print what the broker answered."""
    try:
        print(label, "->", action())
    except Exception as error:
        print(label, "->", type(error).__name__, str(error)[:150])
EOF
```

## Часть 2. Настройка

```bash
cat > setup_access.py <<'EOF'
from sec_utils import sh

sh("rabbitmqctl", "add_vhost", "shop")
# a new vhost is empty for everyone, including guest: grant guest access for the admin steps
sh("rabbitmqctl", "set_permissions", "-p", "shop", "guest", ".*", ".*", ".*")
sh("rabbitmqctl", "add_user", "alice", "pw1")  # lab passwords only
sh("rabbitmqctl", "add_user", "bob", "pw2")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "alice", "^app\\..*", "^app\\..*", "^app\\..*")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "bob", "^$", "^$", "^app\\.read$")
sh("rabbitmqctl", "set_user_tags", "alice", "monitoring")
print(sh("rabbitmqctl", "list_permissions", "-p", "shop"))
EOF
python setup_access.py
```

```text
Listing permissions for vhost "shop" ...
user	configure	write	read
alice	^app\..*	^app\..*	^app\..*
bob	^$	^$	^app\.read$
guest	.*	.*	.*
```

**Проверка:** Права заданы регулярными выражениями на configure, write и read.

## Часть 3. Что происходит при отказе

```bash
cat > refusals.py <<'EOF'
from sec_utils import attempt, connect

attempt("wrong password", lambda: connect("alice", "nope"))
attempt("unknown user", lambda: connect("carol", "x"))
attempt("alice on vhost '/'", lambda: connect("alice", "pw1", "/"))
EOF
python refusals.py
```

```text
wrong password -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For details see the broker logfile.' (host='
unknown user -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For details see the broker logfile.' (host='
alice on vhost '/' -> ProbableAccessDeniedError ConnectionClosedByBroker: (530) "NOT_ALLOWED - access to vhost '/' refused for user 'alice'" (host='localhost', port=5672)
```

**Проверка:** 403 — неверный вход, 530 — нет доступа к vhost.

## Часть 4. Права на операции

```bash
cat > operations.py <<'EOF'
import time

from sec_utils import attempt, connect

alice = connect("alice", "pw1")
bob = connect("bob", "pw2")

attempt("alice declares app.q", lambda: alice.channel().queue_declare("app.q", durable=True).method.queue)
attempt("alice declares other.q", lambda: alice.channel().queue_declare("other.q"))
attempt("bob declares app.read", lambda: bob.channel().queue_declare("app.read"))


def publish_and_check(connection, exchange, key):
    channel = connection.channel()
    channel.basic_publish(exchange, key, b"x")  # publishing is asynchronous: no error here
    time.sleep(0.5)
    return "channel open = " + str(channel.is_open)


attempt("bob publishes to app.ex", lambda: publish_and_check(bob, "app.ex", "k"))
alice.close() if alice.is_open else None
bob.close() if bob.is_open else None
EOF
python operations.py
```

```text
alice declares app.q -> app.q
alice declares other.q -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'other.q' in vhost 'shop' refused for user 'alice'")
bob declares app.read -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'app.read' in vhost 'shop' refused for user 'bob'")
bob publishes to app.ex -> channel open = False
```

**Проверка:** Запрещённая операция закрывает канал.

```bash
cat > default_exchange.py <<'EOF'
import time

from sec_utils import connect, sh


def publish_and_check(connection, exchange, key):
    channel = connection.channel()
    channel.basic_publish(exchange, key, b"x")
    time.sleep(0.5)
    return "channel open = " + str(channel.is_open)


admin = connect("guest", "guest").channel()
admin.exchange_declare("app.ex", "direct", durable=True)
admin.queue_declare("app.read", durable=True)
admin.queue_bind("app.read", "app.ex", "app.read")


def depth():
    return admin.queue_declare("app.read", passive=True).method.message_count


alice = connect("alice", "pw1")
print("publish to default exchange:", publish_and_check(alice, "", "app.read"))
print("publish to app.ex:", publish_and_check(alice, "app.ex", "app.read"), "| depth =", depth())

# let alice write to the default exchange, which is called amq.default in permission checks
sh("rabbitmqctl", "set_permissions", "-p", "shop", "alice", "^app\\..*", "^(app\\..*|amq\\.default)$", "^app\\..*")
time.sleep(1)
alice = connect("alice", "pw1")  # changing permissions closes the user's connections: reconnect
print("after granting write on amq.default:", publish_and_check(alice, "", "app.read"),
      "| depth =", depth())
EOF
python default_exchange.py
```

```text
publish to default exchange: channel open = False
publish to app.ex: channel open = True | depth = 1
after granting write on amq.default: channel open = True | depth = 2
```

**Проверка:** Публикация в обменник по умолчанию тоже требует права write.

## Часть 5. Теги и управление

```bash
cat > management_tags.py <<'EOF'
import base64
import urllib.error
import urllib.request


def management_status(user, password):
    token = base64.b64encode(f"{user}:{password}".encode()).decode()
    request = urllib.request.Request("http://localhost:15672/api/overview",
                                     headers={"Authorization": "Basic " + token})
    try:
        return urllib.request.urlopen(request).status
    except urllib.error.HTTPError as error:
        return f"HTTP {error.code}"


for user, password in (("alice", "pw1"), ("bob", "pw2"), ("guest", "guest")):
    print("management API as", user, "->", management_status(user, password))
EOF
python management_tags.py
```

```text
management API as alice -> 200
management API as bob -> HTTP 401
management API as guest -> 200
```

**Проверка:** Без тега пользователь не входит в management API.

## Часть 6. Пользователь guest

```bash
cat > step1.py <<'EOF'
from sec_utils import sh

for user in ("alice", "bob"):
    sh("rabbitmqctl", "delete_user", user)
sh("rabbitmqctl", "delete_vhost", "shop")
print(sh("rabbitmqctl", "list_users"))
EOF
python step1.py
```

```text
Listing users ...
user	tags
guest	[administrator]
```

**Проверка:** Остался только `guest`.

## Убрать за собой

```bash
docker rm -f -v rmq-practice
deactivate
cd .. && rm -r rmq-practice
```

## Связанные материалы

- [Безопасность](overview.ru.md)
