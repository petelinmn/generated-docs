---
title: "redis-py"
lang: en
track: redis
kind: library
doc: overview
slug: redis-py
part: 2
levels: [1, 2, 3, 4]
tags: [redis-py, redis, python, client, pipeline, asyncio, resp3]
versions: "Redis 8.12.2; redis-py 8.2.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# redis-py

🌐 [Русский](overview.ru.md) · **English**

## In short

`redis-py` (the `redis` package on PyPI) is the official Redis client for Python. Every Redis command is a client method with the same name, and replies are turned into Python objects. Inside there is a connection pool, pipelines and transactions, Lua scripts, pub/sub, the `redis.asyncio` asynchronous client, clients for Redis Cluster and Sentinel, and a client-side cache.

## Key ideas

- One `redis.Redis` client per process: it holds a thread-safe connection pool.
- By default replies are `bytes`; `decode_responses=True` gives `str`. Numbers come back as strings, a missing key as `None`.
- `pipeline()` sends a batch of commands in one round trip, wrapped in `MULTI`/`EXEC` by default; one failing command does not roll back the rest.
- Atomic read-modify-write: `r.transaction(func, *keys)` (`WATCH`) or `register_script` (Lua).
- `scan_iter` instead of `keys`; retries (`Retry`) only for network failures.
- redis-py 8 talks RESP3 to the server by default while keeping the old shape of replies (`legacy_responses=True`).

## Minimal example

```python
import redis

r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.set("visits", 0)
r.incr("visits")
print(r.get("visits"), r.get("missing"))
```

```text
1 None
```

## When to use it and when not

- ✅ Any Python code that works with Redis: caching, queues, counters, locks, sessions.
- ✅ asyncio applications — through `redis.asyncio`.
- ❌ A one-off data check or server diagnostics are faster in [redis-cli](../../tools/redis-cli/overview.en.md).
- ❌ Other languages: for .NET use StackExchange.Redis ([caching in C#](../../../csharp/recipes/caching/overview.en.md)), for Node.js `node-redis`.

## Material levels

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | connecting, `bytes` vs `str`, commands and result types, errors |
| [2. Advanced](advanced.en.md) | the pool, pipelines, transactions and `WATCH`, scripts, pub/sub, `scan_iter`, timeouts and retries |
| [3. Expert](expert.en.md) | parameter reference, RESP3 and reply shapes, client-side caching, asyncio, cluster, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |

## Related materials

- Modules: [01 · Redis basics](../../modules/01-redis-basics/overview.en.md); [05 · Caching](../../modules/05-caching/overview.en.md); [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md).
- Nearby: [redis-cli](../../tools/redis-cli/overview.en.md); the [rate limiter](../../recipes/rate-limiter/overview.en.md) and [distributed lock](../../recipes/distributed-lock/overview.en.md) recipes.
- Other tracks: [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md).
- [clickhouse-connect — the Python ClickHouse client](../../../clickhouse/libraries/clickhouse-connect/overview.en.md)
