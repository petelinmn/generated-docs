---
title: "Pub/Sub and streams"
lang: en
track: redis
kind: module
doc: overview
slug: 08-pubsub-and-streams
part: 2
levels: [1, 2, 3, 4]
tags: [redis, pubsub, streams, consumer-groups, message-queue, keyspace-notifications, xadd, xreadgroup]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Pub/Sub and streams

🌐 [Русский](overview.ru.md) · **English**

## In brief

Redis offers two ways to pass messages between processes. **Pub/Sub** is instant broadcast with no memory: `PUBLISH` sends a message to everyone subscribed right now and forgets it. A late subscriber or a crashed receiver never sees it. **Streams** are a log that is kept: `XADD` appends an entry with an ID, readers take entries from any position, and **consumer groups** split entries among workers and make sure each one is processed and acknowledged. Pub/Sub suits notifications and cache invalidation; streams suit job queues and event pipelines.

## Key ideas

- **Pub/Sub stores nothing** ("fire and forget"): `PUBLISH` returns the number of deliveries, and 0 is a normal answer; there is no redelivery.
- You subscribe to a channel (`SUBSCRIBE`) or a pattern (`PSUBSCRIBE news.*`); a subscribed client can run only subscription commands and `PING`.
- A **stream** is an ordered log of field-value entries with IDs of the form `milliseconds-sequence`; `XADD` appends, `XRANGE` reads a range, `XREAD` waits for new entries.
- A **consumer group** hands each entry to exactly one consumer of the group (`XREADGROUP ... >`) and keeps a pending entries list (PEL); `XACK` removes an entry from it.
- `XAUTOCLAIM` takes over the stuck entries of a crashed consumer; the delivery counter helps filter out "poison" messages.
- A stream grows until you trim it (`MAXLEN`, `MINID`); in Redis 8.2+ `XACKDEL`/`XDELEX` control deletion with groups in mind.
- Keyspace notifications (`notify-keyspace-events`) are Pub/Sub too: no delivery guarantees either.

## Minimal example

```text
> SUBSCRIBE news            (in the first client)
> PUBLISH news "hello"      (in the second)
(integer) 1
> XADD jobs * task resize
"1796793634734-0"
> XGROUP CREATE jobs workers 0
OK
> XREADGROUP GROUP workers alice COUNT 1 STREAMS jobs >
1) 1) "jobs"
   2) 1) 1) "1796793634734-0"
         2) 1) "task"
            2) "resize"
> XACK jobs workers 1796793634734-0
(integer) 1
```

## When to use it and when not to

- ✅ Pub/Sub — messages whose loss is tolerable: "real-time" notifications, a "cache is stale" signal, online chat rooms.
- ✅ Streams — a job queue with acknowledgement, an event log that can be re-read, several independent reader groups on one log.
- ✅ A list with `LMOVE` ([module 03](../03-hashes-lists-and-sets/overview.en.md)) — a simple queue without groups.
- ❌ Pub/Sub for jobs that must not be lost: a crashed receiver loses everything that arrived during the downtime.
- ❌ Streams as multi-year storage or as a Kafka replacement at huge volumes: memory is bounded and there are no partitions (comparison in the [expert level](expert.en.md)).

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | `PUBLISH`/`SUBSCRIBE`/`PSUBSCRIBE`, `XADD`/`XRANGE`/`XREAD`, groups, `XACK`, `XPENDING` |
| [2. Advanced](advanced.en.md) | a worker loop in redis-py, recovery after a failure, trimming, keyspace notifications, sharded Pub/Sub |
| [3. Expert](expert.en.md) | command reference, `XACKDEL`/`XDELEX`/`XNACK`, `IDMP` idempotency, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn redis 08 level 5` |
| 6. Tests | not created yet — `/learn redis 08 level 6` |

## Related materials

- Prerequisites: [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md) (a queue on lists); [05 · Caching](../05-caching/overview.en.md) (invalidation via Pub/Sub); [06 · Persistence](../06-persistence/overview.en.md) (streams persist, Pub/Sub does not).
- Next: [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [10 · Cluster](../10-cluster/overview.en.md) (sharded Pub/Sub).
- Elsewhere: [Kafka](../../../kafka/overview.en.md) and [RabbitMQ](../../../rabbitmq/overview.en.md) — full message brokers.
- [11 · WebSocket and streams (FastAPI)](../../../fastapi/modules/11-websockets-and-streaming/overview.en.md)
