---
title: "Практикум: кэширование"
lang: ru
track: redis
kind: module
doc: practice
slug: 05-caching
part: 1
tags: [redis, caching, cache-aside, ttl, invalidation, hit-ratio]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Практикум: кэширование

🌐 **Русский** · [English](practice.en.md)

Cache-aside руками, статистика попаданий, вытеснение при нехватке памяти и защита от одновременного пересчёта. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Cache-aside

```bash
db() { sleep 1; echo "row-for-$1"; }        # a slow "database"
get() { v=$(docker exec redis-practice redis-cli GET "user:$1"); if [ -z "$v" ]; then v=$(db "$1"); r SET "user:$1" "$v" EX 300 > /dev/null; echo "miss $v"; else echo "hit  $v"; fi; }
get 1
get 1
r TTL user:1
r DEL user:1                                 # invalidate after an update
get 1
```

```text
miss row-for-1
hit  row-for-1
(integer) 299
(integer) 1
miss row-for-1
```

## Часть 2. Статистика попаданий

```bash
r CONFIG RESETSTAT
r SET a 1; r GET a; r GET a; r GET missing
docker exec redis-practice redis-cli INFO stats | grep -E '^keyspace_(hits|misses)'
```

```text
OK
OK
"1"
"1"
(nil)
keyspace_hits:2
keyspace_misses:1
```

## Часть 3. Вытеснение

```bash
r FLUSHALL
r CONFIG SET maxmemory 3mb
r CONFIG SET maxmemory-policy allkeys-lru
v=$(printf 'x%.0s' $(seq 1 1000))
for i in $(seq 1 3000); do echo "SET k:$i $v"; done | docker exec -i redis-practice redis-cli --pipe | tail -1
r DBSIZE
docker exec redis-practice redis-cli INFO stats | grep '^evicted_keys'
r CONFIG SET maxmemory-policy noeviction
r SET big "$v"
r CONFIG SET maxmemory 0
```

```text
OK
OK
OK
errors: 0, replies: 3000
(integer) 1392
evicted_keys:1631
OK
(error) OOM command not allowed when used memory > 'maxmemory'.
OK
```

**Проверка:** с `allkeys-lru` старые ключи вытесняются, с `noeviction` запись отклоняется с ошибкой OOM.

## Часть 4. Один пересчёт вместо многих

```bash
r SET lock:report worker-1 NX EX 10          # OK: this worker recomputes
r SET lock:report worker-2 NX EX 10          # (nil): the others wait or serve the stale value
r DEL lock:report
```

```text
OK
(nil)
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
