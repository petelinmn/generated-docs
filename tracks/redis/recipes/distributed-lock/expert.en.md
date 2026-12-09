---
title: "A distributed lock on Redis: expert"
lang: en
track: redis
kind: recipe
doc: expert
slug: distributed-lock
part: 2
tags: [distributed-lock, redis, fencing-token, failover, redlock, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# A distributed lock on Redis: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~2 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0.

## Reference

| Operation | Command | Result |
|---|---|---|
| Acquire | `SET key token NX PX ttl` | `OK` / `nil` |
| Release (8.4+) | `DELEX key IFEQ token` | `1` / `0` |
| Release (earlier) | Lua: `GET` = token → `DEL` | `1` / `0` |
| Renew (8.4+) | `SET key token IFEQ token PX ttl` | `OK` / `nil` |
| Fencing token | `INCR counter` | an increasing number |

Condition compatibility: `SET … NX IFEQ …` together gives `ERR syntax error`; `SET … IFEQ` on a missing key returned `nil`; `DELEX … IFEQ` on a missing key returned `0`.

## Internals

### Why it works

The `SET NX PX` command is atomic: creating the key and the lifetime happen together, and Redis runs commands one at a time ([module 15](../../modules/15-internals/overview.en.md)), so of many simultaneous attempts exactly one succeeds.

### A lease, not ownership

The lock exists while the key lives. The lifetime ran out — the key vanished, and anyone can take the lock even if the previous owner is still working.

### Replication is asynchronous

> ⚠️ Verify: if the master fails after the acquisition but before the key reaches the replica, then after the replica is promoted there is no lock and another client will get it. This follows from asynchronous replication ([module 09](../../modules/09-replication-and-sentinel/overview.en.md)); the failure scenario was not reproduced here.

> ⚠️ Verify: the Redlock algorithm (acquiring on a majority of several independent nodes) and the debate about its guarantees — per the redis.io documentation and publications; it was not run here.

## Gotchas

### 1. A lock without a lifetime

After the owner crashes the key lives forever.

### 2. `SETNX` and `EXPIRE` separately

A failure between them leaves the lock without a lifetime.

### 3. Releasing with `DEL`

It deletes the new owner's lock (in the experiment `lock:b` disappeared).

### 4. One token for all

Any client can release and renew someone else's lock.

### 5. Expiry in the middle of the work

B acquires the lock while A is still working; on release A gets `0` (token mismatch), but it may already have written stale data.

### 6. Clocks and pauses

A process pause (garbage collector, a VM stop) longer than the lease breaks the assumption "I still own it". Fencing tokens protect the resource.

### 7. Critical data

A Redis lock suits efficiency; for correctness you need fencing tokens or transactions in the store itself.

### 8. The `NX` and `IFEQ` conditions do not combine

`SET k v NX IFEQ v` → `ERR syntax error`.

## Trade-offs and alternatives

| Approach | Pros | Cons |
|---|---|---|
| `SET NX PX` on one Redis | simple, fast | a lease, loss when the master fails |
| Redlock | tolerates failure of some nodes | complexity, disputed guarantees |
| A database lock (`SELECT … FOR UPDATE`, advisory lock) | consistent with the data | load on the database |
| A coordination service (ZooKeeper, etcd) | consensus, sessions | a separate system |
| Idempotency and optimistic locking (`WATCH`) | no locks | needs support in the data |

## Interview questions

<details><summary>1. How do you acquire a distributed lock in Redis?</summary>

`SET key token NX PX ttl`: the key is created only if it does not exist and immediately gets a lifetime.
</details>

<details><summary>2. Why is a token needed?</summary>

So you release and renew only your own lock.
</details>

<details><summary>3. What is wrong with `DEL` for release?</summary>

After the lease expires it deletes the new owner's lock.
</details>

<details><summary>4. How do you release a lock safely?</summary>

`DELEX key IFEQ token` (8.4+) or a Lua "check and delete" script.
</details>

<details><summary>5. How do you renew a lease?</summary>

`SET key token IFEQ token PX ttl`, if the lock is still yours.
</details>

<details><summary>6. What is a fencing token?</summary>

An increasing number issued with the lock; the resource rejects writes with an old number.
</details>

<details><summary>7. What happens if the owner hangs longer than the lease?</summary>

Another client gets the lock; without a fencing token both can write to the resource.
</details>

<details><summary>8. Why can a lock vanish when the master fails?</summary>

Replication is asynchronous: the key may not have reached the replica.
</details>

<details><summary>9. What is a Redis lock suitable for, and what not?</summary>

Suitable for efficiency (not doing work twice); for correctness you need fencing tokens or store transactions.
</details>

<details><summary>10. What are the alternatives?</summary>

Database locks, ZooKeeper/etcd, idempotency, optimistic locking.
</details>

## Cheat sheet

```text
acquire:  SET lock token NX PX ttl          → OK | nil
release:  DELEX lock IFEQ token             → 1 | 0
renew:    SET lock token IFEQ token PX ttl  → OK | nil
fencing:  INCR counter → pass token to the resource
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [15 · Internals](../../modules/15-internals/overview.en.md); [09 · Replication and Sentinel](../../modules/09-replication-and-sentinel/overview.en.md).

## Sources

- [Distributed locks with Redis](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/), [`SET`](https://redis.io/docs/latest/commands/set/), [`DELEX`](https://redis.io/docs/latest/commands/delex/)
