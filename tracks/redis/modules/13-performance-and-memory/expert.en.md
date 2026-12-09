---
title: "Performance and memory: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 13-performance-and-memory
part: 3
tags: [redis, performance, memory, encodings, eviction, slowlog, latency, io-threads, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Performance and memory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

All default values and examples were obtained on Redis 8.12.2 (`CONFIG GET`).

## Reference

### Memory and eviction parameters

| Parameter | Default | Purpose |
|---|---|---|
| `maxmemory` | `0` | data limit in bytes (`0` means no limit) |
| `maxmemory-policy` | `noeviction` | policy at the limit; allowed values below |
| `maxmemory-samples` | `5` | sample size for approximate LRU/LFU/LRM |
| `lfu-log-factor` | `10` | how slowly the LFU counter grows |
| `lfu-decay-time` | `1` | LFU counter decay time (minutes) |
| `maxmemory-clients` | `0` | memory limit for all clients (`0` means off) |
| `activedefrag` | `no` | active defragmentation |
| `active-expire-effort` | `1` | effort of background deletion of expired keys |

Allowed values of `maxmemory-policy` (from the server's error message for a wrong value): `volatile-lru`, `volatile-lfu`, `volatile-random`, `volatile-ttl`, `volatile-lrm`, `allkeys-lru`, `allkeys-lfu`, `allkeys-random`, `allkeys-lrm`, `noeviction`.

> ⚠️ Verify: the purpose of `lfu-log-factor`, `lfu-decay-time`, `active-expire-effort` and `maxmemory-clients` is taken from the documentation and was not checked by running; only the defaults are confirmed.

### Freeing memory in the background

| Parameter | Default |
|---|---|
| `lazyfree-lazy-user-del` | `no` |
| `lazyfree-lazy-eviction` | `no` |
| `lazyfree-lazy-expire` | `no` |
| `lazyfree-lazy-server-del` | `no` |
| `replica-lazy-flush` | `no` |

### Encodings and thresholds

| Type | Compact encoding | Ordinary | Threshold (parameter, default) |
|---|---|---|---|
| String | `int`, `embstr` | `raw` | — |
| Hash | `listpack` | `hashtable` | `hash-max-listpack-entries` 512, `hash-max-listpack-value` 64 |
| Set | `intset`, `listpack` | `hashtable` | `set-max-intset-entries` 512, `set-max-listpack-entries` 128 |
| Sorted set | `listpack` | `btree` (in 8.12.2) | `zset-max-listpack-entries` 128 |
| List | `listpack` | `quicklist` | `list-max-listpack-size` -2 |

### Diagnostics

| Tool | What it shows |
|---|---|
| `SLOWLOG GET/LEN/RESET`, `slowlog-log-slower-than` (10000 µs), `slowlog-max-len` (128) | slow commands |
| `LATENCY LATEST/HISTORY/DOCTOR`, `latency-monitor-threshold` (0 means off) | latency events |
| `INFO` (`memory`, `stats`, `commandstats`, `clients`, `keyspace`) | summary counters |
| `MEMORY USAGE/STATS/DOCTOR/PURGE` | memory use |
| `OBJECT ENCODING/FREQ/IDLETIME/HELP` | encoding and accesses |
| `CLIENT LIST/INFO/KILL`, `maxclients` (10000) | clients |
| `redis-cli --bigkeys` | the biggest keys by type |
| `redis-benchmark` | load test |
| `MONITOR` | a stream of all commands (slows the server) |

## Internals

### Threads

Commands are executed in one main thread ([module 01](../01-redis-basics/advanced.en.md#the-single-thread-model)). In 8.12.2 the `io-threads` parameter is `1` by default, and in `CLIENT LIST` each client has an `io-thread` field. The parameter cannot be changed at runtime:

```text
> CONFIG SET io-threads 4
(error) CONFIG SET failed (possibly related to argument 'io-threads') - can't set immutable config
```

> ⚠️ Verify: how exactly I/O threads share work with the main thread in Redis 8 and when to enable them (per the documentation); only the default value and the immutability of the parameter are confirmed here.

### Pipeline and server

Replies to commands from a pipeline accumulate in the client's output buffer. In `CLIENT LIST` the fields `qbuf` (input buffer), `obl`/`oll`/`omem` (output buffer) and `tot-mem` show how much memory a client takes; the fields `avg-pipeline-len-sum`/`avg-pipeline-len-cnt` give the average pipeline length. Clients have a buffer limit `client-output-buffer-limit`: by default `normal 0 0 0`, `slave 268435456 67108864 60`, `pubsub 33554432 8388608 60`; a slow subscriber or replica is disconnected when it is exceeded.

### Overhead

From the measurements: a key with a 100-byte string is 133 bytes (`MEMORY USAGE`), an `int` 12345 is 21 bytes, a hash field in a `listpack` is about 15 bytes, a separate key with a 10-byte value about 64 bytes. A hash with 200 fields of 100 bytes (the `hashtable` encoding) took 28,239 bytes.

## Gotchas

### 1. The encoding does not go back

```text
> HSET h b <65 bytes>      → hashtable
> HDEL h b                 → still hashtable
```

### 2. Operations on a string make it `raw`

```text
> SET n 10
> APPEND n 0
> OBJECT ENCODING n
"raw"
```

The number `10` modified with `APPEND` stopped being `int` and stayed `raw` even after `SETRANGE`. A new `SET` of a number gives `int` again.

### 3. `volatile-*` without TTLs is `noeviction`

With the `volatile-lru` policy and keys without a TTL a write returned `command not allowed when used memory > 'maxmemory'`.

### 4. `OBJECT FREQ` only under LFU

```text
> OBJECT FREQ a
(error) An LFU maxmemory policy is not selected, access frequency not tracked. Please note that when switching between policies at runtime LRU and LFU data will take some time to adjust.
```

The message warns: after a policy change the LRU/LFU data adjusts not at once. Right after switching to LFU the counter of an existing key showed `0`, and after two reads `2`.

### 5. `noeviction`: writes are rejected, even small ones

With memory full, not only `SET` of a big value but also `SET k0 small` got an error, while `GET` and `DEL` worked.

### 6. LRM ignores reads

A key that was read constantly was evicted under `allkeys-lrm` and kept under `allkeys-lru`.

### 7. A wrong parameter value

```text
> CONFIG SET maxmemory-policy bogus
(error) CONFIG SET failed (possibly related to argument 'maxmemory-policy') - argument(s) must be one of the following: volatile-lru, volatile-lfu, volatile-random, volatile-ttl, volatile-lrm, allkeys-lru, allkeys-lfu, allkeys-random, allkeys-lrm, noeviction
```

### 8. `DEBUG` is disabled

```text
> DEBUG SLEEP 0
(error) DEBUG command not allowed. If the enable-debug-command option is set to "local", you can run it from a local connection, otherwise you need to set this option in the configuration file, and then restart the server.
```

To imitate a slow command in tests, use a real heavy command such as `KEYS *` on a big database.

### 9. Latency monitoring is off

`LATENCY LATEST` returned `[]`, and `LATENCY DOCTOR` a message about the monitor being off. Enable the threshold in advance: events that happened before enabling are lost.

### 10. The slow log measures only execution

The duration in `SLOWLOG` is the time the command ran inside Redis. The latency the client sees includes the network and queue waiting, and may be noticeably larger.

### 11. A large RSS after deleting data

A memory peak of 645 MB at a current 7 MB: `used_memory_rss` stays high, `mem_fragmentation_ratio` is 4.47. `MEMORY PURGE` asks the allocator to return memory, but there are no guarantees.

### 12. `SCAN` is slower than `KEYS`, but does not block

On 100,000 keys `KEYS` with a pattern took 5.7 ms as one block, a full `SCAN` 52 ms in total. Choose `SCAN` if the server must not be frozen.

### 13. Throughput and latency diverge

With a pipeline of 16 commands `redis-benchmark` gave up to 1.7 million requests per second, but p50 grew (from 0.15 to 0.57 ms for `SET`). A pipeline raises throughput, not the latency of a single command.

## Trade-offs and alternatives

| Decision | Gain | Cost |
|---|---|---|
| Pipeline | fewer network round trips | replies come as a batch; no atomicity without `MULTI` |
| Hash buckets | 4 times less memory in the measurement | more complex code, TTL per bucket, the `listpack` threshold |
| Raising `listpack` thresholds | less memory | operations on large structures are costlier |
| `allkeys-lru` / `allkeys-lfu` | eviction when full | approximation, needed data may be lost |
| `UNLINK`, `lazyfree-*` | no pauses on deletion | memory is freed later, higher peak |
| A client-side cache | fewer calls | consistency (see [module 05](../05-caching/advanced.en.md#client-side-caching)) |

## Interview questions

<details>
<summary>1. Why are 2000 separate `SET`s 46 times slower than a pipeline?</summary>

Each command waits for a network round trip (request–response), while a pipeline sends them as a batch and reads the replies at once. The server executes a command in microseconds, and the main time is spent waiting for the network.
</details>

<details>
<summary>2. How does a pipeline differ from a transaction?</summary>

A pipeline only groups the sending of commands: commands of other clients may run between them. A transaction (`MULTI`/`EXEC`) executes them without interleaving. In redis-py `pipeline(transaction=False)` is a pipeline without `MULTI`.
</details>

<details>
<summary>3. Why is `KEYS *` dangerous and what replaces it?</summary>

It walks all keys in one thread and blocks the others (30 ms on 300,000 keys and an entry in `SLOWLOG`). The replacement is `SCAN` with a cursor.
</details>

<details>
<summary>4. How do you find slow commands?</summary>

`SLOWLOG GET` (threshold `slowlog-log-slower-than`, 10 ms by default), the `LATENCY` monitor, the `INFO commandstats` statistics.
</details>

<details>
<summary>5. What does `OBJECT ENCODING` do and why is it needed?</summary>

It shows the internal representation of a value (`int`, `embstr`, `raw`, `listpack`, `intset`, `hashtable`, `quicklist`, `btree`). It helps to understand why a structure takes a lot of memory and whether it has crossed the threshold of the compact encoding.
</details>

<details>
<summary>6. A hash is in `hashtable`: how do you return it to `listpack`?</summary>

It will not return automatically even after big fields are deleted. You have to recreate the key (copy the data into a new hash).
</details>

<details>
<summary>7. Why are many small keys costlier than hashes?</summary>

Every key has overhead (about 64 bytes per key against 15 bytes per field in a `listpack` in the measurement). Grouping into hash "buckets" cuts the cost by roughly a factor of four.
</details>

<details>
<summary>8. What happens with `maxmemory` and `noeviction`?</summary>

Writes that increase memory get the error `OOM command not allowed...`; reads and deletions work. For a cache you choose an eviction policy.
</details>

<details>
<summary>9. What is the difference between `allkeys-lru` and `volatile-lru`?</summary>

`allkeys-*` choose among all keys, `volatile-*` only among keys with a TTL. If there is no TTL, `volatile-*` cannot evict anything.
</details>

<details>
<summary>10. How does LFU differ from LRU and how do you see the counter?</summary>

LRU is based on the time of the last access, LFU on frequency. The counter is visible through `OBJECT FREQ`, but only when an LFU policy is selected.
</details>

<details>
<summary>11. What is `allkeys-lrm`?</summary>

A policy that takes into account the time of a key's last write, not read: a frequently read but long-unchanged key will be evicted (checked by running).
</details>

<details>
<summary>12. Why is `UNLINK` better than `DEL` for big keys?</summary>

`UNLINK` removes the key from the keyspace at once and frees the memory in a background thread; `DEL` frees it in the main thread and blocks it for the time of freeing.
</details>

<details>
<summary>13. `used_memory_rss` is much greater than `used_memory`. Is it a leak?</summary>

Not necessarily: after a peak the allocator does not return memory to the system, and `mem_fragmentation_ratio` stays high. Check `used_memory_peak` and `MEMORY DOCTOR`.
</details>

<details>
<summary>14. Why should you not leave `MONITOR` on a production server?</summary>

It prints every command to the client and noticeably slows the server.
</details>

## Cheat sheet

```text
redis-benchmark -q -n 100000 -t set,get -P 16
SCAN 0 MATCH pat COUNT 1000 · UNLINK key · FLUSHALL ASYNC
SLOWLOG GET 10 · CONFIG SET slowlog-log-slower-than 10000
CONFIG SET latency-monitor-threshold 5 · LATENCY LATEST
INFO memory|stats|commandstats|clients · MEMORY USAGE key · OBJECT ENCODING key
CONFIG SET maxmemory 2gb · CONFIG SET maxmemory-policy allkeys-lru
redis-cli --bigkeys
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [05 · Caching](../05-caching/overview.en.md); [10 · Cluster](../10-cluster/overview.en.md); [15 · Internals](../15-internals/overview.en.md).

## Sources

- [Memory optimization](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/memory-optimization/), [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [Latency](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/latency/), [Benchmarks](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/benchmarks/)
- [`SLOWLOG GET`](https://redis.io/docs/latest/commands/slowlog-get/), [`MEMORY USAGE`](https://redis.io/docs/latest/commands/memory-usage/), [`CLIENT LIST`](https://redis.io/docs/latest/commands/client-list/)
