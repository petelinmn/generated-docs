---
title: "Practicum: Redis internals"
lang: en
track: redis
kind: module
doc: practice
slug: 15-internals
part: 3
tags: [redis, internals, resp, event-loop, expiry, embstr]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Practicum: Redis internals

🌐 [Русский](practice.ru.md) · **English**

Value encodings and the thresholds that change them, server threads and the lazy and active removal of expired keys. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. Encodings

```bash
r SET n 123;  r OBJECT ENCODING n
r SET s hello; r OBJECT ENCODING s
r SET l "$(printf 'x%.0s' $(seq 1 60))"; r OBJECT ENCODING l
r HSET h a 1; r OBJECT ENCODING h
r SADD ints 1 2 3; r OBJECT ENCODING ints
r ZADD z 1 a; r OBJECT ENCODING z
r RPUSH q a b c; r OBJECT ENCODING q
```

```text
OK
"int"
OK
"embstr"
OK
"raw"
(integer) 1
"listpack"
(integer) 3
"intset"
(integer) 1
"listpack"
(integer) 3
"listpack"
```

## Part 2. Thresholds

```bash
r CONFIG GET hash-max-listpack-entries
r CONFIG GET hash-max-listpack-value
r HSET h long "$(printf 'x%.0s' $(seq 1 65))"
r OBJECT ENCODING h                  # a long value turns the listpack into a hashtable
r SADD ints abc; r OBJECT ENCODING ints
```

```text
1) "hash-max-listpack-entries"
2) "512"
1) "hash-max-listpack-value"
2) "64"
(integer) 1
"hashtable"
(integer) 1
"listpack"
```

## Part 3. Threads and the event loop

```bash
docker exec redis-practice redis-cli CONFIG GET io-threads
docker exec redis-practice redis-cli INFO server | grep -E '^(redis_version|process_id|hz)'
docker exec redis-practice sh -c 'cat /proc/1/task/*/comm' | sort | uniq -c
```

```text
io-threads
1
redis_version:8.12.2
process_id:1
hz:10
      1 bio_aof
      1 bio_close_file
      1 bio_lazy_free
      2 jemalloc_bg_thd
      1 redis-server
```

## Part 4. Expired keys

```bash
for i in $(seq 1 1000); do echo "SET t:$i x PX 100"; done | docker exec -i redis-practice redis-cli --pipe | tail -1
sleep 3
r DBSIZE
docker exec redis-practice redis-cli INFO stats | grep '^expired_keys'
```

```text
errors: 0, replies: 1000
(integer) 7
expired_keys:1000
expired_keys_active:1000
```

**Check:** the keys were removed without being accessed: the server periodically samples keys that have an expiry.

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
