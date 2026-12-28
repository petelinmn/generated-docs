---
title: "Redis basics"
lang: en
track: redis
kind: module
doc: overview
slug: 01-redis-basics
part: 1
levels: [1, 2, 3, 4]
tags: [redis, redis-cli, key-value, expiration, data-types]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Redis basics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Redis stores data as keys that point to values of different types (string, list, hash, set, sorted set, stream and others). You talk to it with commands such as `SET`, `GET` and `EXPIRE` through `redis-cli` or a client library. All data lives in memory, every command runs atomically, and a key can be given a lifetime after which it disappears by itself.

## Key ideas

- A **key** is a binary-safe string; a **value** has a type, and commands only work with the matching type (`GET` on a list is an error).
- Commands are executed one at a time by the main thread, so a single command is always atomic.
- Replies are fast because data is in RAM; the price is that the data set must fit in memory.
- `EXPIRE`, `TTL` and the `EX` option of `SET` give a key a lifetime; a key without one lives until it is deleted or evicted.
- There are 16 numbered databases (`SELECT 0`…`15`), but they share one server and are rarely used in production.
- `KEYS *` is for experiments only: it walks every key and blocks the server; `SCAN` is the safe way.
- A fresh Redis 8 server has persistence off for the append-only file (`appendonly no`) and takes snapshots by the default `save` rules.

## Minimal example

```text
> SET session:42 token123 EX 30
OK
> GET session:42
"token123"
> TTL session:42
(integer) 30
> INCR visits
(integer) 1
```

## When to use and when not

- ✅ Cache, sessions, counters, rate limits, leaderboards, short-lived locks, queues of modest size.
- ✅ Data that is read much more often than written and must answer in microseconds.
- ❌ The only copy of data that you cannot afford to lose, unless you configure persistence and replication deliberately.
- ❌ Data much larger than the available memory, or complex ad-hoc queries and joins (use a relational database such as [PostgreSQL](../../../postgresql/overview.en.md)).

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | starting a server, `redis-cli`, `SET`/`GET`, types, expiration, databases |
| [2. Advanced](advanced.en.md) | the single-thread model, atomicity, `INFO` and `CONFIG`, key naming, mistakes |
| [3. Expert](expert.en.md) | command reference, defaults, encodings, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn redis 01 level 5` |
| 6. Tests | not generated yet — `/learn redis 01 level 6` |

## Related materials

- Prerequisites: a terminal; [Docker basics](../../../docker/overview.en.md) to run the server.
- Next: [02 · Strings and keys](../02-strings-and-keys/overview.en.md).
- The same idea in other tracks: [Python dictionaries](../../../python/overview.en.md) (an in-process key-value store); [caching in system design](../../../system-design/modules/03-caching/overview.en.md).
Tools: [redis-cli](../../tools/redis-cli/overview.en.md), the command-line client; [redis-py](../../libraries/redis-py/overview.en.md), the Python client.
