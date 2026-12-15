---
title: "Redis"
lang: en
track: redis
kind: track
doc: overview
slug: redis
tags: [redis, in-memory, key-value, cache, data-structures, nosql]
versions: "Redis 8.12; redis-cli 8.12; Python redis-py"
default_level: 4
status: draft
updated: 2026-12-09
---

# Redis

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Redis is an in-memory data structure server. Clients send commands over a simple text protocol (RESP), and the server keeps strings, lists, hashes, sets, sorted sets, streams and other structures in RAM and runs each command atomically on one main thread. That makes operations take microseconds, so Redis is used as a cache, a session store, a counter and rate limiter, a lightweight queue, a leaderboard and a message bus, and, with the modules built into Redis 8, as a JSON, full-text and vector search store.

Redis is not just a cache. It can persist data to disk (RDB snapshots and the AOF log), replicate to other nodes, fail over automatically (Sentinel) and shard data across nodes (Cluster). The track starts with the commands and data structures, then covers caching, persistence, transactions, replication and clustering, and ends with memory, performance, security and internals.

**Prerequisites:** a terminal and basic knowledge of how a client talks to a server. The [Linux track](../linux/overview.en.md) and the [Docker track](../docker/overview.en.md) help, but are not required.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Server | `redis:8` in Docker: `docker run -d --name learn-redis -p 6379:6379 redis:8` (the examples were run on Redis 8.12.2) |
| CLI | `redis-cli` inside the container: `docker exec -it learn-redis redis-cli` |
| Example language | `redis-cli` commands; the Python `redis-py` client where the client matters |
| Examples in the text | the replies are copied from a real run; the `> ` prefix marks the command you type, lines without it are the reply |
| Module code | levels 1–4 have no `code/`; for levels 5–6 as in the Python track: `code/` with `pyproject.toml`, `examples/`, `solutions/`, `tests/` |
| Run all module tests | `uv run pytest` inside `code/` (tests that need a live server are marked `integration` and are skipped without `localhost:6379`) |
| Disposable server | `docker rm -f learn-redis` removes the server and its data |

> Do not expose a Redis port to the internet. A fresh server without a password accepts commands from anyone who can reach the port; see the security module.

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Default detail level for modules: **4** (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Redis basics](modules/01-redis-basics/overview.en.md) — the model, redis-cli, keys, types, expiration, databases
- [02 · Strings and keys](modules/02-strings-and-keys/overview.en.md) — string commands, counters, bit-level tricks, key design, `SCAN`
- [03 · Hashes, lists and sets](modules/03-hashes-lists-and-sets/overview.en.md) — objects, queues and stacks, unique collections, set algebra
- [04 · Sorted sets](modules/04-sorted-sets/overview.en.md) — scores, ranges, leaderboards, time-ordered indexes
- [05 · Caching](modules/05-caching/overview.en.md) — cache-aside, TTL, `maxmemory` and eviction, stampede protection

### Part 2. Advanced topics

- [06 · Persistence](modules/06-persistence/overview.en.md) — RDB, AOF, fsync policies, rewrites, backups
- [07 · Transactions and scripting](modules/07-transactions-and-scripting/overview.en.md) — `MULTI`, `WATCH`, Lua scripts, functions, atomic patterns
- [08 · Pub/Sub and streams](modules/08-pubsub-and-streams/overview.en.md) — channels, streams, consumer groups, acknowledgements
- [09 · Replication and Sentinel](modules/09-replication-and-sentinel/overview.en.md) — replicas, failover, consistency guarantees
- [10 · Redis Cluster](modules/10-cluster/overview.en.md) — hash slots, resharding, multi-key limits
- [11 · Probabilistic and special types](modules/11-probabilistic-and-special-types/overview.en.md) — bitmaps, HyperLogLog, geo, Bloom and cuckoo filters, Top-K

### Part 3. Expert topics

- [12 · JSON, search and vectors](modules/12-json-search-and-vectors/overview.en.md) — JSON documents, the query engine, vector sets
- [13 · Performance and memory](modules/13-performance-and-memory/overview.en.md) — pipelining, big keys, memory encodings, `SLOWLOG`, latency, I/O threads
- [14 · Security and operations](modules/14-security-and-operations/overview.en.md) — ACL, TLS, configuration, monitoring, upgrades
- [15 · Internals](modules/15-internals/overview.en.md) — the event loop, RESP, object encodings, expiration and eviction algorithms

## Libraries and tools

- [redis-py](libraries/redis-py/overview.en.md) — the Python client
- [redis-cli](tools/redis-cli/overview.en.md) — the command line client and its modes

## Recipes

- [Rate limiter](recipes/rate-limiter/overview.en.md) — fixed window, sliding window and token bucket on Redis
- [Distributed lock](recipes/distributed-lock/overview.en.md) — `SET NX PX`, safe unlock, the limits of the idea

## Related tracks

- [PostgreSQL](../postgresql/overview.en.md) — the usual source of truth behind a Redis cache
- [Kafka](../kafka/overview.en.md) and [RabbitMQ](../rabbitmq/overview.en.md) — heavier brokers; compare them with streams and Pub/Sub
- [System design](../system-design/overview.en.md) — [caching](../system-design/modules/03-caching/overview.en.md) as a design technique
- [Kubernetes](../kubernetes/overview.en.md) — running Redis in a cluster
- [Algorithms](../algorithms/overview.en.md) — [probabilistic structures](../algorithms/modules/15-probabilistic-structures/overview.en.md) behind HyperLogLog and Bloom filters
- [C# caching recipe](../csharp/recipes/caching/overview.en.md) — Redis as a distributed cache for .NET
- [Identity · Sessions and cookies](../identity/modules/03-sessions-and-cookies/overview.en.md)
- [Database internals](../databases-internals/overview.en.md) — pages, WAL, MVCC, replication and sharding from the inside

## Sources

- Official documentation: [Redis documentation](https://redis.io/docs/latest/)
- [Redis commands reference](https://redis.io/docs/latest/commands/)
- [Redis Open Source 8.0 release notes](https://redis.io/docs/latest/operate/oss_and_stack/stack-with-enterprise/release-notes/redisce/redisos-8.0-release-notes/)
