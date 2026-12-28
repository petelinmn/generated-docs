---
title: "Практикум: производительность и память"
lang: ru
track: redis
kind: module
doc: practice
slug: 13-performance-and-memory
part: 3
tags: [redis, performance, pipelining, slowlog, memory, scan, benchmark]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Практикум: производительность и память

🌐 **Русский** · [English](practice.en.md)

Нагрузочный тест, конвейер, медленные команды, память и большие ключи. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Конвейер

```bash
docker exec redis-practice redis-benchmark -q -n 100000 -t set,get -P 1 | tr '\r' '\n' | grep 'requests per second'
docker exec redis-practice redis-benchmark -q -n 100000 -t set,get -P 16 | tr '\r' '\n' | grep 'requests per second'
```

```text
SET: 91074.68 requests per second, p50=0.271 msec
GET: 101936.80 requests per second, p50=0.247 msec
SET: 952381.00 requests per second, p50=0.711 msec
GET: 1265822.75 requests per second, p50=0.519 msec
```

## Часть 2. Медленные команды

```bash
for i in $(seq 1 100000); do echo "SET key:$i $i"; done | docker exec -i redis-practice redis-cli --pipe | tail -1
r CONFIG SET slowlog-log-slower-than 1000
r SLOWLOG RESET
docker exec redis-practice redis-cli KEYS '*' > /dev/null        # walks the whole keyspace at once
r SLOWLOG GET 1
r SCAN 0 COUNT 10 | head -3
```

```text
errors: 0, replies: 100000
OK
OK
1) 1) (integer) 0
   2) (integer) 1798481802
   3) (integer) 11181
   4) 1) "KEYS"
      2) "*"
   5) "127.0.0.1:44906"
   6) ""
...
1) "106496"
2)  1) "key:7820"
    2) "key:2598"
```

## Часть 3. Память

```bash
docker exec redis-practice redis-cli INFO memory | grep -E '^(used_memory_human|used_memory_rss_human|mem_fragmentation_ratio|maxmemory_policy)'
r MEMORY USAGE key:1
r OBJECT ENCODING key:1
```

```text
used_memory_human:6.18M
used_memory_rss_human:29.84M
maxmemory_policy:noeviction
mem_fragmentation_ratio:4.84
(integer) 24
"int"
```

## Часть 4. Большие ключи

```bash
for i in $(seq 1 5000); do echo "RPUSH biglist item-$i"; done | docker exec -i redis-practice redis-cli --pipe | tail -1
docker exec redis-practice redis-cli --bigkeys | grep -E '^Biggest'
r UNLINK biglist                  # frees memory in the background, unlike DEL
```

```text
errors: 0, replies: 5000
Biggest   list found "biglist" has 5000 items
Biggest string found "key:100000" has 6 bytes
(integer) 1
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
