---
title: "10 · Redis and caching: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 10-redis-and-caching
part: 3
tags: [rust, redis, caching, cache-invalidation, distributed-lock]
versions: "Rust 1.101, redis 1.8, SQLx 0.9"
status: draft
updated: 2026-12-31
---

# 10 · Redis and caching: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## A race on invalidation

Even "change the database, delete the key" leaves a gap:

| Step | Reader | Writer |
|---|---|---|
| 1 | a miss, reads the old name from the database | |
| 2 | | changes the database, deletes the key |
| 3 | puts the old name into the cache | |

The old name lives until its lifetime ends. So the lifetime is not made too long even with invalidation. Stricter: store the version number of the row and write with a script only if the version is newer.

If the process died between the commit and `del`, the invalidation is lost. A reliable option is a change message through an [outbox](../07-repositories/expert.en.md) or reading the database log (CDC).

## A lock in Redis

`SET lock:report <random> NX PX 10000` takes a lock with a lifetime, and a script checking that the value is its own releases it. The lock gives no full guarantee: a process may freeze for longer than the lifetime, and a second one starts the work. It suits avoiding needless work but not protecting money: database constraints or a PostgreSQL advisory lock are needed there.

## Gotchas

- One `MultiplexedConnection` is shared by everyone: blocking commands (`BLPOP`, `XREAD BLOCK`) stop the others. They need a separate one.
- `get` into a `u32` with a missing key is a type error; take `Option<u32>`.
- A type with a new mandatory field does not read an old copy: treat a parsing error as a miss.
- `KEYS product:*` stops the server on a large set. `SCAN` exists for walking, and a version in the key for invalidating a group.
- `ConnectionManager` repeats the connection but not the command: the first one after a break returns an error.
- Redis with `maxmemory-policy noeviction` refuses writes when full; a cache uses `allkeys-lru` or `allkeys-lfu`.
- Personal data in keys is visible in `MONITOR` and the slow command log.

## Interview questions

<details>
<summary>What is cache-aside?</summary>


The program itself reads the cache, on a miss takes from the database and puts a copy.


</details>

<details>
<summary>Why is a key deleted and not updated?</summary>


Simultaneous updates may be written in the wrong order.


</details>

<details>
<summary>When to delete the key relative to the commit?</summary>


After: otherwise a reader puts the old value back.


</details>

<details>
<summary>Why a lifetime if there is invalidation?</summary>


Invalidation may be lost; the lifetime limits staleness.


</details>

<details>
<summary>What is a stampede and how to avoid it?</summary>


Many simultaneous misses; coalescing requests, spreading lifetimes, an early refresh.


</details>

<details>
<summary>What to do if Redis is unavailable?</summary>


Go to the database with a short timeout on the cache and protection of the database from overload.


</details>

<details>
<summary>Are a pipeline and a transaction the same?</summary>


No: a pipeline saves exchanges, `MULTI` excludes interference of foreign commands.


</details>

<details>
<summary>Why is a Lua script atomic?</summary>


Redis executes commands and scripts one at a time.


</details>

<details>
<summary>May a cached stock be trusted at a sale?</summary>


For showing yes, for a decision no.


</details>

<details>
<summary>How to invalidate thousands of keys at once?</summary>


Change the version in the key name.


</details>

## Code review checklist

- Every key has a lifetime and a clear name with a version.
- Invalidation stands after the commit.
- A cache error does not reach the user.
- There is protection from a stampede.
- The database makes decisions about money.

## Related materials

- [Performance](../09-performance/overview.en.md)
- [Caching (Redis)](../../../redis/modules/05-caching/overview.en.md)
- [Caching (system design)](../../../system-design/modules/03-caching/overview.en.md)
- [Designing asynchronous programs](../../../rust-async/modules/12-design-patterns/overview.en.md)

## Sources

- [Redis: distributed locks](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/)
- [Redis: key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [AWS: caching challenges](https://aws.amazon.com/builders-library/caching-challenges-and-strategies/)
