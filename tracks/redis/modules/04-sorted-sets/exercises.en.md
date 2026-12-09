---
title: "Exercises: sorted sets"
lang: en
track: redis
kind: module
doc: exercises
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, leaderboard]
status: draft
updated: 2026-12-09
---

# Exercises: sorted sets

🌐 [Русский](exercises.ru.md) · **English**

> Run the commands in `redis-cli` against the `redis:8` container (see the [track overview](../../overview.en.md)). Try each task first; hints and solutions are under the spoilers. Start with `FLUSHALL` in a disposable instance.

## 1. The top two and my place

Add alice 100, bob 250, carol 175. Show the top two with their scores, and carol's place from the top with her score.

<details><summary>Hint</summary>

`ZRANGE … REV WITHSCORES` and `ZREVRANK … WITHSCORE`. See [reading by position](basics.en.md#reading-by-position).

</details>

<details><summary>Solution</summary>

```text
> ZADD board 100 alice 250 bob 175 carol
(integer) 3
> ZRANGE board 0 1 REV WITHSCORES
1) "bob"
2) "250"
3) "carol"
4) "175"
> ZREVRANK board carol WITHSCORE
1) (integer) 1
2) "175"
```

Ranks start at 0, so carol is second.

</details>

## 2. A high score that never goes down

Start with alice at 100. Record a new result 120, then a worse result 90, and show the stored score.

<details><summary>Hint</summary>

`ZADD` with `GT`, and `CH` to see whether anything changed. See [`ZADD` options](advanced.en.md#zadd-options).

</details>

<details><summary>Solution</summary>

```text
> ZADD board 100 alice
(integer) 1
> ZADD board GT CH 120 alice
(integer) 1
> ZADD board GT CH 90 alice
(integer) 0
> ZSCORE board alice
"120"
```

The first result raised the score (1 change), the second was ignored (0 changes). Run `FLUSHALL` first if `alice` already exists from the previous exercise.

</details>

## 3. Autocomplete by prefix

Store the names anna, andrew, bob, alice, carl and list those starting with `an`.

<details><summary>Hint</summary>

All scores 0 and `ZRANGE … BYLEX` with `[an` and `(ao`. See [range modes](advanced.en.md#range-modes-of-zrange).

</details>

<details><summary>Solution</summary>

```text
> ZADD names 0 anna 0 andrew 0 bob 0 alice 0 carl
(integer) 5
> ZRANGE names [an (ao BYLEX
1) "andrew"
2) "anna"
```

`(ao` is the first string after every string that starts with `an`, so the range covers exactly that prefix.

</details>

## 4. Requests in the last minute

Record requests r1 at time 1000, r2 at 1010 and r3 at 1065. At time 1065 only requests newer than 1005 (a 60-second window) should count. Drop the old ones and count the rest.

<details><summary>Hint</summary>

`ZREMRANGEBYSCORE key -inf cutoff` then `ZCARD`. See [sliding window](advanced.en.md#sliding-window-rate-limit).

</details>

<details><summary>Solution</summary>

```text
> ZADD rl 1000 r1 1010 r2 1065 r3
(integer) 3
> ZREMRANGEBYSCORE rl -inf 1005
(integer) 1
> ZCARD rl
(integer) 2
```

In a real limiter these steps run atomically (module 07) and the key gets a TTL equal to the window.

</details>
