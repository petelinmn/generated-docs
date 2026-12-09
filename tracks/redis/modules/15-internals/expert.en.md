---
title: "Redis internals: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 15-internals
part: 3
tags: [redis, internals, resp, event-loop, expiry, eviction, io-threads, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Redis internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0.

## Reference

### Parameters (defaults on 8.12.2)

| Parameter | Value | Purpose |
|---|---|---|
| `hz` | `10` | frequency of background tasks |
| `dynamic-hz` | `yes` | `hz` grows with many clients |
| `io-threads` | `1` | I/O threads (immutable) |
| `maxmemory-samples` | `5` | sample size of approximate LRU/LFU |
| `maxmemory-eviction-tenacity` | `10` | eviction effort |
| `active-expire-effort` | `1` | active expiry effort |
| `lazyfree-lazy-expire` | `no` | asynchronous deletion of expired keys |
| `proto-max-bulk-len` | `536870912` | maximum of one bulk |
| `client-query-buffer-limit` | `1073741824` | input buffer limit |
| `client-output-buffer-limit` | `normal 0 0 0 slave 268435456 67108864 60 pubsub 33554432 8388608 60` | output buffer limits |
| `lfu-log-factor`, `lfu-decay-time` | `10`, `1` | LFU parameters |
| `activedefrag` | `no` | background defragmentation |

### Loop and thread fields of `INFO stats`

`eventloop_cycles`, `eventloop_duration_sum`, `eventloop_duration_cmd_sum`, `instantaneous_eventloop_cycles_per_sec`, `instantaneous_eventloop_duration_usec`, `eventloop_cycles_with_clients_processing`, `eventloop_off_cpu_events`, `total_reads_processed`, `total_writes_processed`, `io_threaded_reads_processed`, `io_threaded_writes_processed`, `io_threaded_total_prefetch_batches`, `io_threaded_total_prefetch_entries`. Expiry and eviction fields: `expired_keys`, `expired_keys_active`, `expired_subkeys`, `expired_subkeys_active`, `expired_stale_perc`, `expired_time_cap_reached_count`, `expire_cycle_cpu_milliseconds`, `evicted_keys`, `evicted_clients`, `evicted_scripts`, `slave_expires_tracked_keys`.

### RESP types

| Prefix | RESP | Type |
|---|---|---|
| `+` `-` `:` `$` `*` | 2 and 3 | simple string, error, integer, bulk, array |
| `%` | 3 | map |
| `~` | 3 | set |
| `_` | 3 | null |
| `,` | 3 | double |

> ⚠️ Verify: the RESP3 types `#` (boolean), `(` (big number), `=` (verbatim string), `!` (bulk error), `|` (attributes), `>` (push) are listed from the specification and were not run here.

### Self-describing commands

`COMMAND`, `COMMAND COUNT` (461), `COMMAND INFO`, `COMMAND DOCS`, `COMMAND GETKEYS`, `COMMAND GETKEYSANDFLAGS`, `COMMAND LIST [FILTERBY MODULE|ACLCAT|PATTERN]`. `COMMAND INFO GET` returns the arity (`2`), flags (`readonly`, `fast`), ACL categories and a description of key positions (`begin_search`, `find_keys`).

## Internals

### One thread and a multiplexer

The multiplexer is `epoll` (`multiplexing_api`). The main thread reads ready sockets, runs commands and writes replies. The fields `eventloop_duration_cmd_sum` and `eventloop_duration_sum` let you separate command execution time from the rest of the loop time.

### Encoding and the key

The experiment showed that `embstr` is decided by the sum of the key and value lengths (≤ 41 bytes for short keys), so the same string can be `embstr` under a short key and `raw` under a long one.

### Expiry

The two mechanisms (lazy and active) give a guarantee: after the TTL the key is **not returned** to the client, and memory is freed later. The active cycle is called `hz` times a second and is time-limited; if there are more keys than it can process, `expired_time_cap_reached_count` grows.

> ⚠️ Verify: the details of the active cycle's sampling (the number of keys in the sample and the repeat-pass thresholds) — per the documentation and source code; only the behavior (200,000 keys in ~1.5 s) and the counters were confirmed here.

### Eviction

Approximate LRU: a sample of `maxmemory-samples` keys, the oldest is removed. The recency field has limited precision; the bigger the sample, the closer the result is to exact LRU.

## Gotchas

### 1. The `embstr` size depends on the key

A 40-byte string is `embstr` under the key `k` and `raw` under a 22-character key. Do not rely on "44 bytes".

### 2. `OBJECT REFCOUNT` of an integer

For `100` and `100000` the command returned `1`.

> ⚠️ Verify: in versions with shared small integers the counter was considered "shared"; on 8.12.2 this behavior did not show in the measurement — the reason has not been established.

### 3. The `HELLO` reply eats the start of the output

If you send `HELLO 3` together with commands in one request, the large `%7` map comes first and your replies follow it. The client must parse the stream one reply at a time.

### 4. `*2000000000` gives no error

The server waits for the declared arguments, and the connection hangs without a reply.

### 5. Closing instead of an error

When `client-query-buffer-limit` is exceeded the connection is closed without an `-ERR`; the client sees the end of the stream.

### 6. `io-threads` is immutable

`CONFIG SET io-threads` gives an error; a restart is needed.

### 7. No `io-threads-do-reads`

A parameter from old guides is absent in 8.12.2: `CONFIG GET io-threads-do-reads` is empty.

### 8. `evicted_keys` is cumulative

The counter is not reset between experiments: compare the difference or use `CONFIG RESETSTAT`.

### 9. `maxmemory-samples 1`

Eviction is almost random: in the experiment 337 of the 712 deleted keys were "hot".

### 10. An expired key is already invisible

Even with `hz 1` a key with `PX 100` did not exist for `EXISTS` after 0.3 s: lazy expiry does not depend on `hz`.

### 11. `HGETALL` depends on the protocol

A flat list in RESP2, a map in RESP3; code that parses the reply by hand breaks when the protocol changes.

### 12. `ZSCORE` in RESP2 is a string

`$3\r\n1.5` versus `,1.5` in RESP3.

### 13. `localhost` and IPv6

In scripts on Windows `localhost` may resolve to `::1`; use `127.0.0.1`.

## Trade-offs and alternatives

| Decision | Gain | Cost |
|---|---|---|
| A single execution thread | simplicity, no locks | a long command blocks everyone |
| `io-threads` > 1 | higher network throughput | complexity, does not speed up the commands themselves |
| Approximate LRU | cheap in memory and CPU | not an exact order |
| Active + lazy expiry | fast access, background cleanup | memory is freed with a delay |
| RESP3 | rich types | client code must know the protocol |
| A larger sample | more accurate eviction | more CPU |

## Interview questions

<details><summary>1. Why is Redis fast with a single execution thread?</summary>

Data is in memory, structures are simple, there are no locks or context switches; a multiplexer serves the network. The bottleneck is long commands.
</details>

<details><summary>2. What does `io-threads` do?</summary>

It spreads socket reads and writes over threads, but does not parallelize command execution. Immutable at runtime.
</details>

<details><summary>3. What parts make up the request `SET k hi` in RESP?</summary>

`*3\r\n$3\r\nSET\r\n$1\r\nk\r\n$2\r\nhi\r\n`: an array of three bulks with lengths.
</details>

<details><summary>4. What do `$-1` and `_` mean?</summary>

No value: `$-1` in RESP2, `_` in RESP3.
</details>

<details><summary>5. How do you choose the protocol version?</summary>

`HELLO 2` or `HELLO 3`; an unknown version gives `-NOPROTO`.
</details>

<details><summary>6. How do keys expire?</summary>

Lazily on access and actively by a periodic cycle `hz` times a second.
</details>

<details><summary>7. What does `expired_time_cap_reached_count` show?</summary>

How many times the active cycle stopped because of its time limit: there are too many keys to delete.
</details>

<details><summary>8. Why is eviction called approximate?</summary>

It picks the best of `maxmemory-samples` random keys, not of all of them.
</details>

<details><summary>9. How do the encodings `int`, `embstr` and `raw` differ?</summary>

`int` is an integer; `embstr` is a short string together with the key; `raw` is the rest. The `embstr` boundary depends on the key length.
</details>

<details><summary>10. What happens to a client that exceeds the output buffer limit?</summary>

It is disconnected; `client_output_buffer_limit_disconnections` grows.
</details>

<details><summary>11. How can a client find out which arguments of a command are keys?</summary>

`COMMAND GETKEYS` or `COMMAND INFO` (the description of key positions).
</details>

<details><summary>12. Why does `GET` not return a key after its TTL even though memory has not been freed yet?</summary>

Lazy expiry checks the deadline on access.
</details>

## Cheat sheet

```text
RESP: + - : $ * (RESP3: % ~ _ ,)   HELLO 2|3
INFO stats → eventloop_*, expired_*, evicted_keys, io_threaded_*
hz 10 · maxmemory-samples 5 · active-expire-effort 1 · io-threads 1 (immutable)
COMMAND GETKEYS cmd args · COMMAND INFO cmd · COMMAND COUNT
client-query-buffer-limit · client-output-buffer-limit · proto-max-bulk-len
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [14 · Security and operations](../14-security-and-operations/overview.en.md).

## Sources

- [RESP spec](https://redis.io/docs/latest/develop/reference/protocol-spec/), [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [`INFO`](https://redis.io/docs/latest/commands/info/), [`COMMAND INFO`](https://redis.io/docs/latest/commands/command-info/), [Client handling](https://redis.io/docs/latest/develop/reference/clients/)
