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
updated: 2026-12-28
---

# Sorted sets: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md) · **Time:** ~1 h

## What this module is about

A [set](../03-hashes-lists-and-sets/basics.en.md) answers "is there an element" but cannot order the elements. A store leaderboard, the top products of the week and an event feed by time require an order by a number. The module introduces the sorted set: elements are unique, each has a score and the server keeps them sorted. By the end of the module the reader can:

- add elements with a score and change it atomically (`ZADD`, `ZINCRBY`);
- read the top and places by position (`ZRANGE ... REV`, `ZRANK`);
- read a range by score (`BYSCORE`, `ZCOUNT`);
- use the score as time for an event index;
- remove and pop extreme elements (`ZREM`, `ZPOPMIN`, `ZPOPMAX`).

## The model: a tournament table

A **sorted set (zset)** is a set of unique elements each of which has a **score** — a number. The server keeps the elements sorted by score so the best ones or those in a range can be selected without sorting on the application side. An analogy: a tournament table where a player's points are updated and the place is recalculated by itself. Anything numeric can be a score: points, a price, time in seconds.

```mermaid
flowchart LR
  Z["zset board: dave 90, alice 100, carol 175, bob 250"] -->|"ZRANGE 0 1 REV"| TOP["top 2: bob, carol"]
  Z -->|"ZRANGE 100 200 BYSCORE"| RNG["range: alice, carol"]
  Z -->|ZINCRBY| Z
```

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

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a leaderboard, top-N | a sorted set, `ZINCRBY` + `ZRANGE REV` | `ORDER BY ... LIMIT` over a big table on every request |
| an event index by time, a window "for the last N minutes" | the score is a timestamp, `BYSCORE` | a list: no selection by time |
| a priority queue | `ZPOPMIN` | a list: no priority |
| a unique set without order | a set | a sorted set: extra memory |
| a complex report with aggregations | a relational database or [ClickHouse](../../../clickhouse/overview.en.md) | Redis |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) the same is achieved with an index and `ORDER BY ... LIMIT` but every update of points writes to disk and rebuilds the index; in Redis an update takes microseconds and the order is kept constantly. For a leaderboard of millions of players Redis is a typical choice.

## Try it yourself

1. Create `ZADD board 100 alice 250 bob 175 carol 90 dave` and print the two best: `ZRANGE board 0 1 REV WITHSCORES`. What do you get?
2. Run `ZADD board GT 50 bob`. Does the score of `bob` change and what does the command return?
3. Write events `ZADD events 1700000000 e1 1700000100 e2 1700000200 e3` and select events between the marks 1700000050 and 1700000150. Which event is returned?

<details>
<summary>Answers</summary>

1. `bob` 250 and `carol` 175: `REV` reads from the greatest score; without `REV` the two weakest would be returned.
2. No: the parameter `GT` updates the score only if the new one is greater than the current (50 < 250); the command returns `0` (no new elements) and `ZSCORE board bob` is still 250.
3. Only `e2`: the score 1700000100 falls into the range and `e1` and `e3` are outside.

</details>

## Beginner mistakes

- ❌ Passing `member score` instead of `score member` → ✅ the score comes first.
- ❌ Expecting `ZADD` to return how many scores changed → ✅ it returns new members (add `CH` to count changes).
- ❌ `ZRANGE board 0 2` for a top-3 → ✅ that is the three lowest; add `REV`.
- ❌ Using a non-numeric score → ✅ `ERR value is not a valid float`.

## Summary

- A sorted set stores unique elements with a score and keeps them sorted.
- `ZADD` returns the number of new elements and `ZINCRBY` changes a score atomically.
- `ZRANGE` reads by position and `ZRANGE ... BYSCORE` by score, `REV` reverses the order; a top-N is `REV`.
- A score can be time: this is how event indexes and windows are built.
- `ZREM`, `ZPOPMIN` and `ZPOPMAX` remove elements.

**Next:** data structures are mastered and their most frequent use is a cache. How to cache properly and what to do when memory runs out — in [module 05](../05-caching/basics.en.md).

## Related materials

- Previous: [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md). Next: [advanced theory](advanced.en.md).

## Sources

- [Redis sorted sets](https://redis.io/docs/latest/develop/data-types/sorted-sets/)
- [`ZADD`](https://redis.io/docs/latest/commands/zadd/), [`ZRANGE`](https://redis.io/docs/latest/commands/zrange/)
