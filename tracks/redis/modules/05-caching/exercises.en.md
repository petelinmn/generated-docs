---
title: "Exercises: caching"
lang: en
track: redis
kind: module
doc: exercises
slug: 05-caching
part: 1
tags: [redis, caching, cache-stampede, eviction]
status: draft
updated: 2026-12-09
---

# Exercises: caching

🌐 [Русский](exercises.ru.md) · **English**

> Run the commands in `redis-cli` against the `redis:8` container (see the [track overview](../../overview.en.md)). Try each task first; hints and solutions are under the spoilers. Start with `FLUSHALL` in a disposable instance.

## 1. A lock so that only one request reloads

Take a 5-second lock `lock:user:7` so that only the first of two callers succeeds, then release it.

<details><summary>Hint</summary>

`SET key value NX PX milliseconds`. See [cache stampede](advanced.en.md#cache-stampede).

</details>

<details><summary>Solution</summary>

```text
> SET lock:user:7 1 NX PX 5000
OK
> SET lock:user:7 1 NX PX 5000
(nil)
> PTTL lock:user:7
(integer) 4999
> DEL lock:user:7
(integer) 1
```

The first caller gets `OK` and loads the data; the second gets `(nil)` and waits. The lock expires by itself if the first caller crashes. For a safe release with an owner token see the [distributed lock recipe](../../recipes/distributed-lock/overview.en.md).

</details>

## 2. Remember that a record does not exist

A lookup of user 99 found nothing in the database. Cache that fact for 30 seconds.

<details><summary>Hint</summary>

An empty string with `EX 30`. See [negative caching](advanced.en.md#negative-caching).

</details>

<details><summary>Solution</summary>

```text
> SET user:99 "" EX 30
OK
> GET user:99
""
> TTL user:99
(integer) 30
```

Your code must tell an empty string (known absent) from `nil` (not cached yet). Delete the key when the record is created.

</details>

## 3. Choose an eviction policy

Switch the instance to a policy suited to a pure cache, check the setting, and then restore the default.

<details><summary>Hint</summary>

`CONFIG SET maxmemory-policy`, `CONFIG GET`. See [what Redis does when memory is full](advanced.en.md#what-redis-does-when-memory-is-full).

</details>

<details><summary>Solution</summary>

```text
> CONFIG SET maxmemory-policy allkeys-lru
OK
> CONFIG GET maxmemory-policy
1) "maxmemory-policy"
2) "allkeys-lru"
> CONFIG SET maxmemory-policy noeviction
OK
```

The policy only matters once `maxmemory` is set (the default `0` means no limit), so a real cache sets both. Persist them in `redis.conf`; `CONFIG SET` changes are lost on restart unless saved with `CONFIG REWRITE`.

</details>

## 4. Compute the hit ratio

Reset the statistics, do two hits and two misses, and compute the ratio.

<details><summary>Hint</summary>

`CONFIG RESETSTAT`, then `INFO stats` and look for `keyspace_hits` and `keyspace_misses`.

</details>

<details><summary>Solution</summary>

```text
> CONFIG RESETSTAT
OK
> SET a 1
OK
> GET a
"1"
> GET a
"1"
> GET zzz
(nil)
> GET yyy
(nil)
> INFO stats
...
keyspace_hits:2
keyspace_misses:2
...
```

The ratio is 2 / (2 + 2) = 50%. These counters are per server, not per feature.

</details>
