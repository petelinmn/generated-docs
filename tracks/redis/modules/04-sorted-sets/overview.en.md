---
title: "Sorted sets"
lang: en
track: redis
kind: module
doc: overview
slug: 04-sorted-sets
part: 1
levels: [1, 2, 3, 4]
tags: [redis, sorted-set, zset, leaderboard, ranking, delayed-queue]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Sorted sets

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A sorted set (`ZSET`) is a set of unique members where every member has a floating-point **score**, and the set is always ordered by score (ties by member, bytewise). You can add, update and remove members in O(log N), fetch a member's rank, and read ranges by position, by score or by name. It is the type behind leaderboards, "top N" lists, time-ordered indexes, delayed job queues and sliding-window rate limits.

## Key ideas

- `ZADD` writes `score member` pairs; updating a member's score re-sorts it, and `ZINCRBY` changes a score atomically.
- `ZRANGE` is one command with modes: by rank (default), `BYSCORE`, `BYLEX`, plus `REV`, `LIMIT` and `WITHSCORES`.
- `ZRANK`/`ZREVRANK` give a member's position, `ZSCORE` its score; `ZCOUNT` counts a score range without reading it.
- `ZPOPMIN`/`ZPOPMAX` and their blocking forms take the extremes, which makes a priority queue.
- `ZUNION`, `ZINTER`, `ZDIFF` (and `…STORE`) combine sets with weights and an aggregate function.
- Scores are 64-bit doubles: integers above 2^53 lose precision.
- Small sorted sets are a compact `listpack`; large ones use a skip-list-like structure (shown as `btree` on Redis 8.12.2).

## Minimal example

```text
> ZADD board 100 alice 250 bob 175 carol
(integer) 3
> ZRANGE board 0 -1 REV WITHSCORES
1) "bob"
2) "250"
3) "carol"
4) "175"
5) "alice"
6) "100"
> ZRANK board alice
(integer) 0
```

## When to use and when not

- ✅ Leaderboards, top-N, ranges by time or price, delayed queues, sliding-window counters, autocomplete with `BYLEX`.
- ❌ Plain unique membership without order: a set is cheaper (module 03).
- ❌ Exact big integers as scores (above 2^53) or multi-key sort orders: encode them into one score or sort in the application.
- ❌ A durable message log with consumers: use streams (module 08).

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | adding, reading by rank, scores, ranks, removing |
| [2. Advanced](advanced.en.md) | range modes, leaderboards, delayed queue, rate limit, combining sets |
| [3. Expert](expert.en.md) | command reference, encodings, precision, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn redis 04 level 5` |
| 6. Tests | not generated yet — `/learn redis 04 level 6` |

## Related materials

- Prerequisites: [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md).
- Next: [05 · Caching](../05-caching/overview.en.md); [11 · Probabilistic and special types](../11-probabilistic-and-special-types/overview.en.md) (geo uses sorted sets).
- Elsewhere: [Algorithms track](../../../algorithms/overview.en.md).
