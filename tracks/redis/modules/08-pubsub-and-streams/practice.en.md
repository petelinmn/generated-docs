---
title: "Practicum: Pub/Sub and streams"
lang: en
track: redis
kind: module
doc: practice
slug: 08-pubsub-and-streams
part: 2
tags: [redis, pubsub, streams, xadd, xread, consumer-groups, xack]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Practicum: Pub/Sub and streams

🌐 [Русский](practice.ru.md) · **English**

Fire-and-forget publishing and streams with consumer groups and acknowledgements. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. Pub/Sub

```bash
r PUBLISH news lost                       # nobody listens: the message is gone
docker exec redis-practice sh -c 'timeout 3 redis-cli SUBSCRIBE news > /tmp/sub.txt' &
sleep 1; r PUBLISH news hello; wait
docker exec redis-practice cat /tmp/sub.txt
```

```text
(integer) 0
(integer) 1
subscribe
news
1
message
news
hello
```

## Part 2. A stream

```bash
r XADD orders 1-0 item apple qty 2
r XADD orders 2-0 item pear qty 1
r XLEN orders
r XADD orders 1-0 item old                # ids only grow
r XRANGE orders - + COUNT 1
r XREAD STREAMS orders 1-0
```

```text
"1-0"
"2-0"
(integer) 2
(error) ERR The ID specified in XADD is equal or smaller than the target stream top item
1) 1) "1-0"
   2) 1) "item"
      2) "apple"
      3) "qty"
      4) "2"
1) 1) "orders"
   2) 1) 1) "2-0"
         2) 1) "item"
            2) "pear"
            3) "qty"
            4) "1"
```

## Part 3. A consumer group

```bash
for i in 1 2 3 4; do r XADD jobs $i-0 task $i > /dev/null; done
r XGROUP CREATE jobs workers 0
r XREADGROUP GROUP workers alice COUNT 2 STREAMS jobs '>'
r XREADGROUP GROUP workers bob COUNT 1 STREAMS jobs '>'
r XPENDING jobs workers
r XACK jobs workers 1-0
r XREADGROUP GROUP workers alice STREAMS jobs 0       # what alice has not acknowledged
```

```text
OK
1) 1) "jobs"
   2) 1) 1) "1-0"
         2) 1) "task"
            2) "1"
      2) 1) "2-0"
         2) 1) "task"
            2) "2"
1) 1) "jobs"
   2) 1) 1) "3-0"
         2) 1) "task"
            2) "3"
1) (integer) 3
2) "1-0"
3) "3-0"
4) 1) 1) "alice"
      2) "2"
   2) 1) "bob"
      2) "1"
(integer) 1
1) 1) "jobs"
   2) 1) 1) "2-0"
         2) 1) "task"
            2) "2"
```

## Part 4. Claiming stuck messages

```bash
sleep 2
r XAUTOCLAIM jobs workers bob 1000 0                  # idle for more than 1 s: move to bob
r XPENDING jobs workers - + 10
```

```text
1) "0-0"
2) 1) 1) "2-0"
      2) 1) "task"
         2) "2"
   2) 1) "3-0"
      2) 1) "task"
         2) "3"
3) (empty array)
1) 1) "2-0"
   2) "bob"
   3) (integer) 432
   4) (integer) 3
2) 1) "3-0"
   2) "bob"
   3) (integer) 432
   4) (integer) 2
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
