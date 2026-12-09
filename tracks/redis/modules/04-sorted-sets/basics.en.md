---
title: "Sorted sets: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, score, rank]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Sorted sets: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md) · **Time:** ~1 h

## Why it matters

A set tells you who is in. A sorted set also tells you in what order, and keeps that order for you. A game leaderboard, "the ten latest posts" and "jobs due before now" all need a collection sorted by a number, with fast inserts and fast range reads. Doing that with a list or a database sort on every request is slow; a sorted set does it incrementally.

## Adding members

`ZADD key score member [score member ...]` adds members. It returns the number of **new** members, like `SADD`; updating the score of an existing member does not count:

```text
> ZADD board 100 alice 250 bob 175 carol
(integer) 3
> ZADD board 300 alice
(integer) 0
> ZSCORE board alice
"300"
> ZMSCORE board carol nobody
1) "175"
2) (nil)
> ZCARD board
(integer) 3
```

`ZINCRBY` adds to a score atomically and creates the member if needed:

```text
> ZINCRBY board 10 carol
"185"
> ZINCRBY board 5 newbie
"5"
```

## Reading by position

`ZRANGE key start stop` returns members from the lowest score up. Indexes are inclusive; `-1` is the last. `WITHSCORES` adds the scores and `REV` reverses the order, so the top of a leaderboard is `ZRANGE board 0 2 REV`:

```text
> ZADD board 90 dave
(integer) 1
> ZRANGE board 0 -1
1) "newbie"
2) "dave"
3) "carol"
4) "bob"
5) "alice"
> ZRANGE board 0 1 REV WITHSCORES
1) "alice"
2) "300"
3) "bob"
4) "250"
```

`ZRANK` returns the position from the lowest score (0 is first), `ZREVRANK` from the highest; both reply `(nil)` for an unknown member:

```text
> ZRANK board alice
(integer) 4
> ZREVRANK board alice
(integer) 0
> ZRANK board nobody
(nil)
```

Members with equal scores are ordered by the member bytes, so the order is always deterministic.

## Reading by score

Add `BYSCORE` and give score bounds instead of positions. A bound is inclusive unless it starts with `(`; `-inf` and `+inf` are open ends. `ZCOUNT` counts without returning:

```text
> ZRANGE board 100 300 BYSCORE
1) "carol"
2) "bob"
3) "alice"
> ZRANGE board (100 +inf BYSCORE LIMIT 0 2 WITHSCORES
1) "carol"
2) "185"
3) "bob"
4) "250"
> ZCOUNT board (100 (300
(integer) 2
```

The examples on this page run in one session on the same `board`, so `carol` is 185 after the `ZINCRBY`.

## Removing

```text
> ZREM board carol nope
(integer) 1
> ZPOPMIN board
1) "newbie"
2) "5"
> ZPOPMAX board
1) "alice"
2) "300"
```

`ZREM` returns how many members were actually removed. `ZPOPMIN`/`ZPOPMAX` remove and return the lowest or highest (several with a count). `ZREMRANGEBYRANK` and `ZREMRANGEBYSCORE` remove a whole range. As with other collections, the key vanishes when the last member goes.

## Beginner mistakes

- ❌ Passing `member score` instead of `score member` → ✅ the score comes first.
- ❌ Expecting `ZADD` to return how many scores changed → ✅ it returns new members (add `CH` to count changes).
- ❌ `ZRANGE board 0 2` for a top-3 → ✅ that is the three lowest; add `REV`.
- ❌ Using a non-numeric score → ✅ `ERR value is not a valid float`.

## Related materials

- Previous: [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md). Next: [advanced theory](advanced.en.md).

## Sources

- [Redis sorted sets](https://redis.io/docs/latest/develop/data-types/sorted-sets/)
- [`ZADD`](https://redis.io/docs/latest/commands/zadd/), [`ZRANGE`](https://redis.io/docs/latest/commands/zrange/)
