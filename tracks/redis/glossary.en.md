---
title: "Glossary: Redis"
lang: en
track: redis
kind: track
doc: glossary
slug: redis
tags: [redis, glossary]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Glossary: Redis

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## TTL

<!-- match: =TTL, PTTL, `EXPIRE`, `PEXPIRE` -->

A key's time to live: once it runs out Redis stops returning the key and deletes it (lazily on access and by a background cycle). [More](modules/01-redis-basics/basics.en.md)

## RESP

<!-- match: =RESP, RESP2, RESP3 -->

The Redis text protocol: type prefixes (`+`, `-`, `:`, `$`, `*`); RESP3 is enabled with `HELLO 3` and adds maps, sets, null and doubles. [More](modules/15-internals/basics.en.md)

## Event loop

<!-- match: event loop, event loops -->

The server's main loop: a multiplexer (`epoll`) waits for ready sockets, and the main thread runs commands one at a time. [More](modules/15-internals/basics.en.md)

## RDB

<!-- match: =RDB -->

A snapshot of the data in a file on disk: compact and fast to restore, but it loses writes made after the last snapshot. [More](modules/06-persistence/basics.en.md)

## AOF

<!-- match: =AOF -->

An append-only log of commands: more durable than a snapshot, restored by replaying the commands. [More](modules/06-persistence/basics.en.md)

## Pipeline

<!-- match: pipeline, pipelines, pipelining -->

Sending several commands in a row without waiting for each reply: it saves network round trips. [More](modules/13-performance-and-memory/basics.en.md)

## Lua script

<!-- match: `EVAL`, `EVALSHA`, Lua script, Lua scripts -->

A Lua program that runs on the server atomically: other commands cannot interleave. [More](modules/07-transactions-and-scripting/basics.en.md)

## MULTI transaction

<!-- match: `MULTI`, `EXEC`, `WATCH` -->

A group of commands executed in a row; `WATCH` gives optimistic locking. There is no rollback on an error. [More](modules/07-transactions-and-scripting/basics.en.md)

## Replica

<!-- match: replica, replicas -->

A copy of the master's data that receives the stream of changes from it. Replication is asynchronous. [More](modules/09-replication-and-sentinel/basics.en.md)

## Sentinel

<!-- match: =Sentinel, Sentinels -->

A separate process that watches the master and promotes a replica on failure. [More](modules/09-replication-and-sentinel/basics.en.md)

## Hash slot

<!-- match: hash slot, hash slots -->

One of the 16384 parts of the Redis Cluster key space; each node owns a set of slots. [More](modules/10-cluster/basics.en.md)

## ACL

<!-- match: =ACL, ACLs -->

An access control list: each user has their own commands, keys and channels. [More](modules/14-security-and-operations/basics.en.md)

## Eviction

<!-- match: eviction, evict, evicted -->

Removing keys when memory reaches `maxmemory`; the policy (`allkeys-lru`, `noeviction`, …) decides which ones to remove. [More](modules/05-caching/basics.en.md)

## LRU and LFU

<!-- match: =LRU, =LFU -->

Eviction policies: remove the least recently used (LRU) or least frequently used (LFU) keys. In Redis both are approximate. [More](modules/15-internals/advanced.en.md)

## Cache-aside

<!-- match: cache-aside -->

A caching pattern: the application reads from the cache, on a miss takes the data from the source and puts it into the cache. [More](modules/05-caching/basics.en.md)

## Stampede

<!-- match: stampede, cache stampede -->

Many clients miss the same key at once and all go to the source. [More](modules/05-caching/advanced.en.md)

## Hot key

<!-- match: hot key, hot keys -->

A key that receives a disproportionately large share of the load. [More](modules/14-security-and-operations/advanced.en.md)

## Big key

<!-- match: big key, big keys -->

A key with a very large value or collection: reading and deleting it blocks the server. [More](modules/13-performance-and-memory/basics.en.md)

## Streams

<!-- match: =Streams, =Stream, `XADD`, `XREADGROUP` -->

A log-like data structure: entries with IDs, consumer groups and acknowledgements. [More](modules/08-pubsub-and-streams/basics.en.md)

## Pub/Sub

<!-- match: =Pub/Sub, pub/sub -->

Publishing messages to channels without storing them: a subscriber gets only what arrived while it was connected. [More](modules/08-pubsub-and-streams/basics.en.md)

## Sorted set

<!-- match: sorted set, sorted sets, ZSET -->

A set of unique elements with a numeric score, ordered by it. [More](modules/04-sorted-sets/basics.en.md)

## HyperLogLog

<!-- match: =HyperLogLog, HLL -->

A probabilistic structure for counting unique elements in little memory with an error of about a percent. [More](modules/11-probabilistic-and-special-types/basics.en.md)

## Bloom filter

<!-- match: Bloom filter, Bloom filters -->

A probabilistic structure: the answer is "definitely not" or "possibly yes"; false positives are possible, false negatives are not. [More](modules/11-probabilistic-and-special-types/basics.en.md)

## Listpack

<!-- match: listpack -->

A compact flat encoding of small hashes, lists and sets; as they grow Redis switches the encoding. [More](modules/13-performance-and-memory/basics.en.md)

## Copy-on-write

<!-- match: copy-on-write -->

An OS technique: after `fork` processes share memory pages and copy them only on change. This is how an RDB snapshot is made. [More](modules/06-persistence/basics.en.md)

## Fencing token

<!-- match: fencing token, fencing tokens -->

An increasing number issued with a lock; the resource rejects writes carrying a stale number. [More](recipes/distributed-lock/advanced.en.md)

## Lease

<!-- match: lease, leases -->

A lock with a limited lifetime: after it runs out another client may take it. [More](recipes/distributed-lock/basics.en.md)

## Token bucket

<!-- match: token bucket -->

A rate-limiting algorithm: the bucket refills at a constant rate and a request takes a token. [More](recipes/rate-limiter/advanced.en.md)

## ACL selector

<!-- match: selector, selectors -->

An independent set of "commands + keys" in an ACL user's rules; it grants additional permissions. [More](modules/14-security-and-operations/advanced.en.md)

## Vector set

<!-- match: vector set, vector sets, `VADD`, `VSIM` -->

A Redis type for storing vectors and finding the nearest ones by similarity. [More](modules/12-json-search-and-vectors/basics.en.md)

## Redis module

<!-- match: RediSearch, RedisJSON, RedisBloom, RedisTimeSeries -->

Extensions shipped with Redis 8: search, JSON, probabilistic structures, time series. [More](modules/12-json-search-and-vectors/basics.en.md)
