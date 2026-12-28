---
title: "Strings and keys"
lang: en
track: redis
kind: module
doc: overview
slug: 02-strings-and-keys
part: 1
levels: [1, 2, 3, 4]
tags: [redis, string, counter, scan, key-design, conditional-write]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Strings and keys

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A Redis string is a binary-safe sequence of bytes up to 512 MB: text, a number, JSON or a serialized object. String commands read and write it whole or in parts, count with `INCR`, write several keys in one call and update conditionally (`NX`, `XX`, and in Redis 8.4 `IFEQ`). Keys themselves have to be designed and iterated with care: `SCAN` walks them in batches instead of blocking the server like `KEYS`.

## Key ideas

- `MSET`/`MGET` read and write many keys in one round trip; `MSETEX` (8.4) also gives them a shared expiration.
- `INCR`, `INCRBY` and `INCRBYFLOAT` are atomic counters; integers are 64-bit signed.
- `SET ... NX` and `SET ... IFEQ` (8.4) are compare-and-set building blocks; `DELEX ... IFEQ` is the matching conditional delete.
- `GETRANGE`, `SETRANGE`, `APPEND` and `STRLEN` treat a string as a byte buffer; `LCS` finds the longest common subsequence of two strings.
- `SCAN` iterates the keyspace by cursor: small batches, no blocking, but it may return a key more than once and its batches can be empty.
- Key names are part of the design: a clear `entity:id:field` scheme and a TTL strategy matter more than the commands.

## Minimal example

```text
> SET token abc
OK
> SET token new IFEQ abc
OK
> GET token
"new"
> DELEX token IFEQ new
(integer) 1
```

## When to use and when not

- ✅ Cached pages and API responses, tokens and sessions, counters, flags, idempotency keys, short locks.
- ❌ An object with many fields that you update separately: use a hash (module 03).
- ❌ Large values that are read in pieces by many clients: they block the single thread while being copied and sent.

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | string commands, counters, conditional writes, finding keys |
| [2. Advanced](advanced.en.md) | how `SCAN` behaves, counter and idempotency patterns, key design |
| [3. Expert](expert.en.md) | command reference with versions, limits, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn redis 02 level 5` |
| 6. Tests | not generated yet — `/learn redis 02 level 6` |

## Related materials

- Prerequisites: [01 · Redis basics](../01-redis-basics/overview.en.md).
- Next: [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md).
- Later: [05 · Caching](../05-caching/overview.en.md); [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md).
