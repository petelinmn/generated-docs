---
title: "Практикум: основы Redis"
lang: ru
track: redis
kind: module
doc: practice
slug: 01-redis-basics
part: 1
tags: [redis, redis-cli, key-value, expiration, data-types]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Практикум: основы Redis

🌐 **Русский** · [English](practice.en.md)

Ключи и значения, счётчики, условная запись, время жизни ключей и базы. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Записать и прочитать

```bash
r SET greeting hello
r GET greeting
r GET missing
r EXISTS greeting missing
r DEL greeting missing
```

```text
OK
"hello"
(nil)
(integer) 1
(integer) 1
```

## Часть 2. Счётчики и условная запись

```bash
r SET counter 10
r INCR counter
r INCRBY counter 5
r SET greeting hi NX          # only if the key does not exist
r SET greeting hi2 NX
r SET greeting hi3 XX         # only if it exists
r GET greeting
```

```text
OK
(integer) 11
(integer) 16
OK
(nil)
OK
"hi3"
```

## Часть 3. Типы

```bash
r LPUSH jobs a b
r TYPE jobs
r GET jobs                    # a list command is needed for a list
r INCR greeting               # not a number
```

```text
(integer) 2
list
(error) WRONGTYPE Operation against a key holding the wrong kind of value
(error) ERR value is not an integer or out of range
```

## Часть 4. Время жизни

```bash
r SET session:42 token123 EX 30
r TTL session:42
r PERSIST session:42
r TTL session:42              # -1: no expiration
r TTL missing                 # -2: no key
r SET short x PX 1000; sleep 2; r GET short
```

```text
OK
(integer) 29
(integer) 1
(integer) -1
(integer) -2
OK
(nil)
```

## Часть 5. Базы данных

Базы с номерами 0–15 разделяют ключи, но не изолируют нагрузку и права.

```bash
r -n 1 SET other 1
r -n 1 DBSIZE
r DBSIZE
```

```text
OK
(integer) 1
(integer) 4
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
