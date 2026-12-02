---
title: "Безопасность: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 11-security
part: 3
tags: [rabbitmq, security, vhost, users, permissions, access-refused, user-tags]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Безопасность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md), [09 · Мониторинг](../09-monitoring/basics.ru.md) · **Время:** ~1,5 ч

## Как проверялся код

Один узел RabbitMQ 4.4.1 в Docker (`rabbitmq:4-management`, контейнер `rabbit`) и pika 1.5.0; выводы скопированы из запусков. **Все учётные записи — учебные и удаляются после опыта.** Пароли в примерах — заглушки. Общая заготовка с помощниками: `sh` выполняет команду в контейнере, `conn` открывает соединение с заданными учётными данными, `attempt` печатает ответ брокера.

```python
import base64, json, subprocess, time, urllib.error, urllib.request
import pika

CONTAINER = "rabbit"

def sh(*cmd):                                    # run a command inside the container
    r = subprocess.run(["docker", "exec", CONTAINER, *cmd], capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def conn(user, pw, vhost="shop", port=5672, **kw):
    return pika.Connection(pika.ConnectionParameters(
        "localhost", port, vhost, pika.PlainCredentials(user, pw), **kw))

def attempt(label, fn):
    """Run fn and print what the broker answered."""
    try:
        print(label, "->", fn())
    except Exception as e:
        print(label, "->", type(e).__name__, str(e)[:110])
```

## Три уровня доступа

| Что | Для чего |
|---|---|
| **vhost** (виртуальный хост) | изолированное пространство имён: свои обменники, очереди, привязки и права |
| **пользователь** | учётная запись с паролем |
| **права** (`configure`/`write`/`read`) | три регулярных выражения на пару «пользователь — vhost» |

Регулярное выражение сопоставляется с **именем** ресурса (обменника или очереди):

| Право | Что разрешает |
|---|---|
| `configure` | объявлять и удалять ресурсы |
| `write` | публиковать в обменник (проверено) |
| `read` | читать из очереди: `basic_get`, `basic_consume`, очистка `queue_purge` (проверено на `bob`) |

Какие права нужны для операций (таблица документации; пометки «проверено» — запуском в [экспертной теории](expert.ru.md#какие-права-нужны-для-операций)):

| Операция | Нужное право |
|---|---|
| `exchange_declare`, `exchange_delete` | `configure` на обменник |
| `queue_declare`, `queue_delete` | `configure` на очередь |
| `queue_bind`, `queue_unbind` | `write` на очередь и `read` на обменник |
| `basic_publish` | `write` на обменник |
| `basic_get`, `basic_consume`, `queue_purge` | `read` на очередь |

Обменник по умолчанию (пустое имя) при проверке прав называется `amq.default`.

## Настройка

```python
sh("rabbitmqctl", "add_vhost", "shop")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "guest", ".*", ".*", ".*")   # a new vhost is empty for everyone
sh("rabbitmqctl", "add_user", "alice", "pw1")
sh("rabbitmqctl", "add_user", "bob", "pw2")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "alice", "^app\\..*", "^app\\..*", "^app\\..*")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "bob", "^$", "^$", "^app\\.read$")
sh("rabbitmqctl", "set_user_tags", "alice", "monitoring")
print(sh("rabbitmqctl", "list_permissions", "-p", "shop"))
```

Новый vhost пуст для всех, в том числе для `guest`: ему права нужно выдать отдельно (в примере — чтобы дальше выполнять административные действия).
```text
Listing permissions for vhost "shop" ...
user	configure	write	read
alice	^app\..*	^app\..*	^app\..*
bob	^$	^$	^app\.read$
guest	.*	.*	.*
```

`alice` работает только с ресурсами `app.*`, `bob` может лишь читать очередь `app.read`; пустое выражение `^$` не разрешает ничего.

## Что происходит при отказе

```python
attempt("wrong password", lambda: conn("alice", "nope"))
attempt("unknown user", lambda: conn("carol", "x"))
attempt("alice on vhost '/' (no permissions)", lambda: conn("alice", "pw1", "/"))
```

```text
wrong password -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For
unknown user -> ProbableAuthenticationError ConnectionClosedByBroker: (403) 'ACCESS_REFUSED - Login was refused using authentication mechanism PLAIN. For
alice on vhost '/' (no permissions) -> ProbableAccessDeniedError ConnectionClosedByBroker: (530) "NOT_ALLOWED - access to vhost '/' refused for user 'alice'" (host='localhost'
```

- Неверный пароль и неизвестный пользователь дают **одинаковую** ошибку `403 ACCESS_REFUSED`: брокер не подсказывает, существует ли пользователь.
- Отсутствие прав на vhost — `530 NOT_ALLOWED`, закрывается соединение.

## Права на операции

```python
alice = conn("alice", "pw1")
bob = conn("bob", "pw2")

attempt("alice declares app.q", lambda: alice.channel().queue_declare("app.q", durable=True).method.queue)
attempt("alice declares other.q (outside regex)", lambda: alice.channel().queue_declare("other.q"))
attempt("bob declares app.read (no configure)", lambda: bob.channel().queue_declare("app.read"))

def publish_and_see(connection, exchange, key):
    ch = connection.channel()
    ch.basic_publish(exchange, key, b"x")
    time.sleep(0.5)
    return "channel open = " + str(ch.is_open)

attempt("bob publishes (no write)", lambda: publish_and_see(bob, "app.ex", "k"))
```

```text
alice declares app.q -> app.q
alice declares other.q (outside regex) -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'other.q' in vhost 'shop' refused for user 'alice'")
bob declares app.read (no configure) -> ChannelClosedByBroker (403, "ACCESS_REFUSED - configure access to queue 'app.read' in vhost 'shop' refused for user 'bob'")
bob publishes (no write) -> channel open = False
```

Нарушение прав закрывает **канал** с `403 ACCESS_REFUSED`; соединение остаётся.

### Публикация в очередь через обменник по умолчанию

Публикация `basic_publish("", "app.read", …)` идёт в обменник по умолчанию (`amq.default`), и для неё нужно право `write` на него. У `alice` выражение `^app\..*` его не покрывает, поэтому канал закрылся без ошибки на стороне вызова:

```python
admin = pika.Connection(pika.ConnectionParameters("localhost", 5672, "shop", pika.PlainCredentials("guest", "guest")))
a = admin.channel()
a.exchange_declare("app.ex", "direct", durable=True)
a.queue_declare("app.read", durable=True)
a.queue_bind("app.read", "app.ex", "app.read")

def depth():
    return a.queue_declare("app.read", passive=True).method.message_count

print("publish to default exchange:", publish_and_see(alice, "", "app.read"))
print("publish to app.ex:", publish_and_see(alice, "app.ex", "app.read"), "depth =", depth())
sh("rabbitmqctl", "set_permissions", "-p", "shop", "alice", "^app\\..*", "^(app\\..*|amq\\.default)$", "^app\\..*")
time.sleep(1)
alice = conn("alice", "pw1")                              # permissions are cached per connection
print("after granting write on amq.default:", publish_and_see(alice, "", "app.read"), "depth =", depth())
```

```text
publish to default exchange: channel open = False
publish to app.ex: channel open = True depth = 1
after granting write on amq.default: channel open = True depth = 2
```

Публикация через `app.ex` (под выражение) сработала; после выдачи права на `amq.default` сработала и публикация в очередь напрямую. **Публикация асинхронна, поэтому отказ виден только по закрытию канала** ([модуль 05](../05-reliability/advanced.ru.md#ошибки-при-которых-подтверждения-не-будет)).

## Теги и управление

Теги (`monitoring`, `administrator`, …) определяют доступ к плагину управления:

```python
def mgmt(user, pw):
    req = urllib.request.Request("http://localhost:15672/api/overview", headers={
        "Authorization": "Basic " + base64.b64encode(f"{user}:{pw}".encode()).decode()})
    try:
        return urllib.request.urlopen(req).status
    except urllib.error.HTTPError as e:
        return f"HTTP Error {e.code}"

for user, pw in (("alice", "pw1"), ("bob", "pw2"), ("guest", "guest")):
    print("mgmt", user, mgmt(user, pw))
```

```text
mgmt alice 200
mgmt bob HTTP Error 401
mgmt guest 200
```

Пользователь с тегом `monitoring` читает API, пользователь без тегов в API не допускается (401), а `guest` имеет тег `administrator`.

## Пользователь `guest`

В образе `rabbitmq:4-management` параметр `loopback_users` пуст (`{loopback_users,[]}`), поэтому `guest`/`guest` принимается и с хоста через проброшенный порт. **Это учебная настройка:** в нормальной установке `guest` разрешён только с `localhost`, а в рабочей системе его удаляют или меняют пароль.

Образ кладёт в `/etc/rabbitmq/conf.d/10-defaults.conf` строку `loopback_users.guest = false`. Если задать `loopback_users.guest = true` (поведение самого брокера по умолчанию) и перезапустить приложение, вход `guest` с хоста через проброшенный порт отклоняется: `403 ACCESS_REFUSED`, а в журнале — `PLAIN login refused: user 'guest' can only connect via localhost` (проверено). Документация советует в рабочей системе удалить `guest` и создать отдельного пользователя на каждое приложение.

## Типичные ошибки новичков

- ❌ Оставить `guest`/`guest` → ✅ создать своих пользователей и удалить `guest`.
- ❌ Выдавать `.*` везде → ✅ минимальные регулярные выражения под приложение.
- ❌ Одно приложение — один общий vhost → ✅ vhost-ы для изоляции.
- ❌ Забыть право на `amq.default` при публикации в очередь → ✅ право `write` на него или публикация через свой обменник.
- ❌ Ожидать исключение при отказе в публикации → ✅ смотреть закрытие канала.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — TLS
- Раньше: [09 · Мониторинг и эксплуатация](../09-monitoring/basics.ru.md), [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md)
- Следующий модуль: [12 · Federation и Shovel](../12-federation-and-shovel/overview.ru.md)
- Аналог в другом треке: [Linux](../../../linux/overview.ru.md)

## Источники

- [Authentication, Authorisation, Access Control](https://www.rabbitmq.com/docs/access-control)
- [Virtual Hosts](https://www.rabbitmq.com/docs/vhosts)
- [Production Checklist](https://www.rabbitmq.com/docs/production-checklist)
