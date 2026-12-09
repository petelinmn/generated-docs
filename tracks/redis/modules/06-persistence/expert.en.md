---
title: "Persistence: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 06-persistence
part: 2
tags: [redis, persistence, rdb, aof, redis-check-aof, shutdown, fork, copy-on-write]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Persistence: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~2 h

All outputs come from Redis 8.12.2 (`redis:8`), partly from a second container with a volume that was killed and restarted.

## Reference

### Configuration

| Setting | Default | Meaning |
|---|---|---|
| `save` | `3600 1 300 100 60 10000` | RDB rules "after N seconds if at least M changes"; `""` disables |
| `dir` | `/data` (image) | working directory for all persistence files |
| `dbfilename` | `dump.rdb` | RDB file name |
| `rdbcompression` | `yes` | LZF-compress string values in the RDB |
| `rdbchecksum` | `yes` | CRC checksum at the end of the RDB |
| `stop-writes-on-bgsave-error` | `yes` | refuse writes while the last background save failed |
| `appendonly` | `no` | enable the AOF |
| `appenddirname` | `appendonlydir` | directory of the AOF files (inside `dir`) |
| `appendfilename` | `appendonly.aof` | base name of the AOF files |
| `appendfsync` | `everysec` | `always`, `everysec`, `no` |
| `no-appendfsync-on-rewrite` | `no` | skip `fsync` while a rewrite runs (trades durability for latency) |
| `auto-aof-rewrite-percentage` | `100` | rewrite when the AOF doubled since the last rewrite; `0` disables |
| `auto-aof-rewrite-min-size` | `64mb` | do not rewrite below this size |
| `aof-use-rdb-preamble` | `yes` | the rewritten base is an RDB |
| `aof-timestamp-enabled` | `no` | write timestamp annotations into the AOF |
| `aof-load-truncated` | `yes` | start even if the AOF ends with a half command |
| `rdb-save-incremental-fsync`, `aof-rewrite-incremental-fsync` | `yes` | `fsync` every few MB while writing, to avoid a big stall at the end |
| `shutdown-on-sigterm` | `default` | `default`, `save`, `nosave`, `now`, `force` |
| `shutdown-timeout` | `10` | seconds to wait for replicas to catch up on shutdown |

### Commands

| Command | Does |
|---|---|
| `SAVE` | synchronous RDB save; blocks the server |
| `BGSAVE [SCHEDULE]` | RDB in a forked child; `SCHEDULE` queues it if an AOF rewrite is running |
| `LASTSAVE` | Unix time of the last successful save |
| `BGREWRITEAOF` | rewrite the AOF in the background (replies `scheduled` if another save is running) |
| `SHUTDOWN [NOSAVE\|SAVE] [NOW] [FORCE] [ABORT]` | stop the server; saves according to the save points unless `NOSAVE`; `NOW` skips waiting for replicas; `FORCE` ignores save errors; `ABORT` cancels a pending shutdown |
| `CONFIG SET / GET / REWRITE` | change settings at runtime / read / write them to the config file |

### `INFO persistence` fields

| Field | Meaning |
|---|---|
| `rdb_changes_since_last_save` | writes since the last save: the loss on a crash |
| `rdb_bgsave_in_progress`, `rdb_last_bgsave_status`, `rdb_last_bgsave_time_sec` | background save state |
| `rdb_saves`, `rdb_saves_consecutive_failures` | counters |
| `rdb_last_cow_size`, `current_cow_size` | copy-on-write bytes |
| `aof_enabled`, `aof_rewrite_in_progress`, `aof_rewrite_scheduled` | AOF state |
| `aof_last_bgrewrite_status`, `aof_last_write_status` | `ok` or `err` |
| `aof_current_size`, `aof_base_size` | file sizes |
| `aof_pending_bio_fsync`, `aof_delayed_fsync` | `fsync` jobs waiting and writes delayed by a running `fsync` |
| `aof_rewrites`, `aof_rewrites_consecutive_failures` | counters |

### Tools

| Tool | Use |
|---|---|
| `redis-check-aof [--fix] manifest-or-file` | verify an AOF; `--fix` truncates at the first bad command |
| `redis-check-rdb file` | verify an RDB (checksum, key count) |

## Internals

**RDB write.** `BGSAVE` forks; the child walks the dataset and writes a temporary file, then renames it over `dump.rdb`, so the file is always whole. The parent only forks and keeps serving. A file holds a version header, auxiliary fields (Redis version, creation time, `aof-base`), the keys per database and a checksum:

```text
[offset 80] AUX FIELD aof-base = '0'
[offset 82] Selecting DB ID 0
[offset 99] Checksum OK
[offset 99] \o/ RDB looks OK! \o/
[info] 1 keys read
```

**AOF write.** Each command that changes data is appended to an in-memory buffer, written to the file at the end of the event-loop cycle (before replies are sent), and `fsync`ed according to the policy. Commands with relative times (`EXPIRE`) are rewritten into absolute ones so that replay gives the same result later.

**AOF rewrite.** The parent forks a child that writes a new base from its memory snapshot. Meanwhile the parent opens a new incremental file for fresh writes, so nothing is lost and no second buffer is kept in memory (a change in 7.0). When the child finishes, the manifest is updated atomically to list the new base and increment, and the old files are deleted.

**Startup.** If `appendonly yes`, Redis loads the AOF from the manifest (base, then increments). If the AOF is off, it loads `dump.rdb` when present. Truncated tails are tolerated with `aof-load-truncated yes`:

```text
# !!! Truncating the AOF appendonly.aof.1.incr.aof at offset 139 !!!
# AOF appendonlydir/appendonly.aof.1.incr.aof loaded anyway because aof-load-truncated is enabled
```

**Shutdown.** On `SIGTERM` or `SHUTDOWN`, if any save point is configured Redis writes a final RDB (and flushes the AOF), after letting lagging replicas catch up for up to `shutdown-timeout` seconds.

## Gotchas

### 1. Turning on AOF at start ignores an existing `dump.rdb`

We saved a key with `SAVE`, removed the container and started a new one on the same volume with `--appendonly yes`:

```text
Creating AOF base file appendonly.aof.1.base.rdb on server start
Creating AOF incr file appendonly.aof.1.incr.aof on server start
> GET k
(nil)
> DBSIZE
(integer) 0
```

No AOF existed, so Redis created an empty one and never read `dump.rdb`, although the file stayed in the directory. To migrate from RDB to AOF on a live server, run `CONFIG SET appendonly yes` (which builds the AOF from the current data), then add the setting to the configuration.

### 2. `CONFIG SET` does not persist, and `CONFIG REWRITE` needs a config file

```text
> CONFIG REWRITE
ERR The server is running without a config file
```

The official image starts without one unless you pass it. After a restart, a setting changed with `CONFIG SET appendonly yes` was gone and the old RDB was loaded.

### 3. Process kill and clean shutdown differ

`docker restart` (SIGTERM) saved a key written after the last snapshot; `docker kill` (SIGKILL) lost it. With the AOF on, all acknowledged writes survived `SIGKILL`.

### 4. `SAVE` freezes the server

It runs in the main thread. Even a small dataset does not show it; a big one stalls every client. Use `BGSAVE`.

### 5. Overlapping background jobs

```text
> BGSAVE
Background saving started
> BGSAVE
(error) ERR Background save already in progress
> BGREWRITEAOF
Background append only file rewriting scheduled
```

Only one fork-based job runs at a time; `BGREWRITEAOF` queues, `BGSAVE` fails unless you use `SCHEDULE`.

### 6. A damaged AOF tail

```text
$ redis-check-aof --fix appendonlydir/appendonly.aof.manifest
0x              9c: Expected to read 3 bytes, got 0 bytes
AOF analyzed: filename=appendonly.aof.1.incr.aof, size=156, ok_up_to=139, ok_up_to_line=39, diff=17
This will shrink the AOF appendonly.aof.1.incr.aof from 156 bytes, with 17 bytes, to 139 bytes
Continue? [y/N]: Successfully truncated AOF appendonly.aof.1.incr.aof
All AOF files and manifest are valid
```

We appended half a command to the file: `redis-check-aof` found the last valid offset and cut the 17 bytes after it. Corruption in the middle (not the tail) needs `--fix` too, and loses everything after the bad command, so keep backups.

### 7. Disk problems show up as errors, not crashes

If an RDB save fails, `rdb_last_bgsave_status` becomes `err` and writes are refused (`stop-writes-on-bgsave-error yes`); if an AOF write fails, `aof_last_write_status` becomes `err`. Alert on both.

## Trade-offs and alternatives

| Choice | Durability | Speed | Restart | Size |
|---|---|---|---|---|
| none | none | best | empty | — |
| RDB only | lose since last snapshot | high | fast | small |
| AOF `everysec` | about 1 s | high | slower | larger (rewritten) |
| AOF `always` | acknowledged writes | low | slower | larger |
| RDB + AOF | as AOF | as AOF | AOF replay (RDB base is quick) | both |
| Replication | survives one machine | high | failover | copies in RAM |

Persistence protects a single instance from a restart; replication protects from a machine loss; backups protect from mistakes. A serious deployment uses all three.

## Interview questions

<details><summary>1. What are RDB and AOF, and how do they differ?</summary>

RDB is a point-in-time snapshot written at intervals: compact, quick to load, but loses writes since the last snapshot. The AOF logs every write and replays it at startup: more durable (up to `always`), larger, slower to load, and rewritten to stay small.

</details>

<details><summary>2. What does `appendfsync everysec` guarantee?</summary>

At most about one second of acknowledged writes can be lost on a power or OS failure; a Redis process crash alone loses less, as the data was already handed to the OS.

</details>

<details><summary>3. Why does `BGSAVE` not block the server, and what does it cost?</summary>

It forks; the child writes the file from a copy-on-write view of memory. The costs are the `fork()` pause, proportional to the dataset's page tables, and extra memory for pages modified during the save.

</details>

<details><summary>4. How does the AOF rewrite work, and is it safe for writes that arrive meanwhile?</summary>

A child writes a new minimal base while the parent switches to a new incremental file; when done, the manifest is updated to the new files. New writes go into the incremental file, so none are lost.

</details>

<details><summary>5. What is in `appendonlydir`?</summary>

A manifest, a base file (RDB format by default) and one or more incremental files; from Redis 7.0.

</details>

<details><summary>6. If both AOF and RDB are enabled, which is loaded at startup?</summary>

The AOF, because it is the more complete record.

</details>

<details><summary>7. You start Redis with `--appendonly yes` on a directory that has a `dump.rdb` and no AOF. What happens?</summary>

Redis creates an empty AOF and starts with no data; the RDB is ignored. Enable the AOF at runtime with `CONFIG SET appendonly yes` to build it from the live data.

</details>

<details><summary>8. How do you repair a truncated AOF?</summary>

Redis starts anyway with `aof-load-truncated yes` (dropping the half command); or run `redis-check-aof --fix` to cut the file at the last valid command.

</details>

<details><summary>9. Why is `SAVE` dangerous in production?</summary>

It writes the snapshot in the main thread and blocks all clients; `BGSAVE` does it in a child.

</details>

<details><summary>10. Is persistence a backup?</summary>

No: a deleted file, a bad write or a corrupt disk is persisted too. Back up files to another machine, keep generations and test restores.

</details>

<details><summary>11. Why might memory nearly double during `BGSAVE`?</summary>

Copy-on-write: every page the parent modifies while the child runs is duplicated; a write-heavy workload on a large dataset touches many pages.

</details>

<details><summary>12. How does a clean shutdown avoid data loss?</summary>

On `SIGTERM`/`SHUTDOWN` with save points configured, Redis writes an RDB (and flushes the AOF), after waiting briefly for replicas to catch up; `SHUTDOWN NOSAVE` skips it.

</details>

<details><summary>13. What happens if the disk is full during a background save?</summary>

The save fails, `rdb_last_bgsave_status` becomes `err`, and with `stop-writes-on-bgsave-error yes` Redis rejects writes until a save succeeds.

</details>

## Cheat sheet

```text
SAVE  BGSAVE [SCHEDULE]  LASTSAVE  BGREWRITEAOF  SHUTDOWN [NOSAVE|SAVE]
CONFIG SET save "60 1000"   CONFIG SET appendonly yes   CONFIG SET appendfsync everysec
INFO persistence      redis-check-aof [--fix] appendonlydir/appendonly.aof.manifest      redis-check-rdb dump.rdb
docker run -v redis-data:/data redis:8 redis-server --appendonly yes
```

## Related materials

- Previous: [advanced theory](advanced.en.md). Next: [07 · Transactions and scripting](../07-transactions-and-scripting/overview.en.md).
- [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [14 · Security and operations](../14-security-and-operations/overview.en.md); [15 · Internals](../15-internals/overview.en.md).

## Sources

- [Redis persistence](https://redis.io/docs/latest/operate/oss_and_stack/management/persistence/)
- [`BGSAVE`](https://redis.io/docs/latest/commands/bgsave/), [`SHUTDOWN`](https://redis.io/docs/latest/commands/shutdown/), [`CONFIG REWRITE`](https://redis.io/docs/latest/commands/config-rewrite/)
- [Redis configuration](https://redis.io/docs/latest/operate/oss_and_stack/management/config/)
- Output of `CONFIG GET`, `redis-check-aof` and `redis-check-rdb` on Redis 8.12.2
