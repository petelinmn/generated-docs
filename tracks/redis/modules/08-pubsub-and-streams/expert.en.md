---
title: "Pub/Sub and streams: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, xackdel, xdelex, xnack, idmp, consumer-groups, pel, internals]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Pub/Sub and streams: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) unless stated otherwise. Command versions come from `COMMAND DOCS` and the documentation.

## Reference

### Pub/Sub

| Command | What it does |
|---|---|
| `SUBSCRIBE channel...` / `UNSUBSCRIBE [channel...]` | subscribe to channels; with no arguments `UNSUBSCRIBE` drops all |
| `PSUBSCRIBE pattern...` / `PUNSUBSCRIBE` | subscribe by pattern (`*`, `?`, `[...]`) |
| `PUBLISH channel message` | broadcast; the reply is the number of deliveries (a client subscribed to both a channel and a matching pattern counts twice) |
| `SSUBSCRIBE` / `SUNSUBSCRIBE` / `SPUBLISH` | sharded Pub/Sub: the channel is tied to a slot; the push type is `smessage` |
| `PUBSUB CHANNELS [pattern]` | active channels (with at least one subscriber) |
| `PUBSUB NUMSUB [channel...]` | number of subscribers per channel (patterns not counted) |
| `PUBSUB NUMPAT` | number of unique subscription patterns |
| `PUBSUB SHARDCHANNELS`, `PUBSUB SHARDNUMSUB` | the same for sharded channels |

Push message types: `subscribe`/`psubscribe`/`ssubscribe` (confirmation), `message` (channel), `pmessage` (pattern), `smessage` (sharded channel), `unsubscribe` and the like. In subscribed mode a RESP2 client may run only `(P|S)SUBSCRIBE`, `(P|S)UNSUBSCRIBE`, `PING`, `QUIT` and `RESET`.

### Core stream commands

| Command | What it does |
|---|---|
| `XADD key [NOMKSTREAM] [KEEPREF\|DELREF\|ACKED] [IDMPAUTO pid\|IDMP pid iid] [MAXLEN\|MINID [=\|~] threshold [LIMIT n]] *\|id field value...` | append an entry; `NOMKSTREAM` does not create the stream |
| `XLEN key` | number of entries |
| `XRANGE key start end [COUNT n]`, `XREVRANGE` | a range (`-`, `+`, `(` — exclusive bound) |
| `XREAD [COUNT n] [BLOCK ms] STREAMS key... id...` | read after an ID; `$` — only new; `+` — the last entry |
| `XDEL key id...` | delete entries (references in the PEL stay) |
| `XTRIM key MAXLEN\|MINID [=\|~] threshold [LIMIT n] [KEEPREF\|DELREF\|ACKED]` | trim |
| `XSETID key last-id [ENTRIESADDED n] [MAXDELETEDID id]` | internal: replication |
| `XINFO STREAM key [FULL [COUNT n]]`, `XINFO GROUPS`, `XINFO CONSUMERS` | metadata |

Redis 8.10 added `MAXCOUNT` and `MAXSIZE` to `XREAD` and `XREADGROUP` (limits on reply size), per `COMMAND DOCS`.

### Consumer groups

| Command | What it does |
|---|---|
| `XGROUP CREATE key group id\|$ [MKSTREAM] [ENTRIESREAD n]` | create a group; `BUSYGROUP` if it exists |
| `XGROUP CREATECONSUMER key group consumer` | create a consumer explicitly |
| `XGROUP DELCONSUMER key group consumer` | delete a consumer **together with its pending entries**; the reply is how many there were |
| `XGROUP DESTROY key group` | delete a group |
| `XGROUP SETID key group id\|$` | move the group's position (entries are delivered again) |
| `XREADGROUP GROUP g c [COUNT n] [BLOCK ms] [CLAIM min-idle] [NOACK] STREAMS key... id...` | `>` — new entries, `0` or another id — your own pending ones |
| `XACK key group id...` | acknowledge; the reply is the number acknowledged |
| `XPENDING key group [[IDLE ms] start end n [consumer]]` | list pending entries |
| `XCLAIM key group consumer min-idle id... [IDLE\|TIME\|RETRYCOUNT\|FORCE\|JUSTID\|LASTID]` | hand over entries |
| `XAUTOCLAIM key group consumer min-idle start [COUNT n] [JUSTID]` | hand over idle entries; the reply: cursor, entries, deleted ids |

### New deletion-control commands (8.2+)

`XACKDEL key group [KEEPREF|DELREF|ACKED] IDS n id...` (since 8.2.0) combines `XACK` and deletion, and `XDELEX key [KEEPREF|DELREF|ACKED] IDS n id...` (8.2.0) deletes without acknowledging. The mode:

| Mode | What it does |
|---|---|
| `KEEPREF` (default) | deletes the entry from the stream, keeps references in all groups' PELs |
| `DELREF` | deletes the entry and all references to it in all groups' PELs |
| `ACKED` | deletes only entries that were read **and acknowledged by all** groups |

The reply is one number per ID: `1` — deleted, `-1` — no such entry, `2` — not deleted because references remain (`ACKED` mode). `XADD ... ACKED` and `XTRIM ... ACKED` apply the same policy to trimming.

```text
> XGROUP CREATE jobs g1 0
> XGROUP CREATE jobs g2 0
> XREADGROUP GROUP g1 alice STREAMS jobs >      (both entries 1-0 and 2-0)
> XREADGROUP GROUP g2 bob STREAMS jobs >        (both)
> XACKDEL jobs g1 ACKED IDS 2 1-0 2-0
1) (integer) 2
2) (integer) 2
> XLEN jobs
(integer) 2
> XACKDEL jobs g2 ACKED IDS 2 1-0 2-0
1) (integer) 1
2) (integer) 1
> XLEN jobs
(integer) 0
```

g1 acknowledged but g2 has not yet — the entries remain (code `2`); once g2 acknowledges too, they are deleted (`1`). This is a safe way to clean a stream with several groups. `XACKDEL ... ACKED IDS 1 99-0` for a nonexistent entry replies `-1`.

### `XNACK` and giving an entry back (8.8+)

`XNACK key group SILENT|FAIL|FATAL IDS n id... [RETRYCOUNT n] [FORCE]` (since 8.8.0) **returns** entries to the group's PEL without acknowledging them and without an owner, so they can be delivered at once without waiting for idle time. The mode decides the fate of the delivery counter: `SILENT` decrements it by 1 (undoing the delivery, for example when a consumer shuts down), `FAIL` leaves it as is (this consumer failed), `FATAL` sets it to the maximum (the entry is hopeless). `RETRYCOUNT` and `FORCE` are internal arguments that consumers usually do not need.

```text
> XREADGROUP GROUP g alice COUNT 2 STREAMS jobs >
> XNACK jobs g SILENT IDS 1 1-0
(integer) 1
> XPENDING jobs g - + 10
1) 1) "1-0"
   2) ""
   3) (integer) -1
   4) (integer) 0
2) 1) "2-0"
   2) "alice"
   3) (integer) 748
   4) (integer) 1
```

Entry `1-0` now has no owner (empty name), idle time `-1`, and the delivery counter rolled back to 0.

### `CLAIM` in `XREADGROUP` (8.4+)

`XREADGROUP ... CLAIM min-idle` (since 8.4.0) returns both new entries and pending entries idle longer than the threshold in one call, so a separate `XAUTOCLAIM` "janitor" is not needed. Two numbers are added to each entry: idle time and delivery count.

```text
> XREADGROUP GROUP g bob CLAIM 0 STREAMS jobs >
1) 1) "jobs"
   2) 1) 1) "1-0"
         2) 1) "task"
            2) "a"
         3) (integer) 1796793690609
         4) (integer) 0
      2) 1) "2-0"
         2) 1) "task"
            2) "b"
         3) (integer) 1121
         4) (integer) 1
```

For an entry after `XNACK` the last delivery time is zeroed, so the idle time is huge; it is delivered with any threshold.

### Idempotent production `IDMP` (8.6+)

The network loses acknowledgements, and a producer retries `XADD` — the entry is duplicated. Since 8.6.0 `XADD` can **avoid duplicates**: the producer supplies its own ID `pid` and an operation ID `iid`; a retry with the same values returns the ID of the original entry.

```text
> XADD jobs IDMP producer1 req-1 * task a
"1796793691723-0"
> XADD jobs IDMP producer1 req-1 * task a
"1796793691723-0"
> XADD jobs IDMPAUTO p1 * task c
"1796793823163-0"
> XADD jobs IDMPAUTO p1 * task d
"1796793823531-0"
> XADD jobs IDMPAUTO p2 * task c
"1796793823906-0"
> XADD jobs IDMPAUTO p1 * task c
"1796793823163-0"
```

`IDMP pid iid` compares the `pid`+`iid` pair; `IDMPAUTO pid` derives the `iid` from the entry content (in the run, a repeat of the same fields from the same `pid` returned the earlier ID, while another `pid` or different content created a new entry). It works only with `*` in place of an ID. `XCFGSET key [IDMP-DURATION s] [IDMP-MAXSIZE n]` (8.6.0) configures the deduplication memory: how many seconds to remember an `iid` (1–86400, default 100) and how many recent `iid`s to keep per producer (1–10000, default 100). `XCFGSET` **clears** the accumulated `iid` history. The counters are visible in `XINFO STREAM`: `iids-added`, `iids-duplicates`, `pids-tracked`.

### Configuration parameters

| Parameter | Default | Meaning |
|---|---|---|
| `notify-keyspace-events` | empty (off) | classes of key events |
| `client-output-buffer-limit pubsub` | `33554432 8388608 60` | hard limit, soft limit and seconds for a Pub/Sub client |
| `stream-node-max-entries` | `100` | entries per internal stream node |
| `stream-node-max-bytes` | `4096` | bytes per internal node |

## Internals

**Pub/Sub.** The server keeps a dictionary "channel → list of subscribed clients" and a separate list of patterns. `PUBLISH` walks the channel's subscribers and matches the channel against every pattern, so the cost grows with the number of patterns; the message is copied into each receiver's output buffer. Nothing is stored, and so replication passes `PUBLISH` along as an ordinary command: the replica broadcasts the message to its own subscribers.

A **stream** is a **radix tree** (rax) whose leaves hold compact `listpack` nodes with entries ([module 03](../03-hashes-lists-and-sets/overview.en.md) shows listpack). The tree key is the entry ID. Field names shared by entries in a node are compressed: common field names are stored once. Node size is set by `stream-node-max-entries` and `stream-node-max-bytes`. So adding an entry costs O(1) (O(N) when trimming), and reading a range costs O(N) in the number of entries returned.

**Trimming.** With `~` Redis removes only **whole** nodes: if the threshold falls inside a node, the node stays, and the stream may end up longer than the threshold by part of a node. With `=` it has to rewrite the node, which is more expensive.

A **group** stores: the ID of the last delivered entry (`last-delivered-id`), a shared **PEL** (a rax: ID → consumer, delivery time, counter) and, per consumer, its own PEL. `XACK` removes the entry from both. The `lag` field in `XINFO GROUPS` is the number of entries the group has not yet received; Redis computes it from `entries-added` and `entries-read`, so it can be unavailable after entries are deleted from the middle of the stream.

**Blocking.** Blocking `XREAD`/`XREADGROUP` do not occupy the processing thread: the client is put on a per-key waiting list, and `XADD` wakes it (`XADD` pays for this, O(N) in the number of waiting clients).

## Gotchas

### 1. `PUBLISH` without subscribers returns 0 and loses the message

```text
> PUBLISH nobody "x"
(integer) 0
```

This is not an error. A late subscriber gets only the subscription confirmation (in the run: `late: {'type': 'subscribe', ...}`, then `None`); there are no past messages.

### 2. Subscribing to a channel and to a matching pattern doubles the message

A client subscribed to both `news.sport` and `news.*` receives a single `PUBLISH news.sport` twice, and `PUBLISH` replies 2: it counts deliveries, not clients.

```text
recv count: 2
message news.sport goal
pmessage news.sport goal
```

### 3. `XDEL` leaves the entry in the PEL

A deleted entry stays in the group's PEL, and reading history shows its ID with an empty body:

```text
> XDEL s 1-0
(integer) 1
> XREADGROUP GROUP g c STREAMS s 0
1) 1) "s"
   2) 1) 1) "1-0"
         2) (nil)
      2) 1) "2-0"
         2) 1) "a"
            2) "2"
```

Such a "dangling" reference must be acknowledged (`XACK`), or the consumer processes emptiness. `XAUTOCLAIM` returns such IDs as the third element of its reply. To avoid dangling references, delete with `XACKDEL`/`XDELEX` using `DELREF` or `ACKED`.

### 4. `XTRIM` does not know about groups

Trimming by `MAXLEN` deletes entries a group has not yet read. The remedy is `ACKED` mode or monitoring the backlog through `lag`.

### 5. Reading history increments the delivery counter

`XREADGROUP ... 0` returns your own pending entries and **increments** their counter (in the run `2-0` became `2`). Frequent re-reads of "your own" history inflate the counter just as real failures do.

### 6. `NOACK` disables reliability

```text
> XREADGROUP GROUP workers alice NOACK STREAMS jobs >
```

Entries are delivered but do not enter the PEL: after a failure they cannot be recovered. Suitable only for streams where loss is acceptable.

### 7. `XGROUP SETID` delivers entries again

```text
> XGROUP SETID jobs workers 0
OK
> XREADGROUP GROUP workers erin COUNT 1 STREAMS jobs >
1) 1) "jobs"
   2) 1) 1) "1-0"
```

Entry `1-0`, long since processed, is delivered again. Move a group's position deliberately.

### 8. An ID cannot be lower than the last one, even if the entry was deleted

```text
> XADD s 0-0 a 1
(error) ERR The ID specified in XADD must be greater than 0-0
> XADD s 5-0 a 1
"5-0"
> XDEL s 5-0
(integer) 1
> XADD s 3-0 a 1
(error) ERR The ID specified in XADD is equal or smaller than the target stream top item
```

The stream remembers the last generated ID (`last-generated-id` in `XINFO STREAM`), so an empty stream does not "roll back".

### 8a. A group's `lag` can be `nil`

If an entry the group has not yet received is deleted from the stream, Redis cannot compute the backlog exactly:

```text
> XDEL s 2-0
> XINFO GROUPS s
...
   11) "lag"
   12) (nil)
```

Do not build algorithms on `lag` in streams where entries are deleted from the middle.

### 9. A subscribed RESP2 client cannot run commands

```text
> SUBSCRIBE c1
> GET k
(error) ERR Can't execute 'get': only (P|S)SUBSCRIBE / (P|S)UNSUBSCRIBE / PING / QUIT / RESET are allowed in this context
```

In this mode the reply to `PING` is a `pong` array, not a simple string.

### 10. Ordinary and sharded Pub/Sub do not intersect

In the run `PUBLISH c` and `SPUBLISH c` each returned 1, but the `SUBSCRIBE c` subscriber received only `x`, and the `SSUBSCRIBE c` one only `y` (type `smessage`).

## Trade-offs and alternatives

| | Pub/Sub | Redis stream | Kafka | RabbitMQ |
|---|---|---|---|---|
| Storage | none | in memory, bounded | disk, unbounded | queue until acknowledged |
| Acknowledgement | none | `XACK`, PEL | group offsets | `ack` |
| Scaling | one node (sharding is separate) | one key — one node | partitions | clusters, queue sharding |
| Ordering | yes | yes | within a partition | within a queue |
| Fits | signals | light queues and logs | large data streams | complex routing |

A Redis stream is a compromise between a list and a broker: it stores and acknowledges, but lives in memory on one node. For large volumes with long retention take [Kafka](../../../kafka/overview.en.md); for complex routing and priorities, [RabbitMQ](../../../rabbitmq/overview.en.md).

## Interview questions

<details><summary>1. How does Pub/Sub differ from a stream?</summary>

Pub/Sub broadcasts messages to the clients subscribed at send time and stores nothing: no history, acknowledgements or redelivery. A stream stores entries, can be read from any position, and supports consumer groups with acknowledgement.

</details>

<details><summary>2. What does a `PUBLISH` reply of 0 mean?</summary>

There were no subscribers on the channel, and the message is lost. It is not an error.

</details>

<details><summary>3. What is a stream entry ID?</summary>

A pair "Unix-time milliseconds — sequence number", for example `1796793634734-0`. It strictly increases; a new entry cannot have an ID lower than or equal to the last one.

</details>

<details><summary>4. How does a consumer group divide work?</summary>

`XREADGROUP ... >` hands each new entry to exactly one consumer of the group, and the group stores the position of the last delivered entry. Different groups read the stream independently of each other.

</details>

<details><summary>5. What is the PEL and why is it needed?</summary>

The list of entries delivered to consumers and not yet acknowledged. It lets you find and reprocess the entries of a crashed consumer; `XACK` removes an entry from it.

</details>

<details><summary>6. How do you recover the entries of a crashed consumer?</summary>

`XAUTOCLAIM` (or `XCLAIM`) hands entries idle longer than a threshold to another consumer; in 8.4+ `XREADGROUP ... CLAIM` does the same. The delivery counter helps filter out "poison" entries.

</details>

<details><summary>7. Does a stream guarantee "exactly once" delivery?</summary>

No: if a failure happens after processing but before `XACK`, the entry is delivered again, i.e. "at least once". The handler must be idempotent. For deduplication on the producer side there is `IDMP` since 8.6.

</details>

<details><summary>8. What is the difference between `MAXLEN =` and `MAXLEN ~`?</summary>

`=` trims exactly; `~` trims approximately: it removes only whole internal nodes and is therefore cheaper, but the stream may end up slightly longer than the threshold.

</details>

<details><summary>9. What does `XACKDEL ... ACKED` do and why is it better than `XACK` plus `XDEL`?</summary>

It acknowledges the entry and deletes it only if **all** groups have read and acknowledged it. Reply `2` means "acknowledged, but still needed by other groups". This prevents losing unacknowledged entries and dangling references in the PEL.

</details>

<details><summary>10. What happens on `XDEL` of an entry that is in the PEL?</summary>

The entry disappears from the stream, but the PEL reference stays; reading history returns it with an empty body. The reference must be acknowledged with `XACK` (or deleted using `DELREF`).

</details>

<details><summary>11. Why can a subscriber be disconnected by the server?</summary>

It cannot keep up, and its output buffer exceeds `client-output-buffer-limit pubsub` (by default a hard limit of 32 MB, or more than 8 MB for over 60 seconds). Redis protects itself from memory growth.

</details>

<details><summary>12. What is sharded Pub/Sub for?</summary>

In Cluster an ordinary `PUBLISH` is broadcast to all nodes. `SPUBLISH`/`SSUBSCRIBE` tie a channel to a slot, and the message stays within the shard, which scales better.

</details>

<details><summary>13. Do `expired` events arrive at exactly the moment the TTL runs out?</summary>

No: the event is published when Redis actually deletes the key (during active expiration or on access), not by the TTL timer.

</details>

## Cheat sheet

```text
Pub/Sub:  SUBSCRIBE ch | PSUBSCRIBE pat | PUBLISH ch msg | PUBSUB CHANNELS|NUMSUB|NUMPAT
Sharded:  SSUBSCRIBE | SPUBLISH | PUBSUB SHARDCHANNELS|SHARDNUMSUB
Stream:   XADD k [MAXLEN ~ n] * f v | XRANGE k - + | XREAD [BLOCK ms] STREAMS k $|id | XTRIM | XDEL
Group:    XGROUP CREATE k g 0|$ [MKSTREAM] | XREADGROUP GROUP g c [BLOCK ms] STREAMS k > | XACK
Recovery: XPENDING k g - + n | XAUTOCLAIM k g c min-idle 0 | XNACK (8.8) | XREADGROUP ... CLAIM (8.4)
Cleanup:  XACKDEL k g ACKED IDS n id... | XDELEX k ACKED IDS n id... (8.2)
Idempotent: XADD k IDMP pid iid * ... | IDMPAUTO pid (8.6) | XCFGSET k IDMP-DURATION s IDMP-MAXSIZE n
```

## Related materials

- Back: [advanced theory](advanced.en.md). Next: [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md).
- [10 · Cluster](../10-cluster/overview.en.md); [15 · Internals](../15-internals/overview.en.md); [Kafka](../../../kafka/overview.en.md); [RabbitMQ](../../../rabbitmq/overview.en.md).

## Sources

- [Redis Streams](https://redis.io/docs/latest/develop/data-types/streams/), [Pub/Sub](https://redis.io/docs/latest/develop/pubsub/)
- [`XACKDEL`](https://redis.io/docs/latest/commands/xackdel/), [`XDELEX`](https://redis.io/docs/latest/commands/xdelex/), [`XNACK`](https://redis.io/docs/latest/commands/xnack/), [`XCFGSET`](https://redis.io/docs/latest/commands/xcfgset/), [`XADD`](https://redis.io/docs/latest/commands/xadd/)
- [Keyspace notifications](https://redis.io/docs/latest/develop/pubsub/keyspace-notifications/)
- `COMMAND DOCS` output and runs on Redis 8.12.2
