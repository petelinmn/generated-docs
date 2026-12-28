---
title: "Redis basics: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 01-redis-basics
part: 1
tags: [redis, redis-cli, key-value, expiration, data-types]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Redis basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** a terminal, Docker · **Time:** ~1 h

## What this module is about

The module opens the track: Redis is a server that keeps data structures in its memory and working with it comes down to commands like "write under a key" and "read by a key". The task of the module is to learn to start the server, run the first commands and understand how a value in Redis differs from a table row. By the end of the module the reader can:

- start Redis in Docker and work in `redis-cli`;
- write, read and delete strings and count with atomic counters;
- tell value types apart and understand the `WRONGTYPE` error;
- set the lifetime of a key and read `TTL`;
- choose clear key names and not abuse database numbers.

The running example of the track is an online store: sessions, carts, view counters and a cache of product cards.

## The model: a giant dictionary in memory

**Redis** is a server that stores data in RAM as a dictionary "key → value" where the value can be a string, a list, a hash, a set and other structures. A **key** is the name of a record and a **command** is an action on it (`SET`, `GET`). An analogy: a cloakroom with tags: by the tag (the key) a thing is given out at once and what lies inside (a coat, a bag) is determined by the type of the value. The server executes commands one by one so each command is atomic: two clients will not see "half" of someone else's operation.

```mermaid
flowchart LR
  C1[client A] -->|"SET session:42 ..."| S[(Redis: key → value in memory)]
  C2[client B] -->|"INCR counter"| S
  S -->|"reply: OK / (integer) 11 / (nil)"| C1
  S --> TTL["TTL: key disappears when time is out"]
```

## Why it matters

A relational database answers a query in milliseconds because it reads from disk, parses SQL and plans the query. For data that is needed on every request (a session, a page fragment, a counter) that is too slow and too heavy. Redis keeps such data in memory under a key and returns it in well under a millisecond. Almost every production system has one.

## Start a server

```text
docker run -d --name learn-redis -p 6379:6379 redis:8
docker exec -it learn-redis redis-cli
```

The first command starts a disposable server (the examples here ran on Redis 8.12.2), the second opens `redis-cli`, an interactive client. Lines starting with `> ` below are commands you type; the lines after them are the reply. `redis-cli` prints replies in a readable form: `(integer) 1`, `"text"`, `(nil)` for a missing value.

```text
> PING
PONG
```

## Strings: `SET` and `GET`

The simplest value is a string. `SET` writes it, `GET` reads it, `DEL` removes keys and `EXISTS` counts how many of the given keys exist.

```text
> SET greeting "hello"
OK
> GET greeting
"hello"
> GET missing
(nil)
> EXISTS greeting missing
(integer) 1
> DEL greeting missing
(integer) 1
```

`(nil)` is how a missing key looks. `DEL` returns the number of keys it removed, not an error for the key that was absent.

A string that looks like an integer can be counted with `INCR` and `INCRBY`. The operation is atomic: two clients that increment at the same time never lose an update.

```text
> SET counter 10
OK
> INCR counter
(integer) 11
> INCRBY counter 5
(integer) 16
```

`SET` has useful options. `NX` writes only if the key does not exist, `XX` only if it does:

```text
> SET greeting hi NX
OK
> SET greeting hi2 NX
(nil)
> SET greeting hi3 XX
OK
> GET greeting
"hi3"
```

## Data types

A key points to a value of one type, and `TYPE` tells which:

| Type | What it holds | Typical use |
|---|---|---|
| `string` | bytes, text or a number | cache entry, counter, token |
| `list` | ordered sequence | queue, recent items |
| `hash` | field → value map | an object (user profile) |
| `set` | unique unordered members | tags, unique visitors |
| `zset` (sorted set) | unique members with a score | leaderboard, time-ordered index |
| `stream` | append-only log of entries | event log, message queue |

There are also bitmaps, HyperLogLog, geospatial indexes and, in Redis 8, JSON, search and vector types; they come in later modules.

A command only works with its own type:

```text
> LPUSH jobs a b
(integer) 2
> TYPE jobs
list
> GET jobs
(error) WRONGTYPE Operation against a key holding the wrong kind of value
> SET greeting hi
OK
> INCR greeting
(error) ERR value is not an integer or out of range
```

## Expiration

A cache must forget. `SET ... EX seconds` writes a value and gives the key a time to live, `EXPIRE` sets it for an existing key, `TTL` shows the seconds left and `PERSIST` removes the limit:

```text
> SET session:42 token123 EX 30
OK
> TTL session:42
(integer) 30
> PERSIST session:42
(integer) 1
> SET greeting hi
OK
> EXPIRE greeting 100
(integer) 1
> TTL greeting
(integer) 100
```

`TTL` returns two special values: `-1` for a key that exists but has no expiration, and `-2` for a key that does not exist:

```text
> TTL counter
(integer) -1
> TTL missing
(integer) -2
```

When the time runs out the key behaves as if it had been deleted. You never have to clean it yourself.

## Databases

One server has 16 numbered databases by default (`databases 16`). A connection starts in database 0; `SELECT` switches. The databases are separate key spaces:

```text
> SELECT 1
OK
> SET other 1
OK
> DBSIZE
(integer) 1
> SELECT 0
OK
> DBSIZE
(integer) 4
```

`DBSIZE` counts the keys in the current database. Prefer one database with well-named keys over many databases: they share one memory, one CPU thread and one persistence file, and Redis Cluster supports only database 0.

## Naming keys

Keys are plain strings; the convention is a colon-separated hierarchy: `user:42:profile`, `session:abc123`, `cache:product:7`. A good name says what the key is and which entity it belongs to, and is short, because the name is stored with every key.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a user session, a token, a cache entry | a string with `EX` | a table in a relational database: slower for frequent reads |
| a view counter, a rate limiter | `INCR` (atomic) | reading and writing from the application: a race |
| an object with several fields | a hash (module 03) | many separate keys |
| data that must not be lost | a relational database as the source of truth | Redis alone |
| complex queries, joins | a relational database ([PostgreSQL](../../../postgresql/overview.en.md)) | Redis: there is no `JOIN` |

Comparison with analogues: an in-process cache (a dictionary in the application, [Python](../../../python/overview.en.md)) is faster but each application instance has its own; Memcached stores only strings without structures and persistence; Redis is shared by all instances and has structures. General caching principles are in [system design](../../../system-design/modules/03-caching/overview.en.md).

## Try it yourself

1. Run `SET score 10` and then `INCRBY score -3`. What does the second command return?
2. Run `SET a 1 EX 100`, then `SET a 2` and `TTL a`. What does `TTL` show?
3. Write `SET greeting hi` in database 0, switch with `SELECT 1` and read `GET greeting`. What is returned?

<details>
<summary>Answers</summary>

1. `(integer) 7`: `INCRBY` accepts a negative number too and the value decreases (checked by running).
2. `(integer) -1`: a plain `SET` without `EX` replaces the value and **removes** the lifetime. To keep the lifetime `SET ... KEEPTTL` is used.
3. `(nil)`: database 1 is a separate key space and a write from database 0 is not visible in it.

</details>

## Beginner mistakes

- ❌ `KEYS *` on a real server → ✅ `SCAN` (module 02): `KEYS` visits every key and blocks everyone else.
- ❌ Keys without a TTL in a cache → ✅ give every cache key a time to live, otherwise memory only grows.
- ❌ Treating Redis as the only copy of important data → ✅ keep the source of truth in a database; Redis persistence is a safety net, not a guarantee (module 06).
- ❌ Reading the type from the key name → ✅ check with `TYPE` when unsure; `WRONGTYPE` means a different command is needed.
- ❌ Opening port 6379 to the internet → ✅ bind to a private interface and set a password or ACL (module 14).

## Summary

- Redis keeps a dictionary "key → value" in memory; commands are executed one by one and are atomic.
- The main types: a string, a list, a hash, a set, a sorted set and a stream; a command works only with its own type (`WRONGTYPE` otherwise).
- `SET ... EX` and `EXPIRE` set a lifetime; `TTL` returns seconds, `-1` without a lifetime and `-2` for an absent key; a plain `SET` removes the lifetime.
- Numbered databases are separate key spaces but one database with good names is better.
- Redis is a fast shared cache and a store of structures and not a replacement for a database with a source of truth.

**Next:** strings hide more than `SET` and `GET`: bit operations, counters with limits and rules for composing names. About this — [module 02](../02-strings-and-keys/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md).
- [02 · Strings and keys](../02-strings-and-keys/overview.en.md).
- The same idea in other tracks: [Python dictionaries](../../../python/overview.en.md); [caching](../../../system-design/modules/03-caching/overview.en.md).

## Sources

- [Redis quick start](https://redis.io/docs/latest/develop/get-started/)
- [Redis data types](https://redis.io/docs/latest/develop/data-types/)
- [`SET`](https://redis.io/docs/latest/commands/set/), [`EXPIRE`](https://redis.io/docs/latest/commands/expire/), [`TTL`](https://redis.io/docs/latest/commands/ttl/)
- [Redis keys and values](https://redis.io/docs/latest/develop/using-commands/keyspace/)
