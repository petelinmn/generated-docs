---
title: "Exercises: Redis basics"
lang: en
track: redis
kind: module
doc: exercises
slug: 01-redis-basics
part: 1
tags: [redis, expiration, counter, atomicity, lock]
status: draft
updated: 2026-12-09
---

# Exercises: Redis basics

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The solutions ran in `redis-cli` against Redis 8.12.2 (`docker exec -it learn-redis redis-cli`). Start every exercise with `FLUSHALL` on a disposable server.

## 1. 🟢 A session with a lifetime

**Task:** store the session `session:7` with the value `abc` for 60 seconds, check the time left, extend it to 120 seconds, then make the session permanent and check the time left again.

**Expected result** (the four replies after `OK`):

```text
(integer) 60
(integer) 1
(integer) 1
(integer) -1
```

<details><summary>Hint</summary>

`SET ... EX`, `TTL`, `EXPIRE`, `PERSIST`. After `EXPIRE` check `TTL` too: it prints `120`.

</details>

<details><summary>Solution</summary>

```text
> SET session:7 abc EX 60
OK
> TTL session:7
(integer) 60
> EXPIRE session:7 120
(integer) 1
> TTL session:7
(integer) 120
> PERSIST session:7
(integer) 1
> TTL session:7
(integer) -1
```

`TTL` can print `59` if a second has passed between the commands.

</details>

## 2. 🟢 Counter and a first-wins write

**Task:** with one counter key `hits`, increase it by 1, then by 9, decrease it by 1 and read it. Then set `views` to `100` and try to overwrite it with `200` only if the key does not exist. What does `GET views` print?

**Expected result:** the counter ends at `9`; `GET views` prints `"100"`.

<details><summary>Hint</summary>

`INCR`, `INCRBY`, `DECR`, `GET`; `SET key value NX`.

</details>

<details><summary>Solution</summary>

```text
> INCR hits
(integer) 1
> INCRBY hits 9
(integer) 10
> DECR hits
(integer) 9
> GET hits
"9"
> SET views 100
OK
> SET views 200 NX
(nil)
> GET views
"100"
```

`NX` makes the write conditional: the reply `(nil)` means "not written". The same pair of options, `NX` and `EX`, is the base of a simple lock.

</details>

## 3. 🟡 Update without losing the lifetime

**Task:** store `page:home` with `<html>` for 100 seconds. Replace the value with `<html>v2` in a way that keeps the remaining time, and show the time left. Then explain what would have happened with a plain `SET`.

**Expected result:** `TTL page:home` prints `100` (or `99`); with a plain `SET` it would print `-1`.

<details><summary>Hint</summary>

One `SET` option keeps the existing expiration.

</details>

<details><summary>Solution</summary>

```text
> SET page:home "<html>" EX 100
OK
> SET page:home "<html>v2" KEEPTTL
OK
> TTL page:home
(integer) 100
```

A plain `SET` writes the new value and removes the TTL, so the page would never expire: the usual reason for "cache keys that live forever".

</details>

## 4. 🔴 Predict the output

**Task:** without running it, say what each reply is, then check:

```text
SET a 1 EX 100
SET b 2
RENAME b a
TTL a
EXPIRE a 30 LT
TTL a
EXPIRE a 60 GT
EXPIRE a 10 GT
GETEX a PERSIST
TTL a
```

**Expected result:** replies `OK`, `OK`, `OK`, `-1`, `1`, `30`, `1`, `0`, `"2"`, `-1`.

<details><summary>Hint</summary>

`RENAME` replaces the target together with its TTL. A key without a TTL counts as infinite for `GT`/`LT`. `GETEX ... PERSIST` returns the value and removes the TTL.

</details>

<details><summary>Solution</summary>

```text
> SET a 1 EX 100
OK
> SET b 2
OK
> RENAME b a
OK
> TTL a
(integer) -1
> EXPIRE a 30 LT
(integer) 1
> TTL a
(integer) 30
> EXPIRE a 60 GT
(integer) 1
> EXPIRE a 10 GT
(integer) 0
> GETEX a PERSIST
"2"
> TTL a
(integer) -1
```

`RENAME b a` leaves `a` with the value `2` and no TTL. `LT` sets 30 because "no TTL" counts as infinite, `GT 60` is later than 30 so it applies, `GT 10` is earlier than 60 so it does not, and `GETEX ... PERSIST` reads `"2"` and removes the TTL.

</details>

## Related materials

- Theory: [basics](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md); the [quiz](quiz.en.md).
- Next: [02 · Strings and keys](../02-strings-and-keys/overview.en.md).
