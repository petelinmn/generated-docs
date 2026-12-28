---
title: "Strings and keys: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 02-strings-and-keys
part: 1
tags: [redis, scan, counter, idempotency, compare-and-set, key-design]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Strings and keys: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~1 h

## How `SCAN` behaves

`SCAN cursor [MATCH pattern] [COUNT n] [TYPE type]` walks the keyspace in steps. The rules to remember:

- **`COUNT` is a hint,** not a limit: it is roughly how many entries the server examines per call (default 10).
- **`MATCH` filters after the work is done.** The server looks at `COUNT` entries and only then drops those that do not match, so a rare pattern yields many empty batches.
- **An empty batch is not the end.** Only the returned cursor `0` ends the iteration.
- **A key present for the whole iteration is returned at least once; it may be returned more than once.** Keys added or removed during the iteration may or may not appear.

Measured on a database of 1002 keys (1000 named `k:*` and two named `other:*`), calling `SCAN` until the cursor returned to `0`:

| Call | Calls needed | Keys returned |
|---|---|---|
| `COUNT 100` | 10 | 1002, all unique |
| `COUNT 100 MATCH other:*` | 10 | 2 (8 of the 10 batches were empty) |
| `COUNT 10 MATCH nomatch*` | 97 | 0 (all 97 batches empty) |

So a `MATCH` over a huge keyspace costs a full pass however few keys match. If you search by pattern often, keep an index instead: a set that holds the keys you need (module 03).

Because duplicates are possible, collect results in a set when duplicates would be harmful. `redis-cli --scan` does the loop for you; it prints each key as it arrives.

## Counter patterns

### A counter with a time window

A common rate limit counts requests in a fixed window: `INCR` the counter, and when it is `1` set the expiration.

```text
> INCR rate:user:7:2026-12-09T10:15
(integer) 1
> EXPIRE rate:user:7:2026-12-09T10:15 60
(integer) 1
```

This has a small race: if the client crashes between `INCR` and `EXPIRE`, the counter lives forever. Two safe ways: put the window in the key name and give the key a TTL longer than the window, or do both steps in one transaction or script (module 07). The [rate limiter recipe](../../recipes/rate-limiter/overview.en.md) builds on these.

### Idempotency keys

To process a request only once, record its id with `SET ... NX EX`:

```text
> SET lock:job 1 NX EX 5
OK
> SET lock:job 2 NX EX 5
(nil)
> GET lock:job
"1"
```

The first caller gets `OK` and does the work; a repeated or concurrent one gets `(nil)`. The expiration makes the marker disappear if the worker dies.

### Compare-and-set with `IFEQ`

Redis 8.4 added conditions on the current value. A token can be swapped only if it is still what you read, and deleted only if it is still yours:

```text
> SET token abc
OK
> SET token new IFEQ abc
OK
> DELEX token IFEQ new
(integer) 1
```

This replaces the older pattern of a small Lua script for "delete the lock only if I still own it" (see [the distributed lock recipe](../../recipes/distributed-lock/overview.en.md)). `IFEQ` and `DELEX` also have digest variants (`IFDEQ`, `IFDNE`) that compare a 16-hex-digit hash returned by `DIGEST`, which avoids sending a large value to compare it.

## Strings or hashes for objects

You can store an object as one string (JSON, MessagePack) or as a hash with one field per attribute (module 03).

| | One string | Hash |
|---|---|---|
| Read the whole object | one `GET` | `HGETALL` |
| Change one field | read, modify, write the whole value | `HSET` of one field |
| Expiration | one for the object | one for the key (per-field expiration exists since 7.4) |
| Concurrent updates to different fields | conflict | no conflict |

Use a string when the object is read and written as a unit (a cached API response); use a hash when fields change on their own.

## Key design

- Put the entity first and the identifier second: `order:1001:items`. A prefix is easy to scan and to document.
- Include a version in cached keys (`v3:product:7`) so a deployment that changes the format does not read stale data.
- Plan the lifecycle: every key either has a TTL or an owner that deletes it.
- Keep key names short, but not cryptic; each name is stored in memory next to its value.
- In Redis Cluster the part of a key inside `{braces}` decides its shard (module 10), so related keys that you want in one multi-key command need a shared hash tag.

## Best practices

- Prefer `MSET`/`MGET` and pipelining to loops of single commands.
- Never rely on a key existing between two commands; use one command (`SET NX`, `GETDEL`, `DELEX`) or a script.
- Keep values small: a value of tens of kilobytes is fine, a megabyte slows every command that follows it.
- Use `UNLINK` instead of `DEL` for large values.

## Common mistakes

- ❌ Treating `SCAN ... MATCH` as cheap → ✅ it still walks the whole keyspace.
- ❌ Stopping the iteration at the first empty batch → ✅ stop only at cursor `0`.
- ❌ `INCR` then `EXPIRE` as two unprotected steps → ✅ put the window in the key name, or use a script.
- ❌ Comparing and deleting a lock with `GET` plus `DEL` → ✅ `DELEX key IFEQ token` (8.4) or a script.

## Related materials

- Previous: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Recipe: rate limiter](../../recipes/rate-limiter/overview.en.md); [recipe: distributed lock](../../recipes/distributed-lock/overview.en.md).
- [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md).

## Sources

- [`SCAN`](https://redis.io/docs/latest/commands/scan/): guarantees and the `COUNT` option
- [`SET`](https://redis.io/docs/latest/commands/set/), [`DELEX`](https://redis.io/docs/latest/commands/delex/), [`DIGEST`](https://redis.io/docs/latest/commands/digest/)
- [Redis keys and values](https://redis.io/docs/latest/develop/using-commands/keyspace/)
