---
title: "Persistence: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 06-persistence
part: 2
tags: [redis, persistence, rdb, aof, save, bgsave]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Persistence: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [01 · Redis basics](../01-redis-basics/overview.en.md) · **Time:** ~1 h

## What this module is about

The cache from [module 05](../05-caching/basics.en.md) can be lost without harm: it will be filled again. Sessions, queues and counters cannot be lost, and Redis keeps data in memory. The module explains what exactly Redis writes to disk, how it is configured and how much data is lost on a failure. By the end of the module the reader can:

- tell an RDB snapshot from an AOF log and name what each one loses;
- call `BGSAVE` and read `INFO persistence`;
- enable AOF and understand why `CONFIG SET` does not survive a restart;
- choose a persistence setting for a task.

## The model: a photograph and a ship's log

**Persistence** is writing data to disk to survive a restart of the process. Redis offers two mechanisms. **RDB** is a snapshot: once in a while the whole memory is photographed into one file; it restores fast but everything after the last snapshot is lost. **AOF** (append-only file) is a log: every write command is appended to the end of a file; on start the log is replayed. An analogy: a photograph of a warehouse against a log of every operation. Both mechanisms can be enabled.

```mermaid
flowchart LR
  W[write commands] --> M[(memory)]
  M -->|"snapshot every N s"| RDB[dump.rdb]
  W -->|"append each command"| AOF[appendonlydir]
  RDB -->|"load on start"| M
  AOF -->|"replay on start"| M
```

## Why it matters

Redis answers from memory, and memory is gone when the process dies. If Redis holds sessions, queues or counters that you cannot recompute, you must decide how much loss is acceptable and configure persistence to match. If it is only a cache, you may decide that nothing needs to survive.

## RDB snapshots

An RDB file is a compact binary snapshot of the whole dataset. Redis writes it to `dump.rdb` in its working directory (`/data` in the official image). Two commands create one on demand:

```text
> SET a 1
OK
> SET b 2
OK
> INFO persistence
...
rdb_changes_since_last_save:2
...
> SAVE
OK
> INFO persistence
...
rdb_changes_since_last_save:0
rdb_saves:1
...
> LASTSAVE
(integer) 1796792652
```

`SAVE` writes the file in the main thread and **blocks every client** until it is done: avoid it on a live server. `BGSAVE` forks a child process that writes the file while the server keeps working:

```text
> BGSAVE
Background saving started
> BGSAVE
(error) ERR Background save already in progress
```

`rdb_changes_since_last_save` counts the writes since the last snapshot: that is what a crash would lose. `LASTSAVE` returns the Unix time of the last successful save.

Redis also snapshots by itself, following the `save` setting, a list of "after N seconds, if at least M keys changed" rules. The default is:

```text
> CONFIG GET save
1) "save"
2) "3600 1 300 100 60 10000"
```

That means: save after 3600 s if at least 1 key changed, after 300 s if at least 100 changed, after 60 s if at least 10000 changed. `CONFIG SET save ""` disables automatic snapshots.

## The append-only file

The AOF logs every write command. At startup Redis replays the log to rebuild the dataset. It is off by default; turn it on with `appendonly yes` (in the config, as a start argument, or at runtime):

```text
> CONFIG SET appendonly yes
OK
> INFO persistence
...
aof_enabled:1
...
```

Redis creates a directory `appendonlydir` with a base file, an incremental log and a manifest, and from then on appends every write to the incremental log, in the same wire format a client would send:

```text
> SET e 5
OK
> INCR counter
(integer) 1
```

The log then contains (shown with `cat -A`, where `^M$` marks the line breaks):

```text
*2^M$ $6^M$ SELECT^M$ $1^M$ 0^M$
*3^M$ $3^M$ SET^M$ $1^M$ e^M$ $1^M$ 5^M$
*2^M$ $4^M$ INCR^M$ $7^M$ counter^M$
```

(Each token is on its own line in the file; they are joined here for space.)

## What survives a restart

In the official image with the defaults (RDB, default save points), we tested three ways to stop the server with three keys saved and a fourth written afterwards:

| Event | Result |
|---|---|
| `docker restart` (a clean `SIGTERM` shutdown) | all keys kept: shutdown saves an RDB when save points are set |
| `docker kill` (`SIGKILL`) right after a write | the last write was **lost**; the file held only the previous snapshot |
| Enabled AOF at start (`redis-server --appendonly yes`), then `docker kill` | all acknowledged writes kept, including a `DEL` |

```text
after kill -9 (RDB only):
1
2
3
(nil)                      <- key d, written after the last snapshot

after kill -9 with AOF:
(nil)                      <- a was deleted before the crash
2
2
```

Note one more trap: `CONFIG SET appendonly yes` changes only the running server. After a restart the server read its start-up configuration again, AOF was off, and it loaded the old `dump.rdb`. Put the setting in `redis.conf` or in the start command.

## Choosing

| Need | Setting |
|---|---|
| A cache you can refill | no persistence (`save ""`, no AOF), or RDB only |
| Fast restarts and backups, small loss acceptable | RDB (default) |
| Little loss on a crash | AOF with `appendfsync everysec`, plus RDB |
| Nothing acknowledged may be lost | AOF with `appendfsync always` (slower), and replication |

Details of the trade-offs are in the [advanced theory](advanced.en.md).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a cache that can be filled again | no persistence or RDB | AOF with `always` (extra disk writes) |
| sessions, counters, a small loss is acceptable | RDB + AOF with `everysec` | RDB alone |
| nothing acknowledged may be lost | AOF `always` and replication | a single node with RDB |
| the only copy of important data | a relational database, for example [PostgreSQL](../../../postgresql/overview.en.md) | Redis as the only store |
| a backup | a copy of the RDB file on another machine | treating `dump.rdb` next to the server as a backup |

Comparison with analogues: A database like [PostgreSQL](../../../postgresql/overview.en.md) writes a write-ahead log before acknowledging and is therefore more reliable by default; Redis trades reliability for speed and the administrator chooses the degree. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Run `CONFIG SET save ""` and then `CONFIG GET save`. What does Redis return and what does it mean for snapshots?
2. Write a key and run `INFO persistence`, then `BGSAVE` and `INFO persistence` again. How does `rdb_changes_since_last_save` change?
3. Run `CONFIG SET appendonly yes`, then `docker restart` of the container. What does `CONFIG GET appendonly` show?

<details>
<summary>Answers</summary>

1. Redis returns `save` and an empty string: automatic snapshots are disabled. A snapshot is still possible manually (`SAVE`, `BGSAVE`) and on a graceful server stop.
2. The counter shows the number of writes after the last snapshot: after a key it grows by 1 and after `BGSAVE` finishes it is reset to 0. This is the number of writes a failure would lose.
3. It shows `no`: `CONFIG SET` changes only the running server and the container starts with the same command. To enable AOF always, set it in the configuration or with the argument `redis-server --appendonly yes`. The same restart returned `save` to the defaults (`3600 1 300 100 60 10000`).

</details>

## Beginner mistakes

- ❌ Assuming Redis is durable because it has a `dump.rdb` → ✅ writes since the last snapshot are lost on a crash.
- ❌ Running `SAVE` on a production server → ✅ use `BGSAVE`.
- ❌ Enabling AOF with `CONFIG SET` and forgetting the config file → ✅ set it in the configuration too.
- ❌ Treating persistence as a backup → ✅ copy the files to another machine; a bad write is persisted as well.
- ❌ Running in a container without a volume → ✅ mount `/data` so files outlive the container.

## Summary

- RDB is a snapshot of memory in `dump.rdb`: it loads fast but a failure loses writes after the last snapshot.
- AOF is a log of write commands: with `appendfsync everysec` no more than a second is lost.
- `BGSAVE` makes a snapshot in a child process, `SAVE` blocks all clients; `INFO persistence` shows the state.
- `CONFIG SET` does not survive a restart: permanent settings go in the configuration.
- Persistence is not a backup: files must be copied to another machine.

**Next:** how to execute several commands as one whole and how to run logic on the server side — in [module 07](../07-transactions-and-scripting/basics.en.md).

## Related materials

- Previous: [05 · Caching](../05-caching/overview.en.md). Next: [advanced theory](advanced.en.md).

## Sources

- [Redis persistence](https://redis.io/docs/latest/operate/oss_and_stack/management/persistence/)
- [`SAVE`](https://redis.io/docs/latest/commands/save/), [`BGSAVE`](https://redis.io/docs/latest/commands/bgsave/), [`LASTSAVE`](https://redis.io/docs/latest/commands/lastsave/)
