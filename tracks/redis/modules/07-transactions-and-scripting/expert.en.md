---
title: "Transactions and scripting: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, lua, functions, script-flags, replication, watch]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Transactions and scripting: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~2.5 h

All outputs come from Redis 8.12.2 (`redis:8`) unless noted.

## Reference

### Transaction commands

| Command | Does | Notes |
|---|---|---|
| `MULTI` | start queuing | nesting is an error |
| `EXEC` | run the queue atomically | `nil` if a watched key changed; `EXECABORT` if a queued command was rejected |
| `DISCARD` | drop the queue and the watches | |
| `WATCH key ...` | monitor keys for the next `EXEC` | not allowed inside `MULTI` |
| `UNWATCH` | forget all watches | |

### Script and function commands

| Command | Does |
|---|---|
| `EVAL script numkeys key ... arg ...` | run a Lua script (and cache it) |
| `EVAL_RO`, `EVALSHA`, `EVALSHA_RO` | read-only variant / by digest / both |
| `SCRIPT LOAD`, `EXISTS`, `FLUSH [ASYNC\|SYNC]`, `KILL` | manage the script cache and the running script |
| `FUNCTION LOAD [REPLACE] code` | load a library (`#!lua name=lib`) |
| `FUNCTION LIST [LIBRARYNAME pattern] [WITHCODE]`, `STATS`, `DELETE lib`, `FLUSH`, `KILL` | manage libraries |
| `FUNCTION DUMP`, `RESTORE` | export and import libraries |
| `FCALL`, `FCALL_RO function numkeys key ... arg ...` | call a function (`_RO` for read-only) |

Read-only variants refuse writes:

```text
> EVAL_RO "return redis.call('SET','a','b')" 0
(error) ERR Write commands are not allowed from read-only scripts. script: 0a9f75e9..., on @user_script:1.
> FCALL_RO getset2 1 k v4
(error) ERR Can not execute a script with write flag using *_ro command.
```

### Script flags

A script can start with a shebang `#!lua flags=...`; a function sets `flags={...}` in `register_function`. Flags tell the server how the script behaves so it can run it in more situations.

| Flag | Meaning |
|---|---|
| `no-writes` | the script only reads; it may run on replicas and with `EVAL_RO`/`FCALL_RO` |
| `allow-oom` | may run when `maxmemory` is exceeded (use only if it does not add data) |
| `allow-stale` | may run on a replica with stale data |
| `no-cluster` | refuse to run in Redis Cluster |
| `allow-cross-slot-keys` | may access keys from different slots (in Cluster) |

A script without a shebang has the legacy behaviour. The `no-writes` flag makes a write an error:

```text
> EVAL "#!lua flags=no-writes\nreturn redis.call('SET','a','b')" 0
(error) ERR Write commands are not allowed from read-only scripts. script: 04a8c636..., on @user_script:2.
```

### The Lua environment

| Item | Available |
|---|---|
| Commands | `redis.call`, `redis.pcall` |
| Replies | `redis.error_reply`, `redis.status_reply`, `{err=...}`, `{ok=...}` |
| Utilities | `redis.sha1hex`, `redis.log`, `redis.setresp(2\|3)`, `redis.REDIS_VERSION` |
| Libraries | `cjson`, `cmsgpack`, `struct`, `bit`, plus the standard `string`, `table`, `math` |
| Not available | file and network access, `os` (except `os.clock`), new globals |

```text
> EVAL "return cjson.encode({a=1,b={1,2}})" 0
"{\"a\":1,\"b\":[1,2]}"
> EVAL "return redis.sha1hex('abc')" 0
"a9993e364706816aba3e25717850c26c9cd0d89d"
> EVAL "return redis.REDIS_VERSION" 0
"8.12.2"
```

### Functions

A function library is loaded once and survives restarts (it is stored in RDB/AOF and replicated). `FUNCTION LOAD` fails if the library exists, unless `REPLACE`:

```text
> FUNCTION LOAD "#!lua name=mylib\nredis.register_function('x', function() return 1 end)"
(error) ERR Library 'mylib' already exists
> FUNCTION LOAD REPLACE "#!lua name=mylib\nredis.register_function('x', function() return 1 end)"
"mylib"
> FUNCTION STATS
1) "running_script"
2) (nil)
3) "engines"
4) 1) "LUA"
   2) 1) "libraries_count"
      2) (integer) 1
      3) "functions_count"
      4) (integer) 1
```

A function's flags are given in `redis.register_function{function_name=..., callback=..., flags={'no-writes'}}`; `FUNCTION LIST` shows them. Function names are global to the server, so a clash between libraries is an error at load.

## Internals

**Atomicity.** Redis executes commands on one thread. `EXEC` runs the whole queue in one go, and a script runs to its end, so no other client's command interleaves. This is **isolation by serialization**, not rollback: effects of the commands that ran stay.

**`WATCH`.** The server remembers, per watching client, which keys it watches and flags the client when any of them is modified by a write command (including `EXPIRE`, `DEL`, `FLUSHALL` and `RENAME`). `EXEC` then returns `nil` and clears the flag. A watched key that merely **expires** by itself does not abort the transaction; an explicit `EXPIRE` that sets a TTL does:

```text
> SET k 1 PX 100
> WATCH k            (after 300 ms the key has expired)
> MULTI
> SET z 1
> EXEC
1) OK

> SET m 1
> WATCH m
> EXPIRE m 100
(integer) 1
> MULTI
> SET z 2
> EXEC
(nil)
```

**Replication and AOF.** A transaction is written to the AOF and sent to replicas wrapped in `MULTI`/`EXEC`, so it stays atomic there too. Since Redis 7.0 scripts and functions are replicated by their **effects**: the commands that actually ran, not the script text. That makes non-deterministic scripts (random numbers, time) safe, and lets replicas apply them without running Lua.

**Script cache.** `EVAL` computes the SHA1 of the text, compiles it once and caches the compiled code. The cache lives in memory per server and is not shared with replicas, which is why `NOSCRIPT` can appear after a failover.

**Blocking.** While a script runs the server cannot serve others. After `busy-reply-threshold` (default 5000 ms; the old name `lua-time-limit` still works) it starts replying `BUSY` to other clients.

## Gotchas

### 1. Queuing errors and run-time errors differ

A rejected command at queue time → `EXECABORT`, nothing runs. A command that fails when run → its own error in the reply array, the others still run.

```text
> MULTI
> SET d 1
> FOOBAR
(error) ERR unknown command 'FOOBAR'
> EXEC
(error) EXECABORT Transaction discarded because of previous errors.
```

### 2. `WATCH` inside `MULTI` is an error

```text
> MULTI
OK
> WATCH k
(error) ERR WATCH inside MULTI is not allowed
```

Call `WATCH` before `MULTI`.

### 3. Lua numbers and arrays lose information

```text
> EVAL "return 10/4" 0
(integer) 2
> EVAL "return tostring(10/4)" 0
"2.5"
> EVAL "return {1, 2, 'three', 4.7, true, false, nil, 5}" 0
1) (integer) 1
2) (integer) 2
3) "three"
4) (integer) 4
5) (integer) 1
6) (nil)
```

A number becomes an integer (truncated), and an array ends at the first `nil`. `false` becomes `nil`, `true` becomes `1`.

### 4. A Redis `nil` is `false` in Lua

```text
> EVAL "return type(redis.call('GET','nokey'))" 0
"boolean"
```

Test with `if not value then`, not `value == nil`.

### 5. `redis.call` versus `redis.pcall` errors

`redis.call` aborts the script and its error text carries the SHA1 and the line; `redis.pcall` returns the error as a table you can inspect. A plain Lua `error()` is caught with Lua's `pcall`:

```text
> EVAL "local ok, err = pcall(function() error('oops') end); return tostring(err)" 0
"user_script:1: oops"
```

### 6. Wrong arguments are checked at run time

```text
> EVAL "return redis.call('NOPE')" 0
(error) ERR Unknown Redis command called from script script: 19965f96..., on @user_script:1.
> EVAL "return redis.call('GET')" 0
(error) ERR Wrong number of args calling Redis command from script script: 72273adc..., on @user_script:1.
```

### 7. Writes before an error stay

A script that does `SET` and then fails keeps the `SET`. Plan the order of operations, or check conditions before writing.

### 8. The script cache is not durable

After `SCRIPT FLUSH` or a restart `EVALSHA` gives `NOSCRIPT`. Functions do not have this problem.

## Trade-offs and alternatives

| Approach | Strength | Weakness |
|---|---|---|
| Single atomic command (`SET NX`, `INCR`, `SET IFEQ`) | simplest, fastest | limited to what the command does |
| `MULTI`/`EXEC` | fixed batch, no interleaving | cannot branch on reads |
| `WATCH` + `MULTI` | read-modify-write | retries under contention |
| Lua script | arbitrary atomic logic, one round trip | blocks the server; code to ship and version |
| Function | same, persisted and named | requires Redis 7+; library management |
| Application lock | works for non-Redis resources | slow, fragile (see the lock recipe) |

## Interview questions

<details><summary>1. Is a Redis transaction ACID?</summary>

It is atomic in the sense of isolated, uninterrupted execution of the queued commands, and durable as far as persistence allows. It has no rollback and no isolation levels, so it is not ACID in the database sense.

</details>

<details><summary>2. What happens if one command in `MULTI`/`EXEC` fails?</summary>

If it was rejected while queuing, `EXEC` aborts everything (`EXECABORT`). If it fails when run, only that command returns an error; the others run and are not undone.

</details>

<details><summary>3. How does `WATCH` work and when does `EXEC` return `nil`?</summary>

It marks keys; if any is modified by another client (or by an explicit `EXPIRE`/`DEL`) before `EXEC`, `EXEC` runs nothing and replies `nil`, and the client should retry.

</details>

<details><summary>4. Why can't you do read-modify-write inside `MULTI`?</summary>

Commands are queued and return `QUEUED`; their results are unknown until `EXEC`. Use `WATCH` to read before `MULTI`, or a script.

</details>

<details><summary>5. Why must scripts declare keys in `KEYS`?</summary>

So that the server (especially Redis Cluster) can route the call and check that the keys live in one slot, and so that tools and replicas know which keys are involved.

</details>

<details><summary>6. How do `EVAL` and `EVALSHA` differ?</summary>

`EVAL` sends the script text (and caches it); `EVALSHA` sends its SHA1 and fails with `NOSCRIPT` if the server does not have it cached.

</details>

<details><summary>7. What is a Redis function and how does it differ from a script?</summary>

A named, library-packaged script stored in the server, persisted in RDB/AOF and replicated, called with `FCALL`. Scripts are cached only in memory and called by text or SHA.

</details>

<details><summary>8. What does `BUSY` mean and how do you recover?</summary>

A script ran longer than `busy-reply-threshold`; the server answers other clients with `BUSY`. `SCRIPT KILL` stops a script that has not written; otherwise only `SHUTDOWN NOSAVE` remains.

</details>

<details><summary>9. How are scripts replicated?</summary>

By effects: the commands the script actually ran are sent to replicas and written to the AOF (since Redis 7.0), so non-deterministic scripts are safe.

</details>

<details><summary>10. What does `return {1, nil, 3}` return from a script?</summary>

An array with only `1`: the conversion stops at the first `nil`.

</details>

<details><summary>11. What does the `no-writes` flag give you?</summary>

The script may run on replicas and through `EVAL_RO`/`FCALL_RO`; any write attempt is an error.

</details>

<details><summary>12. Optimistic versus pessimistic locking in Redis?</summary>

`WATCH` is optimistic: no lock, detect conflicts at the end, retry. A pessimistic approach is a lock key (`SET NX PX`) that others wait for; it is slower and needs expiry and owner checks.

</details>

<details><summary>13. Does a key that expires while watched abort the transaction?</summary>

No: natural expiry does not invalidate a watch; an explicit `EXPIRE` or other write does.

</details>

## Cheat sheet

```text
MULTI  cmd...  EXEC | DISCARD         WATCH k...  UNWATCH
EVAL "lua" numkeys KEYS... ARGV...    SCRIPT LOAD/EXISTS/FLUSH/KILL     EVALSHA sha ...
FUNCTION LOAD [REPLACE] "#!lua name=lib ..."    FCALL fn numkeys ...    FUNCTION LIST/STATS/DELETE
redis.call  redis.pcall  redis.log  redis.sha1hex  cjson  cmsgpack
return: number→integer(trunc)  false→nil  array stops at nil
```

## Related materials

- Previous: [advanced theory](advanced.en.md). Next: [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md).
- [10 · Cluster](../10-cluster/overview.en.md); [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [15 · Internals](../15-internals/overview.en.md).

## Sources

- [Transactions](https://redis.io/docs/latest/develop/using-commands/transactions/)
- [Redis Lua API reference](https://redis.io/docs/latest/develop/programmability/lua-api/), [Scripting](https://redis.io/docs/latest/develop/programmability/eval-intro/)
- [Functions](https://redis.io/docs/latest/develop/programmability/functions-intro/), [Script flags](https://redis.io/docs/latest/develop/programmability/lua-api/#script-flags)
- Output of `COMMAND DOCS` and runs on Redis 8.12.2
