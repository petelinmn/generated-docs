---
title: "Practicum: strings and keys"
lang: en
track: redis
kind: module
doc: practice
slug: 02-strings-and-keys
part: 1
tags: [redis, string, counter, scan, conditional-write, mset]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Practicum: strings and keys

🌐 [Русский](practice.ru.md) · **English**

Multi-key commands, parts of strings, numbers, compare-and-set and walking the keys with SCAN. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. Several keys

```bash
r MSET x 1 y 2
r MGET x y nothing
r MSETNX y 3 z 4              # nothing is written if any key exists
r EXISTS z
r MSETEX 2 a 1 b 2 EX 100
r TTL a
```

```text
OK
1) "1"
2) "2"
3) (nil)
(integer) 0
(integer) 0
(integer) 1
(integer) 100
```

## Part 2. Parts of a string

```bash
r APPEND log a
r APPEND log b
r GET log
r SET s "Hello, Redis"
r GETRANGE s 0 4
r GETRANGE s -5 -1
r SETRANGE s 7 World
r GET s
```

```text
(integer) 1
(integer) 2
"ab"
OK
"Hello"
"Redis"
(integer) 12
"Hello, World"
```

## Part 3. Numbers

```bash
r SET i 5
r INCRBY i -2
r DECRBY i 10
r INCRBYFLOAT price 10.50
r INCRBYFLOAT price -0.25
```

```text
OK
(integer) 3
(integer) -7
"10.5"
"10.25"
```

## Part 4. Compare and set

```bash
r SET token abc
r SET token new IFEQ wrong
r SET token new IFEQ abc
r GET token
r DELEX token IFEQ wrong
r DELEX token IFEQ new
r EXISTS token
```

```text
OK
(nil)
OK
"new"
(integer) 0
(integer) 1
(integer) 0
```

## Part 5. Walking the keys

`KEYS *` blocks the server for the whole walk; production systems use `SCAN`.

```bash
r FLUSHDB
for i in $(seq 1 8); do r SET user:$i x > /dev/null; done
r SCAN 0 MATCH 'user:*' COUNT 3
r --scan --pattern 'user:*' | wc -l
```

```text
OK
1) "9"
2) 1) "user:1"
   2) "user:3"
   3) "user:2"
8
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
