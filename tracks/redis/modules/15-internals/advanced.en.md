---
title: "Redis internals: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 15-internals
part: 3
tags: [redis, internals, resp3, io-threads, client-buffers, lru, expiry, command]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Redis internals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0; the raw socket is the `raw` function from the [basic level](basics.en.md#the-resp-protocol).

## RESP2 and RESP3

The protocol version is chosen with `HELLO`. The same set of commands (`HSET`, `HGETALL`, `GET` of a missing key, `ZADD`, `ZSCORE`):

```text
RESP2:  :1  *2 $1 f $1 1  $-1  :1  $3 1.5
RESP3:  :0  %1 $1 f $1 1  _    :0  ,1.5
```

| Reply | RESP2 | RESP3 |
|---|---|---|
| `HGETALL` | flat array `*2` | map `%1` |
| missing value | `$-1` | `_` |
| `ZSCORE` | string `$3 1.5` | double `,1.5` |
| `SMEMBERS` of an empty set | `*0` | set `~0` |

> The first number in the RESP3 line is `:0` because the field `f` had already been created by the RESP2 run.

`HELLO` with an unknown version answers `-NOPROTO unsupported protocol version`. You can switch back: `HELLO 2`. The redis-py 8.2.0 client uses RESP3 by default; the `protocol=2` parameter returns lists (the examples in this track use it where the reply shape matters).

## Protocol errors

| Request | Reply |
|---|---|
| `*1\r\n$-5\r\n` | `-ERR Protocol error: invalid bulk length` |
| `*1\r\n$abc\r\n` | `-ERR Protocol error: invalid bulk length` |
| `*1\r\n$600000000\r\n` (above `proto-max-bulk-len`) | `-ERR Protocol error: invalid bulk length` |
| `*2000000000\r\n` | no reply: the server waits for 2 billion arguments |
| `*2\r\n$3\r\nGET\r\n$3\r\nk…` (length mismatch) | the reply depends on how many bytes arrive |

The server reads exactly the declared bulk length, so lengths are counted in bytes, not characters (in UTF-8 a character takes up to 4 bytes). The reply to `HELLO 3` is a `%7` map (`server`, `version`, `proto`, `id`, `mode`, `role`, `modules`).

## I/O threads

Command execution stays in one thread; `io-threads` spreads **socket reads and writes** over extra threads. The parameter is immutable and is set at startup:

```text
> CONFIG SET io-threads 4
(error) CONFIG SET failed (possibly related to argument 'io-threads') - can't set immutable config
```

A separate container `redis-server --io-threads 4`, 16 clients with write pipelines:

```text
before load: io_threaded_reads_processed 4, io_threaded_writes_processed 3
after:       io_threaded_reads_processed 8104, io_threaded_writes_processed 8087
             io_threaded_total_prefetch_batches 9227, ..._entries 127987
```

The `io-threads-do-reads` parameter does not exist in 8.12.2 (`CONFIG GET` returned an empty result). In `CLIENT LIST` each client has an `io-thread` field. Threads are worth enabling when the server is bound by network I/O, not by command execution ([module 13](../13-performance-and-memory/advanced.en.md)).

## Client buffers

Each client has an input buffer (`qbuf`) and an output buffer (`obl`, `oll`, `omem`). The limits protect the server:

- `client-query-buffer-limit` (default 1 GB): a client that sends more is disconnected. Experiment: with the limit at `1mb`, a request with a 3 MB bulk closed the connection without a reply (`recv` returned empty bytes), and the counter `client_query_buffer_limit_disconnections` grew to 1.
- `client-output-buffer-limit`: default `normal 0 0 0`, `slave 268435456 67108864 60`, `pubsub 33554432 8388608 60`. Experiment: with `pubsub 100kb 50kb 5` a subscriber that does not read was disconnected, `client_output_buffer_limit_disconnections` = 1.
- `proto-max-bulk-len` (default 536870912): the maximum size of one bulk.

## Eviction: approximate LRU

With `maxmemory` and the `allkeys-lru` policy Redis does not keep an exact recency order. It takes `maxmemory-samples` random keys (default 5) and removes the oldest of them. Experiment: 2000 keys, the first half "hot" (read), the second "cold"; memory was cut and writes began:

| `maxmemory-samples` | "hot" removed | "cold" removed |
|---|---|---|
| 1 | 337 | 375 |
| 5 | 0 | 592 |
| 10 | 0 | 578 |

With `1` the choice is almost random; with `5` and `10` only cold keys were evicted. A bigger sample is more accurate but costs more CPU (see [module 13](../13-performance-and-memory/advanced.en.md)).

## Expiry: what INFO shows

| `INFO stats` field | Meaning |
|---|---|
| `expired_keys` | how many keys expired in total |
| `expired_keys_active` | of them, deleted by the active cycle |
| `expired_stale_perc` | an estimate of the share of expired but not yet deleted keys among those with a TTL |
| `expired_time_cap_reached_count` | how many times the cycle hit its time limit and stopped |
| `expire_cycle_cpu_milliseconds` | total time of the cycle |

In the 200,000-key measurement `expired_time_cap_reached_count` became 14: the cycle could not finish in one pass and continued on the next. Parameters: `hz` (frequency), `active-expire-effort` (default `1`; higher means more active and more costly), `lazyfree-lazy-expire` (default `no`: deleting an expired key is synchronous).

## The embstr threshold

A short string is stored with its key. The experiment showed that the **sum of the key and value lengths** decides the encoding:

| Key length | Max value length for `embstr` | Sum |
|---|---|---|
| 1 | 40 | 41 |
| 10 | 31 | 41 |
| 30 | 11 | 41 |

Anything longer is `raw`.

> ⚠️ Verify: the exact boundary (41 bytes in total) was measured on 8.12.2 for short keys; in older versions the documentation named a 44-byte threshold for the value alone.

## The command table: `COMMAND`

Redis keeps a table of commands, and it can be read:

```text
COMMAND COUNT                                   → 461
COMMAND GETKEYS SET a 1                         → a
COMMAND GETKEYS MSET a 1 b 2                    → a b
COMMAND GETKEYS ZUNIONSTORE d 2 a b             → d a b
COMMAND GETKEYSANDFLAGS LMOVE a b LEFT RIGHT    → a [RW access delete], b [RW insert]
COMMAND INFO GET                                → arity 2, flags readonly/fast, categories @read @string @fast
COMMAND LIST FILTERBY ACLCAT hyperloglog        → pfmerge, pfdebug, pfadd, pfcount, pfselftest
```

`COMMAND GETKEYS` is for clients and proxies to tell which arguments are keys (for the cluster and ACL).

## Best practices

- ✅ Look at `INFO stats` (`eventloop_*`, `expired_*`) before changing `hz` or `io-threads`.
- ✅ When writing a client, count lengths in bytes and use ready-made parsers.
- ✅ Do not rely on the `embstr` threshold in memory estimates: measure `MEMORY USAGE`.
- ❌ Do not set `maxmemory-samples 1` for speed: eviction becomes random.

## Common mistakes

- ❌ Expecting `io-threads` to change without a restart → ✅ the parameter is immutable.
- ❌ Giving millions of keys a TTL at the same moment → ✅ add jitter so the cycle does not hit its limit.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [14 · Security and operations](../14-security-and-operations/overview.en.md); [Networks](../../../networks/overview.en.md).

## Sources

- [RESP spec](https://redis.io/docs/latest/develop/reference/protocol-spec/), [`HELLO`](https://redis.io/docs/latest/commands/hello/)
- [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/), [`COMMAND GETKEYS`](https://redis.io/docs/latest/commands/command-getkeys/)
- [Client handling](https://redis.io/docs/latest/develop/reference/clients/)
