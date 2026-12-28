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
updated: 2026-12-28
---

# Hashes, lists and sets: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [02 · Strings and keys](../02-strings-and-keys/overview.en.md) · **Time:** ~1.5 h

## What this module is about

Strings from [module 02](../02-strings-and-keys/basics.en.md) store one value. A customer's cart, a job queue and a list of unique visitors are arranged in a more complex way: they have fields, an order or uniqueness of elements. The module introduces three structures that solve these tasks on the server side. By the end of the module the reader can:

- store an object in a hash and change its fields separately;
- build a queue and a stack on a list;
- store unique elements in a set and perform intersection and difference operations over them;
- choose a structure for a task.

## The model: three kinds of containers

A **hash** is a dictionary "field → value" under one key: like a product card with columns. A **list** is a sequence with fast work at the ends: like a queue at a till. A **set** is a collection of unique elements without order: like a guest list where everyone is written once. In all three cases the server itself changes the structure so changing one field or adding an element is atomic and does not require reading the whole object.

```mermaid
flowchart LR
  H["hash cart:7: sku1=3, sku2=1"] -->|HINCRBY| H
  L["list jobs: a, b, c"] -->|"RPUSH / LPOP"| L
  S["set visitors: u1, u2"] -->|"SADD (no duplicates)"| S
```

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

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a cart: product → quantity | a hash, `HINCRBY` | a JSON string: every change rewrites the object |
| a job queue, the last N events | a list (`RPUSH` + `LPOP`, `LTRIM`) | a set: there is no order |
| unique visitors, tags, a membership check | a set | a list: duplicates and a slow check |
| a whole object that rarely changes | a string with a serialized value | a hash: an extra structure |
| a reliable queue with acknowledgements | a stream ([module 08](../08-pubsub-and-streams/basics.en.md)) | a list: a lost job cannot be returned |

Comparison with analogues: A Redis hash resembles a table row in [PostgreSQL](../../../postgresql/overview.en.md) but without a schema and joins; a list and a set resemble the collections `list` and `set` in [Python](../../../python/overview.en.md) only shared by all processes. For queues with delivery guarantees there are specialized brokers: [RabbitMQ](../../../rabbitmq/overview.en.md) and [Kafka](../../../kafka/overview.en.md).

## Try it yourself

1. Create a cart `HSET cart:7 sku1 2 sku2 1` and then `HINCRBY cart:7 sku1 1`. What does `HINCRBY` return and how many fields are in the cart?
2. Run `RPUSH jobs a b c` and then `LPOP jobs`. What is left in the list?
3. Add `u1` to the set `visitors:today` twice. What does each `SADD` return and what is `SCARD`?

<details>
<summary>Answers</summary>

1. `HINCRBY` returns `3` (the new value of the field) and the cart has 2 fields (`HLEN` is 2).
2. `LPOP` returns `a` and `b` and `c` remain in the list: `RPUSH` + `LPOP` is a "first in, first out" queue.
3. The first `SADD` returns `1`, the second `0` (the element was already there) and `SCARD` is `1`: a set does not keep duplicates.

</details>

## Beginner mistakes

- ❌ Reading `HGETALL`, changing the object in code, writing it back → ✅ `HSET` or `HINCRBY` on the fields.
- ❌ Expecting `HSET` to return the number of written fields → ✅ it returns the number of new ones.
- ❌ Using a list as a random-access array → ✅ lists are for the ends; use a hash or a sorted set.
- ❌ `SMEMBERS` or `HGETALL` on a big collection in a hot path → ✅ `SSCAN`/`HSCAN` or a smaller structure.
- ❌ Calling a command of the wrong family: `HGET` on a string answers `WRONGTYPE Operation against a key holding the wrong kind of value`.

## Summary

- A hash stores an object with fields and `HSET` or `HINCRBY` change them separately.
- A list is a sequence: `RPUSH` + `LPOP` give a queue and `LPUSH` + `LPOP` a stack; access by index is slow in the middle.
- A set stores unique elements; `SINTER`, `SUNION` and `SDIFF` are executed on the server.
- `HGETALL` and `SMEMBERS` on big collections are replaced by `HSCAN` and `SSCAN`.
- A type is chosen by the operation performed most often.

**Next:** when an order by a score and not by insertion is needed (a leaderboard, a schedule) sorted sets are taken — [module 04](../04-sorted-sets/basics.en.md).

## Related materials

- Previous: [02 · Strings and keys](../02-strings-and-keys/overview.en.md). Next: [advanced theory](advanced.en.md).
- [04 · Sorted sets](../04-sorted-sets/overview.en.md); [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md).

## Sources

- [Redis hashes](https://redis.io/docs/latest/develop/data-types/hashes/)
- [Redis lists](https://redis.io/docs/latest/develop/data-types/lists/)
- [Redis sets](https://redis.io/docs/latest/develop/data-types/sets/)
