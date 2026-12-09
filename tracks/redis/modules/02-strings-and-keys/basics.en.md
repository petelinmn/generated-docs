---
title: "Strings and keys: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 02-strings-and-keys
part: 1
tags: [redis, string, counter, scan, conditional-write, mset]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Strings and keys: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Redis basics](../01-redis-basics/overview.en.md) · **Time:** ~1 h

## Why it matters

Strings are the most used Redis type. A cached HTML page, a login token and a page-view counter are all strings, and a handful of commands cover them. Knowing which command does an update atomically is the difference between a correct system and one that loses writes under load.

## Several keys at once

`MSET` writes many keys and `MGET` reads them in one round trip; a missing key shows up as `(nil)` in its position:

```text
> MSET x 1 y 2
OK
> MGET x y nothing
1) "1"
2) "2"
3) (nil)
```

`MSETNX` writes all keys only if none of them exists, and reports `0` without writing anything otherwise:

```text
> MSETNX y 3 z 4
(integer) 0
> EXISTS z
(integer) 0
> MSETNX p 3 q 4
(integer) 1
```

Since Redis 8.4, `MSETEX` writes several keys and gives them one shared expiration. Its first argument is the number of keys:

```text
> MSETEX 2 a 1 b 2 EX 100
(integer) 1
> TTL a
(integer) 100
> TTL b
(integer) 100
```

## Working with the text

`APPEND` adds to the end and returns the new length, `STRLEN` returns the length in bytes. `GETRANGE` returns a part (the indexes are inclusive; negative ones count from the end) and `SETRANGE` overwrites a part:

```text
> APPEND log "a"
(integer) 1
> APPEND log "b"
(integer) 2
> GET log
"ab"
> SET s "Hello, Redis"
OK
> GETRANGE s 0 4
"Hello"
> GETRANGE s -5 -1
"Redis"
> SETRANGE s 7 "World"
(integer) 12
> GET s
"Hello, World"
```

## Counters

`INCR`/`DECR` change by one, `INCRBY`/`DECRBY` by a given amount (it may be negative). For decimal numbers use `INCRBYFLOAT`; a missing key starts from zero:

```text
> SET i 5
OK
> INCRBY i -2
(integer) 3
> DECRBY i 10
(integer) -7
> INCRBYFLOAT price 10.50
"10.5"
> INCRBYFLOAT price -0.25
"10.25"
```

`INCR` on a key that holds a list fails with `WRONGTYPE`; on a string that is not an integer it fails with `value is not an integer or out of range`.

## Writing conditionally

`SET ... NX` writes only when the key is missing; `XX` only when it exists. In Redis 8.4 two more conditions compare the current value: `IFEQ` writes only if the value equals the one you give, `IFNE` only if it differs. A conditional write that did not happen returns `(nil)`:

```text
> SET token abc
OK
> SET token new IFEQ wrong
(nil)
> SET token new IFEQ abc
OK
> GET token
"new"
```

The matching conditional delete is `DELEX key IFEQ value` (8.4): it removes the key only if the value matches, and returns `1` or `0`:

```text
> DELEX token IFEQ wrong
(integer) 0
> DELEX token IFEQ new
(integer) 1
> EXISTS token
(integer) 0
```

`SETNX` (set if not exists) and `GETSET` (set and return the old value) are old commands. `SET ... NX` and `SET ... GET` replace them.

## Finding keys: `SCAN`

`KEYS pattern` returns every key that matches, in one command. On a big database that stalls the server. `SCAN` returns a few keys and a cursor to continue from; you call it until the cursor is `0`:

```text
> SCAN 0 COUNT 3
1) "12"
2) 1) "p"
   2) "y"
   3) "q"
```

The first element is the next cursor (`"12"`), the second is a batch of keys; your cursor and keys will differ. Repeat with the cursor you got until it is `"0"`. From the command line, `redis-cli --scan --pattern 'user:*'` does the loop for you. Patterns use `*` (any characters), `?` (one character) and `[ab]` (one of the listed characters).

## Beginner mistakes

- ❌ `GET` then `SET` to change a counter → ✅ `INCR`/`INCRBY`.
- ❌ `KEYS *` in application code → ✅ `SCAN`, or better, do not search: keep an index (a set) of the keys you need.
- ❌ Treating `MSETNX` as "write the missing ones" → ✅ it writes all keys or none.
- ❌ Using `SETNX` and a separate `EXPIRE` for a lock → ✅ one command: `SET key value NX EX seconds`.
- ❌ Storing huge values (megabytes) in one key → ✅ keep values small; large ones block the server while they are copied.

## Related materials

- Next level: [advanced theory](advanced.en.md).
- [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md) for objects and collections.

## Sources

- [Redis strings](https://redis.io/docs/latest/develop/data-types/strings/)
- [`SET`](https://redis.io/docs/latest/commands/set/), [`MSETEX`](https://redis.io/docs/latest/commands/msetex/), [`DELEX`](https://redis.io/docs/latest/commands/delex/), [`SCAN`](https://redis.io/docs/latest/commands/scan/)
