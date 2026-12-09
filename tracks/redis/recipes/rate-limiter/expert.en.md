---
title: "A rate limiter on Redis: expert"
lang: en
track: redis
kind: recipe
doc: expert
slug: rate-limiter
part: 2
tags: [rate-limiting, redis, token-bucket, sliding-window, cluster, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# A rate limiter on Redis: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~2 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0.

## Reference

| Algorithm | Structure | Commands | Memory per client | Guarantee |
|---|---|---|---|---|
| Fixed window | counter string | `INCR`, `PEXPIRE` | one key | no more than the limit per window, but up to 2× at the boundary |
| Sliding window | ZSET | `ZREMRANGEBYSCORE`, `ZCARD`, `ZADD`, `PEXPIRE` | an entry per request | no more than the limit in any interval of the window length |
| Token bucket | hash | `TIME`, `HMGET`, `HSET`, `PEXPIRE` | two fields | average rate ≤ `rate`, burst ≤ `cap` |

Token bucket parameters: `cap` (capacity), `rate` (tokens per second); the key's TTL is `cap / rate` seconds plus a margin, after which the bucket is full and the state need not be stored.

## Internals

### Script atomicity

A script runs entirely in the main thread ([module 15](../../modules/15-internals/overview.en.md)), so other commands cannot interleave. The price: a script must not be long.

### The window boundary

For windows tied to the clock (key `fw:u:<window number>`) a client can send the limit of requests at the end of one window and the limit at the start of the next: up to `2 × limit` pass in a short time. A sliding window and a token bucket do not allow this.

### Token bucket state

Tokens are stored as a fractional number (in the experiment the remainder was `0.0199…`), so refilling accumulates exactly even if requests are rare.

## Gotchas

### 1. `INCR` and `EXPIRE` outside a script

After a failure between them the key stays without an expiry: `TTL` shows `-1`, and the client is limited forever.

### 2. Client time

If different instances count time themselves, the clocks diverge and the window "drifts". Use the server's `TIME`.

### 3. A ZSET with identical elements

If the ZSET element is a timestamp, two requests in the same millisecond merge into one entry. In the example the element is a random `uuid`.

### 4. Limits and the cluster

> ⚠️ Verify: in Redis Cluster all of a script's keys must be in one slot — for a per-client limiter this holds (one key); it was not run.

### 5. Redis unavailable

You must choose a policy in advance: allow requests (fail open) or refuse (fail closed).

### 6. A hot key

One very active client loads a single key; a per-IP limiter behind a proxy puts all users into one key.

### 7. A TTL shorter than the window

If the key's lifetime is shorter than the window, the counter resets early and the limit stops working.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| A Redis script | a shared limit, atomicity | a dependency on Redis, network latency |
| An in-process local limiter | no network | a limit per instance |
| A gateway (API gateway) | outside the application | separate infrastructure |
| A Redis module with a ready limiter | less code | depends on the module being shipped |

## Interview questions

<details><summary>1. Why keep counters in Redis instead of in process memory?</summary>

So the limit is shared by all application instances.
</details>

<details><summary>2. What is the drawback of a fixed window?</summary>

At the boundary of windows up to double the limit passes.
</details>

<details><summary>3. How does a sliding window work?</summary>

A request log in a ZSET; entries older than the window are removed; if there are fewer entries than the limit — allow.
</details>

<details><summary>4. How is a token bucket different?</summary>

It allows a burst up to the capacity and bounds the average rate by token refill.
</details>

<details><summary>5. Why must `INCR` and `EXPIRE` be done atomically?</summary>

A failure between them leaves the key without an expiry.
</details>

<details><summary>6. Why take time from `TIME`?</summary>

Client clocks diverge, while the server gives a single time.
</details>

<details><summary>7. What to return to the client on excess?</summary>

`429 Too Many Requests` and `Retry-After`.
</details>

<details><summary>8. What to do if Redis is unavailable?</summary>

Choose fail open or fail closed — depending on the cost of a mistake.
</details>

<details><summary>9. How to avoid accumulating keys of inactive clients?</summary>

Give every key a TTL (`PEXPIRE` in the script).
</details>

<details><summary>10. Which algorithm is the most exact but costs more memory?</summary>

The sliding window: an entry for every request.
</details>

## Cheat sheet

```text
fixed:   INCR k; if 1 → PEXPIRE k win        (script)
sliding: ZREMRANGEBYSCORE; ZCARD < limit → ZADD; PEXPIRE
bucket:  TIME; tokens=min(cap, tokens+Δt*rate); take 1; HSET; PEXPIRE
answer:  429 + Retry-After
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [15 · Internals](../../modules/15-internals/overview.en.md); [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md).

## Sources

- [Rate limiting (redis.io tutorial)](https://redis.io/learn/howtos/ratelimiting), [Redis Lua API](https://redis.io/docs/latest/develop/programmability/lua-api/)
- [Scripting with Lua](https://redis.io/docs/latest/develop/programmability/eval-intro/)
