---
title: "Hashes, lists and sets: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, reliable-queue, field-expiration, set-algebra]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Hashes, lists and sets: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~1.5 h

## Hash fields with their own lifetime

Since Redis 7.4 (and with more commands in 8.0) every field of a hash can expire on its own. `HEXPIRE` takes seconds and a list of fields (the number of fields comes first), and `HTTL` reports the remaining time per field:

```text
> HSET sess:1 user alice otp 123456
(integer) 2
> HEXPIRE sess:1 30 FIELDS 1 otp
1) (integer) 1
> HTTL sess:1 FIELDS 2 otp user
1) (integer) 30
2) (integer) -1
```

The reply is one code per field: `1` expiration set, `-2` no such field or key, `0` the condition (`NX`, `XX`, `GT`, `LT`) was not met, `2` the time was 0 and the field was deleted. `HTTL` gives `-1` for a field without a TTL and `-2` for a missing one. `HPERSIST` removes the expiration; `HGETEX` reads fields and changes their lifetime in one call, and `HSETEX` writes fields with a lifetime:

```text
> HGETEX sess:1 PERSIST FIELDS 1 otp
1) "123456"
> HTTL sess:1 FIELDS 1 otp
1) (integer) -1
```

Two behaviours to remember. Overwriting a field with `HSET` **clears its TTL**; and the TTL of the whole key (`EXPIRE`) is independent of the field TTLs:

```text
> HSET h a 1 b 2
(integer) 2
> HEXPIRE h 100 FIELDS 1 a
1) (integer) 1
> HSET h a 5
(integer) 0
> HTTL h FIELDS 1 a
1) (integer) -1
```

This is the tool for one-time codes, per-device tokens and rate-limit buckets stored inside one object, where one `EXPIRE` for the whole key would be too coarse.

## Reliable queue with `LMOVE`

`RPUSH` + `LPOP` loses a job if the worker crashes after popping it. `LMOVE` takes the job and parks it in a second list in one atomic step; the worker deletes it from there when done:

```text
> RPUSH jobs j1 j2
(integer) 2
> LMOVE jobs processing LEFT RIGHT
"j1"
> LRANGE processing 0 -1
1) "j1"
> LREM processing 1 j1
(integer) 1
> LLEN jobs
(integer) 1
```

If a worker dies, a janitor moves the stale items back with `LMOVE processing jobs RIGHT LEFT`. `BLMOVE` is the blocking version: the worker waits for a job without polling. This pattern gives at-least-once delivery, so jobs must be idempotent. When you also need acknowledgements, retries and several consumers, use [streams](../08-pubsub-and-streams/overview.en.md).

Blocking pops wait for data on one or several lists and return the name of the list that fired; the timeout is in seconds, and `0` means wait forever:

```text
> BLPOP hi lo 1
(nil)
(1.06s)
> RPUSH lo x
(integer) 1
> BLPOP hi lo 1
1) "lo"
2) "x"
```

A blocked client does not block the server, but it holds a connection, so give workers their own connections instead of a shared pool used for requests.

## A capped history

`LPUSH` followed by `LTRIM` keeps only the latest N entries:

```text
> LPUSH recent a
(integer) 1
> LPUSH recent b
(integer) 2
> LPUSH recent c
(integer) 3
> LTRIM recent 0 1
OK
> LRANGE recent 0 -1
1) "c"
2) "b"
```

Send both commands in one pipeline or a transaction so the list never grows far past the limit; module 07 covers that.

## Set algebra for real tasks

Unique visitors per day, and the overlap between two days:

```text
> SADD visitors:mon u1 u2 u3
(integer) 3
> SADD visitors:tue u2 u3 u4
(integer) 3
> SINTERCARD 2 visitors:mon visitors:tue
(integer) 2
> SUNIONSTORE visitors:week visitors:mon visitors:tue
(integer) 4
> SDIFF visitors:mon visitors:tue
1) "u1"
```

`SINTERCARD` returns only the size of the intersection (and accepts `LIMIT` to stop early), so you do not transfer the members. The `…STORE` variants write the result under a new key, handy for caching an expensive combination.

Search by several tags is an intersection of one set per tag:

```text
> SADD tag:redis post:1 post:2 post:3
(integer) 3
> SADD tag:cache post:2 post:3 post:4
(integer) 3
> SINTER tag:redis tag:cache
1) "post:2"
2) "post:3"
```

The cost of `SINTER` is bounded by the smallest set times the number of sets, so intersecting a tiny set with a huge one is cheap, while a union of huge sets is expensive.

## Choosing between a hash and a JSON string

| Question | Hash | JSON string |
|---|---|---|
| Update one field | `HSET`, atomic | read, change, write back |
| Read a few fields | `HMGET` | read everything, parse |
| Nested objects, arrays | not supported (values are strings) | natural; or the JSON type in module 12 |
| TTL per field | yes (7.4+) | no |
| Whole object in one call | `HGETALL` | `GET` |
| Memory for small objects | compact (`listpack`) | one string plus parsing cost |

## Best practices

- Keep hashes of a bounded size; a hash with millions of fields is a big key (module 13).
- Prefer `HMGET` and `HSET` with several fields to loops of single commands.
- Use `LMOVE`/`BLMOVE` rather than `LPOP` for work that must not be lost.
- Use `SSCAN`/`HSCAN` to walk big collections; they behave like [`SCAN`](../02-strings-and-keys/advanced.en.md#how-scan-behaves).
- Give a queue consumer its own connection.

## Common mistakes

- ❌ Reading and writing a whole object to change one field → ✅ `HSET`/`HINCRBY` on that field.
- ❌ Expecting `HSET` on an expiring field to keep its TTL → ✅ it clears it; set the TTL again with `HEXPIRE` or write with `HSETEX`.
- ❌ `LPOP` for jobs that must survive a crash → ✅ `LMOVE` to a processing list, and a janitor.
- ❌ Blocking on a pooled connection that other requests share → ✅ a dedicated connection.
- ❌ Union or difference of huge sets in the request path → ✅ precompute with `…STORE` or keep an index.

## Related materials

- Previous: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md); [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md); [04 · Sorted sets](../04-sorted-sets/overview.en.md).

## Sources

- [`HEXPIRE`](https://redis.io/docs/latest/commands/hexpire/), [`HGETEX`](https://redis.io/docs/latest/commands/hgetex/), [`HSETEX`](https://redis.io/docs/latest/commands/hsetex/)
- [`LMOVE`](https://redis.io/docs/latest/commands/lmove/), [`BLMOVE`](https://redis.io/docs/latest/commands/blmove/), [`BLPOP`](https://redis.io/docs/latest/commands/blpop/)
- [`SINTERCARD`](https://redis.io/docs/latest/commands/sintercard/)
