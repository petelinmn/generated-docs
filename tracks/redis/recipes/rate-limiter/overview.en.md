---
title: "A rate limiter on Redis"
lang: en
track: redis
kind: recipe
doc: overview
slug: rate-limiter
part: 2
levels: [1, 2, 3, 4]
tags: [rate-limiting, redis, token-bucket, sliding-window, fixed-window, lua]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# A rate limiter on Redis

🌐 [Русский](overview.ru.md) · **English**

## In brief

The recipe: limit the number of a client's requests per period by keeping counters in Redis, so the limit applies at once to all application instances. Three algorithms: **fixed window** (a counter with a TTL), **sliding window** (a log in a sorted set) and **token bucket** (a bucket of tokens, a Lua script). The main requirement is **atomicity** of the check and the update: a script provides it.

## Key ideas

- Fixed window: `INCR` + TTL; cheap, but at the window boundary it allows up to double the limit.
- Sliding window: a ZSET with timestamps; exact, but memory grows with the limit.
- Token bucket: capacity and refill rate; allows a burst with a bounded average rate.
- The check and the update run in one script — otherwise there are races.
- Time is taken on the server (`TIME`), so client clocks do not matter.
- The key carries the client identifier, and the TTL guarantees cleanup.

## Minimal example

```python
FW = r.register_script("""
local c = redis.call('INCR', KEYS[1])
if c == 1 then redis.call('PEXPIRE', KEYS[1], ARGV[1]) end
return c
""")
print([FW(keys=["fw:u1"], args=[1000]) <= 3 for _ in range(5)])
```

```text
[True, True, True, False, False]
```

## When to use and when not to

- ✅ Several application instances with a shared per-client limit.
- ✅ Protecting an API against brute force and bursts.
- ❌ If the limit is needed only inside one process, the framework's built-in limiter is enough (for example, [rate limiting in ASP.NET Core](../../../csharp/recipes/rate-limiting/overview.en.md)).
- ❌ Redis is not a replacement for a gateway: it limits the rate but does not protect against network attacks.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | fixed window, the reply to the client |
| [2. Advanced](advanced.en.md) | sliding window, token bucket, atomicity, `TIME` |
| [3. Expert](expert.en.md) | algorithm comparison, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |

## Related materials

- Modules: [02 · Strings and keys](../../modules/02-strings-and-keys/overview.en.md); [04 · Sorted sets](../../modules/04-sorted-sets/overview.en.md); [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md).
- Nearby: [the distributed lock recipe](../distributed-lock/overview.en.md).
- Other tracks: [rate limiting in ASP.NET Core](../../../csharp/recipes/rate-limiting/overview.en.md); [reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md).
The client used in the examples: [redis-py](../../libraries/redis-py/overview.en.md).
