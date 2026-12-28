---
title: "Pub/Sub and streams: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, xautoclaim, redis-py, keyspace-notifications, sharded-pubsub, maxlen]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Pub/Sub and streams: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~2.5 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) and redis-py 8.2.0.

## Pub/Sub in redis-py

A `pubsub()` object holds its own connection. You can read messages manually (`get_message`) or hand processing to a background thread.

```python
import redis, time

r = redis.Redis(decode_responses=True)
got = []
p = r.pubsub(ignore_subscribe_messages=True)
p.subscribe(**{"alerts": lambda m: got.append(m["data"])})
t = p.run_in_thread(sleep_time=0.05)
time.sleep(0.2)
for i in range(3):
    r.publish("alerts", f"msg-{i}")
time.sleep(0.3)
t.stop()
print("pubsub got:", got)
```

```text
pubsub got: ['msg-0', 'msg-1', 'msg-2']
```

`ignore_subscribe_messages=True` removes the service messages about subscribing. The pause after `subscribe` is needed because subscription is asynchronous: a message published before the subscription is confirmed is lost.

What to remember about a subscriber:

- If it reads slower than messages are published, Redis accumulates them in the client's **output buffer**. For Pub/Sub the default limit is `pubsub 33554432 8388608 60`: a hard limit of 32 MB, or more than 8 MB for over 60 seconds, and the server **disconnects** the client.
- A lost connection means lost messages. After reconnecting you must subscribe again, and what was missed cannot be recovered.
- Publishing does not depend on subscribers and is not slowed by them until a buffer overflows.

## Keyspace notifications

Redis can publish events about keys by itself, through the same Pub/Sub. It is off by default; you enable it with the `notify-keyspace-events` parameter, whose value is a set of letters: `K` (channels `__keyspace@<db>__:<key>`), `E` (channels `__keyevent@<db>__:<event>`), `A` (all event classes) and individual classes (`x` — expiration, `g` — generic commands like `DEL`, `$` — strings, and so on).

```python
r.config_set("notify-keyspace-events", "KEA")
k = r.pubsub(); k.psubscribe("__keyevent@0__:*"); time.sleep(0.2)
r.set("user:1", "a"); r.expire("user:1", 1); r.hset("h", "f", 1); r.lpush("l", 1); r.delete("l")
time.sleep(2.2)
while (m := k.get_message(timeout=0.3)):
    print(m["channel"], m["data"])
```

```text
__keyevent@0__:* 1
__keyevent@0__:set user:1
__keyevent@0__:expire user:1
__keyevent@0__:hset h
__keyevent@0__:lpush l
__keyevent@0__:del l
__keyevent@0__:expired user:1
```

The first line is the subscription confirmation; after that the channel carries the event name and the data is the key name. The `expired` event arrives when Redis **actually deletes** the expired key (by active expiration or on access), not at the exact moment the TTL runs out: [module 02](../02-strings-and-keys/overview.en.md) explains how expiration works. To listen only to expirations, `Ex` is enough:

```python
r.config_set("notify-keyspace-events", "Ex")
```

Notifications are ordinary Pub/Sub, so they carry no guarantees: a disconnected subscriber misses events. Enabling `KEA` on a busy server adds noticeable load, so enable only the classes you need.

## Sharded Pub/Sub

In Cluster an ordinary `PUBLISH` is broadcast to all nodes, which scales poorly. **Sharded Pub/Sub** (`SPUBLISH`, `SSUBSCRIBE`) ties a channel to a hash slot, like a key: the message travels only within the shard that owns the slot.

```text
> SSUBSCRIBE orders
1) "ssubscribe"
2) "orders"
3) (integer) 1
> SPUBLISH orders "o1"
(integer) 1
> PUBSUB SHARDCHANNELS
1) "orders"
> PUBSUB SHARDNUMSUB orders
1) "orders"
2) (integer) 1
```

On a single server it works the same as the ordinary one, but in Cluster the slot restrictions apply to it too (details in [module 10](../10-cluster/overview.en.md)). Sharded and ordinary channels are separate spaces: `SPUBLISH` does not reach `SUBSCRIBE` subscribers and vice versa.

## Streams as a queue in redis-py

A typical loop of a reliable consumer:

```python
STREAM, GROUP = "jobs", "workers"
for i in range(1, 6):
    r.xadd(STREAM, {"n": i})
r.xgroup_create(STREAM, GROUP, id="0")

batch = r.xreadgroup(GROUP, "A", {STREAM: ">"}, count=3)[0][1]
print("A read:", [f["n"] for _, f in batch])
r.xack(STREAM, GROUP, batch[0][0])
print("pending after A:", r.xpending(STREAM, GROUP)["pending"])
```

```text
A read: ['1', '2', '3']
pending after A: 2
```

`xreadgroup` returns a list per stream: `[[name, [(id, {field: value}), ...]]]`, so `[0][1]` is the entries of the first stream. Worker A acknowledged only the first entry and "crashed": entries 2 and 3 stay in the PEL. A blocking read with a timeout:

```python
import threading
def producer():
    time.sleep(0.3); r.xadd(STREAM, {"n": 6})
threading.Thread(target=producer).start()
res = r.xreadgroup(GROUP, "B", {STREAM: ">"}, count=1, block=2000)
print("blocking got:", res[0][1][0][1])
res = r.xreadgroup(GROUP, "B", {STREAM: ">"}, count=1, block=200)
print("timeout result:", res)
```

```text
blocking got: {'n': '6'}
timeout result: []
```

When `block` runs out, redis-py returns an empty list. A worker loop usually looks like this: read with `block`, process each entry, acknowledge, and on an exception **do not** acknowledge — the entry stays in the PEL for reprocessing.

## Recovery after a failure

The entries of a crashed consumer hang in the PEL. Another consumer can take them with `XAUTOCLAIM`: it hands over entries that have been idle longer than a given time.

```python
batch_b = r.xreadgroup(GROUP, "B", {STREAM: ">"}, count=10)[0][1]
print("B read:", [f["n"] for _, f in batch_b])
r.xack(STREAM, GROUP, *[i for i, _ in batch_b])
print("pending after B:", r.xpending(STREAM, GROUP)["pending"])

time.sleep(0.3)
nxt, claimed, deleted = r.xautoclaim(STREAM, GROUP, "B", min_idle_time=200, start_id="0")
print("claimed:", [f["n"] for _, f in claimed], "next:", nxt, "deleted:", deleted)
r.xack(STREAM, GROUP, *[i for i, _ in claimed])
print("pending final:", r.xpending(STREAM, GROUP)["pending"])
print("lag:", r.xinfo_groups(STREAM)[0]["lag"], "consumers:", [c["name"] for c in r.xinfo_consumers(STREAM, GROUP)])
```

```text
B read: ['4', '5']
pending after B: 2
claimed: ['2', '3'] next: 0-0 deleted: []
pending final: 0
lag: 0 consumers: ['A', 'B']
```

`XAUTOCLAIM` returns three values: a **cursor** for the next call (`0-0` — the whole PEL was scanned), the claimed entries, and the IDs of those already deleted from the stream. With `min_idle_time` you set a threshold: it must not be shorter than the processing time, or you will take an entry from a worker that is merely still working.

Each delivery increments the **delivery counter**, visible in the detailed `XPENDING` (the last field). It helps catch a "poison" message on which consumers crash again and again: once the counter passes a threshold, you move the entry to a separate "dead letter" stream and acknowledge it in the main one.

```text
> XPENDING jobs workers - + 10
1) 1) "2-0"
   2) "carol"
   3) (integer) 368
   4) (integer) 3
```

`XCLAIM` is the older variant with an explicit ID list; `XAUTOCLAIM` (6.2) replaced the "find and hand over" loop with one command.

## Limiting stream length

A stream does not shrink by itself. There are two trimming strategies: by entry count (`MAXLEN`) and by age (`MINID`). It runs on append or as a separate command.

```text
> XADD orders MAXLEN 3 * item kiwi qty 1
> XADD orders MAXLEN ~ 1000 * item lime qty 1
> XTRIM orders MAXLEN 2
(integer) 2
> XTRIM orders MINID 1700000000001
(integer) 0
```

`~` before the threshold lets Redis trim **inexactly**: it removes only whole internal nodes, but this is far cheaper (internals are in the [expert level](expert.en.md)). `=` demands exactness. `LIMIT` caps how many entries to remove at once with `~`. Trimming ignores consumer groups: it may delete entries a group has not yet read or acknowledged. If that is unacceptable, use `ACKED` (see the [expert level](expert.en.md#reference)).

## Choosing: list, Pub/Sub or stream

| | List (`LMOVE`) | Pub/Sub | Stream + group |
|---|---|---|---|
| Stores messages | yes, until taken | no | yes, until trimmed |
| Acknowledgement | manual (`LREM`) | none | `XACK` |
| Several reader groups | no | yes, all at once | yes |
| Re-read history | no | no | yes |
| Failure recovery | manual | none | `XAUTOCLAIM` |
| Simplicity | high | high | medium |

## Best practices

- For jobs that must not be lost, use streams with groups, not Pub/Sub and not a bare `XREAD`.
- Acknowledge entries **after** successful processing, and make the handler idempotent: on redelivery an entry is processed again.
- Limit stream length: `MAXLEN ~` is cheap and precise enough.
- Run a "janitor" process that periodically calls `XAUTOCLAIM` and sends entries with a high delivery count to a separate stream.
- Name consumers stably (by node name) so that after a restart they find their pending entries.
- For cache invalidation signals ([module 05](../05-caching/overview.en.md)) Pub/Sub is enough if clients have a fallback TTL.

## Common mistakes

- ❌ `XAUTOCLAIM` with a zero idle threshold → ✅ a threshold above the usual processing time.
- ❌ One consumer name shared by several processes → ✅ a unique name per process.
- ❌ Expecting `XTRIM` to spare unacknowledged entries → ✅ it does not tell them apart.
- ❌ Enabling `notify-keyspace-events KEA` "just in case" → ✅ only the classes you need.
- ❌ Reading the PEL with `>` → ✅ `>` delivers only new entries; read your own pending ones with `0`.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [02 · Strings and keys](../02-strings-and-keys/overview.en.md) (key expiration); [05 · Caching](../05-caching/overview.en.md); [10 · Cluster](../10-cluster/overview.en.md).
- Analogues: [Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md).

## Sources

- [Pub/Sub](https://redis.io/docs/latest/develop/pubsub/), [Keyspace notifications](https://redis.io/docs/latest/develop/pubsub/keyspace-notifications/)
- [Redis Streams](https://redis.io/docs/latest/develop/data-types/streams/)
- [`XAUTOCLAIM`](https://redis.io/docs/latest/commands/xautoclaim/), [`XTRIM`](https://redis.io/docs/latest/commands/xtrim/), [`SPUBLISH`](https://redis.io/docs/latest/commands/spublish/)
- [redis-py: Pub/Sub and streams](https://redis.readthedocs.io/en/stable/)
