---
title: "Performance and memory: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 13-performance-and-memory
part: 3
tags: [redis, memory, encodings, listpack, eviction, lru, lfu, lrm, unlink, lazyfree, big-keys, latency-monitor]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Performance and memory: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md); [03 · Hashes, lists, sets](../03-hashes-lists-and-sets/overview.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) and redis-py 8.2.0.

## Encodings: how Redis saves memory

Redis can store the same value in different ways. The current encoding is shown by `OBJECT ENCODING`:

```text
> SET e abc
> OBJECT ENCODING e
"embstr"
> SET s1 <100 characters>
> OBJECT ENCODING s1
"raw"
> SET n1 12345
> OBJECT ENCODING n1
"int"
> HSET h a 1 b 2
> OBJECT ENCODING h
"listpack"
> SADD si 1 2 3
> OBJECT ENCODING si
"intset"
> SADD ss a b
> OBJECT ENCODING ss
"listpack"
> ZADD z 1 a
> OBJECT ENCODING z
"listpack"
> RPUSH l 0 1 2 3 4 5 6 7 8 9
> OBJECT ENCODING l
"listpack"
```

Strings are `int` (a number stored as an integer), `embstr` (a compact representation of short strings) and `raw`. Small hashes, lists, sets and sorted sets live in a **listpack**, a dense sequential structure, and sets of only integers in an `intset`. While the structure is small, such storage saves memory and scanning a few elements is fast.

When the structure grows, Redis converts it to an ordinary table. The thresholds are set by parameters (defaults in 8.12.2):

| Parameter | Default | What it limits |
|---|---|---|
| `hash-max-listpack-entries` | `512` | number of hash fields |
| `hash-max-listpack-value` | `64` | length of a field value in bytes |
| `set-max-intset-entries` | `512` | number of integers in an `intset` |
| `set-max-listpack-entries` | `128` | number of elements in a `listpack` set |
| `zset-max-listpack-entries` | `128` | number of sorted-set elements |
| `list-max-listpack-size` | `-2` | list node size (8 KB) |

A check of the transitions:

```text
> HSET h a <64 bytes>
> OBJECT ENCODING h
"listpack"
> HSET h b <65 bytes>
> OBJECT ENCODING h
"hashtable"
> HDEL h b
> OBJECT ENCODING h
"hashtable"
```

A 65-byte value moved the hash to `hashtable`, and it **did not return** even after that field was deleted. The same with sets and sorted sets: 512 integers stayed an `intset`, the 513th moved the set to `hashtable`; a sorted set of 128 elements is a `listpack`, and the 129th gave `btree`. A long list (200,000 elements) is stored as a `quicklist`.

> **Important.** You can raise the thresholds, but a listpack is a dense sequential structure, and operations on it get more expensive as it grows, so thresholds that are too large slow things down. Change them only after measuring.

## Saving on small keys: hash "buckets"

Every key has overhead. A measurement: 10,000 key–value pairs, a 10-byte value.

```text
10,000 separate keys (SET u:N ...)     649,136 bytes   — 64 bytes per key
the same data in hashes of 100 fields  157,616 bytes   — 15 bytes per field
```

The data was spread over hashes `b:0 … b:99` (hash number `N // 100`, field `N % 100`); each hash stayed in the `listpack` encoding. Memory shrank by a factor of 4. The downsides of the trick: a TTL is set on the whole bucket, and for individual fields you need `HEXPIRE` (`HEXPIRE hx 100 FIELDS 1 a` returned `1`); the bucket size must be kept below the `hash-max-listpack-entries` threshold, otherwise the gain is lost.

## Eviction policies in detail

The general rules are described in [module 05](../05-caching/advanced.en.md#what-redis-does-when-memory-is-full). What is worth knowing in addition. The server accepts these `maxmemory-policy` values:

```text
noeviction, allkeys-lru, allkeys-lfu, allkeys-random, allkeys-lrm,
volatile-lru, volatile-lfu, volatile-random, volatile-ttl, volatile-lrm
```

- `allkeys-*` choose among **all** keys, `volatile-*` only among keys with a TTL. If no key has a TTL, `volatile-*` behaves like `noeviction`: with `volatile-lru` and no TTLs a write returned the same error `command not allowed when used memory > 'maxmemory'`.
- **LRU** (least recently used) evicts keys not used for a long time, **LFU** (least frequently used) evicts rarely used ones. LFU works by an access counter: its value is shown by `OBJECT FREQ`, but only when an LFU policy is selected; otherwise the command answers with the error `An LFU maxmemory policy is not selected`.
- **LRM** (`allkeys-lrm`, `volatile-lrm`) is a policy new in 8.x that takes into account the time of the last **write**, not read. A test: with `maxmemory 20mb` 40,000 keys of 1 KB were written and the key `hot` was read every 20 writes.

```text
allkeys-lru   hot exists: 1   evicted: 22050
allkeys-lrm   hot exists: 0   evicted: 22052
```

With LRU the frequent reads kept `hot`, with LRM it was evicted: reading does not protect it. Choose LRM if "freshness" is defined by writes.

> ⚠️ Verify: the exact name and definition of LRM (presumably least recently modified) against the official documentation; the behavior above was checked by running.

- LRU and LFU are approximate: Redis picks from a random sample (`maxmemory-samples`, `5` by default) and evicts the best candidate from it. A larger sample is more accurate and more expensive.
- On eviction `INFO stats` shows `evicted_keys`: in the measurement with `allkeys-lru`, 5008 keys were evicted after 5000 writes.

## Big keys and `UNLINK`

A **big key** is a key with a huge value: a list of a million elements, a hash with hundreds of thousands of fields. Three problems come with it: transfer over the network, slow deletion and uneven load (in a cluster such a key sits on one node).

`redis-cli --bigkeys` helps to find them:

```text
$ redis-cli --bigkeys
Biggest   hash found "h" has 1 fields
Biggest string found "big" has 1000000 bytes
Biggest    set found "s" has 513 members
Biggest   zset found "z" has 129 members
...
```

`MEMORY USAGE key` shows the size of a specific key: a list of 1,000,000 integers took 4,991,654 bytes, a string of a million characters 1,048,598.

`DEL` frees memory synchronously in the main thread, while `UNLINK` detaches the key instantly and frees memory in the background. In a measurement on a list of a million elements `UNLINK` took 0.34 ms and `DEL` 0.73 ms; the difference here is small, but it grows with the size and complexity of the structure. For big keys use `UNLINK`; do partial cleanups in portions (`SSCAN`, `HSCAN` with `HDEL`/`SREM`, `LTRIM`). The parameters `lazyfree-lazy-user-del`, `lazyfree-lazy-eviction`, `lazyfree-lazy-expire` and `lazyfree-lazy-server-del` enable such freeing for `DEL`, eviction, expiration and internal deletions; in 8.12.2 all of them default to `no`. `FLUSHALL ASYNC` clears the database in the background.

## Diagnosing latency

Besides `SLOWLOG` there is the **latency monitor**. It is off (`latency-monitor-threshold 0`); set a threshold in milliseconds:

```text
> CONFIG SET latency-monitor-threshold 1
OK
> KEYS *           (300,000 keys)
> LATENCY LATEST
1) 1) "command"
   2) (integer) 1796804708      event time
   3) (integer) 30              latest latency, ms
   4) (integer) 30              maximum, ms
> LATENCY HISTORY command
1) 1) (integer) 1796804708
   2) (integer) 30
```

In `SLOWLOG` the same command was recorded with a duration of 30,530 µs. With the monitor off, `LATENCY DOCTOR` replies that monitoring is disabled.

`INFO commandstats` shows for each command the number of calls and the total time (`calls`, `usec`, `usec_per_call`): this shows which commands occupy the CPU. `CLIENT LIST` and `CLIENT INFO` show client state (memory, number of commands, library name), `INFO clients` the number of connections.

`MONITOR` prints all commands in real time but noticeably slows the server: it is not turned on in production.

## Fragmentation

`mem_fragmentation_ratio` in `INFO memory` is the ratio of memory occupied from the operating system's view (RSS) to `used_memory`. In the measurement after a big peak it was 4.47, and `MEMORY DOCTOR` explained that the allocator (jemalloc) does not give memory back to the system after a peak and that this is harmless. A value much greater than 1 after deleting keys is not necessarily a leak. `MEMORY PURGE` asks the allocator to return memory. The `activedefrag` parameter (`no` by default) enables active defragmentation.

## Best practices

- Group commands: a pipeline, `MGET`/`MSET`, scripts.
- Keep values small; split big structures.
- Use the `SCAN` family, `UNLINK` and `ASYNC` variants.
- For a cache set `maxmemory` and a policy; watch `evicted_keys`.
- Set a reasonable `slowlog-log-slower-than` and read `SLOWLOG` regularly.
- Load the server with real commands and volumes (`redis-benchmark` gives only a rough idea).

## Common mistakes

- ❌ Assuming a hash returns to `listpack` after a big field is deleted → ✅ there is no reverse transition.
- ❌ Choosing `volatile-*` when keys have no TTL → ✅ it behaves like `noeviction`.
- ❌ Expecting the LFU counter to be visible under LRU → ✅ `OBJECT FREQ` works only with LFU.
- ❌ Deleting huge keys with `DEL` → ✅ `UNLINK`.
- ❌ Treating any large RSS as a leak → ✅ compare with `used_memory` and the peak.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [03 · Hashes, lists, sets](../03-hashes-lists-and-sets/overview.en.md); [05 · Caching](../05-caching/overview.en.md); [10 · Cluster](../10-cluster/overview.en.md) (big keys and distribution).
- [Caching in system-design](../../../system-design/modules/03-caching/overview.en.md).

## Sources

- [Memory optimization](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/memory-optimization/), [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [Latency monitoring](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/latency-monitor/), [`UNLINK`](https://redis.io/docs/latest/commands/unlink/), [`OBJECT ENCODING`](https://redis.io/docs/latest/commands/object-encoding/)
- [`redis-cli`: bigkeys](https://redis.io/docs/latest/develop/tools/cli/)
