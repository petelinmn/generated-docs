---
title: "Exercises: hashes, lists and sets"
lang: en
track: redis
kind: module
doc: exercises
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, queue]
status: draft
updated: 2026-12-09
---

# Exercises: hashes, lists and sets

🌐 [Русский](exercises.ru.md) · **English**

> Run the commands in `redis-cli` against the `redis:8` container (see the [track overview](../../overview.en.md)). Try each task first; hints and solutions are under the spoilers. Start with `FLUSHALL` in a disposable instance.

## 1. A profile with a login counter

Store a profile `p` with `name` Bob and `logins` 0. Register two logins and read both fields in one command.

<details><summary>Hint</summary>

`HSET` to create, `HINCRBY` to count, `HMGET` to read several fields. See [hashes](basics.en.md#hashes).

</details>

<details><summary>Solution</summary>

```text
> HSET p name Bob logins 0
(integer) 2
> HINCRBY p logins 1
(integer) 1
> HINCRBY p logins 1
(integer) 2
> HMGET p name logins
1) "Bob"
2) "2"
```

`HINCRBY` is atomic, so concurrent logins are never lost, and the rest of the profile is untouched.

</details>

## 2. The last two events

Keep the two most recent events of `recent`, newest first. Push `a`, `b`, `c` in turn and show that only `c` and `b` remain.

<details><summary>Hint</summary>

`LPUSH` adds to the head; `LTRIM key 0 1` keeps the first two elements.

</details>

<details><summary>Solution</summary>

```text
> LPUSH recent a
(integer) 1
> LPUSH recent b
(integer) 2
> LPUSH recent c
(integer) 3
> LTRIM recent 0 1
OK
> LRANGE recent 0 -1
1) "c"
2) "b"
```

In an application, send `LPUSH` and `LTRIM` together in a pipeline or transaction (module 07) so the list stays within its limit.

</details>

## 3. A queue that does not lose a job

Put `j1` and `j2` into `jobs`. Take a job so that it is not lost if the worker dies, finish it, and then show that one job is left. Then show how a stuck job is returned.

<details><summary>Hint</summary>

`LMOVE jobs processing LEFT RIGHT` takes it; `LREM processing 1 job` finishes it; `LMOVE processing jobs RIGHT LEFT` returns it. See [reliable queue](advanced.en.md#reliable-queue-with-lmove).

</details>

<details><summary>Solution</summary>

```text
> RPUSH jobs j1 j2
(integer) 2
> LMOVE jobs processing LEFT RIGHT
"j1"
> LRANGE processing 0 -1
1) "j1"
> LREM processing 1 j1
(integer) 1
> LLEN jobs
(integer) 1
> LMOVE jobs processing LEFT RIGHT
"j2"
> LMOVE processing jobs RIGHT LEFT
"j2"
> LRANGE jobs 0 -1
1) "j2"
```

While `j1` is being processed it lives in `processing`, so a janitor can find and return it. Delivery is at least once: processing must be idempotent.

</details>

## 4. Posts by two tags

Posts 1, 2, 3 have the tag `redis`; posts 2, 3, 4 have `cache`. Find the posts with both tags, and count them without transferring the ids.

<details><summary>Hint</summary>

One set per tag; `SINTER` and `SINTERCARD`. See [set algebra](advanced.en.md#set-algebra-for-real-tasks).

</details>

<details><summary>Solution</summary>

```text
> SADD tag:redis post:1 post:2 post:3
(integer) 3
> SADD tag:cache post:2 post:3 post:4
(integer) 3
> SINTER tag:redis tag:cache
1) "post:2"
2) "post:3"
> SINTERCARD 2 tag:redis tag:cache
(integer) 2
```

The order of the members in `SINTER` is not defined. To cache the result, write it with `SINTERSTORE` and give the new key a TTL.

</details>
