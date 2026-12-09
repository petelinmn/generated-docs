---
title: "Exercises: transactions and scripting"
lang: en
track: redis
kind: module
doc: exercises
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, watch, lua]
status: draft
updated: 2026-12-09
---

# Exercises: transactions and scripting

🌐 [Русский](exercises.ru.md) · **English**

> Run the commands in `redis-cli` against the `redis:8` container (see the [track overview](../../overview.en.md)); exercise 2 needs two `redis-cli` windows. Try each task first; hints and solutions are under the spoilers. Start with `FLUSHALL` in a disposable instance.

## 1. An atomic transfer

Alice has 100 and Bob 0. Move 30 from Alice to Bob so that no other command can run between the two updates.

<details><summary>Hint</summary>

`MULTI`, `DECRBY`, `INCRBY`, `EXEC`. See [`MULTI` and `EXEC`](basics.en.md#multi-and-exec).

</details>

<details><summary>Solution</summary>

```text
> SET alice 100
OK
> SET bob 0
OK
> MULTI
OK
> DECRBY alice 30
QUEUED
> INCRBY bob 30
QUEUED
> EXEC
1) (integer) 70
2) (integer) 30
> MGET alice bob
1) "70"
2) "30"
```

If you later also need to check that Alice has enough money first, a transaction alone is not enough (it cannot branch on a read); use `WATCH` or a script.

</details>

## 2. A conflict and a retry

In window 1 watch `balance` (100), read it, and start a transaction that sets it to 150. Before `EXEC`, change it to 50 from window 2. Show the result and then retry correctly.

<details><summary>Hint</summary>

`WATCH`, then `MULTI`/`EXEC` in window 1 and `SET` in window 2. After `(nil)`, watch again. See [`WATCH`](basics.en.md#watch-optimistic-locking).

</details>

<details><summary>Solution</summary>

```text
> SET balance 100
OK
> WATCH balance
OK
> GET balance
"100"
              (window 2: SET balance 50)
> MULTI
OK
> SET balance 150
QUEUED
> EXEC
(nil)
> GET balance
"50"
> WATCH balance
OK
> GET balance
"50"
> MULTI
OK
> SET balance 60
QUEUED
> EXEC
1) OK
```

`(nil)` means nothing ran because the watched key changed. The retry reads the new value (50) and computes from it.

</details>

## 3. Release a lock only if it is yours

Key `lock` holds `owner1`. Write a script that deletes it only when the stored value equals the argument. Show a refused release by `owner2` and a successful one by `owner1`.

<details><summary>Hint</summary>

`GET`, compare, `DEL` inside one `EVAL`; the key in `KEYS[1]`, the owner in `ARGV[1]`.

</details>

<details><summary>Solution</summary>

```text
> SET lock owner1
OK
> EVAL "if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end" 1 lock owner2
(integer) 0
> EVAL "if redis.call('GET', KEYS[1]) == ARGV[1] then return redis.call('DEL', KEYS[1]) else return 0 end" 1 lock owner1
(integer) 1
```

On Redis 8.4+ the same is `DELEX lock IFEQ owner1` (see [strings and keys](../02-strings-and-keys/advanced.en.md#compare-and-set-with-ifeq)).

</details>

## 4. A rate limiter in a script

Allow at most 2 calls per 60 seconds for the key `rl:u`: count with `INCR`, set the window on the first call, and return `1` if allowed or `0` if not. Call it three times and read the TTL.

<details><summary>Hint</summary>

`INCR`; if the result is 1, `EXPIRE`; compare with the limit. See [why scripts](advanced.en.md#why-scripts).

</details>

<details><summary>Solution</summary>

```text
> EVAL "local c = redis.call('INCR', KEYS[1]); if c == 1 then redis.call('EXPIRE', KEYS[1], ARGV[1]) end; if c > tonumber(ARGV[2]) then return 0 end; return 1" 1 rl:u 60 2
(integer) 1
> EVAL "local c = redis.call('INCR', KEYS[1]); if c == 1 then redis.call('EXPIRE', KEYS[1], ARGV[1]) end; if c > tonumber(ARGV[2]) then return 0 end; return 1" 1 rl:u 60 2
(integer) 1
> EVAL "local c = redis.call('INCR', KEYS[1]); if c == 1 then redis.call('EXPIRE', KEYS[1], ARGV[1]) end; if c > tonumber(ARGV[2]) then return 0 end; return 1" 1 rl:u 60 2
(integer) 0
> TTL rl:u
(integer) 59
```

`INCR` and `EXPIRE` run as one step, so a crash cannot leave a counter without a TTL (the problem described in [strings and keys](../02-strings-and-keys/advanced.en.md#a-counter-with-a-time-window)).

</details>
