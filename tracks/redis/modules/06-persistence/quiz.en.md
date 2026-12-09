---
title: "Quiz: persistence"
lang: en
track: redis
kind: module
doc: quiz
slug: 06-persistence
part: 2
tags: [redis, persistence, rdb, aof]
status: draft
updated: 2026-12-09
---

# Quiz: persistence

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The label shows the question level: 🟢 [basic](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which command writes an RDB snapshot without blocking the server?

- A) `SAVE`
- B) `BGSAVE`
- C) `LASTSAVE`
- D) `BGREWRITEAOF`

<details><summary>Answer</summary>

**B.** `BGSAVE` forks a child that writes the file. `SAVE` blocks all clients, `LASTSAVE` only reports the time, `BGREWRITEAOF` rewrites the AOF.
→ [Basic theory](basics.en.md#rdb-snapshots)

</details>

## 2. 🟢 What does `rdb_changes_since_last_save:2` tell you?

- A) Two keys exist
- B) Two writes happened since the last snapshot and would be lost in a crash
- C) The snapshot is two seconds old
- D) Two snapshots are running

<details><summary>Answer</summary>

**B.** It counts the writes after the last save.
→ [Basic theory](basics.en.md#rdb-snapshots)

</details>

## 3. 🟢 What happens to writes made after the last snapshot if the process is killed with `SIGKILL` and only RDB is enabled?

- A) They are saved on exit
- B) They are lost
- C) They are replayed from the AOF
- D) Redis refuses to start

<details><summary>Answer</summary>

**B.** Only a clean shutdown saves a final RDB. In our test the key written after the snapshot was gone after `docker kill`.
→ [Basic theory](basics.en.md#what-survives-a-restart)

</details>

## 4. 🟡 Which `appendfsync` value is the default, and what can be lost after a power failure?

- A) `always`, nothing
- B) `everysec`, about one second of writes
- C) `no`, about 30 seconds
- D) `everysec`, nothing

<details><summary>Answer</summary>

**B.** `everysec` calls `fsync` once per second in a background thread.
→ [Advanced theory](advanced.en.md#how-the-durability-of-the-aof-is-chosen)

</details>

## 5. 🟡 What is in `appendonlydir` since Redis 7.0?

- A) A single `appendonly.aof`
- B) A manifest, a base file and incremental files
- C) Only `dump.rdb`
- D) A directory of one file per key

<details><summary>Answer</summary>

**B.** The base (RDB format by default) plus increments since the last rewrite, listed in the manifest.
→ [Advanced theory](advanced.en.md#the-aof-is-a-set-of-files)

</details>

## 6. 🟡 Why do `BGSAVE` and `BGREWRITEAOF` need extra memory headroom?

- A) The child process loads the dataset twice
- B) Copy-on-write duplicates pages that the parent modifies while the child runs
- C) They disable `maxmemory`
- D) They compress values in RAM

<details><summary>Answer</summary>

**B.** The fork shares pages at first; each page written by the parent is copied, so a write-heavy workload can nearly double memory use.
→ [Advanced theory](advanced.en.md#rdb-fork-and-memory)

</details>

## 7. 🟡 Which statements about backups are true? Choose all.

- A) Persistence files on the same disk are a sufficient backup
- B) A bad write is persisted as well, so keep several generations
- C) Test restores regularly
- D) Copying a finished `dump.rdb` to another machine is a consistent backup

<details><summary>Answer</summary>

**B, C, D.** A is wrong: the disk, the host or a mistake can destroy both the data and the files.
→ [Advanced theory](advanced.en.md#backups)

</details>

## 8. 🔴 You start Redis with `--appendonly yes` on a volume that contains `dump.rdb` but no AOF files. What does `DBSIZE` return?

- A) The number of keys in `dump.rdb`
- B) `0`: Redis creates an empty AOF and ignores the RDB
- C) An error
- D) It asks for confirmation

<details><summary>Answer</summary>

**B.** Redis logged "Creating AOF base file ... on server start" and the key was gone. To migrate, enable the AOF at runtime with `CONFIG SET appendonly yes`.
→ [Expert theory](expert.en.md#1-turning-on-aof-at-start-ignores-an-existing-dumprdb)

</details>

## 9. 🔴 You ran `CONFIG SET appendonly yes` and later restarted the container. What state is Redis in?

- A) AOF still on
- B) AOF off: `CONFIG SET` is not saved without `CONFIG REWRITE` and a config file
- C) AOF on, but empty
- D) Redis does not start

<details><summary>Answer</summary>

**B.** The server re-read its startup configuration. `CONFIG REWRITE` also fails in the image with `The server is running without a config file`.
→ [Expert theory](expert.en.md#2-config-set-does-not-persist-and-config-rewrite-needs-a-config-file)

</details>

## 10. 🔴 The AOF ends with half a command after a crash. What happens at start with default settings?

- A) Redis refuses to start
- B) Redis drops the half command and starts (`aof-load-truncated yes`)
- C) Redis deletes the whole AOF
- D) Redis silently loads garbage

<details><summary>Answer</summary>

**B.** It logs `Truncating the AOF ... loaded anyway because aof-load-truncated is enabled`. `redis-check-aof --fix` can cut the file explicitly.
→ [Expert theory](expert.en.md#6-a-damaged-aof-tail)

</details>
