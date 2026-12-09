---
title: "A distributed lock on Redis: basics"
lang: en
track: redis
kind: recipe
doc: basics
slug: distributed-lock
part: 2
tags: [distributed-lock, redis, set-nx, lease]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# A distributed lock on Redis: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Strings and keys](../../modules/02-strings-and-keys/overview.en.md) · **Time:** ~1 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0 (address `127.0.0.1`).

## Why this matters

Several application instances must do a task once: for example, one recomputes a cache while the rest wait. Redis serves as the shared arbiter: whoever creates the key first is the owner.

## Acquiring the lock

```python
import redis, time, uuid
r = redis.Redis(host="127.0.0.1", decode_responses=True)

token = uuid.uuid4().hex
print("acquire", r.set("lock:a", token, nx=True, px=3000))
print("again", r.set("lock:a", "other", nx=True, px=3000))
```

```text
acquire True
again None
```

- `NX` — write only if the key does not exist;
- `PX 3000` — the key disappears in 3 seconds: the lease time;
- the value — a unique token of the owner.

Acquisition and the lifetime are set by **one** command: the pair "`SETNX` and then `EXPIRE`" would leave the lock forever if a failure came between them.

## Safe release

You must release only your own lock. Redis 8.4+ has a conditional delete:

```python
print(r.execute_command("DELEX", "lock:a", "IFEQ", "wrong"))   # 0 — not yours
print(r.exists("lock:a"))                                       # 1 — still locked
print(r.execute_command("DELEX", "lock:a", "IFEQ", token))     # 1 — released
```

```text
0
1
1
```

Before version 8.4 a Lua script did the same:

```python
REL = r.register_script(
    "if redis.call('GET',KEYS[1])==ARGV[1] then return redis.call('DEL',KEYS[1]) else return 0 end")
```

## Why not a plain `DEL`

If the lease has run out and the owner does not know it, its `DEL` deletes the lock of the new owner:

```python
r.set("lock:b", "A", nx=True, px=100); time.sleep(0.2)   # A's lease expired
r.set("lock:b", "B", nx=True, px=5000)                   # B acquired
r.delete("lock:b")                                       # A releases blindly
print(r.exists("lock:b"))
```

```text
0
```

B's lock is gone. The token and a conditional release protect against this.

## Common beginner mistakes

- ❌ A lock without a lifetime → ✅ always `PX`.
- ❌ `SETNX`, then `EXPIRE` → ✅ one command `SET … NX PX`.
- ❌ Releasing with `DEL` → ✅ `DELEX … IFEQ token` or a script.
- ❌ The same token for everyone → ✅ a random one per acquisition.

## Related materials

- Next: [advanced theory](advanced.en.md). [Recipe: rate limiter](../rate-limiter/overview.en.md).
- [05 · Caching](../../modules/05-caching/overview.en.md): protection against a "stampede" on a cache miss.

## Sources

- [`SET`](https://redis.io/docs/latest/commands/set/), [`DELEX`](https://redis.io/docs/latest/commands/delex/)
- [Distributed locks with Redis](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/)
