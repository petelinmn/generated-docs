---
title: "Caching: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 05-caching
part: 1
tags: [redis, caching, cache-aside, ttl, invalidation, hit-ratio]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Caching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Strings and keys](../02-strings-and-keys/overview.en.md) · **Time:** ~1 h

## Why it matters

A database query that takes 50 ms and runs on every page view limits your whole system. The same answer from Redis takes well under a millisecond. A cache turns repeated work into a memory lookup, but it also creates a second copy of the data that can go stale. Using it well means deciding how stale is acceptable and how to refresh.

## The cache-aside pattern

The application owns the logic: look in the cache first, and on a miss load from the source of truth and store the result with a time to live.

```python
import json
import redis

r = redis.Redis(decode_responses=True)

def get_user(user_id, ttl=60):
    key = f"user:{user_id}"
    cached = r.get(key)
    if cached is not None:
        return json.loads(cached)              # hit
    user = load_from_db(user_id)               # miss: go to the source
    r.set(key, json.dumps(user), ex=ttl)       # store with a TTL
    return user
```

The first call for a user loads from the database; the second is answered from Redis:

```text
{'id': 1, 'name': 'user1'} db_calls 1
{'id': 1, 'name': 'user1'} db_calls 1
```

`db_calls` stayed at 1: the second call never touched the database. (`load_from_db` is a stand-in for your real query; here it counts calls.)

Redis never loads data by itself: if the key is absent, `GET` returns `(nil)` and your code does the rest.

## Choose a TTL

Every cached key needs a lifetime. The TTL is the upper bound on how stale a value can be, and it also ensures that forgotten keys go away.

```text
> SET page:home "<html>..." EX 300
OK
> TTL page:home
(integer) 300
> GET page:home
"<html>..."
```

Short TTLs mean fresher data and more load on the source; long TTLs the opposite. Pick it from how fast the data changes and how bad stale data is: seconds for a stock price, minutes for a product page, hours for a country list. `SET ... EX` writes the value and the TTL in one command, so a crash cannot leave an immortal key (see [strings and keys](../02-strings-and-keys/basics.en.md#writing-conditionally)).

## Invalidate on change

Waiting for the TTL is the simplest invalidation. When data must change at once, delete the key in the code that updates the source, and let the next read reload it:

```text
> DEL user:1
(integer) 1
```

Delete rather than update the cached value: updating requires the same serialization and loses races more easily. Deleting a key that is not there is harmless (`0`).

## Measure the hit ratio

Redis counts successful and failed key lookups:

```text
> CONFIG RESETSTAT
OK
> SET a 1
OK
> GET a
"1"
> GET a
"1"
> GET missing
(nil)
> INFO stats
...
keyspace_hits:2
keyspace_misses:1
...
```

The hit ratio is `hits / (hits + misses)`. A low ratio means a TTL that is too short, a poor key choice or data that is not worth caching. These counters cover the whole server, so a ratio per cached feature needs counters of your own.

## Beginner mistakes

- ❌ Caching without a TTL → ✅ always `EX`/`PX`; forgotten keys otherwise accumulate.
- ❌ Treating the cache as the only copy → ✅ the source of truth stays in the database; the cache can lose keys.
- ❌ Updating the source and forgetting to invalidate → ✅ delete the key in the same code path.
- ❌ Caching per-user data under a shared key → ✅ include the identifier in the key (`user:1`, not `user`).

## Related materials

- Previous: [04 · Sorted sets](../04-sorted-sets/overview.en.md). Next: [advanced theory](advanced.en.md).
- [System design: caching](../../../system-design/modules/03-caching/overview.en.md).

## Sources

- [Redis as an in-memory cache](https://redis.io/docs/latest/develop/get-started/data-store/)
- [`SET`](https://redis.io/docs/latest/commands/set/), [`INFO`](https://redis.io/docs/latest/commands/info/)
- [redis-py documentation](https://redis.readthedocs.io/en/stable/)
