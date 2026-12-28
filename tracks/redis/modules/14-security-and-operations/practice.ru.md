---
title: "Практикум: безопасность и эксплуатация"
lang: ru
track: redis
kind: module
doc: practice
slug: 14-security-and-operations
part: 3
tags: [redis, security, acl, authentication, permissions]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Практикум: безопасность и эксплуатация

🌐 **Русский** · [English](practice.en.md)

ACL-пользователь с минимальными правами, проверка прав, журнал отказов и отключение пользователя по умолчанию. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер запускается в своём контейнере `redis-practice` без открытых портов, команды выполняет `redis-cli` внутри него. Ключ `--no-raw` сохраняет тот же вид ответов, что и в интерактивной консоли.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name redis-practice redis:8 > /dev/null
r() { docker exec -i redis-practice redis-cli --no-raw "$@"; }
until r PING > /dev/null 2>&1; do sleep 1; done; r PING
```

```text
PONG
```

## Часть 1. Что открыто сейчас

```bash
r ACL WHOAMI
r ACL LIST
r CONFIG GET protected-mode
```

```text
"default"
1) "user default on nopass sanitize-payload ~* &* +@all"
1) "protected-mode"
2) "no"
```

## Часть 2. Пользователь приложения

Пароль `s3cret` — учебный.

```bash
r ACL SETUSER app on '>s3cret' '~app:*' '&chan:*' +@read +@write -@dangerous
r ACL DRYRUN app GET app:1
r ACL DRYRUN app GET other
r ACL DRYRUN app FLUSHALL
a() { docker exec -i redis-practice redis-cli --no-raw --user app --pass s3cret --no-auth-warning "$@"; }
a SET app:1 ok
a GET other
a CONFIG GET save
r ACL LOG 1 | head -12
```

```text
OK
OK
"User app has no permissions to access the 'other' key"
"User app has no permissions to run the 'flushall' command"
OK
(error) NOPERM No permissions to access a key
(error) NOPERM User app has no permissions to run the 'config|get' command
1)  1) "count"
    2) (integer) 1
    3) "reason"
    4) "command"
    5) "context"
    6) "toplevel"
    7) "object"
    8) "config|get"
    9) "username"
   10) "app"
   11) "age-seconds"
   12) "0.52"
```

## Часть 3. Отключить пользователя default

Сначала создают администратора, иначе управлять сервером будет некому.

```bash
r ACL SETUSER admin on '>admin-secret' '~*' '&*' +@all
r ACL SETUSER default off
r PING
docker exec -i redis-practice redis-cli --no-raw --user admin --pass admin-secret --no-auth-warning PING
docker exec -i redis-practice redis-cli --no-raw --user admin --pass admin-secret --no-auth-warning ACL SETUSER default on
r PING
```

```text
OK
OK
(error) NOAUTH Authentication required.
PONG
OK
PONG
```

## Убрать за собой

```bash
docker rm -f -v redis-practice
```

```text
redis-practice
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
