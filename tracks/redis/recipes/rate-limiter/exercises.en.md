---
title: "Exercises: a rate limiter on Redis"
lang: en
track: redis
kind: recipe
doc: exercises
slug: rate-limiter
part: 2
tags: [rate-limiting, redis, fixed-window, token-bucket]
status: draft
updated: 2026-12-09
---

# Exercises: a rate limiter on Redis

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run on `redis:8` from the [track overview](../../overview.en.md). Hints and solutions are under spoilers.

Setup:

```python
import redis, time, uuid, threading
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## 1. Fixed window

Implement `allowed(key, limit, window_ms)` with a script. Check five calls with a limit of 3, then wait for the window to end.

<details><summary>Hint</summary>

`INCR`, and `PEXPIRE` when the result is 1. See [fixed window](basics.en.md#fixed-window).

</details>

<details><summary>Solution</summary>

```python
FW = r.register_script("""
local c = redis.call('INCR', KEYS[1])
if c == 1 then redis.call('PEXPIRE', KEYS[1], ARGV[1]) end
return c
""")
def allowed(key, limit, window_ms):
    return FW(keys=[key], args=[window_ms]) <= limit

print([allowed("fw:u1", 3, 1000) for _ in range(5)])
time.sleep(1.1)
print(allowed("fw:u1", 3, 1000))
```

```text
[True, True, True, False, False]
True
```

</details>

## 2. Sliding window

Implement `sliding(key, limit, win_ms)` on a ZSET. Check that after five calls the log holds three entries.

<details><summary>Hint</summary>

`ZREMRANGEBYSCORE`, `ZCARD`, `ZADD` with a `uuid` as the element. See [sliding window](advanced.en.md#sliding-window).

</details>

<details><summary>Solution</summary>

```python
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
```

```text
[True, True, True, False, False] 3
```

</details>

## 3. Token bucket

Implement a bucket of capacity 5 at 2 tokens per second. Make 8 requests in a row, wait a second and make 3 more.

<details><summary>Hint</summary>

A hash `tokens`/`ts`, time from `TIME`. See [token bucket](advanced.en.md#token-bucket).

</details>

<details><summary>Solution</summary>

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

</details>

## 4. A concurrent check

Start 20 threads, each calling `allowed("fw:c", 10, 5000)`. How many are allowed? And what if you do `INCR` and `EXPIRE` as separate calls and break off after `INCR`?

<details><summary>Hint</summary>

Collect the results into a list from the threads. See [atomicity](advanced.en.md#atomicity).

</details>

<details><summary>Solution</summary>

```python
out = []
def w(): out.append(allowed("fw:c", 10, 5000))
ts = [threading.Thread(target=w) for _ in range(20)]
[t.start() for t in ts]; [t.join() for t in ts]
print(sum(out))

r.delete("na"); r.incr("na")   # a crash right after INCR
print(r.ttl("na"))
```

```text
10
-1
```

The script let exactly 10 through; after the "crash" the key stayed without an expiry (`-1`).

</details>
