---
title: "Persistence: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 06-persistence
part: 2
tags: [redis, persistence, aof, rdb, fsync, aof-rewrite, backup, fork]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Persistence: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~2 h

## How the durability of the AOF is chosen

Writing to a file hands the data to the operating system, which may keep it in memory for a while. `fsync` forces it to disk. `appendfsync` sets how often Redis calls it:

| Value | Behaviour | What can be lost |
|---|---|---|
| `always` | `fsync` before replying to each batch of commands (one write and one `fsync` for a batch or pipeline) | nothing acknowledged; very slow |
| `everysec` (default) | `fsync` in a background thread every second | about one second of writes after a power or OS failure |
| `no` | never `fsync`; the kernel flushes when it wants (often about every 30 s on Linux) | whatever the kernel had not flushed |

```text
> CONFIG SET appendfsync always
OK
> CONFIG SET appendfsync bogus
(error) ERR CONFIG SET failed (possibly related to argument 'appendfsync') - argument(s) must be one of the following: everysec, always, no
```

Distinguish the failure types. If only the **Redis process** dies, data that Redis already handed to the OS survives, and in our `docker kill` test with AOF every acknowledged write was kept. The policy matters when the **machine** dies (power loss, kernel panic), because data that never left the OS cache is gone. For a stronger guarantee than one machine's disk, add [replication](../09-replication-and-sentinel/overview.en.md) and, for `WAIT`-style acknowledgement, see module 09.

## The AOF is a set of files

Since Redis 7.0 the AOF is not one file. In `appendonlydir` there is a **base** file (a snapshot at the last rewrite), one or more **incremental** files with the writes since, and a **manifest** that lists them:

```text
appendonly.aof.1.base.rdb
appendonly.aof.1.incr.aof
appendonly.aof.manifest
```

```text
file appendonly.aof.1.base.rdb seq 1 type b
file appendonly.aof.1.incr.aof seq 1 type i startoffset 0
```

At startup Redis reads the manifest, loads the base, then replays the increments in order. If both an AOF and an RDB are enabled, **the AOF is used** to rebuild the data, because it is the more complete one.

## Rewriting the AOF

An append-only log of `INCR counter` a million times is a million lines for one number. A **rewrite** produces the shortest set of commands that recreates the current dataset. Redis does it in the background (`BGREWRITEAOF`, or automatically when the file has grown by `auto-aof-rewrite-percentage`, default 100%, and is larger than `auto-aof-rewrite-min-size`, default 64 MB):

```text
> BGREWRITEAOF
Background append only file rewriting started
```

After it finished, in our test the files changed from sequence 1 to 2: a new base, a new empty increment, and a manifest pointing at them:

```text
file appendonly.aof.2.base.rdb seq 2 type b
file appendonly.aof.2.incr.aof seq 2 type i startoffset 3
```

If a rewrite is already running, the command replies `Background append only file rewriting scheduled` and runs it afterwards. The base file is in the RDB format by default (`aof-use-rdb-preamble yes`), which makes it compact and quick to load; set it to `no` and the base is a plain command log.

## RDB, fork and memory

Both `BGSAVE` and `BGREWRITEAOF` start with `fork()`. The child sees a frozen copy of the memory; the operating system copies a memory page only when the parent modifies it (**copy-on-write**). Two costs follow:

- The `fork()` call itself takes time proportional to the size of the page tables. On a large dataset the server can stop serving for milliseconds, or around a second on a very large one. `INFO stats` shows `latest_fork_usec`.
- While the child runs, every page the parent writes is copied. A write-heavy workload can nearly double memory use, so leave RAM headroom (`rdb_last_cow_size` and `current_cow_size` in `INFO persistence` show how much was copied).

Virtual machines with slow `fork()` make this worse; test it on your hardware.

`stop-writes-on-bgsave-error yes` (the default) makes Redis refuse writes if the last background save failed, so that you notice a broken disk instead of silently running without snapshots.

## Backups

Persistence is not a backup (see the [basics](basics.en.md#beginner-mistakes)). A practical plan:

- Keep periodic RDB snapshots (`save` rules or a scheduled `BGSAVE`) and copy `dump.rdb` to another machine or object storage. The file is written to a temporary name and renamed, so a copy of a finished `dump.rdb` is consistent.
- Keep several generations (hourly, daily), because a bad deploy that deletes keys is persisted too.
- To copy the AOF directory, avoid doing it during a rewrite, or use a filesystem snapshot.
- Restore by stopping Redis, putting the file in `dir`, and starting it; test the restore regularly.

## Running in Docker

The container's filesystem disappears with the container, so mount a volume at `/data`:

```bash
docker run -d --name redis -v redis-data:/data redis:8 redis-server --appendonly yes
```

Without the volume, the data dies with `docker rm`. The setting is in the start command, which survives restarts (unlike `CONFIG SET`). With `--appendonly yes` and no RDB present, `/data` contained only `appendonlydir` in our test.

## Best practices

- Decide on durability first: what loss per crash is acceptable? Then pick the setting.
- Use AOF (`everysec`) with RDB for important data; RDB alone for caches you want warm.
- Always combine persistence with replication and off-machine backups for data that matters.
- Keep RAM headroom for copy-on-write, and `maxmemory` below physical memory.
- Monitor `rdb_last_bgsave_status`, `aof_last_bgrewrite_status`, `aof_last_write_status` and `latest_fork_usec`.
- Put the AOF on a disk that is not shared with noisy neighbours; slow disks delay `fsync`.

## Common mistakes

- ❌ `appendfsync no` on a database → ✅ `everysec` or `always`.
- ❌ Expecting `always` to be as fast as `everysec` → ✅ it is much slower; batch with pipelines.
- ❌ No volume in Docker → ✅ mount `/data`.
- ❌ Starting a rewrite by hand during a file copy → ✅ avoid, or snapshot the filesystem.
- ❌ Never testing the restore → ✅ restore into a scratch instance on a schedule.

## Related materials

- Previous: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [14 · Security and operations](../14-security-and-operations/overview.en.md).

## Sources

- [Redis persistence](https://redis.io/docs/latest/operate/oss_and_stack/management/persistence/)
- [`BGREWRITEAOF`](https://redis.io/docs/latest/commands/bgrewriteaof/), [`CONFIG SET`](https://redis.io/docs/latest/commands/config-set/)
- [Redis latency: fork](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/latency/)
