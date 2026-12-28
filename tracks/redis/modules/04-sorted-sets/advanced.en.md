---
title: "Sorted sets: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, leaderboard, delayed-queue, sliding-window, zadd-options]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Sorted sets: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~1.5 h

## `ZADD` options

`ZADD` takes flags **before** the first score. They control how existing members are treated:

| Flag | Meaning |
|---|---|
| `NX` | add new members only, never update |
| `XX` | update existing members only, never add |
| `GT` | update only if the new score is greater (still adds new members) |
| `LT` | update only if the new score is lower (still adds new members) |
| `CH` | the reply counts changed members (added or updated), not just added |
| `INCR` | act like `ZINCRBY`: one pair only, replies with the new score |

```text
> ZADD hi 100 a
(integer) 1
> ZADD hi GT CH 150 a
(integer) 1
> ZADD hi GT CH 120 a
(integer) 0
> ZSCORE hi a
"150"
> ZADD hi LT CH 90 a
(integer) 1
> ZADD hi INCR 5 a
"95"
> ZADD hi XX INCR 1 nobody
(nil)
```

`GT` is the "keep the best score" tool: a player's high score is only raised. With `INCR` the reply is the new score, or `(nil)` if a flag stopped the write. `NX` cannot be combined with `XX`, `GT` or `LT`.

## Range modes of `ZRANGE`

One command, three coordinate systems:

| Mode | Bounds | Example |
|---|---|---|
| rank (default) | positions, `-1` is last | `ZRANGE k 0 9` |
| `BYSCORE` | scores; `(` makes a bound exclusive; `-inf`/`+inf` | `ZRANGE k (100 +inf BYSCORE LIMIT 0 10` |
| `BYLEX` | member names: `[a` inclusive, `(a` exclusive, `-` and `+` ends | `ZRANGE k [an (ao BYLEX` |

`LIMIT offset count` works with `BYSCORE` and `BYLEX` only. `BYLEX` needs all members to have the same score (conventionally 0); it is the basis of prefix autocomplete:

```text
> ZADD names 0 anna 0 andrew 0 bob 0 alice 0 carl
(integer) 5
> ZRANGE names [an (ao BYLEX
1) "andrew"
2) "anna"
```

`ZRANGESTORE dst src ...` writes a range into a new sorted set, for example a cached top 100.

## Leaderboards

Update with `ZADD GT` or `ZINCRBY`, read the top with `ZRANGE ... REV`, and answer "what is my position" with `ZREVRANK key member WITHSCORE`:

```text
> ZADD board 300 alice 250 bob 175 carol
(integer) 3
> ZRANGE board 0 1 REV WITHSCORES
1) "alice"
2) "300"
3) "bob"
4) "250"
> ZREVRANK board bob WITHSCORE
1) (integer) 1
2) "250"
```

Equal scores are ordered by member name, so a tie is resolved alphabetically, not by who got there first. To prefer the earlier player, encode the time into the score, for example `score * 1e6 + (1e6 - timestamp)`, and mind the precision limit in the [expert theory](expert.en.md#internals).

## Sliding-window rate limit

Store each request with its timestamp as the score, drop the old ones and count what is left:

```text
> ZADD rl:u1 1000 req1
(integer) 1
> ZADD rl:u1 1010 req2
(integer) 1
> ZADD rl:u1 1065 req3
(integer) 1
> ZREMRANGEBYSCORE rl:u1 -inf 1005
(integer) 1
> ZCARD rl:u1
(integer) 2
```

Here the "current time minus the window" was 1005, so `req1` fell out. The check-and-add must be atomic, so run it as a transaction or a script (module 07) and give the key a TTL equal to the window. This is more exact than a fixed-window counter, at the price of memory per request.

## A delayed queue

Use the time to run as the score. A worker reads the jobs that are due and claims one with `ZREM`; only the worker whose `ZREM` returns `1` owns the job:

```text
> ZADD delayed 1100 job:a 1050 job:b 1200 job:c
(integer) 3
> ZRANGE delayed -inf 1100 BYSCORE LIMIT 0 1
1) "job:b"
> ZREM delayed job:b
(integer) 1
> ZREM delayed job:b
(integer) 0
```

Two workers can read the same job, but the second `ZREM` gets `0` and skips it. Redis 8.12 adds `ZMOVE`, which claims in one atomic step and keeps the score, so the job parks in a "running" set that a janitor can scan:

```text
> ZMOVE delayed running BYSCORE 1000 1150
1) 1) "job:a"
   2) "1100"
> ZRANGE running 0 -1 WITHSCORES
1) "job:a"
2) "1100"
```

(Here `job:b` had already been moved by `ZREM`, so only `job:a` is in range. `BYSCORE 1000 1150` moves everything due.) If a worker dies after claiming, the job is lost; re-add it with a visibility timeout (as with the processing list in [module 03](../03-hashes-lists-and-sets/advanced.en.md#reliable-queue-with-lmove)).

## Combining sorted sets

`ZUNION`, `ZINTER` and `ZDIFF` (and the `…STORE` forms) combine sets; scores are summed by default, `AGGREGATE MIN|MAX` changes that and `WEIGHTS` multiplies each input:

```text
> ZADD math 80 ann 90 bob 70 cy
(integer) 3
> ZADD phys 60 ann 95 bob 85 dee
(integer) 3
> ZINTER 2 math phys WITHSCORES
1) "ann"
2) "140"
3) "bob"
4) "185"
> ZINTER 2 math phys WITHSCORES WEIGHTS 2 1
1) "ann"
2) "220"
3) "bob"
4) "275"
> ZUNION 2 math phys WITHSCORES AGGREGATE MAX
1) "cy"
2) "70"
3) "ann"
4) "80"
5) "dee"
6) "85"
7) "bob"
8) "95"
```

A plain set can be an input too; its members count as score 1.

## Best practices

- Keep one sorted set per ranking and per time window; expire time-based ones with a TTL.
- Page with `LIMIT` or rank ranges, not by reading everything.
- Use `ZADD GT`/`LT` for "best/worst so far" instead of read-compare-write.
- Make claims atomic (`ZREM` result, `ZPOPMIN`, or a script).
- Watch the size: a sorted set with millions of members is a big key (module 13).

## Common mistakes

- ❌ Flags after the score (`ZADD k 1 a NX`) → ✅ flags go before the first score.
- ❌ Expecting ties to keep insertion order → ✅ they sort by member bytes.
- ❌ Reading all members to find a rank → ✅ `ZRANK`/`ZREVRANK`.
- ❌ Rate limiter with separate `ZADD` and `ZCARD` calls from many clients → ✅ one atomic script or transaction.

## Related materials

- Previous: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md); [Recipe: rate limiter](../../recipes/rate-limiter/overview.en.md).

## Sources

- [`ZADD`](https://redis.io/docs/latest/commands/zadd/), [`ZRANGE`](https://redis.io/docs/latest/commands/zrange/), [`ZRANGESTORE`](https://redis.io/docs/latest/commands/zrangestore/)
- [`ZUNION`](https://redis.io/docs/latest/commands/zunion/), [`ZINTER`](https://redis.io/docs/latest/commands/zinter/)
