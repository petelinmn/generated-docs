---
title: "Practicum: caching"
lang: en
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

# Practicum: caching

🌐 [Русский](practice.ru.md) · **English**

Cache-aside by hand, hit statistics, eviction under memory pressure and protection against simultaneous recomputation. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker is required. The server runs in its own container `redis-practice` with no published ports and commands are executed by the `redis-cli` inside it. The `--no-raw` option keeps the replies looking as they do in the interactive console.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name redis-practice redis:8 > /dev/null
r() { docker exec -i redis-practice redis-cli --no-raw "$@"; }
until r PING > /dev/null 2>&1; do sleep 1; done; r PING
```

```text
PONG
```

## Part 1. Cache-aside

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

## Part 2. Hit statistics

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

## Part 3. Eviction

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

**Check:** with `allkeys-lru` old keys are evicted, with `noeviction` the write fails with an OOM error.

## Part 4. One recomputation instead of many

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

## Cleaning up

```bash
docker rm -f -v redis-practice
```

```text
redis-practice
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
