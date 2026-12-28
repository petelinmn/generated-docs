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
updated: 2026-12-28
---

# Caching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [02 · Strings and keys](../02-strings-and-keys/overview.en.md) · **Time:** ~1 h

## What this module is about

A database query of 50 ms on every page view limits the whole system. In [module 02](../02-strings-and-keys/basics.en.md) strings stored tokens and counters and now they store copies of data from a source. The module explains how to build a cache so that it speeds the system up and does not lie longer than allowed. By the end of the module the reader can:

- implement the cache-aside pattern: a cache check, a miss, loading, a write with a TTL;
- choose a TTL as the upper bound of staleness;
- invalidate a cache when data changes;
- measure the hit ratio and understand what it says about the cache.

## The model: an order desk with a notebook

A **cache** is a fast store of copies of data that are expensive to get from a source. The **cache-aside** pattern: the application asks the cache first; if there is no value (a **miss**) it goes to the source, puts the answer into the cache and returns it; if there is (a **hit**) it answers at once. An analogy: a waiter writes popular orders in a notebook so as not to run to the kitchen; when the menu changes the page of the notebook must be torn out. Redis loads nothing by itself: the application owns the logic.

```mermaid
flowchart LR
  APP[application] -->|"1. GET user:1"| R[(Redis)]
  R -->|"hit: value"| APP
  R -->|"miss: nil"| APP
  APP -->|"2. load"| DB[(database)]
  APP -->|"3. SET user:1 ... EX 60"| R
```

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

## A scenario: a user cache in front of a database

The Python script (`pip install redis`, client redis-py 8.2) wraps a "database" (a dictionary with a call counter) with a cache. It reads a user twice, changes the source, drops the cache, checks self-deletion of a key by TTL and counts the hit ratio. The port is set by the variable `REDIS_PORT` (6379 by default). The results were obtained on Redis 8:

`cache.py`:

```python
"""Cache-aside with a TTL, invalidation and a hit ratio (redis-py)."""
import json
import os
import time

import redis

r = redis.Redis(host="localhost", port=int(os.environ.get("REDIS_PORT", "6379")), decode_responses=True)
r.flushdb()
r.config_resetstat()

DB = {1: {"id": 1, "name": "Ann", "plan": "free"}}   # stand-in for the real database
db_calls = 0

def load_from_db(user_id):
    global db_calls
    db_calls += 1
    return dict(DB[user_id])

def get_user(user_id, ttl=60):
    key = f"user:{user_id}"
    cached = r.get(key)
    if cached is not None:
        return json.loads(cached)                    # hit
    user = load_from_db(user_id)                     # miss: ask the source
    r.set(key, json.dumps(user), ex=ttl)             # store with a TTL
    return user

print("1st read:", get_user(1), "db_calls =", db_calls)
print("2nd read:", get_user(1), "db_calls =", db_calls)
print("ttl is set:", 0 < r.ttl("user:1") <= 60)

# The source changes: delete the cached copy so the next read is fresh.
DB[1]["plan"] = "pro"
print("stale read:", get_user(1)["plan"])
r.delete("user:1")
print("after delete:", get_user(1)["plan"], "db_calls =", db_calls)

# A short TTL: the entry disappears by itself.
r.delete("user:1")
get_user(1, ttl=1)
time.sleep(1.5)
print("after expiry exists:", r.exists("user:1"))
get_user(1)
print("db_calls =", db_calls)

info = r.info("stats")
hits, misses = info["keyspace_hits"], info["keyspace_misses"]
print(f"hits={hits} misses={misses} ratio={hits / (hits + misses):.2f}")
```

```text
1st read: {'id': 1, 'name': 'Ann', 'plan': 'free'} db_calls = 1
2nd read: {'id': 1, 'name': 'Ann', 'plan': 'free'} db_calls = 1
ttl is set: True
stale read: free
after delete: pro db_calls = 2
after expiry exists: 0
db_calls = 4
hits=3 misses=5 ratio=0.38
```

### Walkthrough

- The first read is a miss: `db_calls` became 1. The second returned the same value from Redis and `db_calls` stayed 1.
- After the source changed (`plan` became `pro`) the reader gets the old value `free`: the cache does not know about the change. While the key is alive the data may be stale; the upper bound of staleness is the TTL.
- `r.delete("user:1")` is invalidation: the next read is a miss and returns `pro` (`db_calls` = 2).
- A key written with `ttl=1` disappeared by itself after 1.5 seconds (`exists` is 0) and the next read went to the source again (`db_calls` = 4).
- The counters `keyspace_hits` and `keyspace_misses` count key lookups by any command including `TTL` and `EXISTS`: that is why 3 hits and 5 misses are more than the number of `get_user` calls. The hit ratio is `hits / (hits + misses)`.

## When to use what

| Data | Suits | Does not suit, better |
|---|---|---|
| a product card, a profile, a result of a heavy query | cache-aside with a TTL | reading from the database on every view |
| data must be current right after a change | invalidation by `DEL` on write + a TTL as insurance | a TTL alone |
| data changes on every read | do not cache | a cache with a low hit ratio |
| user data | a key with an identifier (`user:42`) | one key for everyone |
| important data without a copy in a source | a database | a cache alone |

Comparison with analogues: A cache inside a process (a dictionary in [Python](../../../python/overview.en.md)) is faster but each application instance has its own and it is not reset centrally; Redis is shared by all instances. A browser cache and a CDN work at another level — for pages and static files. The general theory is in [system design](../../../system-design/modules/03-caching/overview.en.md).

## Try it yourself

1. Change the source and read the user without `delete`. Which value does `get_user` return and why?
2. Two copies of the application discovered a miss on one key at the same time. What will they do?
3. Read one and the same key 100 times with an empty cache. What will the hit ratio be?

<details>
<summary>Answers</summary>

1. The old one (`free`): the key is still alive and the cache does not know about the change of the source. Staleness is limited only by the TTL.
2. Both will load data from the source and write it into the cache (a so-called stampede): for expensive queries a lock or a random spread of the TTL is added (see the [advanced theory](advanced.en.md)).
3. 99 hits out of 100 with one miss, that is 0.99: the first read filled the cache (a calculation by the rule `hits / (hits + misses)`).

</details>

## Beginner mistakes

- ❌ Caching without a TTL → ✅ always `EX`/`PX`; forgotten keys otherwise accumulate.
- ❌ Treating the cache as the only copy → ✅ the source of truth stays in the database; the cache can lose keys.
- ❌ Updating the source and forgetting to invalidate → ✅ delete the key in the same code path.
- ❌ Caching per-user data under a shared key → ✅ include the identifier in the key (`user:1`, not `user`).

## Summary

- A cache stores copies of data; cache-aside — the application checks the cache, loads from the source on a miss and writes with a TTL.
- Every cache key must have a lifetime: the TTL is the upper bound of staleness.
- When the source changes the key is deleted (`DEL`); deleting is more reliable than updating.
- The hit ratio `hits / (hits + misses)` shows whether the cache helps; `keyspace_hits` counts auxiliary commands too.
- The source of truth stays in the database.

**Next:** a cache lives in memory and the server loses it on a restart. How Redis saves data to disk and what it threatens — in [module 06](../06-persistence/basics.en.md).

## Related materials

- Previous: [04 · Sorted sets](../04-sorted-sets/overview.en.md). Next: [advanced theory](advanced.en.md).
- [System design: caching](../../../system-design/modules/03-caching/overview.en.md).

## Sources

- [Redis as an in-memory cache](https://redis.io/docs/latest/develop/get-started/data-store/)
- [`SET`](https://redis.io/docs/latest/commands/set/), [`INFO`](https://redis.io/docs/latest/commands/info/)
- [redis-py documentation](https://redis.readthedocs.io/en/stable/)
