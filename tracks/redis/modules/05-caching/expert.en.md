---
title: "Caching: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 05-caching
part: 1
tags: [redis, caching, eviction, maxmemory, lru, lfu, client-tracking]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Caching: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~2 h

## Reference

### Eviction policies

`maxmemory-policy` (default `noeviction`; change at runtime with `CONFIG SET`):

| Policy | Candidates | Chooses |
|---|---|---|
| `noeviction` | — | evicts nothing; writes that would add data fail with `OOM`, reads and `DEL` work |
| `allkeys-lru` | all keys | approximately the least recently used |
| `allkeys-lfu` | all keys | approximately the least frequently used |
| `allkeys-random` | all keys | a random key |
| `volatile-lru` | keys with a TTL | approximately the least recently used |
| `volatile-lfu` | keys with a TTL | approximately the least frequently used |
| `volatile-random` | keys with a TTL | a random key |
| `volatile-ttl` | keys with a TTL | the one closest to expiry |

With a `volatile-*` policy and no key that has a TTL, the server behaves like `noeviction`.

### Configuration

| Setting | Default (8.12.2) | Meaning |
|---|---|---|
| `maxmemory` | `0` (no limit) | data limit in bytes (units like `2gb` accepted) |
| `maxmemory-policy` | `noeviction` | see above |
| `maxmemory-samples` | `5` | keys sampled per eviction for LRU, LFU and `volatile-ttl`; higher is closer to exact and slower |
| `maxmemory-eviction-tenacity` | `10` | how much effort an eviction cycle may spend (higher = more CPU, more freed per cycle) |
| `lfu-log-factor` | `10` | how fast the LFU counter saturates |
| `lfu-decay-time` | `1` | minutes without access before the LFU counter decays |
| `lazyfree-lazy-eviction` | `no` | free evicted values in a background thread |
| `tracking-table-max-keys` | `1000000` | cap on keys remembered for client tracking |

### Client tracking (`CLIENT TRACKING`)

| Option | Effect |
|---|---|
| `ON` / `OFF` | enable or disable tracking for this connection |
| `REDIRECT id` | send invalidations to another connection (needed on RESP2: it must subscribe to `__redis__:invalidate`) |
| `BCAST` | broadcast mode: notify about every key matching the prefixes, no server-side table |
| `PREFIX p` | with `BCAST`, only keys that start with `p` (repeatable) |
| `OPTIN` | track only the next read after `CLIENT CACHING YES` |
| `OPTOUT` | track everything except the next read after `CLIENT CACHING NO` |
| `NOLOOP` | do not notify this connection about its own writes |

## Internals

### When eviction runs

Before executing a command that may add data, Redis checks `used_memory` against `maxmemory`. If it is above the limit, it evicts keys, using the policy, until memory is below the limit or it gives up for this cycle; if it cannot get under, a command flagged as using memory fails with `OOM command not allowed when used memory > 'maxmemory'.` Memory used by replication and AOF buffers is not counted, so leave headroom below the physical RAM.

### Approximated LRU and LFU

Exact LRU needs a linked list over all keys, which costs memory. Redis keeps a small timestamp in each object and, to evict, **samples** `maxmemory-samples` random keys and removes the best candidate among them. Five samples is close to true LRU on typical access patterns; 10 is closer, at a CPU price.

LFU keeps in the same field a logarithmic 8-bit counter and a last-decrement time. New keys start at 5, so a fresh key is not evicted instantly. The counter grows probabilistically (`lfu-log-factor` controls it) and decays by one for every `lfu-decay-time` minutes without access. `OBJECT FREQ` shows it, and only under an LFU policy:

```text
> CONFIG SET maxmemory-policy allkeys-lfu
OK
> OBJECT FREQ hot            (after 50 reads)
(integer) 7
> OBJECT FREQ cold           (never read)
(integer) 5
> CONFIG SET maxmemory-policy allkeys-lru
OK
> OBJECT FREQ hot
(error) ERR An LFU maxmemory policy is not selected, access frequency not tracked. Please note that when switching between policies at runtime LRU and LFU data will take some time to adjust.
```

LFU resists one-time scans (a rarely used key does not look "recent"), while LRU favours whatever was touched last.

### Replication

Eviction on a primary generates `DEL` commands for the replicas, so replicas stay consistent; replicas do not evict on their own by default (`replica-ignore-maxmemory yes`). Size `maxmemory` on both for a failover.

### How tracking works

In normal mode the server remembers, per tracked key, which connections read it (a table capped by `tracking-table-max-keys`). When the key is modified, expires or is evicted, each remembered connection gets one `invalidate` push and the entry is forgotten, so the client must read the key again to be told about the next change. In `BCAST` mode there is no table: every matching change is pushed to every connection that registered the prefix.

## Gotchas

### 1. `noeviction` is the default, and a full instance stops accepting writes

```text
> SET new v
OOM command not allowed when used memory > 'maxmemory'.
> GET k0
"xxxxx..."
> DEL k0
(integer) 1
> SET new v
OOM command not allowed when used memory > 'maxmemory'.
```

Reads and deletes keep working, and a single `DEL` of a small key frees too little to let writes in again. Only a policy or more memory fixes it.

### 2. `maxmemory` below current usage

Setting `maxmemory 3mb` on an instance that already uses 5.4 MB made even the first write fail. `maxmemory` is a limit on the whole dataset plus overhead, not an allowance on top of it.

### 3. A `volatile-*` policy needs TTLs

With `volatile-lru` and 1902 keys without TTL, the instance filled and rejected writes. Evicting is only allowed among keys that have an expiration.

### 4. `OBJECT FREQ` fails under LRU

See the error above; the same holds for `OBJECT IDLETIME` under LFU. Switching policies at runtime needs time before the per-key data is meaningful.

### 5. A tracked key is notified once

After the first `invalidate` the table forgets the key. A client that does not read it again never hears of the next change.

### 6. Counters are per server

`keyspace_hits` and `keyspace_misses` count every lookup by every client, including those that are not cache reads. Compute a per-feature hit ratio in your application.

## Trade-offs and alternatives

| Question | Choices |
|---|---|
| Refresh | TTL only · explicit invalidation · write-through (update cache with the source) · write-behind (cache first, source later, risky) |
| Stampede | lock · single flight · early refresh · stale-while-revalidate |
| Memory | `allkeys-lru` (general) · `allkeys-lfu` (hot set, scans) · `volatile-*` (mixed instance) |
| Where | shared Redis · in-process cache · both with client tracking |
| Consistency | accept staleness (TTL) · invalidate on write · version keys |

## Interview questions

<details><summary>1. What does Redis do at `maxmemory` with the default policy?</summary>

`noeviction`: commands that would add data fail with an `OOM` error; reads and deletes still work.

</details>

<details><summary>2. How does Redis approximate LRU, and why?</summary>

It samples `maxmemory-samples` random keys (5 by default) and evicts the least recently used of them, avoiding a per-key linked list and its memory cost.

</details>

<details><summary>3. LRU or LFU for a cache that sees occasional full scans?</summary>

LFU: a scan touches keys once, which LRU treats as recent but LFU treats as rarely used.

</details>

<details><summary>4. What is a cache stampede and how do you prevent it?</summary>

Many requests recomputing the same missing key at once. Prevent it with a short lock (`SET NX PX`), single flight inside a process, early refresh before expiry, or serving stale data while one request refreshes.

</details>

<details><summary>5. Why add jitter to a TTL?</summary>

So that keys written together do not expire together and cause a burst of misses.

</details>

<details><summary>6. What is negative caching?</summary>

Storing a short-lived "not found" marker so repeated requests for a missing record do not hit the database each time.

</details>

<details><summary>7. How does client-side caching work in Redis?</summary>

With `CLIENT TRACKING` (RESP3, or RESP2 with `REDIRECT`) the server remembers which keys a connection read and sends an `invalidate` push when one changes; the client drops its local copy. `BCAST` mode notifies by key prefix without a server-side table.

</details>

<details><summary>8. Why is a `volatile-lru` instance able to run out of memory?</summary>

It only evicts keys that have a TTL. If most keys have none, there is nothing to evict and writes fail.

</details>

<details><summary>9. Are replica and AOF buffers counted against `maxmemory`?</summary>

No, so set `maxmemory` below the physical RAM to leave room for them.

</details>

<details><summary>10. How do you measure whether a cache works?</summary>

The hit ratio from `keyspace_hits`/`keyspace_misses` (or your own per-feature counters), `evicted_keys`, latency and memory. A low ratio or high eviction means a poor TTL, keys or size.

</details>

<details><summary>11. Cache-aside versus write-through?</summary>

Cache-aside: the application reads the cache and loads on a miss, deleting on writes. Write-through: every write updates the cache and the source together, so reads are warm, at the cost of write latency and caching data that may never be read.

</details>

<details><summary>12. Why delete a key on update rather than overwrite it?</summary>

Overwriting needs the same serialization and can race with a concurrent reader that loads old data and stores it after your write. Deleting lets the next read load fresh data; the race window still exists, so keep the TTL as a backstop.

</details>

## Cheat sheet

```text
SET k v EX 60 [NX]        GET k      DEL k       TTL k
CONFIG SET maxmemory 2gb  CONFIG SET maxmemory-policy allkeys-lru
INFO stats  -> keyspace_hits keyspace_misses evicted_keys expired_keys
OBJECT FREQ k (LFU only)  MEMORY USAGE k
HELLO 3  CLIENT TRACKING on [BCAST PREFIX p] [NOLOOP]
```

## Related materials

- Previous: [advanced theory](advanced.en.md). Next: [06 · Persistence](../06-persistence/overview.en.md).
- [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [09 · Replication and Sentinel](../09-replication-and-sentinel/overview.en.md); [Recipe: distributed lock](../../recipes/distributed-lock/overview.en.md).

## Sources

- [Key eviction](https://redis.io/docs/latest/develop/reference/eviction/)
- [Client-side caching](https://redis.io/docs/latest/develop/clients/client-side-caching/), [`CLIENT TRACKING`](https://redis.io/docs/latest/commands/client-tracking/)
- [`OBJECT FREQ`](https://redis.io/docs/latest/commands/object-freq/), [`INFO`](https://redis.io/docs/latest/commands/info/)
