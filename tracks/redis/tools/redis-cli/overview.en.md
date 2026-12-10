---
title: "redis-cli"
lang: en
track: redis
kind: library
doc: overview
slug: redis-cli
part: 2
levels: [1, 2, 3, 4]
tags: [redis-cli, redis, cli, scan, bigkeys, latency, mass-insertion]
versions: "Redis 8.12.2; redis-cli 8.12.2"
status: draft
updated: 2026-12-10
---

# redis-cli

🌐 [Русский](overview.ru.md) · **English**

## In short

`redis-cli` is the command-line client that ships with Redis. It works as an interactive shell with hints and help, runs a single command for shell scripts, and includes a set of diagnostic modes: finding keys without blocking, analyzing big keys and memory, measuring latency, statistics, mass insertion and taking an RDB snapshot.

## Key ideas

- Two modes: interactive (no command in the arguments) and single command (`redis-cli GET k`).
- The output format depends on whether stdout is a terminal: in a terminal `(integer) 1`, in a pipe `1`. Explicitly: `--raw`, `--no-raw`, `--csv`, `--json`.
- A Redis error gives exit code 0 by default; scripts need `-e`.
- `--scan --pattern` instead of `KEYS`: a cursor walk does not block the server.
- `--bigkeys` (elements), `--memkeys` (memory), `--keystats` (top and percentiles) — finding big keys.
- `--latency`, `--stat`, `MONITOR` for diagnostics; `--pipe` for fast loading; `--eval` for Lua scripts from a file.
- The password goes through `REDISCLI_AUTH` or `--askpass`, not `-a`.

## Minimal example

```bash
redis-cli FLUSHALL
redis-cli PING
redis-cli SET greeting "hello world"
redis-cli GET greeting
redis-cli INCR visits
```

```text
OK
PONG
OK
hello world
1
```

The commands run in the shell of the track's container (`docker exec -it learn-redis sh`); the output is raw because stdout is not a terminal.

## When to use it and when not

- ✅ Checking a connection and data, running a one-off command.
- ✅ Diagnostics on a running server: latency, big keys, the command stream.
- ✅ Simple shell scripts, cron, mass insertion via `--pipe`.
- ❌ Logic with branches, retries and arbitrary key names is easier and more reliable in a client library ([redis-py](../../libraries/redis-py/overview.en.md)).
- ❌ Browsing data with a mouse — that is what the Redis Insight GUI is for.

## Material levels

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | modes, output format, connecting, `-x`, `-e`, `-r`, `HELP` |
| [2. Advanced](advanced.en.md) | `--scan`, `--bigkeys`/`--memkeys`/`--keystats`, latency, `--stat`, `MONITOR`, CSV/JSON, `--eval`, `--pipe` |
| [3. Expert](expert.en.md) | flag reference, protocol, `--rdb`, authentication, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |

## Related materials

- Modules: [01 · Redis basics](../../modules/01-redis-basics/overview.en.md); [13 · Performance and memory](../../modules/13-performance-and-memory/overview.en.md); [14 · Security and operations](../../modules/14-security-and-operations/overview.en.md).
- Nearby: [redis-py](../../libraries/redis-py/overview.en.md), the Python client.
- Other tracks: [Kafka CLI](../../../kafka/tools/kafka-cli/overview.en.md); [psql](../../../postgresql/tools/psql/overview.en.md); [sqlcmd](../../../mssql/tools/sqlcmd/overview.en.md).
- [clickhouse-client — the ClickHouse command-line client](../../../clickhouse/tools/clickhouse-client/overview.en.md)
