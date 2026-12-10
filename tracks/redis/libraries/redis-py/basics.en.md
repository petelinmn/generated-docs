---
title: "redis-py: basics"
lang: en
track: redis
kind: library
doc: basics
slug: redis-py
part: 2
tags: [redis-py, redis, python, client]
versions: "Redis 8.12.2; redis-py 8.2.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# redis-py: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Redis basics](../../modules/01-redis-basics/overview.en.md); [03 · Hashes, lists and sets](../../modules/03-hashes-lists-and-sets/overview.en.md) · **Time:** ~45 min

All output was captured on Redis 8.12.2 (the `learn-redis` container from the [track overview](../../overview.en.md)) and redis-py 8.2.0 on Python 3.14.

## Why it matters

`redis-py` is the official Redis client for Python. It opens connections, turns method calls into RESP protocol commands and turns replies into Python objects: `int`, `str`/`bytes`, `list`, `dict`, `set`. Every Redis command has a method with the same name in lower case: `SET` → `r.set()`, `HGETALL` → `r.hgetall()`.

## Installing and connecting

```text
pip install redis            # or: uv add redis
pip install "redis[hiredis]" # with the fast C reply parser
```

```python
import redis

r = redis.Redis(host="127.0.0.1", port=6379, db=0, decode_responses=True)
print(r.ping())
r.flushall()
```

```text
True
```

A `Redis` object does not open a connection right away: one is taken from the pool on the first command. The same client can be created from a URL: `redis.Redis.from_url("redis://127.0.0.1:6379/0")`. The track's examples connect to `127.0.0.1`.

## Bytes or strings: `decode_responses`

By default the client returns `bytes` — Redis stores bytes and knows nothing about encodings. With `decode_responses=True` replies are decoded to `str` (UTF-8):

```python
raw = redis.Redis(host="127.0.0.1")
raw.set("greeting", "hello")
print(raw.get("greeting"))
print(r.get("greeting"))
print(r.get("missing"))
```

```text
b'hello'
hello
None
```

A missing key gives `None`. Arguments can be passed as `str`, `bytes`, `int` or `float`: the client converts numbers to strings itself.

## Commands and result types

```python
print(r.set("visits", 0), r.incr("visits"), r.incrby("visits", 10))
print(r.set("lock", "me", nx=True, ex=30), r.set("lock", "you", nx=True))
print(r.ttl("lock"))

r.hset("user:1", mapping={"name": "Alice", "age": 30})
print(r.hgetall("user:1"), r.hget("user:1", "age"))

r.rpush("queue", "a", "b", "c")
print(r.lrange("queue", 0, -1), r.lpop("queue"))

r.sadd("tags", "redis", "python")
print(sorted(r.smembers("tags")), type(r.smembers("tags")).__name__)

r.zadd("scores", {"alice": 120, "bob": 95.5})
print(r.zrange("scores", 0, -1, withscores=True))
```

```text
True 1 11
True None
30
{'name': 'Alice', 'age': '30'} 30
['a', 'b', 'c'] a
['python', 'redis'] set
[('bob', 95.5), ('alice', 120.0)]
```

| Redis reply | Python type | Example |
|---|---|---|
| `OK` | `bool` (`True`) | `set`, `flushall` |
| integer | `int` | `incr`, `rpush`, `exists`, `ttl` |
| string | `str` (or `bytes` without `decode_responses`) | `get`, `hget` — numbers also come back as strings: `'30'` |
| `nil` | `None` | `get` of a missing key, `set(..., nx=True)` on failure |
| array | `list` | `lrange`, `mget` |
| field–value pairs | `dict` | `hgetall` |
| set | `set` | `smembers` |
| members with scores | `list` of tuples `(member, float)` | `zrange(..., withscores=True)` |

Command options became keyword arguments: `SET k v NX EX 30` → `r.set("k", "v", nx=True, ex=30)`.

## Errors

All client exceptions derive from `redis.RedisError`. Three are the most common:

```python
try:
    r.incr("user:1")
except redis.ResponseError as e:
    print("ResponseError:", e)

try:
    r.set("flag", True)
except redis.DataError as e:
    print("DataError:", e)

try:
    redis.Redis(host="127.0.0.1", port=6390).ping()
except redis.ConnectionError as e:
    print("ConnectionError")
```

```text
ResponseError: WRONGTYPE Operation against a key holding the wrong kind of value
DataError: Invalid input of type: 'bool'. Convert to a bytes, string, int or float first.
ConnectionError
```

- `ResponseError` — the server returned an error (`WRONGTYPE`, `ERR syntax error`).
- `DataError` — the client does not know how to send a value: `None`, `bool`, `list`, `dict` must first be turned into a string (for example, `json.dumps`).
- `ConnectionError` and `TimeoutError` — the server is unreachable or did not answer in time.

## Closing the client

The pool keeps connections open. In a long-running application the client is created once per process and used everywhere; in a script it is closed — explicitly or with `with`:

```python
with redis.Redis(host="127.0.0.1", decode_responses=True) as client:
    print(client.get("visits"))
```

```text
11
```

## Common beginner mistakes

- ❌ Comparing `r.get("k") == "v"` without `decode_responses=True` → ✅ without it you get `b"v"`, and the comparison is false.
- ❌ Expecting an `int` from `r.get("visits")` → ✅ strings come back as strings: `int(r.get("visits"))`.
- ❌ `r.set("flag", True)` or `r.set("k", None)` → ✅ `DataError`; store `"1"`/`"0"` or JSON.
- ❌ Creating `redis.Redis(...)` for every request → ✅ one client per process: it has a connection pool inside.

## Related materials

- Next: [advanced theory](advanced.en.md) — pipelines, transactions, scripts, pub/sub, `scan_iter`, retries.
- [02 · Strings and keys](../../modules/02-strings-and-keys/overview.en.md); [03 · Hashes, lists and sets](../../modules/03-hashes-lists-and-sets/overview.en.md).
- The command-line tool: [redis-cli](../../tools/redis-cli/overview.en.md).
