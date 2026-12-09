---
title: "Hashes, lists and sets: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, queue]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Hashes, lists and sets: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Strings and keys](../02-strings-and-keys/overview.en.md) · **Time:** ~1.5 h

## Why it matters

A string holds one value. Real data has structure: a user has fields, a job queue has an order, a post has tags. Redis offers a type for each shape, and its commands change the structure in place and atomically. You do not read a whole object, change it in your code and write it back; you say "increment this field" or "add this member" and Redis does it in one step.

## Hashes

A hash maps field names to string values and lives under one key. `HSET` writes one or more fields and returns how many fields were **new**, not how many were written:

```text
> HSET user:1 name Alice age 30 city Paris
(integer) 3
> HSET user:1 age 31 email a@x.io
(integer) 1
> HGET user:1 name
"Alice"
> HMGET user:1 name zip age
1) "Alice"
2) (nil)
3) "31"
> HGETALL user:1
1) "name"
2) "Alice"
3) "age"
4) "31"
5) "city"
6) "Paris"
7) "email"
8) "a@x.io"
```

The second `HSET` changed `age` and added `email`, so it returned 1. A missing field shows as `(nil)`. `HGETALL` returns field and value alternately (in RESP3 clients it arrives as a map).

Other everyday commands:

```text
> HLEN user:1
(integer) 4
> HEXISTS user:1 city
(integer) 1
> HDEL user:1 city zip
(integer) 1
> HINCRBY user:1 age 1
(integer) 32
> HINCRBYFLOAT user:1 score 1.5
"1.5"
> HSETNX user:1 name Bob
(integer) 0
> HSETNX user:1 zip 75001
(integer) 1
> HSTRLEN user:1 email
(integer) 6
```

`HDEL` returns the number of fields actually removed, `HINCRBY` creates a missing field from 0, and `HSETNX` writes a field only if it does not exist. `HKEYS` and `HVALS` return only the field names or only the values.

## Lists

A list keeps elements in insertion order. `LPUSH` adds to the head (left), `RPUSH` to the tail (right); both return the new length. `LRANGE` reads a range with inclusive indexes, and `-1` means the last element:

```text
> RPUSH q a b c
(integer) 3
> LPUSH q z
(integer) 4
> LRANGE q 0 -1
1) "z"
2) "a"
3) "b"
4) "c"
> LLEN q
(integer) 4
> LINDEX q 1
"a"
> LINDEX q -1
"c"
> LINDEX q 99
(nil)
```

`LPOP` and `RPOP` remove and return an element from the head or tail; with a count they return several. On a missing key they return `(nil)`:

```text
> LPOP q
"z"
> RPOP q 2
1) "c"
2) "b"
> LPOP nolist
(nil)
```

A list used with `RPUSH` + `LPOP` is a **queue** (first in, first out); with `LPUSH` + `LPOP` it is a **stack**.

`LRANGE` outside the list is not an error, it is an empty result, while `LSET` on a missing index is an error:

```text
> RPUSH l 1 2 3 4 5 6
(integer) 6
> LRANGE l 1 3
1) "2"
2) "3"
3) "4"
> LRANGE l 10 20
(empty array)
> LSET l 0 one
OK
> LSET l 99 x
(error) ERR index out of range
```

Access by index (`LINDEX`, `LSET`, `LINSERT`) walks from an end, so it is fast near the ends and slow in the middle of a long list. Lists are for working at the ends.

## Sets

A set holds unique members without order. `SADD` returns how many members were new:

```text
> SADD tags redis cache db
(integer) 3
> SADD tags redis fast
(integer) 1
> SCARD tags
(integer) 4
> SISMEMBER tags redis
(integer) 1
> SMISMEMBER tags redis nope cache
1) (integer) 1
2) (integer) 0
3) (integer) 1
> SREM tags db nothere
(integer) 1
```

`SCARD` is the size, `SISMEMBER` checks one member and `SMISMEMBER` several at once. `SMEMBERS` returns every member; on a big set use `SSCAN` instead, as `HGETALL` and `SMEMBERS` block the server for the whole copy.

Set algebra runs on the server:

```text
> SADD a 1 2 3 4
(integer) 4
> SADD b 3 4 5
(integer) 3
> SINTER a b
1) "3"
2) "4"
> SUNION a b
1) "1"
2) "2"
3) "3"
4) "4"
5) "5"
> SDIFF a b
1) "1"
2) "2"
> SDIFF b a
1) "5"
```

The order of members in a reply is not defined: do not rely on it.

## Which type to choose

| You need | Use |
|---|---|
| An object with fields you update separately | hash |
| A queue, a stack, the last N events | list |
| Unique items, membership tests, intersections | set |
| Items ordered by a score | sorted set (module 04) |
| One opaque value | string ([module 02](../02-strings-and-keys/overview.en.md)) |

## Beginner mistakes

- ❌ Reading `HGETALL`, changing the object in code, writing it back → ✅ `HSET` or `HINCRBY` on the fields.
- ❌ Expecting `HSET` to return the number of written fields → ✅ it returns the number of new ones.
- ❌ Using a list as a random-access array → ✅ lists are for the ends; use a hash or a sorted set.
- ❌ `SMEMBERS` or `HGETALL` on a big collection in a hot path → ✅ `SSCAN`/`HSCAN` or a smaller structure.
- ❌ Calling a command of the wrong family: `HGET` on a string answers `WRONGTYPE Operation against a key holding the wrong kind of value`.

## Related materials

- Previous: [02 · Strings and keys](../02-strings-and-keys/overview.en.md). Next: [advanced theory](advanced.en.md).
- [04 · Sorted sets](../04-sorted-sets/overview.en.md); [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md).

## Sources

- [Redis hashes](https://redis.io/docs/latest/develop/data-types/hashes/)
- [Redis lists](https://redis.io/docs/latest/develop/data-types/lists/)
- [Redis sets](https://redis.io/docs/latest/develop/data-types/sets/)
