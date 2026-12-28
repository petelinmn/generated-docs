---
title: "Practicum: transactions and scripting"
lang: en
track: redis
kind: module
doc: practice
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, multi-exec, watch, lua, eval]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Practicum: transactions and scripting

🌐 [Русский](practice.ru.md) · **English**

MULTI/EXEC, errors inside a transaction, optimistic locking with WATCH and atomic Lua scripts. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. MULTI and EXEC

A transaction belongs to a connection, so the commands are fed to one `redis-cli` run.

```bash
printf 'MULTI\nSET a 1\nINCR a\nGET a\nEXEC\n' | r
printf 'MULTI\nSET f 1\nDISCARD\nGET f\n' | r
```

```text
OK
QUEUED
QUEUED
QUEUED
1) OK
2) (integer) 2
3) "2"
OK
QUEUED
OK
(nil)
```

## Part 2. Errors

```bash
printf 'MULTI\nSET d 1\nFOOBAR\nSET e 2\nEXEC\nGET d\n' | r        # an unknown command cancels everything
printf 'MULTI\nSET b 1\nLPUSH b x\nSET c 3\nEXEC\nGET c\n' | r     # a runtime error does not roll back
```

```text
OK
QUEUED
(error) ERR unknown command 'FOOBAR'
QUEUED
(error) EXECABORT Transaction discarded because of previous errors.
(nil)
OK
QUEUED
QUEUED
QUEUED
1) OK
2) (error) WRONGTYPE Operation against a key holding the wrong kind of value
3) OK
"3"
```

## Part 3. WATCH

```bash
r SET balance 100
( printf 'WATCH balance\nGET balance\n'; sleep 2; printf 'MULTI\nSET balance 60\nEXEC\n' ) | r &
sleep 1; r SET balance 150; wait
r GET balance
```

```text
OK
OK
"100"
OK
OK
QUEUED
(nil)
"150"
```

**Check:** `EXEC` returned `(nil)`: another client changed the key and the transaction did not run.

## Part 4. Lua

```bash
r EVAL "return {KEYS[1], ARGV[1], ARGV[2]}" 1 mykey a1 a2
r SET lock owner1
UNLOCK="if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end"
r EVAL "$UNLOCK" 1 lock intruder
r EVAL "$UNLOCK" 1 lock owner1
r SET lock owner1
r SCRIPT LOAD "$UNLOCK"
r EVALSHA "$(docker exec redis-practice redis-cli SCRIPT LOAD "$UNLOCK")" 1 lock owner1
```

```text
1) "mykey"
2) "a1"
3) "a2"
OK
(integer) 0
(integer) 1
OK
"d02e481a9c91ceec59c5822a58a49d5d5d7ac80b"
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
