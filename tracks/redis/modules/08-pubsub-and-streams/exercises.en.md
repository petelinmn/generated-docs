---
title: "Exercises: Pub/Sub and streams"
lang: en
track: redis
kind: module
doc: exercises
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, consumer-groups]
status: draft
updated: 2026-12-09
---

# Exercises: Pub/Sub and streams

🌐 [Русский](exercises.ru.md) · **English**

> Run the commands in `redis-cli` in a `redis:8` container (see the [track overview](../../overview.en.md)); exercises 1 and 3 need two `redis-cli` windows. Try on your own first; hints and solutions are under spoilers. Start with `FLUSHALL` on a throwaway instance.

## 1. Channel and pattern

In window 1 subscribe to the channel `news` and the pattern `news.*`. In window 2 publish messages to `news`, `news.sport` and `other`. What did `PUBLISH` return and what did the subscriber receive?

<details><summary>Hint</summary>

`SUBSCRIBE`, `PSUBSCRIBE`, `PUBLISH`. See [pattern subscriptions](basics.en.md#pattern-subscriptions).

</details>

<details><summary>Solution</summary>

```text
# window 1
> SUBSCRIBE news
> PSUBSCRIBE news.*

# window 2
> PUBLISH news "a"
(integer) 1
> PUBLISH news.sport "b"
(integer) 1
> PUBLISH other "c"
(integer) 0
```

`news` arrives as `message`, `news.sport` as `pmessage` (pattern `news.*`), and nobody listens to `other`, so the message vanishes (reply 0).

</details>

## 2. Order log

Add three entries to the stream `orders`, read the last one, then all entries after the second. Try adding an entry with an ID that is too small.

<details><summary>Hint</summary>

`XADD`, `XREVRANGE ... COUNT 1`, `XRANGE` with `(`.

</details>

<details><summary>Solution</summary>

```text
> XADD orders 1-0 item apple
"1-0"
> XADD orders 2-0 item pear
"2-0"
> XADD orders 3-0 item plum
"3-0"
> XREVRANGE orders + - COUNT 1
1) 1) "3-0"
   2) 1) "item"
      2) "plum"
> XRANGE orders (2-0 +
1) 1) "3-0"
   2) 1) "item"
      2) "plum"
> XADD orders 1-5 item old
(error) ERR The ID specified in XADD is equal or smaller than the target stream top item
```

</details>

## 3. A queue with two workers

Create a stream `jobs` with four entries and a group `workers`. Alice reads two entries, Bob one. Acknowledge Alice's first entry and show what remains in the PEL.

<details><summary>Hint</summary>

`XGROUP CREATE ... 0`, `XREADGROUP ... COUNT n STREAMS jobs >`, `XACK`, `XPENDING`.

</details>

<details><summary>Solution</summary>

```text
> XADD jobs 1-0 task a
> XADD jobs 2-0 task b
> XADD jobs 3-0 task c
> XADD jobs 4-0 task d
> XGROUP CREATE jobs workers 0
OK
> XREADGROUP GROUP workers alice COUNT 2 STREAMS jobs >
> XREADGROUP GROUP workers bob COUNT 1 STREAMS jobs >
> XACK jobs workers 1-0
(integer) 1
> XPENDING jobs workers
1) (integer) 2
2) "2-0"
3) "3-0"
4) 1) 1) "alice"
      2) "1"
   2) 1) "bob"
      2) "1"
```

Two pending entries remain: `2-0` with Alice and `3-0` with Bob; `4-0` has not been delivered to anyone yet.

</details>

## 4. Recovery after a failure

Continuing exercise 3: Alice "crashed". Hand her entry to the consumer `carol` once it has been idle for at least a second, and acknowledge it. What does the delivery counter show?

<details><summary>Hint</summary>

Wait a second, then `XAUTOCLAIM jobs workers carol 1000 0`. The counter is the last field of the detailed `XPENDING`. See [recovery after a failure](advanced.en.md#recovery-after-a-failure).

</details>

<details><summary>Solution</summary>

```text
> XAUTOCLAIM jobs workers carol 1000 0 COUNT 10
1) "0-0"
2) 1) 1) "2-0"
      2) 1) "task"
         2) "b"
   2) 1) "3-0"
      2) 1) "task"
         2) "c"
3) (empty array)
> XACK jobs workers 2-0 3-0
(integer) 2
```

`XAUTOCLAIM` handed Carol both idle entries (including Bob's, if he was idle too); cursor `0-0` means the whole PEL was scanned. The delivery counter of each claimed entry grew by 1; once it exceeds a threshold, the entry should go to a "dead letter" stream.

</details>

## 5. A "janitor" in Python

Write a function that claims group entries idle longer than `idle_ms` and returns their count; entries with a delivery count above 3 it moves to the stream `jobs:dead` and acknowledges.

<details><summary>Hint</summary>

`xautoclaim`, then `xpending_range(..., idle=...)` or the detailed `XPENDING` for the delivery count; `xadd` to `jobs:dead`, `xack`.

</details>

<details><summary>Solution</summary>

```python
import redis

def reap(r: redis.Redis, stream: str, group: str, consumer: str, idle_ms: int, max_deliveries: int = 3) -> int:
    nxt, claimed, _deleted = r.xautoclaim(stream, group, consumer, min_idle_time=idle_ms, start_id="0")
    if not claimed:
        return 0
    counts = {p["message_id"]: p["times_delivered"] for p in r.xpending_range(stream, group, "-", "+", len(claimed) + 100)}
    for msg_id, fields in claimed:
        if counts.get(msg_id, 0) > max_deliveries:
            r.xadd(stream + ":dead", fields)  # keep the payload for inspection
            r.xack(stream, group, msg_id)
    return len(claimed)
```

A check on a "poison" entry nobody acknowledges (a call every 120 ms with `idle_ms=100`; columns: iteration, claimed, left in the PEL, length of `jobs:dead`):

```text
0 1 1 0
1 1 1 0
2 1 0 1
3 0 0 1
4 0 0 1
```

On the third call the delivery counter exceeded 3 and the entry went to `jobs:dead`. `idle_ms` must exceed the usual processing time, or you will take an entry from a worker that is still working.

</details>
