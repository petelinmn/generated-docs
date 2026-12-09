---
title: "Performance and memory: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 13-performance-and-memory
part: 3
tags: [redis, performance, pipelining, slowlog, memory, scan, benchmark]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Performance and memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Redis basics](../01-redis-basics/overview.en.md), [02 · Strings and keys](../02-strings-and-keys/overview.en.md) · **Time:** ~2 h

All outputs were obtained on Redis 8.12.2 (`redis:8`, a container on the same machine) and redis-py 8.2.0.

## Why this matters

Redis answers in fractions of a millisecond, but an application can still be slow: because of hundreds of sequential network calls, because of one heavy command that holds everyone up, or because memory ran out. These three causes are the most common, and each has a simple remedy.

## Pipelining

Every command is a request and a response over the network. If you run 2000 commands in a row, the client waits for a reply 2000 times. A **pipeline** sends commands in a batch and reads the replies in one go:

```python
import redis, time
r = redis.Redis(decode_responses=True)
t = time.perf_counter()
for i in range(2000): r.set(f"k{i}", i)
t1 = time.perf_counter() - t
t = time.perf_counter(); p = r.pipeline(transaction=False)
for i in range(2000): p.set(f"k{i}", i)
p.execute()
t2 = time.perf_counter() - t
print(f"2000 SET: one by one {t1*1000:.0f} ms, pipeline {t2*1000:.0f} ms, ratio {t1/t2:.0f}x")
```

```text
2000 SET: one by one 592 ms, pipeline 13 ms, ratio 46x
```

The same effect is visible in `redis-benchmark` (the built-in load-testing utility), where `-P` sets the number of commands in a pipeline:

```text
$ redis-benchmark -q -n 100000 -t set,get -P 1
SET: 164203.61 requests per second, p50=0.151 msec
GET: 155279.50 requests per second, p50=0.159 msec
$ redis-benchmark -q -n 100000 -t set,get -P 16
SET: 1123595.50 requests per second, p50=0.567 msec
GET: 1724138.00 requests per second, p50=0.359 msec
```

Throughput grew 7–11 times; the latency of a single command is slightly higher (p50 from 0.15 to 0.57 ms) because the reply comes after the whole batch. The numbers were obtained in a container on one machine and depend on the hardware.

`pipeline(transaction=False)` in redis-py simply groups commands. An ordinary `r.pipeline()` also wraps them in `MULTI`/`EXEC` (see [module 07](../07-transactions-and-scripting/advanced.en.md)). If you need only speed, not atomicity, take `transaction=False`. For several values of one type there are also ready multi-key commands: `MGET`, `MSET`.

## Do not block the server: `KEYS` and `SCAN`

Redis executes commands in one thread ([module 01](../01-redis-basics/advanced.en.md#the-single-thread-model)). While a heavy command runs, other clients wait. The classic example is `KEYS`, which walks all keys:

```text
> KEYS *
```

On 300,000 keys it took 30 ms and landed in the slow-command log (see below). Use `SCAN` instead: it returns keys in portions and does not block the server for long ([more](../02-strings-and-keys/advanced.en.md#how-scan-behaves)):

```text
> SCAN 0 COUNT 10
1) "73728"
2) 1) "scan:66911"
   2) "scan:95310"
   ...
```

The first element of the reply is the cursor for the next call (`0` means the end). In a measurement over 100,000 keys, `KEYS` with a pattern took 5.7 ms as one block, while a full `SCAN` traversal with `COUNT 1000` took 52 ms in total, but as many short calls: the server stayed responsive the whole time. `SCAN` is slower in total time but does not freeze the others.

## The slow-command log: `SLOWLOG`

Redis records commands that ran longer than the `slowlog-log-slower-than` threshold (`10000` microseconds, i.e. 10 ms, by default). `slowlog-max-len` entries are kept (128 by default). To see it work, the threshold is temporarily lowered to zero:

```text
> CONFIG SET slowlog-log-slower-than 0
OK
> SLOWLOG RESET
OK
> SET a 1
> KEYS *
> SLOWLOG GET 2
1) 1) (integer) 8                       entry id
   2) (integer) 1796804677              time (Unix)
   3) (integer) 6                       duration, microseconds
   4) 1) "KEYS"
      2) "*"
   5) "172.17.0.1:43206"                 client address
   6) ""                                 client name
2) 1) (integer) 7
   ...
> SLOWLOG LEN
(integer) 4
> CONFIG SET slowlog-log-slower-than 10000
OK
```

After the client name, 8.12.2 has two more numeric fields (omitted in the example).

> ⚠️ Verify: the purpose of these two fields in the `SLOWLOG GET` documentation.

The duration is the time of the command's execution itself, without the network. Do not leave the threshold at `0` on a production server: the log will fill with any commands.

## Memory: what to look at

```text
> INFO memory
used_memory:7345352             bytes taken by data and internal structures
used_memory_human:7.01M
used_memory_rss:37683200        memory as seen by the operating system
used_memory_peak:676326272      the maximum during the uptime
maxmemory:0                     0 means no limit
> MEMORY USAGE mykey
(integer) 133
```

`MEMORY USAGE key` returns the key's size in bytes together with internal overhead: a 100-character string took 133 bytes, and the number `12345` took 21. `used_memory_rss` can greatly exceed `used_memory`: after a peak, memory is not returned to the system at once (in the test the peak was 645 MB, the current value 7 MB). You can ask the server itself: `MEMORY DOCTOR` explains such situations in words.

## Limiting memory

Without `maxmemory` Redis grows until it hits the machine's memory. The `maxmemory` parameter limits the data volume, and `maxmemory-policy` (`noeviction` by default) decides what to do at the limit. With `noeviction`, reads and `DEL` work, and writes are rejected:

```text
OOM command not allowed when used memory > 'maxmemory'.
```

In the measurement with `maxmemory 20mb` the error appeared after 18,053 keys of 1 KB; even writing a small value was rejected, while `DEL` went through. For a cache you usually choose an eviction policy (more in [module 05](../05-caching/advanced.en.md#what-redis-does-when-memory-is-full) and the [advanced level](advanced.en.md#eviction-policies-in-detail)).

## What to choose

| Problem | Remedy |
|---|---|
| Many commands in a row, high network latency | a pipeline, `MGET`/`MSET` |
| You need to iterate keys | `SCAN`, not `KEYS` |
| It is unclear which commands are slow | `SLOWLOG GET` |
| Memory grows | `INFO memory`, `MEMORY USAGE`, `maxmemory` |
| You want to know throughput | `redis-benchmark` |

## Common beginner mistakes

- ❌ A loop of thousands of separate commands → ✅ a pipeline.
- ❌ `KEYS *` on a production server → ✅ `SCAN`.
- ❌ Leaving `slowlog-log-slower-than 0` → ✅ restore the default.
- ❌ Not setting `maxmemory` for a cache → ✅ `maxmemory` and an eviction policy.
- ❌ Reading speed from a single measurement → ✅ repeat measurements and compare ratios.

## Related materials

- Back: [12 · JSON, search and vectors](../12-json-search-and-vectors/overview.en.md). Next: [advanced theory](advanced.en.md).
- [01 · Redis basics](../01-redis-basics/overview.en.md); [05 · Caching](../05-caching/overview.en.md); [07 · Transactions and scripts](../07-transactions-and-scripting/overview.en.md).
- [Caching in system-design](../../../system-design/modules/03-caching/overview.en.md).

## Sources

- [Pipelining](https://redis.io/docs/latest/develop/using-commands/pipelining/), [`SCAN`](https://redis.io/docs/latest/commands/scan/), [`SLOWLOG`](https://redis.io/docs/latest/commands/slowlog-get/)
- [`INFO`](https://redis.io/docs/latest/commands/info/), [`MEMORY USAGE`](https://redis.io/docs/latest/commands/memory-usage/), [Benchmarks](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/benchmarks/)
- [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
