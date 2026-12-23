---
title: "Безопасность: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 11-security
part: 3
tags: [rabbitmq, security, vhost, permissions, authentication, access-control]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Безопасность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md), [09 · Мониторинг](../09-monitoring/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

До сих пор каждый пример входил в брокер как `guest`/`guest` и мог всё. В реальной системе у магазина несколько приложений: сервис заказов публикует, склад читает, бухгалтерия смотрит только свои очереди. Если каждое приложение имеет полный доступ, ошибка или взлом любого из них позволяет читать чужие заказы, удалять очереди и останавливать остальных. Нужно, чтобы каждое приложение имело ровно те права, которые ему нужны.

Модуль отвечает на вопросы:

1. **Из чего состоит контроль доступа** в RabbitMQ: vhost, пользователь, права?
2. **Как выдать права**, чтобы приложение работало только со своими ресурсами?
3. **Как выглядят отказы** и какой операции какое право нужно?
4. **Что делать с пользователем `guest`** и как выдать доступ к веб-интерфейсу?

После модуля вы сможете создать пользователя с минимальными правами, объяснить по тексту ошибки, чего ему не хватило, и не оставить в брокере учётную запись по умолчанию. Шифрование соединения (TLS) разбирается в [продвинутой теории](advanced.ru.md). Следующий шаг — [federation и shovel](../12-federation-and-shovel/basics.ru.md).

## Три уровня доступа

Аналогия — офисное здание. **Виртуальный хост (vhost)** — отдельный этаж со своими комнатами (обменники и очереди): на одном этаже можно держать всё приложение, а другое приложение живёт на другом и не видит чужих комнат. **Пользователь** — сотрудник с пропуском (логин и пароль). **Права** — список комнат, в которые его пускают, отдельно для трёх действий: создавать и удалять (`configure`), класть (`write`) и брать (`read`).

```mermaid
flowchart LR
    U[Пользователь alice] -->|подключается к vhost shop| V{vhost shop}
    V -->|есть права на vhost?| P[Права пары<br/>alice + shop]
    P -->|configure| C[объявить, удалить]
    P -->|write| W[публиковать в обменник]
    P -->|read| R[читать из очереди]
```

| Что | Для чего |
|---|---|
| **vhost** (виртуальный хост) | изолированное пространство имён: свои обменники, очереди, привязки и права |
| **пользователь** | учётная запись с паролем |
| **права** (`configure`/`write`/`read`) | три регулярных выражения на пару «пользователь — vhost» |

Регулярное выражение сопоставляется с **именем** ресурса (обменника или очереди). Пустое выражение `^$` не разрешает ничего, `.*` разрешает всё.

| Право | Что разрешает |
|---|---|
| `configure` | объявлять и удалять ресурсы |
| `write` | публиковать в обменник |
| `read` | читать из очереди: `basic_get`, `basic_consume`, очистка `queue_purge` |

Какие права нужны для операций (таблица документации; часть строк подтверждена опытами ниже и в [экспертной теории](expert.ru.md#какие-права-нужны-для-операций)):

| Операция | Нужное право |
|---|---|
| `exchange_declare`, `exchange_delete` | `configure` на обменник |
| `queue_declare`, `queue_delete` | `configure` на очередь |
| `queue_bind`, `queue_unbind` | `write` на очередь и `read` на обменник |
| `basic_publish` | `write` на обменник |
| `basic_get`, `basic_consume`, `queue_purge` | `read` на очередь |

Обменник по умолчанию (пустое имя) при проверке прав называется `amq.default`.

## Подготовка

Нужны брокер с плагином управления (образ `rabbitmq:4-management`, контейнер `learn-rabbit`) и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). **Все учётные записи в примерах учебные, пароли — заглушки;** в конце есть шаг очистки. Общий файл `sec_utils.py`:

```python
import subprocess

import pika

CONTAINER = "learn-rabbit"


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
```

- `sh` выполняет команду внутри контейнера (администрирование идёт командой `rabbitmqctl`).
- `connect` открывает соединение от имени заданного пользователя к заданному vhost.
- `attempt` выполняет действие и печатает ответ брокера или класс ошибки.

## Настройка

`setup_access.py` создаёт vhost `shop`, двух пользователей и выдаёт права: `alice` работает только с ресурсами, имена которых начинаются на `app.`, `bob` может лишь читать очередь `app.read`.

```python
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
```

```text
Listing permissions for vhost "shop" ...
user	configure	write	read
alice	^app\..*	^app\..*	^app\..*
bob	^$	^$	^app\.read$
guest	.*	.*	.*
```

Разбор:

- Новый vhost пуст для всех, в том числе для `guest`: ему права нужно выдать отдельно (здесь — чтобы выполнять административные шаги следующих примеров).
- `alice` может объявлять, публиковать и читать только `app.*`.
- `bob` не может ни объявлять, ни публиковать (`^$` — пустое выражение не совпадает ни с чем), а читать — только очередь `app.read`.
- Пользователю `alice` ещё задан тег `monitoring`: он нужен для доступа к веб-интерфейсу (см. ниже).

## Что происходит при отказе

`refusals.py` пробует три неудачных входа.

```python
from sec_utils import attempt, connect

attempt("wrong password", lambda: connect("alice", "nope"))
attempt("unknown user", lambda: connect("carol", "x"))
attempt("alice on vhost '/'", lambda: connect("alice", "pw1", "/"))
```

```text
wrong password -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For details see the broker logfile.' (host='
unknown user -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For details see the broker logfile.' (host='
alice on vhost '/' -> ProbableAccessDeniedError ConnectionClosedByBroker: (530) "NOT_ALLOWED - access to vhost '/' refused for user 'alice'" (host='localhost', port=5672)
```

Разбор:

- Неверный пароль и неизвестный пользователь дают **одинаковую** ошибку `403 ACCESS_REFUSED`: брокер не подсказывает, существует ли пользователь. Подробности — только в журнале брокера.
- Отсутствие прав на vhost — `530 NOT_ALLOWED`; соединение закрывается.

## Права на операции

`operations.py` выполняет операции от имени `alice` и `bob`.

```python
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
```

```text
alice declares app.q -> app.q
alice declares other.q -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'other.q' in vhost 'shop' refused for user 'alice'")
bob declares app.read -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'app.read' in vhost 'shop' refused for user 'bob'")
bob publishes to app.ex -> channel open = False
```

Разбор:

- `alice` объявила `app.q` (имя подходит под выражение `configure`), но `other.q` вне выражения: `403 ACCESS_REFUSED`.
- `bob` не может даже объявить очередь `app.read`, хотя читать из неё может: объявление требует `configure`, а чтение — `read`.
- Нарушение прав закрывает **канал** с `403 ACCESS_REFUSED`, соединение остаётся. Публикация асинхронна, поэтому у вызова `basic_publish` ошибки нет: отказ виден только по закрытию канала (`channel open = False`) — [модуль 05](../05-reliability/basics.ru.md#publisher-confirms).

### Публикация в очередь через обменник по умолчанию

Публикация `basic_publish("", "app.read", …)` идёт в обменник по умолчанию (`amq.default`), и для неё нужно право `write` на него. У `alice` выражение `^app\..*` его не покрывает. `default_exchange.py` показывает, как отказ превращается в успех после выдачи права:

```python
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
```

```text
publish to default exchange: channel open = False
publish to app.ex: channel open = True | depth = 1
after granting write on amq.default: channel open = True | depth = 2
```

Разбор:

- Публикация в очередь напрямую (через `amq.default`) закрыла канал: права нет.
- Публикация через `app.ex` (имя подходит под выражение) сработала, сообщение дошло (`depth = 1`).
- После выдачи права на `amq.default` сработала и публикация в очередь напрямую (`depth = 2`). Смена прав закрывает открытые соединения пользователя (`320 CONNECTION_FORCED - permissions of user 'alice' in vhost 'shop' were changed`), поэтому после выдачи права нужно подключиться заново.

## Теги и управление

**Теги** (`monitoring`, `administrator`, `management` и другие) определяют доступ к плагину управления, а не к очередям. `management_tags.py` обращается к API от имени трёх пользователей:

```python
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
```

```text
management API as alice -> 200
management API as bob -> HTTP 401
management API as guest -> 200
```

Пользователь с тегом `monitoring` читает API; пользователь без тегов (`bob`) в API не допускается (`401`), а `guest` имеет тег `administrator`. Права на очереди и теги — независимые вещи: `bob` не пускают в интерфейс, но его права на `app.read` остаются.

## Пользователь guest

В образе `rabbitmq:4-management` файл `/etc/rabbitmq/conf.d/10-defaults.conf` содержит `loopback_users.guest = false`, поэтому `guest`/`guest` принимается и с хоста через проброшенный порт (так работали все примеры). **Это учебная настройка:** у самого брокера по умолчанию `guest` разрешён только с `localhost`, а в рабочей системе `guest` удаляют или меняют пароль, а на каждое приложение создают отдельного пользователя.

Убрать учебные записи этого модуля:

```python
from sec_utils import sh

for user in ("alice", "bob"):
    sh("rabbitmqctl", "delete_user", user)
sh("rabbitmqctl", "delete_vhost", "shop")
print(sh("rabbitmqctl", "list_users"))
```

```text
Listing users ...
user	tags
guest	[administrator]
```

## Когда использовать

| Ситуация | Решение |
|---|---|
| Несколько приложений на одном брокере | отдельный vhost на приложение или окружение |
| Приложение только публикует | `write` на нужный обменник, `configure` и `read` пустые |
| Приложение только читает | `read` на свои очереди |
| Оператору нужен веб-интерфейс | тег `monitoring` (просмотр) или `administrator` |
| Секреты в конфигурации приложения | менеджер секретов, не файл в репозитории |

| Критерий | RabbitMQ: vhost + права | [Kafka](../../../kafka/modules/11-security/basics.ru.md): ACL | База данных: роли |
|---|---|---|---|
| Единица изоляции | vhost | кластер, темы, группы | схема, база |
| Что проверяется | имя ресурса по регулярному выражению | ресурс и операция (Read, Write, Describe…) | право на объект |
| Отказ при публикации | закрытие канала | исключение авторизации | ошибка |
| Учётная запись по умолчанию | `guest` (только localhost) | нет | зависит от СУБД |

## Попробуйте сами

<details>
<summary>1. Выдайте <code>bob</code> право <code>read</code> <code>.*</code> вместо <code>^app\.read$</code>. Что изменится?</summary>

`bob` сможет читать любую очередь vhost `shop` (в том числе `app.q`), но по-прежнему не сможет ничего объявлять и публиковать. Права `configure`, `write` и `read` независимы.

</details>

<details>
<summary>2. Подключитесь как <code>alice</code> к vhost <code>shop</code>, затем удалите её права (<code>clear_permissions</code>). Продолжит ли работать открытое соединение?</summary>

Нет: брокер сразу закрывает открытое соединение с ошибкой `320 CONNECTION_FORCED - permissions of user 'alice' in vhost 'shop' were cleared`, а новое подключение отклоняется с `530 NOT_ALLOWED`. Отзыв прав действует немедленно.

</details>

<details>
<summary>3. Почему отказ в публикации не вызывает исключения в <code>basic_publish</code>?</summary>

Публикация асинхронна: клиент отправляет сообщение и не ждёт ответа, а брокер закрывает канал уже после. Заметить отказ можно по закрытию канала (`is_open == False`) или по подтверждениям издателя ([модуль 05](../05-reliability/basics.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ Оставить `guest`/`guest` → ✅ создать своих пользователей и удалить `guest`.
- ❌ Выдавать `.*` везде → ✅ минимальные регулярные выражения под приложение.
- ❌ Одно общее пространство для всех приложений → ✅ vhost-ы для изоляции.
- ❌ Забыть право на `amq.default` при публикации в очередь → ✅ право `write` на него или публикация через свой обменник.
- ❌ Ожидать исключение при отказе в публикации → ✅ смотреть закрытие канала.
- ❌ Хранить пароли в репозитории → ✅ менеджер секретов или переменные окружения.

## Итоги

- Доступ складывается из vhost, пользователя и прав `configure`/`write`/`read`, заданных регулярными выражениями по именам ресурсов.
- Неверный пароль и неизвестный пользователь дают одну ошибку; отсутствие прав на vhost — `530`, нарушение прав на операцию — закрытие канала с `403`.
- Смена или отзыв прав немедленно закрывает открытые соединения пользователя (`320`); после выдачи права подключитесь заново.
- Теги определяют доступ к веб-интерфейсу и API управления, а не к очередям.
- `guest` — учебная запись: в рабочей системе её удаляют и заводят отдельного пользователя на приложение.

**Дальше:** все эти настройки защищают доступ внутри одного брокера. Что делать, когда брокеров несколько (разные дата-центры, филиалы) и нужно передавать сообщения между ними — [модуль 12 · Federation и Shovel](../12-federation-and-shovel/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — TLS
- Раньше: [09 · Мониторинг и эксплуатация](../09-monitoring/basics.ru.md), [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md)
- Следующий модуль: [12 · Federation и Shovel](../12-federation-and-shovel/basics.ru.md)
- Аналог: [Kafka: безопасность](../../../kafka/modules/11-security/basics.ru.md), [Linux](../../../linux/overview.ru.md)

## Источники

- [Authentication, Authorisation, Access Control](https://www.rabbitmq.com/docs/access-control)
- [Virtual Hosts](https://www.rabbitmq.com/docs/vhosts)
- [Production Checklist](https://www.rabbitmq.com/docs/production-checklist)
