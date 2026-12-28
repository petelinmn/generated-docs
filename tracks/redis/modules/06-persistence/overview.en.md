---
title: "Persistence"
lang: en
track: redis
kind: module
doc: overview
slug: 06-persistence
part: 2
levels: [1, 2, 3, 4]
tags: [redis, persistence, rdb, aof, snapshot, durability, fsync]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Persistence

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Redis keeps its data in memory, and persistence is how it survives a restart. There are two mechanisms: **RDB** snapshots (a compact point-in-time copy of the dataset, written at intervals) and the **AOF** (append-only file: a log of every write command, replayed at startup). They can be used alone, together, or not at all. The choice is a trade between durability, speed and restart time, and it decides what a crash costs you.

## Key ideas

- **RDB** writes a snapshot to `dump.rdb` by forking a child process; it is compact and fast to load, but everything since the last snapshot is lost on a crash.
- **AOF** logs every write; with `appendfsync everysec` you lose at most about a second on a power failure, with `always` nothing acknowledged.
- The AOF grows, so Redis **rewrites** it in the background into a minimal equivalent; since 7.0 it is a set of files (a base, increments and a manifest) in `appendonlydir`.
- By default the image runs with RDB snapshots (`save 3600 1 300 100 60 10000`) and no AOF.
- A clean shutdown saves an RDB when save points are configured; `kill -9` does not.
- Persistence is not a backup: a corrupt or deleted file, or a bad write, is persisted too. Copy files off the machine.
- `BGSAVE` and `BGREWRITEAOF` fork the process; on a large dataset the fork and copy-on-write memory are the cost to plan for.

## Minimal example

```text
> SET a 1
OK
> SAVE
OK
> LASTSAVE
(integer) 1796792650
> BGSAVE
Background saving started
```

## When to use and when not

- ✅ RDB: periodic backups, fast restarts, a cache you want warm after a restart.
- ✅ AOF: data that should survive a crash with little loss; combine it with RDB.
- ❌ No persistence at all is right for a pure cache that is cheap to refill.
- ❌ Relying on persistence instead of replication and backups for important data.

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | RDB, AOF, saving, restarting, choosing |
| [2. Advanced](advanced.en.md) | fsync policies, rewrite, files, fork cost, backups, Docker |
| [3. Expert](expert.en.md) | configuration and `INFO` reference, startup order, repair tools, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn redis 06 level 5` |
| 6. Tests | not generated yet — `/learn redis 06 level 6` |

## Related materials

- Prerequisites: [01 · Redis basics](../01-redis-basics/overview.en.md); [05 · Caching](../05-caching/overview.en.md).
- Next: [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md); [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md).
- Elsewhere: [PostgreSQL write-ahead log](../../../postgresql/overview.en.md); [Linux: filesystems and `fsync`](../../../linux/overview.en.md).
