---
title: "A distributed lock on Redis"
lang: en
track: redis
kind: recipe
doc: overview
slug: distributed-lock
part: 2
levels: [1, 2, 3, 4]
tags: [distributed-lock, redis, set-nx, fencing-token, lease]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# A distributed lock on Redis

🌐 [Русский](overview.ru.md) · **English**

## In brief

The recipe: guarantee that at any moment only one process out of many does some piece of work. A lock is a key created with `SET key token NX PX ttl`: `NX` — only if the key does not exist, `PX` — the lease time, the token — a unique identifier of the owner. A lock must be released only with your own token. A Redis lock is a **lease**: once the time is up, someone else can take it, so for critical data you also need a **fencing token**.

## Key ideas

- Acquire: `SET lock token NX PX ttl`; the reply `OK` — acquired, `nil` — busy.
- A lifetime is mandatory: a crashed owner must not block the key forever.
- The token is random and unique: you may release and renew only your own lock.
- Release: `DELEX key IFEQ token` (Redis 8.4+) or a Lua "check and delete" script.
- A plain `DEL` is dangerous: after the lease expires it deletes someone else's lock.
- A lock with a lease does not guarantee mutual exclusion across long pauses — fencing tokens are needed.

## Minimal example

```python
import uuid
token = uuid.uuid4().hex
print(r.set("lock:a", token, nx=True, px=3000))      # True — acquired
print(r.set("lock:a", "other", nx=True, px=3000))    # None — busy
print(r.execute_command("DELEX", "lock:a", "IFEQ", token))   # 1 — released
```

## When to use and when not to

- ✅ Efficiency: not doing expensive work twice (for example, a cache recomputation).
- ✅ A single executor of a periodic task.
- ❌ Correctness at any price (money, data consistency): the lease can expire, and when the master fails the lock can vanish. You need fencing tokens or transactions in the data store itself.
- ❌ If idempotency or optimistic locking is enough ([`WATCH`](../../modules/07-transactions-and-scripting/overview.en.md)).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | acquire, lifetime, safe release |
| [2. Advanced](advanced.en.md) | renewal, waiting, lease expiry, fencing tokens |
| [3. Expert](expert.en.md) | reference, gotchas, limits of the idea, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |

## Related materials

- Modules: [02 · Strings and keys](../../modules/02-strings-and-keys/overview.en.md); [05 · Caching](../../modules/05-caching/overview.en.md); [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md); [09 · Replication and Sentinel](../../modules/09-replication-and-sentinel/overview.en.md).
- Nearby: [the rate limiter recipe](../rate-limiter/overview.en.md).
- Other tracks: [consensus and coordination](../../../system-design/modules/12-consensus-and-coordination/overview.en.md).
The client used in the examples: [redis-py](../../libraries/redis-py/overview.en.md).
