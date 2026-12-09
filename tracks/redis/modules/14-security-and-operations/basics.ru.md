---
title: "Безопасность и эксплуатация: основы"
lang: ru
track: redis
kind: module
doc: basics
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, authentication, permissions]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Безопасность и эксплуатация: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы Redis](../01-redis-basics/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на Redis 8.12.2 (`redis:8`) и redis-py 8.2.0. Примеры меняют права в учебном контейнере; на чужом сервере их не повторяйте.

## Зачем это нужно

Redis создавался для доверенной сети, и свежий сервер впускает любого, кто достучится до порта: пользователь `default` не требует пароля и может всё. Если порт доступен снаружи, посторонний прочитает, перезапишет или сотрёт все данные (`FLUSHALL`) за несколько секунд. Поэтому перед боевым запуском закрывают доступ из сети и вводят пользователей с минимальными правами.

## Что открыто по умолчанию

```text
> ACL WHOAMI
"default"
> ACL LIST
1) "user default on nopass sanitize-payload ~* &* +@all"
> CONFIG GET bind
1) "bind"
2) "* -::*"
> CONFIG GET protected-mode
1) "protected-mode"
2) "no"
```

Расшифровка строки пользователя: `default` — имя, `on` — включён, `nopass` — пароль не нужен, `~*` — доступны все ключи, `&*` — все каналы Pub/Sub, `+@all` — все команды. Параметр `bind` равен `* -::*`: сервер слушает все интерфейсы. В образе `redis:8` защищённый режим `protected-mode` выключен (в обычной установке он включён и ограничивает доступ извне, пока не заданы пароль или `bind`).

> ⚠️ Проверить: что `protected-mode` по умолчанию `yes` вне образа Docker и как именно он ограничивает доступ (по документации); здесь подтверждено только значение `no` в образе `redis:8`.

Контейнер `learn-redis` из этого курса слушает только на вашей машине, но настоящий сервер так оставлять нельзя.

## Пользователи ACL

**ACL** (Access Control List) описывает пользователей правилами. Пользователя создаёт `ACL SETUSER`:

```text
> ACL SETUSER app on >s3cret ~app:* &chan:* +@read +@write -@dangerous +set
OK
> ACL GETUSER app
 1) "flags"
 2) 1) "on"
    2) "sanitize-payload"
 3) "passwords"
 4) 1) "1ec1c26b50d5d3c58d9583181af8076655fe00756bf7285940ba3670f99fcba0"
 5) "commands"
 6) "-@all +@read +@write -@dangerous +set"
 7) "keys"
 8) "~app:*"
 9) "channels"
10) "&chan:*"
11) "selectors"
12) (empty array)
```

Основные правила:

| Правило | Что значит |
|---|---|
| `on` / `off` | пользователь включён или выключен |
| `>пароль` | добавить пароль (хранится как SHA-256, не открытым текстом) |
| `nopass` | пароль не нужен |
| `~шаблон` | разрешить ключи по шаблону (`~app:*`) |
| `&шаблон` | разрешить каналы Pub/Sub |
| `+@категория`, `-@категория` | разрешить/запретить категорию команд (`@read`, `@write`, `@dangerous`) |
| `+команда`, `-команда` | разрешить/запретить отдельную команду |

Правила применяются по порядку. Команды нового пользователя запрещены сначала (`-@all`), поэтому в списке видно `-@all +@read +@write -@dangerous +set`: сначала всё запрещено, потом разрешены чтение и запись, затем исключены опасные команды. Порядок важен: `+@all -@dangerous` — это «всё, кроме опасного», а `-@dangerous +@all` вернуло бы всё.

Войти под пользователем можно командой `AUTH пользователь пароль`, а в redis-py — параметрами клиента:

```python
import redis
app = redis.Redis(decode_responses=True, username="app", password="s3cret")
print(app.set("app:1", "x"), app.get("app:1"))
```

```text
True x
```

## Что будет, если прав не хватает

```python
for cmd in (("GET", "other"), ("FLUSHALL",), ("KEYS", "*"), ("CONFIG", "GET", "maxmemory")):
    try:
        app.execute_command(*cmd)
    except redis.ResponseError as e:
        print(cmd[0], "->", e)
```

```text
GET -> No permissions to access a key
FLUSHALL -> User app has no permissions to run the 'flushall' command
KEYS -> User app has no permissions to run the 'keys' command
CONFIG -> User app has no permissions to run the 'config|get' command
```

Две разные причины отказа: **нет права на команду** и **нет права на ключ** (ключ `other` не подходит под шаблон `app:*`). Для команд с подкомандами в сообщении указывается полное имя (`config|get`). Даже `ACL WHOAMI` для этого пользователя запрещён: категория `@dangerous` включает команды `ACL`.

## Проверка прав без выполнения

`ACL DRYRUN` отвечает, разрешена ли команда пользователю, и ничего не выполняет:

```text
> ACL DRYRUN app GET other
"User app has no permissions to access the 'other' key"
> ACL DRYRUN app GET app:1
OK
> ACL DRYRUN app FLUSHALL
"User app has no permissions to run the 'flushall' command"
```

Удобно проверять правила перед выдачей пользователя приложению.

## Журнал отказов: `ACL LOG`

Redis запоминает отказы:

```text
> ACL LOG 1
1)  1) "count"
    2) (integer) 1
    3) "reason"
    4) "key"
    5) "context"
    6) "toplevel"
    7) "object"
    8) "ro:1"
    9) "username"
   10) "rw"
   11) "age-seconds"
   12) "0.001"
   13) "client-info"
   14) "id=13 addr=172.17.0.1:50160 ..."
```

Поле `reason` — причина (`command`, `key`, `channel`, `auth`), `object` — к чему обращались, `username` — кто, `count` — сколько раз подряд. Неудачные попытки входа попадают в журнал с причиной `auth`. Размер журнала задаёт `acllog-max-len` (128), очистка — `ACL LOG RESET`.

## Удаление и защита пользователя `default`

```text
> ACL DELUSER app
(integer) 1
> ACL DELUSER default
(error) ERR The 'default' user cannot be removed
```

Пользователя `default` удалить нельзя, но можно изменить: задать ему пароль или отключить. Отключение требует осторожности (см. [подвохи](expert.ru.md#1-acl-setuser-default-off-запирает-сервер)): без другого пользователя с правами администратора вы потеряете доступ. Надёжный порядок — сначала создать администратора, проверить вход, затем закрывать `default`.

## Что выбрать

| Задача | Средство |
|---|---|
| Закрыть сервер от посторонних | `bind` на нужный интерфейс, firewall, отдельная сеть |
| Разные права для разных приложений | отдельные пользователи ACL и префиксы ключей |
| Узнать, почему отказали | `ACL LOG`, `ACL DRYRUN` |
| Сгенерировать надёжный пароль | `ACL GENPASS` |
| Шифрование канала | TLS (см. [продвинутый уровень](advanced.ru.md#tls)) |

## Частые ошибки новичков

- ❌ Оставлять `default` без пароля на сервере, доступном из сети → ✅ закрыть сеть и создать пользователей.
- ❌ Выдавать приложению `+@all` → ✅ только нужные категории и шаблоны ключей.
- ❌ Придумывать пароли вручную → ✅ `ACL GENPASS`.
- ❌ Отключить `default`, не проверив другого администратора → ✅ сначала проверьте вход.
- ❌ Считать ACL защитой от внешней сети → ✅ это второй слой после сетевой изоляции.

## Связанные материалы

- Назад: [13 · Производительность и память](../13-performance-and-memory/overview.ru.md). Дальше: [продвинутая теория](advanced.ru.md).
- [01 · Основы Redis](../01-redis-basics/overview.ru.md); [Kubernetes](../../../kubernetes/overview.ru.md) для хранения секретов и сетевых политик.

## Источники

- [ACL](https://redis.io/docs/latest/operate/oss_and_stack/management/security/acl/), [Security](https://redis.io/docs/latest/operate/oss_and_stack/management/security/)
- [`ACL SETUSER`](https://redis.io/docs/latest/commands/acl-setuser/), [`ACL DRYRUN`](https://redis.io/docs/latest/commands/acl-dryrun/), [`ACL LOG`](https://redis.io/docs/latest/commands/acl-log/)
