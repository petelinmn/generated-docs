---
title: "Caching: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 05-caching
part: 1
tags: [redis, caching, cache-stampede, jitter, negative-caching, eviction, maxmemory, client-side-caching]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Caching: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~2 h

## TTL jitter

If a thousand keys are written together with `EX 60`, they expire together, and the database sees a thousand misses at once. Add a random spread to the TTL:

```python
r.set(key, json.dumps(user), ex=ttl + random.randint(0, ttl // 10))
```

For `ttl=60` the lifetime is between 60 and 66 seconds (our run confirmed that `TTL` lay in that range). A spread of 5 to 20 percent is usual.

## Cache stampede

When a popular key expires, every request that arrives before it is reloaded misses and goes to the database. With ten simultaneous requests for the same missing key and a 200 ms query:

```text
without protection: db_calls 10
```

All ten did the same expensive work. The standard defences:

- **A short lock**: the first request takes `SET lock:key 1 NX PX 5000` and loads; the others wait briefly and re-read the cache.
- **Request coalescing** inside one process (single flight): one in-flight load per key, shared by all local callers.
- **Early refresh**: refresh a key shortly before it expires, in the background, so readers never see a miss.
- **Serving stale data** while one request refreshes.

The lock version:

```python
def get_user_locked(user_id, ttl=60):
    key = f"user:{user_id}"
    for _ in range(50):
        cached = r.get(key)
        if cached is not None:
            return json.loads(cached)
        if r.set(f"lock:{key}", "1", nx=True, px=5000):
            try:
                user = load_from_db(user_id)
                r.set(key, json.dumps(user), ex=ttl)
                return user
            finally:
                r.delete(f"lock:{key}")
        time.sleep(0.05)        # someone else is loading: wait and retry
    raise TimeoutError
```

With the same ten simultaneous requests:

```text
with lock: db_calls 1
```

The lock has a TTL (`PX 5000`) so a crashed loader cannot block the key forever. This version releases the lock with a plain `DEL`; if the load can outlive the lock, the lock may already belong to someone else, so use a token and a compare-and-delete (see the [distributed lock recipe](../../recipes/distributed-lock/overview.en.md)).

## Negative caching

A request for a key that does not exist in the source misses every time and hits the database every time. Cache the "not found" answer briefly:

```python
r.set(key, "", ex=30)       # an empty string means "known to be absent"
```

```text
None '' 30
```

`find(99)` returned `None`, the key holds an empty string and lives 30 seconds. Use a shorter TTL than for real data, so that a record created right after still appears soon, and delete the key when the record is created.

## What Redis does when memory is full

Set `maxmemory` to bound the data, and `maxmemory-policy` to decide what happens at the limit. The default policy is `noeviction`: reads and `DEL` still work, writes fail.

```text
> SET new v
OOM command not allowed when used memory > 'maxmemory'.
```

For a cache you almost always want an eviction policy. We set `maxmemory` to 2 MB above the current usage, wrote 1 KB values, and tried 5000 keys:

| Policy | Result in our run |
|---|---|
| `noeviction` | 1919 keys stored, then every write failed with `OOM` |
| `allkeys-lru` | all 5000 writes succeeded, 3126 keys evicted; `k0` gone, `k4999` kept |
| `volatile-lru` (keys without TTL) | 1902 keys stored, then `OOM`: nothing was eligible for eviction |
| `volatile-lru` (keys with TTL) | all 5000 succeeded, 3171 evicted |
| `allkeys-random` | all succeeded, 3100 evicted |

The counts depend on the machine and Redis version; the behaviour does not. For a pure cache use `allkeys-lru` or `allkeys-lfu`. Use a `volatile-*` policy when the instance mixes cache keys (with TTL) and keys that must never be evicted (without TTL), and remember that a `volatile-*` policy fails with `OOM` when no key has a TTL. See the [expert theory](expert.en.md#eviction-policies) for all eight policies.

`INFO stats` shows `evicted_keys`. A rising value is normal for a cache; a rising value together with a falling hit ratio means the cache is too small for its working set.

## Client-side caching

Even a fast network round trip costs more than a local map lookup. With RESP3 the server can **track** the keys a connection read and push an invalidation when one changes, so the client keeps a local copy and discards it on the message:

```text
> HELLO 3
> CLIENT TRACKING on
OK
> GET user:1
"v1"
              (another client runs SET user:1 v2)
-> push: invalidate ["user:1"]
> GET user:1
"v2"
```

On the wire (raw RESP3) the push is `>2 $10 invalidate *1 $6 user:1`: a push of two elements, the word `invalidate` and an array of keys. After an invalidation the next read fetches the new value and tracking starts again for that key.

`CLIENT TRACKING on BCAST PREFIX user:` switches to broadcast mode: the client gets a message for every change to a key with that prefix, without the server remembering what it read:

```text
bcast push: invalidate ["user:2"]        (SET user:2 x)
no push for other:1                       (SET other:1 x)
```

Normal mode costs server memory per tracked key; broadcast costs bandwidth for changes you may not care about. Client libraries such as redis-py implement a local cache on top of this; use their support instead of hand-rolling the protocol.

## Best practices

- Make cache keys deterministic and versioned: `v2:product:7:en`.
- Add jitter to every TTL for bulk-loaded keys.
- Protect expensive, hot keys from the stampede with a lock, single flight or early refresh.
- Cache "not found" briefly.
- Use `allkeys-lru`/`allkeys-lfu` for a dedicated cache instance; keep durable data on another instance.
- Track the hit ratio and `evicted_keys`, and alert when they move.
- Keep values small and avoid caching what is cheaper to recompute than to serialize.

## Common mistakes

- ❌ A thousand keys with the same TTL → ✅ add jitter.
- ❌ Every miss goes to the database at once → ✅ lock, coalesce or refresh early.
- ❌ A lock without a TTL → ✅ always `PX`, so a crash cannot freeze a key.
- ❌ `noeviction` on a cache → ✅ writes start failing when memory fills.
- ❌ `volatile-lru` with keys that have no TTL → ✅ `OOM`; use `allkeys-*` or give keys a TTL.
- ❌ Caching under a pattern you later scan with `KEYS` to invalidate → ✅ version the key or use a tag set.

## Related materials

- Previous: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Recipe: distributed lock](../../recipes/distributed-lock/overview.en.md); [06 · Persistence](../06-persistence/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).

## Sources

- [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [Client-side caching](https://redis.io/docs/latest/develop/clients/client-side-caching/)
- [`CLIENT TRACKING`](https://redis.io/docs/latest/commands/client-tracking/)
