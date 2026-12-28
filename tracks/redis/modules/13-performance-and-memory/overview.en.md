---
title: "Performance and memory"
lang: en
track: redis
kind: module
doc: overview
slug: 13-performance-and-memory
part: 3
levels: [1, 2, 3, 4]
tags: [redis, performance, memory, pipelining, eviction, maxmemory, slowlog, latency, big-keys, encodings]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Performance and memory

🌐 [Русский](overview.ru.md) · **English**

## In brief

Redis is fast because it keeps data in memory and executes commands in a single thread; but in practice its speed hits two limits: the **number of network round trips** and the **amount of memory**. The first is fixed by pipelining and by avoiding long commands (`KEYS`, huge keys), the second by compact structures (encodings), an eviction policy (`maxmemory`) and control of key sizes. Diagnostics rely on a few tools: `SLOWLOG`, the latency monitor, `INFO`, `MEMORY USAGE`, `redis-benchmark` and `redis-cli --bigkeys`.

## Key ideas

- One command is one network round trip: 2000 separate `SET`s took 592 ms, while a pipeline of the same commands took 13 ms (46 times faster).
- One slow command blocks everyone: `KEYS *` over 300,000 keys took 30 ms and landed in `SLOWLOG`.
- Memory depends on the **encoding**: small hashes, lists, sets and sorted sets are stored compactly (`listpack`, `intset`), and when thresholds are exceeded they switch to ordinary tables.
- Thousands of small keys cost more than the same data in hashes: 64 bytes per key against 15 bytes per hash field in our measurement.
- When `maxmemory` is reached, Redis either refuses writes (`noeviction`) or evicts keys by a policy (LRU, LFU, random, by TTL).
- Delete large structures with `UNLINK` (in the background), iterate keys with `SCAN`, not `KEYS`.
- Measure: `redis-benchmark`, `SLOWLOG`, `LATENCY`, `INFO commandstats`.

## Minimal example

```python
import redis, time
r = redis.Redis(decode_responses=True)
t = time.perf_counter()
for i in range(2000): r.set(f"k{i}", i)           # 2000 network round trips
t1 = time.perf_counter() - t
t = time.perf_counter(); p = r.pipeline(transaction=False)
for i in range(2000): p.set(f"k{i}", i)
p.execute()                                       # one round trip
t2 = time.perf_counter() - t
print(f"{t1*1000:.0f} ms vs {t2*1000:.0f} ms")
```

```text
592 ms vs 13 ms
```

(absolute numbers depend on the machine and network; the ratio is what matters).

## When to use and when not to

- ✅ Many independent commands in a row: a pipeline.
- ✅ You need to fit a large set of small values in memory: hashes and compact encodings.
- ✅ Redis works as a cache: `maxmemory` and an eviction policy.
- ❌ A pipeline is not a transaction: its commands are not atomic (see [module 07](../07-transactions-and-scripting/overview.en.md)).
- ❌ Do not optimize blindly: measure first (`SLOWLOG`, `INFO`).
- ❌ Do not turn on `MONITOR` on a loaded server for diagnosis: it slows the server down.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | pipelining, `KEYS` versus `SCAN`, `SLOWLOG`, `INFO memory`, `maxmemory` |
| [2. Advanced](advanced.en.md) | encodings and thresholds, memory savings, eviction policies, big keys, `UNLINK`, the latency monitor |
| [3. Expert](expert.en.md) | parameter reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet: `/learn redis 13 level 5` |
| 6. Tests | not created yet: `/learn redis 13 level 6` |

## Related materials

- Prerequisites: [01 · Redis basics](../01-redis-basics/overview.en.md); [02 · Strings and keys](../02-strings-and-keys/overview.en.md); [03 · Hashes, lists, sets](../03-hashes-lists-and-sets/overview.en.md).
- Next: [14 · Security and operations](../14-security-and-operations/overview.en.md); [15 · Internals](../15-internals/overview.en.md).
- Analogues: [caching in system-design](../../../system-design/modules/03-caching/overview.en.md).
Command-line diagnostics (`--bigkeys`, `--memkeys`, `--latency`): [redis-cli](../../tools/redis-cli/overview.en.md).
