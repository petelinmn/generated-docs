---
title: "Exercises: a distributed lock on Redis"
lang: en
track: redis
kind: recipe
doc: exercises
slug: distributed-lock
part: 2
tags: [distributed-lock, redis, fencing-token]
status: draft
updated: 2026-12-09
---

# Exercises: a distributed lock on Redis

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run on `redis:8` from the [track overview](../../overview.en.md) (`DELEX` and `IFEQ` need Redis 8.4+). Hints and solutions are under spoilers.

Setup:

```python
import redis, time, uuid, threading
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
def ex(*c):
    try:
        return r.execute_command(*c)
    except redis.ResponseError as e:
        return f"ERR {e}"
```

## 1. Acquire and release

Acquire the lock `lock:a` for 3 seconds, try to acquire it again, then release it with someone else's token and with your own.

<details><summary>Hint</summary>

`r.set(..., nx=True, px=...)`, `DELEX … IFEQ`. See [acquiring](basics.en.md#acquiring-the-lock).

</details>

<details><summary>Solution</summary>

```python
tok = uuid.uuid4().hex
print(r.set("lock:a", tok, nx=True, px=3000), r.set("lock:a", "other", nx=True, px=3000))
print(ex("DELEX", "lock:a", "IFEQ", "wrong"), r.exists("lock:a"))
print(ex("DELEX", "lock:a", "IFEQ", tok), r.exists("lock:a"))
```

```text
True None
0 1
1 0
```

</details>

## 2. Renewal

Acquire a lock, renew it with your token for 5 seconds and with someone else's.

<details><summary>Hint</summary>

`SET key token IFEQ token PX 5000`. See [renewal](advanced.en.md#renewing-the-lease).

</details>

<details><summary>Solution</summary>

```python
tok = uuid.uuid4().hex
r.set("lock:a", tok, nx=True, px=3000)
print(ex("SET", "lock:a", tok, "IFEQ", tok, "PX", 5000), r.pttl("lock:a") > 3000)
print(ex("SET", "lock:a", tok, "IFEQ", "wrong", "PX", 5000))
```

```text
OK True
None
```

</details>

## 3. Mutual exclusion

Start 8 threads of 20 iterations: each takes the lock `lock:m` (waiting), reads a shared counter, waits 0.5 ms, writes +1 and releases the lock. What comes out?

<details><summary>Hint</summary>

A loop `while not r.set(..., nx=True, px=2000): time.sleep(0.001)`. See [mutual exclusion](advanced.en.md#mutual-exclusion).

</details>

<details><summary>Solution</summary>

```python
shared = {"v": 0}; inside = [0]; viol = [0]
def worker():
    for _ in range(20):
        t = uuid.uuid4().hex
        while not r.set("lock:m", t, nx=True, px=2000):
            time.sleep(0.001)
        inside[0] += 1
        if inside[0] > 1: viol[0] += 1
        v = shared["v"]; time.sleep(0.0005); shared["v"] = v + 1
        inside[0] -= 1
        ex("DELEX", "lock:m", "IFEQ", t)
ts = [threading.Thread(target=worker) for _ in range(8)]
[t.start() for t in ts]; [t.join() for t in ts]
print(shared["v"], viol[0])
```

```text
160 0
```

</details>

## 4. Lease expiry and a fencing token

Acquire the lock for 100 ms as A, wait for expiry, acquire as B. Try to release as A. Then issue `INCR fence` tokens for A and B and check a write into a "store" that rejects tokens below the maximum.

<details><summary>Hint</summary>

`time.sleep(0.2)`; the store is a dict with a `max` field. See [fencing tokens](advanced.en.md#fencing-tokens).

</details>

<details><summary>Solution</summary>

```python
a, b = uuid.uuid4().hex, uuid.uuid4().hex
r.delete("lock:d")
r.set("lock:d", a, nx=True, px=100); time.sleep(0.2)
print(r.set("lock:d", b, nx=True, px=2000), ex("DELEX", "lock:d", "IFEQ", a), r.get("lock:d") == b)

r.delete("fence")
t1 = r.incr("fence"); t2 = r.incr("fence")
store = {"max": 0}
def write(token):
    if token < store["max"]:
        return "rejected"
    store["max"] = token
    return "ok"
print(t1, t2, write(t2), write(t1))
```

```text
True 0 True
1 2 ok rejected
```

A's release returned `0`, B's lock is intact; A's write with the stale token is rejected.

</details>
