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
updated: 2026-12-09
---

# Persistence: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Redis basics](../01-redis-basics/overview.en.md) · **Time:** ~1 h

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

## Beginner mistakes

- ❌ Assuming Redis is durable because it has a `dump.rdb` → ✅ writes since the last snapshot are lost on a crash.
- ❌ Running `SAVE` on a production server → ✅ use `BGSAVE`.
- ❌ Enabling AOF with `CONFIG SET` and forgetting the config file → ✅ set it in the configuration too.
- ❌ Treating persistence as a backup → ✅ copy the files to another machine; a bad write is persisted as well.
- ❌ Running in a container without a volume → ✅ mount `/data` so files outlive the container.

## Related materials

- Previous: [05 · Caching](../05-caching/overview.en.md). Next: [advanced theory](advanced.en.md).

## Sources

- [Redis persistence](https://redis.io/docs/latest/operate/oss_and_stack/management/persistence/)
- [`SAVE`](https://redis.io/docs/latest/commands/save/), [`BGSAVE`](https://redis.io/docs/latest/commands/bgsave/), [`LASTSAVE`](https://redis.io/docs/latest/commands/lastsave/)
