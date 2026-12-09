---
title: "A rate limiter on Redis: advanced"
lang: en
track: redis
kind: recipe
doc: advanced
slug: rate-limiter
part: 2
tags: [rate-limiting, redis, sliding-window, token-bucket, lua, time]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# A rate limiter on Redis: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0.

## Sliding window

Every allowed request is recorded in a sorted set with the timestamp as the score. Before the check, entries older than the window are removed; if fewer than the limit remain, the request is allowed.

```python
import time, uuid

SW = r.register_script("""
local now = tonumber(ARGV[1]); local win = tonumber(ARGV[2]); local limit = tonumber(ARGV[3])
redis.call('ZREMRANGEBYSCORE', KEYS[1], 0, now - win)
if redis.call('ZCARD', KEYS[1]) < limit then
  redis.call('ZADD', KEYS[1], now, ARGV[4]); redis.call('PEXPIRE', KEYS[1], win); return 1
end
return 0
""")

def sliding(key, limit, win_ms):
    now = int(time.time() * 1000)
    return SW(keys=[key], args=[now, win_ms, limit, uuid.uuid4().hex]) == 1

print([sliding("sw:u1", 3, 1000) for _ in range(5)], r.zcard("sw:u1"))
time.sleep(1.05)
print(sliding("sw:u1", 3, 1000))
```

```text
[True, True, True, False, False] 3
True
```

Exact, but memory grows with the limit (one entry per request). Here the client supplies the time; for strict consistency between instances use the server's `TIME`, as in the next section.

## Token bucket

A bucket of capacity `cap` is refilled at `rate` tokens per second; a request takes one token. The state is a hash of the token count and the last-update timestamp.

```python
TB = r.register_script("""
local cap = tonumber(ARGV[1]); local rate = tonumber(ARGV[2])
local t = redis.call('TIME'); local now = t[1]*1000 + math.floor(t[2]/1000)
local d = redis.call('HMGET', KEYS[1], 'tokens', 'ts')
local tokens = tonumber(d[1]); local ts = tonumber(d[2])
if tokens == nil then tokens = cap; ts = now end
tokens = math.min(cap, tokens + (now - ts) * rate / 1000)
local ok = 0
if tokens >= 1 then tokens = tokens - 1; ok = 1 end
redis.call('HSET', KEYS[1], 'tokens', tokens, 'ts', now)
redis.call('PEXPIRE', KEYS[1], math.ceil(cap / rate * 1000) + 1000)
return ok
""")

print([TB(keys=["tb:u1"], args=[5, 2]) for _ in range(8)])
time.sleep(1.0)
print([TB(keys=["tb:u1"], args=[5, 2]) for _ in range(3)])
```

```text
[1, 1, 1, 1, 1, 0, 0, 0]
[1, 1, 0]
```

A capacity of 5 allowed a burst of 5 requests; a second later, at a rate of 2 per second, two more tokens had appeared. `PEXPIRE` removes inactive clients: the bucket will be completely refilled by the time of expiry (`PTTL` showed 3499 ms for capacity 5 and rate 2).

## Atomicity

A "read, decide, write" check from the client allows a race: two requests read the same value at once. A Lua script runs as a whole, so it lets no extra requests through: in the experiment 20 threads with a limit of 10 got exactly 10 permissions.

```text
concurrent allowed 10
```

## Time

A client timestamp depends on its machine's clock and may differ between instances. `redis.call('TIME')` inside a script gives the single server clock (in the token bucket script above).

## Which algorithm to choose

| Algorithm | Memory per client | Accuracy | Burst |
|---|---|---|---|
| Fixed window | one counter | coarse | up to double the limit at the boundary |
| Sliding window | an entry per request | exact | none |
| Token bucket | a hash of two fields | average rate | up to the bucket capacity |

## Best practices

- ✅ Key `rate:<client>[:<resource>]`, always with a TTL.
- ✅ Return `Retry-After`.
- ✅ Limits in settings, not in code.
- ✅ Decide what to do when Redis is unavailable: allow (fail open) or refuse (fail closed).

## Common mistakes

- ❌ Client time in a sliding window across instances → ✅ the server `TIME`.
- ❌ Keys without a TTL → ✅ `PEXPIRE` in the script.
- ❌ Check and write separately → ✅ one script.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [04 · Sorted sets](../../modules/04-sorted-sets/overview.en.md); [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md).

## Sources

- [`TIME`](https://redis.io/docs/latest/commands/time/), [`ZREMRANGEBYSCORE`](https://redis.io/docs/latest/commands/zremrangebyscore/), [Redis Lua API](https://redis.io/docs/latest/develop/programmability/lua-api/)
