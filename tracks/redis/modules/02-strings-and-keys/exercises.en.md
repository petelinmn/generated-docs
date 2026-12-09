---
title: "Exercises: strings and keys"
lang: en
track: redis
kind: module
doc: exercises
slug: 02-strings-and-keys
part: 1
tags: [redis, string, scan, counter, compare-and-set]
status: draft
updated: 2026-12-09
---

# Exercises: strings and keys

🌐 [Русский](exercises.ru.md) · **English**

> Run the commands in `redis-cli` against the `redis:8` container (see the [track overview](../../overview.en.md)). Try each task first; hints and solutions are under the spoilers. Start with `FLUSHALL` in a disposable instance.

## 1. A counter that cannot be left without a lifetime

Create the counter `visits` with value 0 that lives 60 seconds, but only if it does not exist yet. Increment it twice and check the remaining life.

<details><summary>Hint</summary>

`SET` takes both an expiry option and a condition: see [conditional writes](basics.en.md#writing-conditionally).

</details>

<details><summary>Solution</summary>

```text
> SET visits 0 EX 60 NX
OK
> INCR visits
(integer) 1
> INCR visits
(integer) 2
> TTL visits
(integer) 60
```

One command sets the value and the lifetime, so a crash between two commands cannot leave an immortal counter. `INCR` does not change the TTL. If you run `TTL` a moment later, it may show 59.

</details>

## 2. Claim a unique code

Store `abc` under `code:42` only if nobody has claimed the code yet. Then try to claim it with `xyz` and make sure the first value survives.

<details><summary>Hint</summary>

The `NX` option; the reply tells whether the write happened.

</details>

<details><summary>Solution</summary>

```text
> SET code:42 abc NX
OK
> SET code:42 xyz NX
(nil)
> GET code:42
"abc"
```

`OK` means "claimed", `(nil)` means "already taken". Both outcomes come from a single atomic command.

</details>

## 3. Release a lock only if you own it

Take the key `lock:job` for `owner-1` with a 30-second lifetime, only if free. Show that `owner-2` cannot take it, and that `owner-2` cannot release it, while `owner-1` can.

<details><summary>Hint</summary>

`SET … NX EX` to take it; `DELEX key IFEQ value` (Redis 8.4+) to release conditionally. See the conditional commands in the [expert theory](expert.en.md).

</details>

<details><summary>Solution</summary>

```text
> SET lock:job owner-1 NX EX 30
OK
> SET lock:job owner-2 NX EX 30
(nil)
> DELEX lock:job IFEQ owner-2
(integer) 0
> DELEX lock:job IFEQ owner-1
(integer) 1
> EXISTS lock:job
(integer) 0
```

The value is the owner's token, and the compare-and-delete is one atomic step. Without it (`GET` then `DEL`) the lock could expire and be taken by someone else between the two commands, and you would delete their lock. On older versions the same is done with a Lua script (see module 07).

</details>

## 4. Find keys by prefix safely

Create `user:1`, `user:2`, `user:3` and `order:1`. List the `user:*` keys without `KEYS`, and explain what to do when a batch comes back empty.

<details><summary>Hint</summary>

`SCAN` with `MATCH` and `COUNT`; loop until the cursor is `0`.

</details>

<details><summary>Solution</summary>

```text
> MSET user:1 a user:2 b user:3 c order:1 x
OK
> SCAN 0 MATCH user:* COUNT 100
1) "0"
2) 1) "user:2"
   2) "user:1"
   3) "user:3"
```

The order is not defined, so yours may differ. With so few keys, one call returns everything and the cursor is `0`. On a big keyspace a batch can be empty while the cursor is not `0`: keep calling with the returned cursor, and deduplicate the results, because a key may come back more than once. See [how SCAN behaves](advanced.en.md#how-scan-behaves).

</details>
