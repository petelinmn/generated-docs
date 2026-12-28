---
title: "Practicum: sorted sets"
lang: en
track: redis
kind: module
doc: practice
slug: 04-sorted-sets
part: 1
tags: [redis, sorted-set, zset, score, rank]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Practicum: sorted sets

🌐 [Русский](practice.ru.md) · **English**

A leaderboard - scores, ranks and ranges by rank and by score. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. Adding and changing scores

```bash
r ZADD board 100 alice 250 bob 175 carol
r ZADD board 300 alice
r ZSCORE board alice
r ZINCRBY board 10 carol
r ZADD board 90 dave
r ZCARD board
```

```text
(integer) 3
(integer) 0
"300"
"185"
(integer) 1
(integer) 4
```

## Part 2. Ranks and ranges

```bash
r ZRANGE board 0 -1
r ZRANGE board 0 1 REV WITHSCORES       # top two
r ZRANK board alice
r ZREVRANK board alice
r ZRANGE board 100 300 BYSCORE
r ZCOUNT board '(100' '(300'            # "(" excludes the boundary
```

```text
1) "dave"
2) "carol"
3) "bob"
4) "alice"
1) "alice"
2) "300"
3) "bob"
4) "250"
(integer) 3
(integer) 0
1) "carol"
2) "bob"
3) "alice"
(integer) 2
```

## Part 3. Removal

```bash
r ZREM board carol nope
r ZPOPMIN board
r ZPOPMAX board
r ZRANGE board 0 -1 WITHSCORES
```

```text
(integer) 1
1) "dave"
2) "90"
1) "alice"
2) "300"
1) "bob"
2) "250"
```

## Part 4. A sliding window

The time is the score of an element: old entries are removed by a score range.

```bash
r ZADD hits 1000 a 1005 b 1055 c 1065 d
r ZREMRANGEBYSCORE hits -inf 1005
r ZCARD hits                             # requests within the last 60 seconds
```

```text
(integer) 4
(integer) 2
(integer) 2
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
