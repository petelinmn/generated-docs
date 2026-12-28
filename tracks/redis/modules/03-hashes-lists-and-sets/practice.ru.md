---
title: "Практикум: хеши, списки и множества"
lang: ru
track: redis
kind: module
doc: practice
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, queue]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Практикум: хеши, списки и множества

🌐 **Русский** · [English](practice.en.md)

Объект в хеше, очередь в списке и операции над множествами. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Хеш

```bash
r HSET user:1 name Alice age 30 city Paris
r HSET user:1 age 31 email a@x.io       # 1: only email is new
r HGET user:1 name
r HMGET user:1 name zip age
r HGETALL user:1
r HDEL user:1 city zip
r HINCRBY user:1 age 1
r HSETNX user:1 name Bob
```

```text
(integer) 3
(integer) 1
"Alice"
1) "Alice"
2) (nil)
3) "31"
1) "name"
2) "Alice"
3) "age"
4) "31"
5) "city"
6) "Paris"
7) "email"
8) "a@x.io"
(integer) 1
(integer) 32
(integer) 0
```

## Часть 2. Список

```bash
r RPUSH q a b c
r LPUSH q z
r LRANGE q 0 -1
r LLEN q
r LINDEX q -1
r LPOP q
r RPOP q 2
r LPOP nolist
```

```text
(integer) 3
(integer) 4
1) "z"
2) "a"
3) "b"
4) "c"
(integer) 4
"c"
"z"
1) "c"
2) "b"
(nil)
```

## Часть 3. Блокирующее чтение очереди

```bash
( sleep 1; r LPUSH work job-1 > /dev/null ) &
r BLPOP work 5                 # waits until the element appears
wait
```

```text
1) "work"
2) "job-1"
```

## Часть 4. Множества

```bash
r SADD a 1 2 3 4
r SADD b 3 4 5
r SISMEMBER a 2
r SINTER a b
r SUNION a b
r SDIFF a b
r SREM a 1 9
r SCARD a
```

```text
(integer) 4
(integer) 3
(integer) 1
1) "3"
2) "4"
1) "1"
2) "2"
3) "3"
4) "4"
5) "5"
1) "1"
2) "2"
(integer) 1
(integer) 3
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
