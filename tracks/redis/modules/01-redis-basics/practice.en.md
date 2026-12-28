---
title: "Practicum: Redis basics"
lang: en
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

# Practicum: Redis basics

🌐 [Русский](practice.ru.md) · **English**

Keys and values, counters, conditional writes, expiration and databases. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. Write and read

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

## Part 2. Counters and conditional writes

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

## Part 3. Types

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

## Part 4. Expiration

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

## Part 5. Databases

Databases numbered 0–15 separate keys but do not isolate load or permissions.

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
