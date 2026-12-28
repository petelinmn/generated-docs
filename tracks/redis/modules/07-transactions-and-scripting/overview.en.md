---
title: "Transactions and scripting"
lang: en
track: redis
kind: module
doc: overview
slug: 07-transactions-and-scripting
part: 2
levels: [1, 2, 3, 4]
tags: [redis, transactions, multi-exec, watch, lua, scripting, functions, atomicity]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Transactions and scripting

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Every single Redis command is atomic, but real operations need several: check a balance, then change it; read a lock, then delete it. Redis offers two tools for that. **Transactions** (`MULTI`/`EXEC`, with `WATCH` for optimistic locking) run a queued batch of commands without interruption. **Scripts** (Lua via `EVAL`, and persistent **functions** via `FUNCTION LOAD`/`FCALL`) run your own logic on the server, so reads and decisions and writes happen as one atomic step. Neither is a database transaction: there is no rollback.

## Key ideas

- `MULTI` starts queuing, `EXEC` runs the queue atomically, `DISCARD` throws it away; no other client's command runs between the queued ones.
- There is **no rollback**: if one queued command fails at run time, the others still run. Only a command rejected while queuing (a syntax error) cancels the whole transaction.
- `WATCH key` makes `EXEC` abort (reply `nil`) if the key changed since the watch: optimistic locking with retry.
- A **Lua script** runs atomically and can read, decide and write in one step, which transactions cannot (inside `MULTI` you cannot use a read result).
- Scripts receive `KEYS` and `ARGV`; declare every key you touch in `KEYS` (required for Cluster).
- `EVALSHA` runs a cached script by its SHA1; **functions** are scripts stored in the server with a name, persisted and replicated.
- A long script blocks the whole server; Redis answers other clients with `BUSY` after 5 seconds.

## Minimal example

```text
> MULTI
OK
> SET a 1
QUEUED
> INCR a
QUEUED
> EXEC
1) OK
2) (integer) 2
> EVAL "return redis.call('GET', KEYS[1])" 1 a
"2"
```

## When to use and when not

- ✅ `MULTI`/`EXEC` for a fixed batch of writes that must not interleave (and that does not depend on its own reads).
- ✅ `WATCH` for a read-modify-write with low contention.
- ✅ Lua scripts or functions for compare-and-set, atomic conditional logic, rate limiters, safe lock release.
- ❌ Long computations or loops over huge collections in a script: they block everyone.
- ❌ Expecting rollback or isolation levels: Redis provides atomic execution only.
- ❌ Business logic that belongs in the application; keep scripts small.

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | `MULTI`/`EXEC`/`DISCARD`, errors, `WATCH`, first `EVAL` |
| [2. Advanced](advanced.en.md) | optimistic-locking retries, script patterns, type conversion, `EVALSHA`, functions, `BUSY` |
| [3. Expert](expert.en.md) | command and flag reference, replication of scripts, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn redis 07 level 5` |
| 6. Tests | not generated yet — `/learn redis 07 level 6` |

## Related materials

- Prerequisites: [02 · Strings and keys](../02-strings-and-keys/overview.en.md); [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md).
- Next: [08 · Pub/Sub and streams](../08-pubsub-and-streams/overview.en.md); [10 · Cluster](../10-cluster/overview.en.md) (keys in one slot).
- Elsewhere: [PostgreSQL transactions](../../../postgresql/overview.en.md); [recipe: rate limiter](../../recipes/rate-limiter/overview.en.md); [recipe: distributed lock](../../recipes/distributed-lock/overview.en.md).
Pipelines, `WATCH` and scripts from Python: [redis-py](../../libraries/redis-py/overview.en.md); scripts from a file: [redis-cli --eval](../../tools/redis-cli/overview.en.md).
