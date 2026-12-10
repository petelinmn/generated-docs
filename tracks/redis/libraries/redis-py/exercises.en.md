---
title: "Exercises: redis-py"
lang: en
track: redis
kind: library
doc: exercises
slug: redis-py
part: 2
tags: [redis-py, redis, python, caching, transactions, asyncio]
status: draft
updated: 2026-12-10
---

# Exercises: redis-py

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run against `redis:8` from the [track overview](../../overview.en.md) with redis-py 8.2. Hints and solutions are under spoilers.

Setup:

```python
import redis, json, asyncio
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## 1. A cache-aside lookup

Write `get_user(uid)`: first look the user up in Redis (key `user:<uid>`, JSON); on a miss take it from the "database" `DB` and put it into Redis for 60 seconds. Make sure two calls hit the database once.

```python
DB = {1: {"name": "Alice", "plan": "pro"}}
db_hits = 0
```

<details><summary>Hint</summary>

`r.get` → `None` on a miss; `r.set(key, json.dumps(...), ex=60)`. The pattern itself is in [05 · Caching](../../modules/05-caching/overview.en.md).

</details>

<details><summary>Solution</summary>

```python
def get_user(uid):
    global db_hits
    key = f"user:{uid}"
    cached = r.get(key)
    if cached is not None:
        return json.loads(cached)
    db_hits += 1
    user = DB[uid]
    r.set(key, json.dumps(user), ex=60)
    return user

print(get_user(1), get_user(1), db_hits, r.ttl("user:1"))
```

```text
{'name': 'Alice', 'plan': 'pro'} {'name': 'Alice', 'plan': 'pro'} 1 60
```

</details>

## 2. Batch writes

Write 1000 keys `item:0` … `item:999` with the fewest network round trips, without a transaction, in batches of 250 commands.

<details><summary>Hint</summary>

`r.pipeline(transaction=False)` and `execute()` after every 250 commands. See [pipelines](advanced.en.md#pipelines).

</details>

<details><summary>Solution</summary>

```python
pipe = r.pipeline(transaction=False)
batches = 0
for i in range(1000):
    pipe.set(f"item:{i}", i)
    if (i + 1) % 250 == 0:
        pipe.execute()
        batches += 1
print(batches, r.get("item:999"), sum(1 for _ in r.scan_iter(match="item:*", count=1000)))
```

```text
4 999 1000
```

After `execute()` the pipeline is cleared and ready for the next batch.

</details>

## 3. A transfer that never goes negative

Write `transfer(src, dst, amount)`: atomically move the amount between balances if `src` has enough funds and return `True`; otherwise change nothing and return `False`.

<details><summary>Hint</summary>

`r.transaction(func, src, dst, value_from_callable=True)` returns what the function returned. Read before `pipe.multi()`. See [`WATCH`](advanced.en.md#optimistic-transactions-watch).

</details>

<details><summary>Solution</summary>

```python
r.set("acc:a", 100)
r.set("acc:b", 0)

def transfer(src, dst, amount):
    def tx(pipe):
        if int(pipe.get(src)) < amount:
            return False
        pipe.multi()
        pipe.decrby(src, amount)
        pipe.incrby(dst, amount)
        return True
    return r.transaction(tx, src, dst, value_from_callable=True)

print(transfer("acc:a", "acc:b", 70), transfer("acc:a", "acc:b", 70))
print(r.get("acc:a"), r.get("acc:b"))
```

```text
True False
30 70
```

When funds are insufficient, the function returns before `multi()`: no commands are queued, and the data does not change. The same transfer can be written as a Lua script.

</details>

## 4. A leaderboard

Award points: alice +10, bob +25, alice +20, carol +5. Print the top three in descending order with the points as `int`.

<details><summary>Hint</summary>

`zincrby`, then `zrange(..., desc=True, withscores=True)`; scores come back as `float`. The structure is covered in [04 · Sorted sets](../../modules/04-sorted-sets/overview.en.md).

</details>

<details><summary>Solution</summary>

```python
for name, pts in [("alice", 10), ("bob", 25), ("alice", 20), ("carol", 5)]:
    r.zincrby("board", pts, name)
top = r.zrange("board", 0, 2, desc=True, withscores=True)
print([(name, int(score)) for name, score in top])
```

```text
[('alice', 30), ('bob', 25), ('carol', 5)]
```

Unpacking `name, score` works with both tuples and lists — the code does not depend on `legacy_responses`.

</details>

## 5. Concurrent increments in asyncio

Run 100 coroutines, each doing `INCR hits`, via `asyncio.gather` on one asynchronous client. Check that the counter equals 100.

<details><summary>Hint</summary>

`redis.asyncio.Redis`, `await asyncio.gather(*(ar.incr("hits") for _ in range(100)))`, then `await ar.aclose()`. See [the asynchronous client](expert.en.md#the-asynchronous-client).

</details>

<details><summary>Solution</summary>

```python
import redis.asyncio as aioredis

async def main():
    ar = aioredis.Redis(host="127.0.0.1", decode_responses=True)
    await ar.delete("hits")
    results = await asyncio.gather(*(ar.incr("hits") for _ in range(100)))
    print(len(results), max(results), await ar.get("hits"))
    await ar.aclose()

asyncio.run(main())
```

```text
100 100 100
```

`INCR` is atomic on the server, so concurrent calls lose no updates; the pool opens several connections for them.

</details>
