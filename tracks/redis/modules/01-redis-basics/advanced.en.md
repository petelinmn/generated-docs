---
title: "Redis basics: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 01-redis-basics
part: 1
tags: [redis, atomicity, single-thread, info, config, key-naming, expiration]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Redis basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~1 h

## The single-thread model

Redis executes commands one at a time on its main thread. While one command runs, no other command from any client runs. Network reads and writes may be spread over helper I/O threads (`io-threads`, 1 by default, see module 13), but the commands themselves are still executed serially.

Two consequences follow:

- **A single command is atomic.** `INCR`, `LPUSH` or `HSET` never observe a half-finished state of another command, and no locks are needed inside Redis.
- **A slow command stalls everyone.** `KEYS *` on millions of keys, a huge `SMEMBERS`, or a long Lua script blocks all clients until it finishes.

Atomicity covers one command, not a sequence. The classic mistake is a read-modify-write across two commands:

```text
> SET stock 5
OK
> GET stock
"5"
> SET stock 4
OK
```

Between `GET` and `SET` another client can change the value, and one of the two updates is lost. Use a single atomic command (`DECR stock`), a transaction (`MULTI`/`WATCH`) or a script (module 07).

## Round trips matter more than commands

A Redis command takes microseconds, but every request waits for a network round trip, often hundreds of microseconds. A loop of 1000 `GET` calls spends most of its time waiting. Multi-key commands (`MGET`, `MSET`) and pipelining (module 13) send many commands in one trip.

```text
> MSET user:1 a user:2 b cache:1 c
OK
> MGET user:1 user:2 nothing
1) "a"
2) "b"
3) (nil)
```

## Looking inside a running server

`INFO` prints the server's state in sections: `server`, `clients`, `memory`, `persistence`, `threads`, `stats`, `replication`, `cpu`, `modules`, `errorstats`, `cluster`, `keyspace` and others. Ask for one section by name:

```text
> INFO keyspace
# Keyspace
db0:keys=3,expires=0,avg_ttl=0,subexpiry=0
```

Fields worth knowing:

| Section | Field | Meaning |
|---|---|---|
| `clients` | `connected_clients` | current connections |
| `memory` | `used_memory_human`, `maxmemory_human` | memory in use and the limit (`0B` means no limit) |
| `stats` | `keyspace_hits`, `keyspace_misses` | lookups that found or missed a key: the cache hit ratio |
| `stats` | `expired_keys`, `evicted_keys` | keys removed by TTL and by memory pressure |
| `stats` | `instantaneous_ops_per_sec` | current throughput |

`CONFIG GET` reads settings and `CONFIG SET` changes many of them at run time without a restart:

```text
> CONFIG GET maxmemory
1) "maxmemory"
2) "0"
> CONFIG SET maxmemory 100mb
OK
> CONFIG GET maxmemory
1) "maxmemory"
2) "104857600"
```

A run-time change is lost on restart unless it is also written to the config file. `CONFIG REWRITE` does that, but fails when the server was started without a config file, as this container was:

```text
> CONFIG REWRITE
(error) ERR The server is running without a config file
```

## Key naming conventions

- Separate parts with a colon: `object-type:id:field`.
- Keep names short but readable: `user:1000:cart` rather than `u1000c`.
- Put a version or an application prefix in shared servers: `shop:v2:product:7`.
- Do not put unbounded or secret data (full URLs, emails, tokens) in the name: names are visible in `SCAN`, `MONITOR`, slow logs and metrics.

`redis-cli --scan` iterates over keys safely from the command line:

```text
$ redis-cli --scan --pattern 'user:*'
user:2
user:1
```

## Expiration pitfalls

Overwriting a key with `SET` removes its time to live. This is the most common cause of "cache keys that never expire":

```text
> SET t v EX 100
OK
> SET t v2
OK
> TTL t
(integer) -1
```

Pass `KEEPTTL` to keep the old limit, or give a new `EX` every time you write.

## Best practices

- Give every cache key a TTL, with a little random jitter so that many keys do not expire at the same second.
- Set `maxmemory` and a suitable eviction policy on any server that holds a cache; the default `maxmemory 0` means unlimited memory and the default policy `noeviction` returns errors on writes once a limit is reached (module 05).
- Watch the hit ratio: `keyspace_hits / (keyspace_hits + keyspace_misses)`.
- Never run `KEYS`, `FLUSHALL` or `DEBUG` on a production server by hand; restrict them with ACLs (module 14).
- Use one connection pool per process; opening a connection per request wastes the speed Redis gives you.

## Common mistakes

- ❌ `GET` then `SET` for a counter → ✅ `INCR`.
- ❌ Overwriting a key and losing its TTL → ✅ `SET ... KEEPTTL` or a fresh `EX`.
- ❌ One command per item in a loop → ✅ `MGET`/`MSET`, pipelining.
- ❌ Reading `used_memory` as "how much data I have" → ✅ it includes overhead and fragmentation; compare with the data you stored using `MEMORY USAGE`.

## Related materials

- Previous: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [02 · Strings and keys](../02-strings-and-keys/overview.en.md); [05 · Caching](../05-caching/overview.en.md).
- Operating systems: [I/O and async](../../../operating-systems/modules/09-io-and-async/overview.en.md): the event loop that Redis is built on.

## Sources

- [Redis `INFO`](https://redis.io/docs/latest/commands/info/)
- [Redis `CONFIG SET`](https://redis.io/docs/latest/commands/config-set/) and [`CONFIG REWRITE`](https://redis.io/docs/latest/commands/config-rewrite/)
- [Redis benchmark and pipelining](https://redis.io/docs/latest/develop/using-commands/pipelining/)
