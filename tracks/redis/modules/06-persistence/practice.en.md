---
title: "Practicum: persistence"
lang: en
track: redis
kind: module
doc: practice
slug: 06-persistence
part: 2
tags: [redis, persistence, rdb, aof, save, bgsave]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Practicum: persistence

🌐 [Русский](practice.ru.md) · **English**

RDB snapshots, the AOF log and what survives a sudden stop of the server. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker is required. The server runs in its own container `redis-practice` with no published ports and commands are executed by the `redis-cli` inside it. The `--no-raw` option keeps the replies looking as they do in the interactive console.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name redis-practice redis:8 > /dev/null
r() { docker exec -i redis-practice redis-cli --no-raw "$@"; }
until r PING > /dev/null 2>&1; do sleep 1; done; r PING
```

```text
PONG
```

## Part 1. RDB

```bash
r CONFIG GET save
r SET a 1
r SET b 2
r BGSAVE; sleep 1
docker exec redis-practice redis-cli INFO persistence | grep -E '^rdb_(last_bgsave_status|changes_since_last_save)'
docker exec redis-practice ls -l /data | awk 'NR>1 {print $5, $NF}'
```

```text
1) "save"
2) "3600 1 300 100 60 10000"
OK
OK
Background saving started
rdb_changes_since_last_save:0
rdb_last_bgsave_status:ok
104 dump.rdb
```

## Part 2. A sudden stop without AOF

```bash
r SET c 3                                 # written after the snapshot
docker kill redis-practice > /dev/null; docker start redis-practice > /dev/null; sleep 2
r MGET a b c
```

```text
OK
1) "1"
2) "2"
3) (nil)
```

**Check:** `c` is lost: it was written after the last snapshot.

## Part 3. AOF

```bash
r CONFIG SET appendonly yes
r CONFIG GET appendfsync
r SET e 5
r INCR counter
sleep 2                                    # everysec: the log is flushed once a second
docker kill redis-practice > /dev/null
docker start redis-practice > /dev/null; sleep 2
docker exec redis-practice sh -c 'ls /data /data/appendonlydir'
```

```text
OK
1) "appendfsync"
2) "everysec"
OK
(integer) 1
/data:
appendonlydir
dump.rdb

/data/appendonlydir:
appendonly.aof.1.base.rdb
appendonly.aof.1.incr.aof
appendonly.aof.manifest
```

A setting made with `CONFIG SET` does not survive a restart: the server starts without AOF again and reads the RDB.

## Part 4. AOF from the start

```bash
docker rm -f -v redis-practice > /dev/null
docker run -d --name redis-practice redis:8 redis-server --appendonly yes > /dev/null; sleep 2
r SET e 5; r INCR counter; sleep 2
docker kill redis-practice > /dev/null; docker start redis-practice > /dev/null; sleep 2
r MGET e counter
docker exec redis-practice sh -c 'tail -n 12 /data/appendonlydir/*.incr.aof' | tr -d '\r' | paste -sd' ' -
```

```text
OK
(integer) 1
1) "5"
2) "1"
*3 $3 SET $1 e $1 5 *2 $4 INCR $7 counter
```

## Cleaning up

```bash
docker rm -f -v redis-practice
```

```text
redis-practice
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
