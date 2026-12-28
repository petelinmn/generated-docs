---
title: "Practicum: probabilistic and special types"
lang: en
track: redis
kind: module
doc: practice
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, geospatial, bloom-filter, probabilistic]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Practicum: probabilistic and special types

🌐 [Русский](practice.ru.md) · **English**

HyperLogLog, bitmaps, geospatial data and the Bloom filter. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. HyperLogLog: how many unique

```bash
r PFADD visitors alice bob carol
r PFADD visitors alice dave
r PFCOUNT visitors
r PFADD v2 dave erin frank
r PFMERGE all visitors v2
r PFCOUNT all
for i in $(seq 1 100000); do echo "PFADD big u$i"; done | docker exec -i redis-practice redis-cli --pipe | tail -1
r PFCOUNT big                       # about 100000, with an error under 1%
r MEMORY USAGE big
```

```text
(integer) 1
(integer) 1
(integer) 4
(integer) 1
OK
(integer) 6
errors: 0, replies: 100000
(integer) 100425
(integer) 14358
```

## Part 2. Bitmaps

```bash
r SETBIT active:mon 1 1
r SETBIT active:mon 5 1
r SETBIT active:tue 5 1
r SETBIT active:tue 7 1
r BITCOUNT active:mon
r BITOP AND both active:mon active:tue
r BITCOUNT both
```

```text
(integer) 0
(integer) 0
(integer) 0
(integer) 0
(integer) 2
(integer) 1
(integer) 1
```

## Part 3. Geospatial data

```bash
r GEOADD cities 13.361389 38.115556 Palermo 15.087269 37.502669 Catania
r GEODIST cities Palermo Catania km
r GEOSEARCH cities FROMLONLAT 15 37 BYRADIUS 200 km ASC WITHDIST
```

```text
(integer) 2
"166.2742"
1) 1) "Catania"
   2) "56.4413"
2) 1) "Palermo"
   2) "190.4424"
```

## Part 4. The Bloom filter

```bash
r BF.RESERVE seen 0.01 1000
r BF.ADD seen alice
r BF.EXISTS seen alice
r BF.EXISTS seen bob                 # 0 means definitely absent
r BF.MADD seen carol dave
r BF.MEXISTS seen carol nobody
```

```text
OK
(integer) 1
(integer) 1
(integer) 0
1) (integer) 1
2) (integer) 1
1) (integer) 1
2) (integer) 0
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
