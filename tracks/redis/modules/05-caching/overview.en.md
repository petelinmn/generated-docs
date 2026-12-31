---
title: "Caching"
lang: en
track: redis
kind: module
doc: overview
slug: 05-caching
part: 1
levels: [1, 2, 3, 4]
tags: [redis, caching, cache-aside, ttl, eviction, maxmemory, cache-stampede, client-side-caching]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Caching

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Caching is the most common use of Redis: keep the result of a slow operation (a database query, an API call, a rendered page) in fast memory and reuse it until it expires or changes. The work is not in the `GET` and `SET`; it is in the policy around them: what to cache, for how long, how to invalidate, what happens when many requests miss at once, and what Redis does when memory runs out.

## Key ideas

- **Cache-aside** is the default pattern: the application checks the cache, loads from the source on a miss, and writes the result back with a TTL.
- A TTL bounds staleness; **jitter** spreads expirations so that keys do not all vanish at once.
- A **cache stampede** is many requests recomputing the same missing key; a short lock, request coalescing or early refresh prevents it.
- **Negative caching** stores "not found" for a short time so that missing keys do not hammer the database.
- With `maxmemory` set, Redis **evicts** keys according to `maxmemory-policy`; the default `noeviction` rejects writes instead.
- Client-side caching (`CLIENT TRACKING`) lets the application keep a local copy and be told by the server when it changes.
- Always measure the hit ratio: `keyspace_hits` and `keyspace_misses` in `INFO stats`.

## Minimal example

```text
> SET user:1 "{\"name\":\"Ann\"}" EX 60
OK
> GET user:1
"{\"name\":\"Ann\"}"
> TTL user:1
(integer) 60
```

## When to use and when not

- ✅ Read-heavy data that is expensive to compute and tolerates some staleness: profiles, catalogues, rendered fragments, sessions, rate-limit counters.
- ❌ The only copy of important data: a cache may lose keys at any time (eviction, restart without persistence).
- ❌ Data that must be exactly current on every read, unless you invalidate precisely.
- ❌ Huge values or an unbounded key space without `maxmemory` and a TTL strategy.

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | cache-aside, TTL, invalidation, measuring hits |
| [2. Advanced](advanced.en.md) | stampede, jitter, negative caching, eviction policies, client-side caching |
| [3. Expert](expert.en.md) | policy and tracking reference, LFU internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn redis 05 level 5` |
| 6. Tests | not generated yet — `/learn redis 05 level 6` |

## Related materials

- Prerequisites: [02 · Strings and keys](../02-strings-and-keys/overview.en.md); [01 · Redis basics](../01-redis-basics/overview.en.md) (expiration).
- Next: [06 · Persistence](../06-persistence/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- Elsewhere: [System design: caching](../../../system-design/modules/03-caching/overview.en.md); [C# recipe: caching](../../../csharp/recipes/caching/overview.en.md).
Caching in Python code and client-side caching: [redis-py](../../libraries/redis-py/overview.en.md).
- [10 · Redis and caching (Rust databases)](../../../rust-databases/modules/10-redis-and-caching/overview.en.md)
- [09 · Middleware, signals, cache (Django)](../../../django/modules/09-middleware-signals-cache/overview.en.md)
- [11 · Redis and caching (Go databases)](../../../go-databases/modules/11-redis-and-caching/overview.en.md)
