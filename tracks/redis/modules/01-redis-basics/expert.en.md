---
title: "Redis basics: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 01-redis-basics
part: 1
tags: [redis, keyspace, expiration, object-encoding, internals, resp]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Redis basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~2 h

Everything marked "observed" was run on Redis 8.12.2 in the `redis:8` image.

## Reference

### `SET` options

| Option | Meaning |
|---|---|
| `NX` / `XX` | write only if the key does not exist / exists |
| `GET` | return the old value (`nil` if there was none); also works with `NX` since 7.0 |
| `EX s` / `PX ms` | time to live in seconds / milliseconds |
| `EXAT ts` / `PXAT ts` | expiration as an absolute Unix time in seconds / milliseconds |
| `KEEPTTL` | keep the existing time to live |
| `IFEQ v` / `IFNE v` | since 8.4: write only if the current value equals / differs from `v` |
| `IFDEQ d` / `IFDNE d` | since 8.4: the same, comparing a 16-hex-digit XXH3 digest (see `DIGEST`) |

Without any expiration option `SET` removes the old time to live. `SET k v GET` is atomic "swap and return the old value":

```text
> SET k v GET
(nil)
> SET k v2 GET
"v"
> SET k v3 PX 60000 GET
"v2"
> PTTL k
(integer) 59999
```

### Expiration commands

| Command | What it does |
|---|---|
| `EXPIRE key s [NX\|XX\|GT\|LT]` | relative expiration in seconds |
| `PEXPIRE key ms [...]` | the same in milliseconds |
| `EXPIREAT key ts [...]` / `PEXPIREAT` | absolute Unix time |
| `TTL` / `PTTL` | remaining time; `-1` no expiration, `-2` no such key |
| `EXPIRETIME` / `PEXPIRETIME` | the absolute time the key expires at |
| `PERSIST` | remove the expiration |
| `GETEX key [EX\|PX\|EXAT\|PXAT\|PERSIST]` | read a value and change its expiration atomically |

The condition flags (since 7.0): `NX` only if no expiration is set, `XX` only if one is, `GT` only if the new time is later, `LT` only if it is earlier. A key without expiration counts as having an infinite one for `GT` and `LT`. A zero or negative time deletes the key at once.

### Keyspace commands

| Command | What it does |
|---|---|
| `DEL k...` / `UNLINK k...` | delete keys; `UNLINK` frees memory in a background thread |
| `DELEX k IFEQ v` | since 8.4: delete only if the value equals `v` (also `IFNE`, `IFDEQ`, `IFDNE`) |
| `EXISTS k...` | how many of the keys exist (a repeated key counts repeatedly) |
| `TYPE k` | `string`, `list`, `set`, `zset`, `hash`, `stream`, … or `none` |
| `RENAME` / `RENAMENX` | rename (overwrites the target) / rename only if the new name is free |
| `COPY src dst [DB n] [REPLACE]` | copy a key and its value |
| `MOVE k db` | move a key to another database |
| `SCAN` / `KEYS` | iterate incrementally / all at once (blocking) |
| `RANDOMKEY` | a random key |
| `TOUCH k...` | update the last-access time; counts existing keys |
| `OBJECT ENCODING\|IDLETIME\|FREQ k` | internal representation, idle time, access frequency |
| `DBSIZE`, `FLUSHDB`, `FLUSHALL`, `SWAPDB a b`, `SELECT n` | database-level operations |
| `DUMP` / `RESTORE` | serialize a value and load it back |

### Observed server defaults

| Setting | Default | Meaning |
|---|---|---|
| `port` | `6379` | TCP port |
| `bind` | `* -::*` | all IPv4 and IPv6 interfaces (the Docker image) |
| `protected-mode` | `no` | in the `redis:8` image; the built-in default is `yes` |
| `requirepass` | empty | no password |
| `databases` | `16` | numbered databases |
| `maxclients` | `10000` | simultaneous connections |
| `maxmemory` | `0` | no limit |
| `maxmemory-policy` | `noeviction` | writes fail at the limit |
| `maxmemory-samples` | `5` | keys sampled per eviction |
| `appendonly` | `no` | append-only file off |
| `appendfsync` | `everysec` | when the AOF is enabled |
| `save` | `3600 1 300 100 60 10000` | snapshot after N seconds if M keys changed |
| `stop-writes-on-bgsave-error` | `yes` | refuse writes if the last snapshot failed |
| `hz` / `dynamic-hz` | `10` / `yes` | background task frequency |
| `active-expire-effort` | `1` | CPU spent on active expiration |
| `lazyfree-lazy-user-del`, `-lazy-expire`, `-lazy-eviction` | `no` | delete in the background |
| `slowlog-log-slower-than` | `10000` | microseconds |
| `proto-max-bulk-len` | `536870912` | 512 MB: the largest string |
| `tcp-keepalive` | `300` | seconds |
| `io-threads` | `1` | I/O threads |
| `enable-debug-command` | `no` | `DEBUG` is disabled |

### String encodings

`OBJECT ENCODING` shows how a string is stored:

| Encoding | When |
|---|---|
| `int` | the value is an integer that fits a 64-bit signed integer |
| `embstr` | a short string, stored in the same memory block as the object header |
| `raw` | a long string, or one that was modified (`APPEND`, `SETRANGE`) |

In 8.12.2 a string of 40 bytes is still `embstr`, one of 41 bytes is `raw`; the threshold has changed between versions (44 bytes in older ones), so never rely on it. An integer above 2^63−1 is stored as `embstr`.

## Internals

- **Event loop.** One thread multiplexes all sockets with `epoll` (`multiplexing_api:epoll` in `INFO server`), reads the requests, runs the commands and writes the replies. There are no locks around the data because only this thread touches it.
- **Keyspace.** Each database is a hash table from key to value object. A second table holds the expiration time of keys that have one.
- **Expiration** has two parts. *Lazy*: a key is checked, and removed if it is past its time, when a command touches it. *Active*: a background job samples keys that have a time to live and removes the expired ones, so keys that are never read still go away. `hz` sets how often the job runs. A replica does not expire keys on its own: it waits for the `DEL` from its master.
- **RESP** is the wire protocol. Version 2 is the default; `HELLO 3` switches the connection to RESP3, which adds maps, sets and typed replies (the `1# "maxmemory" => "0"` form `redis-cli` printed for `HELLO 3` sessions).
- **Modules in Redis 8.** The image ships with JSON (`ReJSON`), search, time series, Bloom filters and the vector set type loaded; `HELLO 3` lists them in `modules`.

## Gotchas

### 1. `SET` removes the TTL

```text
> SET t v EX 100
OK
> SET t v2
OK
> TTL t
(integer) -1
```

A cache write path that forgets `EX` makes keys immortal. Use `KEEPTTL` when you update a value but must keep its lifetime.

### 2. `INCR` is stricter than it looks

```text
> SET s "  42"
OK
> INCR s
(error) ERR value is not an integer or out of range
> SET f 1.5
OK
> INCR f
(error) ERR value is not an integer or out of range
> INCRBYFLOAT f 0.25
"1.75"
> SET n 9223372036854775807
OK
> INCR n
(error) ERR increment or decrement would overflow
```

Whitespace, decimals and overflow are errors; floats need `INCRBYFLOAT`.

### 3. `GT` and `LT` on a key without TTL

```text
> SET nt v
OK
> EXPIRE nt 50 GT
(integer) 0
> EXPIRE nt 50 LT
(integer) 1
```

A key with no expiration is "infinitely long-lived", so `GT` never fires and `LT` always does.

### 4. `RENAME` overwrites and replaces the TTL

```text
> SET a 1 EX 100
OK
> SET b 2
OK
> RENAME b a
OK
> TTL a
(integer) -1
```

The target key `a` takes the value and the (missing) TTL of `b`. `RENAMENX` renames only if the target does not exist.

### 5. A negative expiration deletes

```text
> EXPIRE a -1
(integer) 1
> EXISTS a
(integer) 0
```

Code that computes a TTL as "deadline minus now" and gets a negative number deletes the key instead of failing.

### 6. `APPEND` and `SETRANGE` change the encoding and can pad with zeros

```text
> SET i 9999
OK
> OBJECT ENCODING i
"int"
> APPEND i x
(integer) 5
> OBJECT ENCODING i
"raw"
> SETRANGE r 5 x
(integer) 6
> GET r
"\x00\x00\x00\x00\x00x"
```

### 7. An empty string is a value

```text
> SET empty ""
OK
> EXISTS empty
(integer) 1
> STRLEN empty
(integer) 0
```

`EXISTS` is how you tell an empty string from a missing key; `GET` returns `""` for one and `(nil)` for the other.

### 8. Fresh images are open

`requirepass` is empty and `DEBUG` is off, but anyone who can reach port 6379 can run any other command. In the `redis:8` image `protected-mode` is `no`, so the server does not refuse connections from other hosts even with no password. The security module explains how to close the server.

## Trade-offs and alternatives

| Need | Redis | Alternative |
|---|---|---|
| Fast cache, expiry | very good | Memcached (simpler, no data types, multithreaded) |
| Rich structures, atomic operations | very good | in-process dictionaries (no network, no sharing) |
| Durable primary store | possible, needs care | [PostgreSQL](../../../postgresql/overview.en.md) |
| Big streaming log | streams work | [Kafka](../../../kafka/overview.en.md) |
| Complex queries | limited (search module) | an SQL database or [OpenSearch](../../../opensearch/overview.en.md) |

Valkey is a fork of Redis 7.2 maintained by the Linux Foundation; the basic commands in this module work in both, but later features differ.

## Interview questions

<details><summary>1. Why is Redis fast if it is single-threaded?</summary>

Data is in memory, commands are short, there are no locks or context switches around the data, and one `epoll` loop serves thousands of connections. The cost is that a slow command blocks everybody.

</details>

<details><summary>2. Is `GET` followed by `SET` atomic?</summary>

No. Each command is atomic, the pair is not: another client can change the value in between. Use `INCR`/`DECR`, `MULTI` with `WATCH`, or a script.

</details>

<details><summary>3. What do `TTL` return values `-1` and `-2` mean?</summary>

`-1`: the key exists and has no expiration. `-2`: the key does not exist (or has just expired).

</details>

<details><summary>4. What does a plain `SET` do to an existing time to live?</summary>

It removes it. To keep it, use `KEEPTTL`.

</details>

<details><summary>5. How does Redis expire keys?</summary>

Lazily when a key is accessed, and actively with a periodic background sample of keys that have a TTL. Replicas wait for the `DEL` sent by the master.

</details>

<details><summary>6. Why is `KEYS *` dangerous and what replaces it?</summary>

It walks all keys in one command, blocking the single thread; with millions of keys that is a stall. `SCAN` returns keys in small batches with a cursor.

</details>

<details><summary>7. `DEL` or `UNLINK`?</summary>

`DEL` frees memory synchronously, which blocks on a huge value; `UNLINK` removes the key at once and frees the memory in a background thread.

</details>

<details><summary>8. What happens when you run a list command on a string key?</summary>

`WRONGTYPE Operation against a key holding the wrong kind of value`. Commands are type-specific.

</details>

<details><summary>9. Why are there 16 databases and should you use them?</summary>

They are separate keyspaces of one server selected by `SELECT`. Redis Cluster supports only database 0, and the databases share memory, CPU and persistence, so one database with good key names is the usual choice.

</details>

<details><summary>10. How can you tell an empty-string value from a missing key?</summary>

`GET` returns `""` for the empty string and `(nil)` for a missing key; `EXISTS` returns 1 or 0.

</details>

<details><summary>11. What is the difference between `EXPIRE k 10 NX` and `GT`?</summary>

`NX` sets the expiration only if the key has none; `GT` only if the new time is later than the current one, and a key without expiration counts as infinite, so `GT` never sets it.

</details>

<details><summary>12. A default `redis:8` container is started with `-p 6379:6379`. What is wrong from a security standpoint?</summary>

There is no password and `protected-mode` is off in the image, so anyone who can reach the host's port can read, write and delete data. Bind to localhost, set a password or ACL and use a firewall.

</details>

## Cheat sheet

```text
SET k v [EX s|PX ms|KEEPTTL] [NX|XX] [GET]    GET k    DEL k    UNLINK k    EXISTS k
INCR k   INCRBY k n   INCRBYFLOAT k f   APPEND k s   STRLEN k
EXPIRE k s [NX|XX|GT|LT]   TTL k   PERSIST k   GETEX k [EX s|PERSIST]
TYPE k   OBJECT ENCODING k   SCAN 0 [MATCH p] [COUNT n] [TYPE t]
INFO [section]   CONFIG GET|SET p   DBSIZE   SELECT n   FLUSHDB
```

## Related materials

- Previous: [advanced theory](advanced.en.md). Next: [02 · Strings and keys](../02-strings-and-keys/overview.en.md).
- [15 · Internals](../15-internals/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [14 · Security and operations](../14-security-and-operations/overview.en.md).

## Sources

- [`SET`](https://redis.io/docs/latest/commands/set/), [`EXPIRE`](https://redis.io/docs/latest/commands/expire/), [`GETEX`](https://redis.io/docs/latest/commands/getex/), [`OBJECT ENCODING`](https://redis.io/docs/latest/commands/object-encoding/)
- [Key expiration](https://redis.io/docs/latest/develop/using-commands/keyspace/#key-expiration) and [`EXPIRE`: how Redis expires keys](https://redis.io/docs/latest/commands/expire/#how-redis-expires-keys)
- [`HELLO`](https://redis.io/docs/latest/commands/hello/) and the [RESP protocol specification](https://redis.io/docs/latest/develop/reference/protocol-spec/)
- [Redis security](https://redis.io/docs/latest/operate/oss_and_stack/management/security/)
