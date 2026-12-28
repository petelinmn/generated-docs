---
title: "Hashes, lists and sets"
lang: en
track: redis
kind: module
doc: overview
slug: 03-hashes-lists-and-sets
part: 1
levels: [1, 2, 3, 4]
tags: [redis, hash, list, set, queue, data-structures]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Hashes, lists and sets

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Three collection types cover most everyday needs. A **hash** is a map of fields to string values (an object, a profile, a group of counters). A **list** is an ordered sequence you push to and pop from at both ends (a queue, a stack, a short history). A **set** is an unordered collection of unique members with fast membership tests and set algebra (tags, unique visitors, "who follows both"). Each has its own atomic commands, and all of them delete the key when the last element is removed.

## Key ideas

- A hash updates single fields atomically (`HSET`, `HINCRBY`) without reading and rewriting the object; since Redis 7.4 each field can even have its own expiration.
- A list is a queue with `RPUSH` + `LPOP`, a stack with `LPUSH` + `LPOP`, and a capped history with `LPUSH` + `LTRIM`; the `B…` commands block until an element arrives.
- `LMOVE`/`BLMOVE` move an element between lists atomically, the basis of a reliable work queue.
- A set answers "is it a member?" in constant time and computes `SINTER`, `SUNION` and `SDIFF` on the server.
- Small collections are stored compactly (`listpack`, `intset`) and switch to a bigger encoding past configurable limits.
- An empty collection does not exist: the key disappears with its last element, and takes its TTL with it.

## Minimal example

```text
> HSET user:1 name Alice age 30
(integer) 2
> RPUSH queue job1 job2
(integer) 2
> LPOP queue
"job1"
> SADD tags redis cache
(integer) 2
> SISMEMBER tags redis
(integer) 1
```

## When to use and when not

- ✅ Object with separately updated fields (hash); queue or recent-items list (list); tags, unique ids, relations (set).
- ❌ Ranking or ordering by a score: use a sorted set (module 04).
- ❌ A durable queue with acknowledgement and consumer groups: use streams (module 08).
- ❌ One huge collection with millions of elements that you read whole: split it or page with `SCAN` family commands.

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | hashes, lists, sets and their everyday commands |
| [2. Advanced](advanced.en.md) | field expiration, reliable queues, set algebra patterns, choosing a type |
| [3. Expert](expert.en.md) | command reference, encodings and limits, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn redis 03 level 5` |
| 6. Tests | not generated yet — `/learn redis 03 level 6` |

## Related materials

- Prerequisites: [02 · Strings and keys](../02-strings-and-keys/overview.en.md).
- Next: [04 · Sorted sets](../04-sorted-sets/overview.en.md); [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md).
- Analogues: [RabbitMQ queues](../../../rabbitmq/overview.en.md), [PostgreSQL arrays and JSON](../../../postgresql/overview.en.md).
