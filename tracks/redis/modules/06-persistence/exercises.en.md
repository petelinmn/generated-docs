---
title: "Exercises: persistence"
lang: en
track: redis
kind: module
doc: exercises
slug: 06-persistence
part: 2
tags: [redis, persistence, rdb, aof]
status: draft
updated: 2026-12-09
---

# Exercises: persistence

🌐 [Русский](exercises.ru.md) · **English**

> Run these in a disposable container: `docker run -d --name redis-p -p 6380:6379 redis:8`, then `docker exec -it redis-p redis-cli` (see the [track overview](../../overview.en.md)). Try each task first; hints and solutions are under the spoilers. Remove the container afterwards: `docker rm -f redis-p`.

## 1. How much would a crash lose?

Write a key, look at the number of unsaved writes, save synchronously, and look again.

<details><summary>Hint</summary>

`INFO persistence` and the field `rdb_changes_since_last_save`. See [RDB snapshots](basics.en.md#rdb-snapshots).

</details>

<details><summary>Solution</summary>

```text
> SET a 1
OK
> INFO persistence
...
rdb_changes_since_last_save:1
rdb_saves:0
...
> SAVE
OK
> INFO persistence
...
rdb_changes_since_last_save:0
rdb_saves:1
...
```

Use `SAVE` only on a scratch instance: it blocks the server. On a real one use `BGSAVE`.

</details>

## 2. Change the snapshot rules

Read the current `save` rules and set a rule "after 60 seconds if at least 1 key changed".

<details><summary>Hint</summary>

`CONFIG GET save`, `CONFIG SET save "60 1"`.

</details>

<details><summary>Solution</summary>

```text
> CONFIG GET save
1) "save"
2) "3600 1 300 100 60 10000"
> CONFIG SET save "60 1"
OK
> CONFIG GET save
1) "save"
2) "60 1"
```

The change is lost on restart unless it is also in the configuration (`CONFIG REWRITE` needs a config file).

</details>

## 3. Turn on the AOF at runtime

Check whether the AOF is on, turn it on, and confirm in `INFO persistence`. Then try `BGREWRITEAOF` immediately and explain the reply.

<details><summary>Hint</summary>

`CONFIG SET appendonly yes` starts a background rewrite that builds the first base file. See [the append-only file](basics.en.md#the-append-only-file).

</details>

<details><summary>Solution</summary>

```text
> CONFIG GET appendonly
1) "appendonly"
2) "no"
> CONFIG SET appendonly yes
OK
> INFO persistence
...
aof_enabled:1
...
> BGREWRITEAOF
(error) ERR Background append only file rewriting already in progress
```

Enabling the AOF itself runs a rewrite to create the base file, so a second one right away is refused. After a restart the setting is gone unless it is in the configuration or the start command.

</details>

## 4. Pick the fsync policy

You must not lose any acknowledged write, even on a power failure, and you accept slower writes. Set the policy and read it back. Name the default and what it can lose.

<details><summary>Hint</summary>

`appendfsync`. See [how the durability of the AOF is chosen](advanced.en.md#how-the-durability-of-the-aof-is-chosen).

</details>

<details><summary>Solution</summary>

```text
> CONFIG SET appendfsync always
OK
> CONFIG GET appendfsync
1) "appendfsync"
2) "always"
```

`always` calls `fsync` before replying to each batch of commands, so use pipelines to amortize the cost. The default is `everysec`, which can lose about one second of writes after a power or OS failure. For stronger protection than one disk, add replication.

</details>
