---
title: "Redis internals"
lang: en
track: redis
kind: module
doc: overview
slug: 15-internals
part: 3
levels: [1, 2, 3, 4]
tags: [redis, internals, resp, event-loop, expiry, eviction, encodings, io-threads]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Redis internals

🌐 [Русский](overview.ru.md) · **English**

## In brief

Knowing what happens between sending a command and getting the reply explains most of Redis's "oddities": why one slow command stalls everyone, where replies like `$-1` and `%7` come from, why a key disappears by itself and why eviction is "not exact". The module walks through the path of a command: socket → event loop → RESP parsing → execution in the main thread → reply, plus the background mechanisms: key expiry, eviction and I/O threads.

## Key ideas

- Commands run **in a single main thread**; a multiplexer (`epoll` on Linux) serves the network.
- The **RESP** protocol is textual and binary-safe: `+` string, `-` error, `:` integer, `$` bulk, `*` array; RESP3 (`HELLO 3`) adds `%` map, `~` set, `_` null, `,` double.
- A string is stored as `int`, `embstr` or `raw`; the `embstr` boundary depends on the key length (in our measurements key + value ≤ 41 bytes).
- Keys expire in two ways: **lazily** (on access) and **actively** (a periodic cycle, `hz`).
- Eviction at `maxmemory` is **approximate**: the best of `maxmemory-samples` random keys is chosen.
- `io-threads` offloads socket reads and writes but not command execution; the parameter is immutable.
- Client buffer limits protect the server: a client that exceeds them is disconnected.

## Minimal example

```text
> (raw socket) *3\r\n$3\r\nSET\r\n$1\r\nk\r\n$2\r\nhi\r\n*2\r\n$3\r\nGET\r\n$1\r\nk\r\n
+OK
$2
hi
```

## When to use and when not to

- ✅ Debugging: reading traffic, explaining latency, tuning `hz`, `maxmemory-samples`, buffers.
- ✅ Writing a client or a proxy: parsing RESP is enough.
- ❌ Do not rely on internal details (encoding thresholds, the expiry cycle) in application logic: they change between versions.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | the path of a command, RESP, the event loop, string encodings, expiry |
| [2. Advanced](advanced.en.md) | RESP2 and RESP3, protocol errors, I/O threads, client buffers, approximate LRU, `COMMAND` |
| [3. Expert](expert.en.md) | parameter and `INFO` reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn redis 15 level 5` |
| 6. Tests | not created yet — `/learn redis 15 level 6` |

## Related materials

- Prerequisites: [01 · Redis basics](../01-redis-basics/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- Nearby: [14 · Security and operations](../14-security-and-operations/overview.en.md); [05 · Caching](../05-caching/overview.en.md).
- Analogues: [operating systems](../../../operating-systems/overview.en.md), [networks](../../../networks/overview.en.md).
