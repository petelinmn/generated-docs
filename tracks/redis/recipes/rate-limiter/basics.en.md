---
title: "A rate limiter on Redis: basics"
lang: en
track: redis
kind: recipe
doc: basics
slug: rate-limiter
part: 2
tags: [rate-limiting, redis, fixed-window, lua]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# A rate limiter on Redis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Strings and keys](../../modules/02-strings-and-keys/overview.en.md), [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md) · **Time:** ~1 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0 (address `127.0.0.1`).

## Why this matters

If the limit is kept in the application's memory, each instance counts on its own: three instances with a limit of 3 let 9 requests through. Redis gives one counter for all of them.

## Fixed window

A counter per client: the first request creates the key and gives it a lifetime, the rest increase the value. When the number exceeds the limit — a refusal. When the key expires, the window starts over.

```python
import redis
r = redis.Redis(host="127.0.0.1", decode_responses=True)

FW = r.register_script("""
local c = redis.call('INCR', KEYS[1])
if c == 1 then redis.call('PEXPIRE', KEYS[1], ARGV[1]) end
return c
""")

def allowed(key, limit, window_ms):
    return FW(keys=[key], args=[window_ms]) <= limit

print([allowed("fw:u1", 3, 1000) for _ in range(5)])
```

```text
[True, True, True, False, False]
```

After 1.1 seconds the window had ended and the next request was allowed again (`True`).

## Why a script

Two separate calls, `INCR` and `EXPIRE`, are unreliable: if the client crashes between them, the key stays without an expiry forever.

```text
> INCR na
(integer) 1
> TTL na
(integer) -1
```

A script runs atomically: both steps happen together.

## The reply to the client

A refusal is conventionally signalled with the HTTP code `429 Too Many Requests` and a `Retry-After` header (seconds until the window ends: the key's `PTTL`). That way the client knows when to retry.

## Common beginner mistakes

- ❌ `INCR` and `EXPIRE` as separate calls → ✅ a script or `MULTI`.
- ❌ One key for everyone → ✅ a key with the client identifier (`fw:user:7`).
- ❌ Assuming the window "slides" → ✅ a fixed window has a burst at the boundary ([advanced level](advanced.en.md)).

## Related materials

- Next: [advanced theory](advanced.en.md). [Recipe: distributed lock](../distributed-lock/overview.en.md).
- [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md).

## Sources

- [`INCR`](https://redis.io/docs/latest/commands/incr/), [`PEXPIRE`](https://redis.io/docs/latest/commands/pexpire/), [Scripting with Lua](https://redis.io/docs/latest/develop/programmability/eval-intro/)
- [Rate limiting (redis.io tutorial)](https://redis.io/learn/howtos/ratelimiting)
