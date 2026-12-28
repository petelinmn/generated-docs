---
title: "Практикум: Pub/Sub и потоки"
lang: ru
track: redis
kind: module
doc: practice
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, xadd, xread, consumer-groups, xack]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Практикум: Pub/Sub и потоки

🌐 **Русский** · [English](practice.en.md)

Рассылка без сохранения и потоки с группами потребителей и подтверждениями. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Pub/Sub

```bash
r PUBLISH news lost                       # nobody listens: the message is gone
docker exec redis-practice sh -c 'timeout 3 redis-cli SUBSCRIBE news > /tmp/sub.txt' &
sleep 1; r PUBLISH news hello; wait
docker exec redis-practice cat /tmp/sub.txt
```

```text
(integer) 0
(integer) 1
subscribe
news
1
message
news
hello
```

## Часть 2. Поток

```bash
r XADD orders 1-0 item apple qty 2
r XADD orders 2-0 item pear qty 1
r XLEN orders
r XADD orders 1-0 item old                # ids only grow
r XRANGE orders - + COUNT 1
r XREAD STREAMS orders 1-0
```

```text
"1-0"
"2-0"
(integer) 2
(error) ERR The ID specified in XADD is equal or smaller than the target stream top item
1) 1) "1-0"
   2) 1) "item"
      2) "apple"
      3) "qty"
      4) "2"
1) 1) "orders"
   2) 1) 1) "2-0"
         2) 1) "item"
            2) "pear"
            3) "qty"
            4) "1"
```

## Часть 3. Группа потребителей

```bash
for i in 1 2 3 4; do r XADD jobs $i-0 task $i > /dev/null; done
r XGROUP CREATE jobs workers 0
r XREADGROUP GROUP workers alice COUNT 2 STREAMS jobs '>'
r XREADGROUP GROUP workers bob COUNT 1 STREAMS jobs '>'
r XPENDING jobs workers
r XACK jobs workers 1-0
r XREADGROUP GROUP workers alice STREAMS jobs 0       # what alice has not acknowledged
```

```text
OK
1) 1) "jobs"
   2) 1) 1) "1-0"
         2) 1) "task"
            2) "1"
      2) 1) "2-0"
         2) 1) "task"
            2) "2"
1) 1) "jobs"
   2) 1) 1) "3-0"
         2) 1) "task"
            2) "3"
1) (integer) 3
2) "1-0"
3) "3-0"
4) 1) 1) "alice"
      2) "2"
   2) 1) "bob"
      2) "1"
(integer) 1
1) 1) "jobs"
   2) 1) 1) "2-0"
         2) 1) "task"
            2) "2"
```

## Часть 4. Забрать зависшие сообщения

```bash
sleep 2
r XAUTOCLAIM jobs workers bob 1000 0                  # idle for more than 1 s: move to bob
r XPENDING jobs workers - + 10
```

```text
1) "0-0"
2) 1) 1) "2-0"
      2) 1) "task"
         2) "2"
   2) 1) "3-0"
      2) 1) "task"
         2) "3"
3) (empty array)
1) 1) "2-0"
   2) "bob"
   3) (integer) 432
   4) (integer) 3
2) 1) "3-0"
   2) "bob"
   3) (integer) 432
   4) (integer) 2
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
