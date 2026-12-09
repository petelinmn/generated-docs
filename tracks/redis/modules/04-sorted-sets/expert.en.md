---
title: "Sorted sets: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, listpack, skiplist, precision, zrange]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Sorted sets: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~2.5 h

All outputs were produced by Redis 8.12.2 (`redis:8`) in `redis-cli`.

## Reference

| Command | Does | Notes |
|---|---|---|
| `ZADD key [NX\|XX] [GT\|LT] [CH] [INCR] score member ...` | add / update | flags before the first score; replies with new members (`CH`: changed) |
| `ZINCRBY key n member` | add to a score | creates the member |
| `ZSCORE`, `ZMSCORE` | score of one / several | `nil` for unknown |
| `ZRANK`, `ZREVRANK key m [WITHSCORE]` | position | `WITHSCORE` since 7.2 |
| `ZCARD`, `ZCOUNT key min max`, `ZLEXCOUNT key min max` | sizes | `ZCOUNT` takes `(` and `-inf`/`+inf` |
| `ZRANGE key a b [BYSCORE\|BYLEX] [REV] [LIMIT o n] [WITHSCORES]` | read a range | replaces `ZREVRANGE`, `ZRANGEBYSCORE`, `ZREVRANGEBYSCORE`, `ZRANGEBYLEX`, `ZREVRANGEBYLEX` (deprecated since 6.2) |
| `ZRANGESTORE dst src a b [options]` | range into a new key | returns the size |
| `ZREM`, `ZREMRANGEBYRANK`, `ZREMRANGEBYSCORE`, `ZREMRANGEBYLEX` | remove | number removed |
| `ZPOPMIN`, `ZPOPMAX key [count]` | remove the extremes | flat reply `member score ...` |
| `BZPOPMIN`, `BZPOPMAX key ... timeout` | blocking forms | reply `key member score` |
| `ZMPOP`, `BZMPOP numkeys key ... MIN\|MAX [COUNT n]` | pop from the first non-empty set | nested reply |
| `ZUNION`, `ZINTER`, `ZDIFF numkeys key ... [WEIGHTS ...] [AGGREGATE SUM\|MIN\|MAX] [WITHSCORES]` | combine | plain sets count as score 1 |
| `ZUNIONSTORE`, `ZINTERSTORE`, `ZDIFFSTORE dst ...` | combine into a key | returns the size |
| `ZINTERCARD numkeys key ... [LIMIT n]` | size of the intersection | |
| `ZRANDMEMBER key [count [WITHSCORES]]` | random members | negative count allows repeats |
| `ZSCAN key cursor [MATCH] [COUNT]` | iterate | same guarantees as `SCAN` |
| `ZMOVE src dst MIN\|MAX\|BYSCORE a b [COUNT n]` (8.12) | move extremes or a score range, keeping scores | atomic; deletes an emptied source |
| `ZMOVEMEMBER src dst [NX\|XX] MEMBERS n m ...` (8.12) | move named members, keeping scores | `NX`: only members absent from `dst`; `XX`: only present |
| `BZMOVE src dst MIN\|MAX timeout [COUNT n]` (8.12) | blocking `ZMOVE` | |

`ZMOVE` and `ZMOVEMEMBER` reply with `member score` pairs of what moved, or `nil` when nothing did:

```text
> ZMOVE delayed running MIN COUNT 1
1) 1) "job:b"
   2) "1050"
> ZMOVEMEMBER delayed dst NX MEMBERS 1 job:c
1) 1) "job:c"
   2) "1200"
> ZMOVEMEMBER delayed dst NX MEMBERS 1 nothere
(nil)
```

## Internals

| Size | Encoding | Switches when |
|---|---|---|
| small | `listpack` | more than `zset-max-listpack-entries` (128) members or a member longer than `zset-max-listpack-value` (64 bytes) |
| large | `btree` on Redis 8.12.2 | — |

```text
zset 128 members  listpack     zset 129 members  btree
member 64 bytes   listpack     member 65 bytes   btree
200 members trimmed to 4   -> still btree
```

The documentation of `OBJECT ENCODING` still names the large encoding `skiplist`, which is what older versions report; on the 8.12.2 server used here it showed `btree`. Either way the contract is the same: ordered by `(score, member)`, O(log N) insert, delete and rank, O(log N + M) for a range of M elements. In the `listpack` form everything is O(N) but N is at most 128. Like hashes and sets, a large sorted set was not converted back after shrinking in our test (200 members trimmed to 4 stayed `btree`).

Scores are IEEE 754 double-precision floats. An integer is exact up to 2^53 (9,007,199,254,740,992); above that, neighbouring integers collapse:

```text
> ZADD big 9007199254740993 x
(integer) 1
> ZSCORE big x
"9007199254740992"
> ZADD big 9007199254740992 y
(integer) 1
> ZRANGE big 0 -1 WITHSCORES
1) "x"
2) "9007199254740992"
3) "y"
4) "9007199254740992"
```

Two different scores became equal and `x`, `y` are ordered by name. Millisecond timestamps (about 1.8·10^12) are safe; nanosecond ones (about 1.8·10^18) are not.

## Gotchas

### 1. `ZADD` returns new members, not changes

```text
> ZADD board 300 alice
(integer) 0
```

The score changed and the reply is still `0`. Add `CH` to count changes.

### 2. Flags go before the scores

```text
> ZADD k 1 a NX
(error) ERR syntax error
> ZADD k 1 a INCR
(error) ERR syntax error
```

Conflicting flags are rejected explicitly: `NX` with `XX`, `GT` or `LT`, `GT` with `LT`, and `INCR` with more than one pair (`ERR INCR option supports a single increment-element pair`).

### 3. `REV` with `BYSCORE` swaps the bounds

```text
> ZADD k 1 a 2 b 3 c
(integer) 3
> ZRANGE k 1 3 BYSCORE REV
(empty array)
> ZRANGE k 3 1 BYSCORE REV
1) "c"
2) "b"
3) "a"
```

With `REV` the first bound is the **max** and the second the **min**. Rank ranges with `REV` are different: indexes count from the end, so `ZRANGE k 0 1 REV` gives the two highest and `ZRANGE k 2 0 REV` is empty.

### 4. `LIMIT` needs `BYSCORE` or `BYLEX`

```text
> ZRANGE g 0 -1 LIMIT 0 1
(error) ERR syntax error, LIMIT is only supported in combination with either BYSCORE or BYLEX
```

### 5. Infinity is shown without a sign, NaN is rejected

```text
> ZADD k +inf top
(integer) 1
> ZSCORE k top
"inf"
> ZADD z nan x
(error) ERR value is not a valid float
```

`-inf` and `+inf` are valid scores (and bounds); `nan` is not.

### 6. `BYLEX` on members with different scores is undefined

The lexicographic mode assumes all members have the same score. With mixed scores the result is not meaningful, so keep a separate sorted set (all scores 0) for autocomplete.

### 7. Combining with a plain set gives every member score 1

```text
> SADD sset x y
(integer) 2
> ZUNION 2 math sset WITHSCORES
 1) "x"
 2) "1"
 3) "y"
 4) "1"
 5) "cy"
 6) "70"
 ...
```

The default aggregate is a sum, and a non-sorted set contributes 1 per member (times its weight).

### 8. The empty-result shapes differ

```text
> ZPOPMIN nokey
(empty array)
> ZMPOP 1 math MAX
1) "math"
2) 1) 1) "bob"
      2) "90"
```

`ZPOPMIN` replies with a flat `member score` list, `ZMPOP` with the key and then a nested list of pairs. Parse them differently.

## Trade-offs and alternatives

| Need | Sorted set | Alternative |
|---|---|---|
| Ranking | `ZADD`, `ZREVRANGE` | a database `ORDER BY` with an index (not for hot, high-rate updates) |
| Delayed jobs | score = due time | streams plus a scheduler; a database table |
| Rate limit | sliding window with `ZADD`/`ZREMRANGEBYSCORE` | fixed-window `INCR`; token bucket in a script |
| Time series | score = timestamp | Redis Time Series (module 12) |
| Geo search | `GEOADD` (module 11) is built on a sorted set | |
| Exact big integers as keys | not suitable | encode into a string with `BYLEX`, or a database |

## Interview questions

<details><summary>1. What is the order of members with equal scores?</summary>

By member bytes, ascending. That makes the order deterministic, but it is not insertion order.

</details>

<details><summary>2. What is the complexity of `ZADD`, `ZRANK` and `ZRANGE`?</summary>

`ZADD` and `ZRANK` O(log N); `ZRANGE` O(log N + M) for M returned elements.

</details>

<details><summary>3. Why can't a sorted set hold nanosecond timestamps exactly?</summary>

Scores are doubles: integers are exact only up to 2^53. Nanoseconds since the epoch (about 1.8·10^18) exceed it and neighbours merge.

</details>

<details><summary>4. How do you implement a leaderboard where a player's score can only go up?</summary>

`ZADD board GT score player`. `GT` ignores a lower score for an existing member and still adds new members.

</details>

<details><summary>5. What does `ZADD key 5 a` return when `a` exists with score 3?</summary>

`0`: no new member. Use `CH` to get `1` (changed).

</details>

<details><summary>6. How do you page a leaderboard by position and by score?</summary>

By position: `ZRANGE board start stop REV`. By score: `ZRANGE board max min BYSCORE REV LIMIT offset count` (note the bound order with `REV`).

</details>

<details><summary>7. How would you build a sliding-window rate limiter?</summary>

Per user a sorted set of request ids scored by time: `ZREMRANGEBYSCORE` removes entries older than the window, `ZCARD` counts the rest, `ZADD` records the request, all atomically in a script or transaction, with a TTL equal to the window.

</details>

<details><summary>8. How do you build a delayed queue?</summary>

Score = due time. Workers read `ZRANGE q -inf now BYSCORE LIMIT 0 n` and claim with `ZREM` (only the one who gets `1` runs the job), or use `ZMOVE` (8.12) to claim atomically into a running set.

</details>

<details><summary>9. What does `BYLEX` require?</summary>

All members must have the same score; then the order is lexicographic and the range syntax is `[a`, `(a`, `-`, `+`.

</details>

<details><summary>10. How do `ZUNION` and `ZINTER` combine scores?</summary>

By summing, unless `AGGREGATE MIN|MAX` is given; `WEIGHTS` multiplies each input first. A plain set contributes 1 per member.

</details>

<details><summary>11. Why does `ZRANGE k 1 3 BYSCORE REV` return nothing?</summary>

With `REV` the first bound is the maximum, so the range is "from 1 down to 3", which is empty. Write `ZRANGE k 3 1 BYSCORE REV`.

</details>

<details><summary>12. How does a sorted set differ from a list or a set for a "top N" task?</summary>

A list is ordered by insertion and has no score lookup; a set has no order. A sorted set keeps the order by score as data changes and gives rank and range queries in O(log N).

</details>

<details><summary>13. What happens to the key when the last member is removed?</summary>

The key disappears, like any collection, and its TTL goes with it.

</details>

## Cheat sheet

```text
ZADD k [NX|XX] [GT|LT] [CH] [INCR] s m ...      ZINCRBY k n m      ZSCORE  ZMSCORE
ZRANGE k a b [BYSCORE|BYLEX] [REV] [LIMIT o n] [WITHSCORES]       ZRANK/ZREVRANK k m [WITHSCORE]
ZCOUNT k min max   ZREM   ZPOPMIN/ZPOPMAX   BZPOPMIN   ZMPOP   ZMOVE (8.12)
ZUNION|ZINTER|ZDIFF n k... [WEIGHTS] [AGGREGATE]   ...STORE   ZINTERCARD
bounds: 5  (5  -inf  +inf  [a  (a  -  +
```

## Related materials

- Previous: [advanced theory](advanced.en.md). Next: [05 · Caching](../05-caching/overview.en.md).
- [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [15 · Internals](../15-internals/overview.en.md); [11 · Probabilistic and special types](../11-probabilistic-and-special-types/overview.en.md).

## Sources

- [Redis commands: sorted set](https://redis.io/docs/latest/commands/?group=sorted-set)
- [`ZADD`](https://redis.io/docs/latest/commands/zadd/), [`ZRANGE`](https://redis.io/docs/latest/commands/zrange/), [`OBJECT ENCODING`](https://redis.io/docs/latest/commands/object-encoding/)
- [IEEE 754 double precision](https://en.wikipedia.org/wiki/Double-precision_floating-point_format)
- `COMMAND DOCS` output on Redis 8.12.2 for `ZMOVE`, `ZMOVEMEMBER`, `BZMOVE`
