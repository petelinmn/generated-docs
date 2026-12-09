---
title: "A distributed lock on Redis: advanced"
lang: en
track: redis
kind: recipe
doc: advanced
slug: distributed-lock
part: 2
tags: [distributed-lock, redis, lease, fencing-token, renewal]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# A distributed lock on Redis: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0.

## Renewing the lease

If the work runs longer than the lease, the owner renews it, but only if the lock is still its own: `SET` with the `IFEQ` condition.

```python
print(r.execute_command("SET", "lock:a", token, "IFEQ", token, "PX", 5000))
print(r.execute_command("SET", "lock:a", token, "IFEQ", "wrong", "PX", 5000))
```

```text
OK
None
```

Renewal with someone else's token fails (`None`). For versions before 8.4 a Lua script does this with a `GET` check and `PEXPIRE`.

## Waiting for the lock

A simple way: retry after short pauses until you acquire it or the total time runs out.

```python
def acquire(key, ttl_ms, wait_s=5.0):
    token = uuid.uuid4().hex
    deadline = time.time() + wait_s
    while time.time() < deadline:
        if r.set(key, token, nx=True, px=ttl_ms):
            return token
        time.sleep(0.01)
    return None
```

It is useful to make the pause random and growing so that waiters do not hit the key all at once.

## Mutual exclusion

A check: 8 threads take the lock 20 times each, read a shared counter, wait and write the value + 1. The lock guarantees there are no lost updates:

```text
counter 160  violations 0
```

160 = 8 × 20, there were no simultaneous owners.

## Lease expiry

The most delicate spot. If owner A "hangs" longer than the lease (a garbage collector pause, the network), the lock passes to B, and A does not know it:

```text
B acquires after A's lease expired: True
A's release attempt: 0   (token mismatch — A is not harmed)
still B's: True
```

The token protects the **lock** from being released by the wrong party, but it does not protect the **resource**: while A thinks it owns the lock, it may write stale data to the store.

## Fencing tokens

A reliable solution is to issue an increasing number with each lock (an `INCR` counter) and check it on the resource side:

```python
t1 = r.incr("fence")   # A gets 1
t2 = r.incr("fence")   # B gets 2

store = {"max": 0}
def write(token, val):
    if token < store["max"]:
        return "rejected"
    store["max"] = token
    return "ok"

print(write(t2, "b"), write(t1, "a"))
```

```text
ok rejected
```

A's write with the stale token 1 is rejected. This requires support for the token in the store itself.

## Best practices

- ✅ The lease is longer than the usual work time, but short; renew as the work goes on.
- ✅ The token is random and unique.
- ✅ Release and renewal only conditionally.
- ✅ For critical data — fencing tokens.
- ✅ A lock protects efficiency; correctness is ensured by the store.

## Common mistakes

- ❌ Assuming lock ownership lasts forever → ✅ remember the lease.
- ❌ Long work without renewal → ✅ renew or split the task.
- ❌ Waiting without a bound → ✅ a total wait time.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [09 · Replication and Sentinel](../../modules/09-replication-and-sentinel/overview.en.md); [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md).

## Sources

- [`SET`](https://redis.io/docs/latest/commands/set/), [`DELEX`](https://redis.io/docs/latest/commands/delex/)
- [Distributed locks with Redis](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/)
