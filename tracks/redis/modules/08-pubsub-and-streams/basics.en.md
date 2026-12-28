---
title: "Pub/Sub and streams: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, xadd, xread, consumer-groups, xack]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Pub/Sub and streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md) · **Time:** ~2 h


## What this module is about

The lists from [module 03](../03-hashes-lists-and-sets/basics.en.md) suit simple queues but do not broadcast one message to many and do not remember who read what. The module shows two Redis tools for messaging: Pub/Sub for instant broadcasting without memory and streams for an event log with consumer groups. By the end of the module the reader can:

- publish and subscribe to channels, including by pattern;
- explain why Pub/Sub can lose messages;
- write to a stream and read it from any position;
- read a stream with a consumer group and acknowledge processing.

## The model: a radio and a mailbox with a log

**Pub/Sub** (publish/subscribe) is a radio broadcast: listeners tuned in at the moment of transmission hear it and latecomers do not. A **stream** is a log with numbered entries: entries are stored and can be read from any position and repeatedly. A **consumer group** is several workers that share the entries of a stream so that each entry goes to one of them; Redis remembers what was delivered and what was acknowledged. For comparison with brokers — [Kafka](../../../kafka/overview.en.md) and [RabbitMQ](../../../rabbitmq/overview.en.md).

```mermaid
flowchart LR
  P[publisher] -->|"PUBLISH news"| CH((channel))
  CH --> S1[subscriber 1]
  CH --> S2[subscriber 2]
  PR[producer] -->|"XADD jobs"| ST[(stream jobs)]
  ST -->|"XREADGROUP"| G[group workers]
  G --> A[alice]
  G --> B[bob]
  A -->|"XACK"| ST
```

## Why this matters

An application often has to tell one process about something that happened in another: "an order arrived", "the cache is stale", "process this image". Redis does this in two ways with different guarantees. Pub/Sub is fast and simple but stores nothing. Streams store messages and let you process them reliably. The main goal of this level is to understand the difference and not reach for Pub/Sub where a queue is needed.

## Pub/Sub: broadcast without memory

One client subscribes to a **channel**, another publishes to it. You do not create a channel: it exists as long as it has subscribers.

```text
# client 1
> SUBSCRIBE news
1) "subscribe"
2) "news"
3) (integer) 1

# client 2
> PUBLISH news "hello"
(integer) 1
> PUBLISH nobody "x"
(integer) 0
```

`PUBLISH` returns the **number of deliveries** (usually the number of clients that received the message). For a channel without subscribers it is 0: the message is simply gone, and that is not an error. Client 1 receives the message as a push:

```text
1) "message"
2) "news"
3) "hello"
```

Three properties define everything else:

- **No history.** A subscriber that arrives later does not see past messages. A new subscriber's first reply is just the `subscribe` confirmation, nothing more.
- **No acknowledgements.** Redis does not know whether the receiver processed the message and does not retry delivery.
- **No storage.** Messages are not written to memory, RDB or AOF ([module 06](../06-persistence/overview.en.md)); a client that is not connected at send time loses them.

A subscribed client is busy reading push messages. Regular commands are unavailable to it:

```text
> SUBSCRIBE c1
> GET k
(error) ERR Can't execute 'get': only (P|S)SUBSCRIBE / (P|S)UNSUBSCRIBE / PING / QUIT / RESET are allowed in this context
```

So publishing and subscribing use **different connections**.

## Pattern subscriptions

`PSUBSCRIBE` takes a pattern with `*`, `?` and `[...]`, like `KEYS`. The message arrives with the pattern and the actual channel.

```text
> PSUBSCRIBE news.*
> PUBLISH news.sport "goal"
(integer) 1
```

In redis-py the message type and pattern are explicit:

```python
import redis
r = redis.Redis(decode_responses=True)
p = r.pubsub()
p.subscribe("news"); p.psubscribe("news.*")
r.publish("news", "hello")
r.publish("news.sport", "goal")
while (m := p.get_message(timeout=0.2)):
    print(m)
```

```text
{'type': 'subscribe', 'pattern': None, 'channel': 'news', 'data': 1}
{'type': 'psubscribe', 'pattern': None, 'channel': 'news.*', 'data': 2}
{'type': 'message', 'pattern': None, 'channel': 'news', 'data': 'hello'}
{'type': 'pmessage', 'pattern': 'news.*', 'channel': 'news.sport', 'data': 'goal'}
```

If a client is subscribed both to a channel and to a matching pattern, one message arrives twice: as `message` and as `pmessage`.

To find out who is listening, use `PUBSUB`: `PUBSUB CHANNELS` (active channels), `PUBSUB NUMSUB news` (subscribers of a channel), `PUBSUB NUMPAT` (number of patterns).

## Streams: an event log

A **stream** is a log key to whose end entries are appended. An entry is a set of field-value pairs with a unique ID.

```text
> XADD orders * item apple qty 2
"1796793634734-0"
> XADD orders * item pear qty 1
"1796793634901-0"
> XLEN orders
(integer) 2
```

`*` means "generate the ID yourself". An ID consists of **Unix-time milliseconds and a sequence number** within that millisecond: `1796793634734-0`. IDs grow strictly monotonically. You can set your own, but it must be greater than the last one:

```text
> XADD orders 1-0 item old
(error) ERR The ID specified in XADD is equal or smaller than the target stream top item
```

The IDs in the examples come from a real run; yours will differ. Unlike Pub/Sub, an entry stays in the stream after being read: the reader does not "take" it.

You read a range with `XRANGE` (from the smaller ID to the larger), where `-` is the smallest and `+` the largest:

```text
> XRANGE orders - + COUNT 1
1) 1) "1796793634734-0"
   2) 1) "item"
      2) "apple"
      3) "qty"
      4) "2"
> XRANGE orders (1796793634734-0 +
1) 1) "1796793634901-0"
   2) 1) "item"
      2) "pear"
      3) "qty"
      4) "1"
```

A parenthesis `(` before an ID makes the bound exclusive, which is handy for paging. `XREVRANGE` reads in reverse order (`XREVRANGE orders + - COUNT 1` is the last entry).

## Reading new entries and blocking

`XREAD` reads entries **after** a given ID from one or more streams.

```text
> XREAD COUNT 2 STREAMS orders 0
1) 1) "orders"
   2) 1) 1) "1796793634734-0"
         2) 1) "item"
            2) "apple"
            ...
> XREAD STREAMS orders 1796793634901-0
(nil)
```

ID `0` means "from the very beginning". If there are no new entries the reply is `(nil)`. With `BLOCK` the command waits for an entry to appear:

```text
> XREAD BLOCK 5000 STREAMS orders $
```

`$` means "only what arrives after this moment". `BLOCK 0` waits forever. A typical reader loop takes the last received ID and passes it to the next `XREAD`, so it neither loses nor repeats entries.

Unlike Pub/Sub, a stream can be read **again** and from **any position**: a reader that crashed continues from the last ID it remembered after it returns.

## Consumer groups

A plain `XREAD` gives the same entries to all readers. A queue needs something else: each entry is processed by **one** worker out of several. That is what a **consumer group** is for.

```text
> XADD jobs 1-0 task a
> XADD jobs 2-0 task b
> XADD jobs 3-0 task c
> XADD jobs 4-0 task d
> XGROUP CREATE jobs workers 0
OK
```

`XGROUP CREATE stream group id` creates a group; `0` means "start from the beginning of the stream", `$` means "only new entries". To create a group for a stream that does not exist yet, add `MKSTREAM`; otherwise you get an error. Creating a group with an existing name gives `BUSYGROUP`.

Consumers in a group are created on their first read. `XREADGROUP` with ID `>` asks for entries the group **has not yet delivered to anyone**:

```text
> XREADGROUP GROUP workers alice COUNT 2 STREAMS jobs >
1) 1) "jobs"
   2) 1) 1) "1-0"
         2) 1) "task"
            2) "a"
      2) 1) "2-0"
         2) 1) "task"
            2) "b"
> XREADGROUP GROUP workers bob COUNT 1 STREAMS jobs >
1) 1) "jobs"
   2) 1) 1) "3-0"
         2) 1) "task"
            2) "c"
```

Alice got two entries, Bob the next one; no entry went to two consumers. This is how work is divided.

## Acknowledgement and stuck messages

A delivered entry **is not considered processed** until the consumer acknowledges it. Until then it sits in the group's **pending entries list** (PEL).

```text
> XPENDING jobs workers
1) (integer) 3
2) "1-0"
3) "3-0"
4) 1) 1) "alice"
      2) "2"
   2) 1) "bob"
      2) "1"
```

The short `XPENDING` reply is the number of pending entries (3), the smallest and largest IDs, and per-consumer counts. The detailed form shows each entry:

```text
> XPENDING jobs workers - + 10
1) 1) "1-0"
   2) "alice"
   3) (integer) 1117
   4) (integer) 1
```

The fields are: ID, consumer, **idle time** in milliseconds since the last delivery, and the **delivery count**. `XACK` acknowledges an entry:

```text
> XACK jobs workers 1-0
(integer) 1
> XACK jobs workers 1-0 99-0
(integer) 0
```

`XACK` returns the number of entries actually acknowledged: an already acknowledged or nonexistent entry does not count.

If a consumer crashed without acknowledging an entry, it stays in the PEL. You can read your own pending entries by passing ID `0` instead of `>`:

```text
> XREADGROUP GROUP workers alice STREAMS jobs 0
```

This is the main loop of reliable processing: `XREADGROUP ... >` → process → `XACK`. What to do with entries nobody acknowledged is covered at the [advanced level](advanced.en.md#recovery-after-a-failure).

## Which to choose

| You need | Use |
|---|---|
| Notify everyone listening now; loss is acceptable | Pub/Sub |
| A simple job queue without groups and acknowledgements | a list + `LMOVE` ([module 03](../03-hashes-lists-and-sets/overview.en.md)) |
| A queue with acknowledgement, retries and several workers | a stream + a consumer group |
| An event log read by many independent consumers and re-read | a stream |

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| tell all running nodes "drop the cache" | Pub/Sub | a stream (history is not needed) |
| a task queue that must not be lost | a stream with a consumer group and `XACK` | Pub/Sub (no storage) |
| an event log with re-reading | a stream | Pub/Sub |
| millions of messages per second, days of storage, many independent readers | [Kafka](../../../kafka/overview.en.md) | a Redis stream (limited by memory) |
| routing, priorities, complex delivery | [RabbitMQ](../../../rabbitmq/overview.en.md) | a Redis stream |

Comparison with analogues: Redis Pub/Sub is the lightest way to broadcast but without guarantees. A Redis stream is comparable to a queue with acknowledgements but lives in memory and has neither the routing of [RabbitMQ](../../../rabbitmq/overview.en.md) nor the storage scale of [Kafka](../../../kafka/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Publish a message to a channel nobody subscribes to. What does `PUBLISH` return and where does the message end up?
2. Create a stream with entries `1-0` and `2-0`, a group `g` with id `0`, read both entries with the reader alice and acknowledge `1-0`. How many entries remain in `XPENDING`?
3. After that run `XREADGROUP GROUP g bob STREAMS q >`. What does bob get and what is `XLEN`?

<details>
<summary>Answers</summary>

1. `PUBLISH` returns `0` (nobody received it) and the message is stored nowhere: Pub/Sub does not store messages.
2. One: `2-0` remains in alice's pending list until it is acknowledged (`XPENDING q g` showed `1`).
3. Nothing (an empty reply): both entries were already delivered to alice and `>` means "not yet delivered". `XLEN` stays 2: an acknowledgement does not delete an entry from the stream, `XTRIM` does.

</details>

## Common beginner mistakes

- ❌ Using Pub/Sub for jobs that must not be lost → ✅ a stream with a group and `XACK`.
- ❌ Treating a `PUBLISH` reply of 0 as an error → ✅ 0 means "nobody was listening".
- ❌ Publishing and subscribing on one connection → ✅ a subscribed client accepts only subscription commands.
- ❌ Forgetting `XACK` → ✅ entries pile up in the PEL and are reprocessed after a failure.
- ❌ Reading with `XREAD` without remembering the ID → ✅ pass the last received ID.
- ❌ Letting a stream grow without trimming → ✅ limit its length (see the [advanced level](advanced.en.md#limiting-stream-length)).

## Summary

- Pub/Sub sends a message to all subscribers connected now; there is no history, acknowledgement or storage.
- A stream is a log of entries with ids `time-sequence`; `XADD` appends and `XRANGE` and `XREAD` read from any position.
- `XREAD BLOCK` waits for new entries; `$` means "only new ones".
- A consumer group shares entries among workers; `XREADGROUP ... >` delivers new ones and `XACK` acknowledges processing.
- Unacknowledged entries are visible in `XPENDING`; an entry is removed from a stream only by `XTRIM` or `XDEL`.

**Next:** how Redis copies data to other servers and switches over when the primary fails — in [module 09](../09-replication-and-sentinel/basics.en.md).

## Related materials

- Back: [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md). Next: [advanced theory](advanced.en.md).
- Analogues: queues in [Kafka](../../../kafka/overview.en.md) and [RabbitMQ](../../../rabbitmq/overview.en.md).

## Sources

- [Pub/Sub](https://redis.io/docs/latest/develop/pubsub/)
- [Redis Streams](https://redis.io/docs/latest/develop/data-types/streams/)
- [`PUBLISH`](https://redis.io/docs/latest/commands/publish/), [`XADD`](https://redis.io/docs/latest/commands/xadd/), [`XREADGROUP`](https://redis.io/docs/latest/commands/xreadgroup/), [`XACK`](https://redis.io/docs/latest/commands/xack/)
