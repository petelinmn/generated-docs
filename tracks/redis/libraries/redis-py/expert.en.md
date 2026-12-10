---
title: "redis-py: expert"
lang: en
track: redis
kind: library
doc: expert
slug: redis-py
part: 2
tags: [redis-py, redis, resp3, asyncio, client-side-caching, redis-cluster, sentinel]
versions: "Redis 8.12.2; redis-py 8.2.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# redis-py: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory; [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md) · **Time:** ~2 h

All output was captured on Redis 8.12.2 and redis-py 8.2.0 on Python 3.14.

```python
import redis, time, asyncio
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## Reference

### `redis.Redis` parameters

| Parameter | Default | Purpose |
|---|---|---|
| `host`, `port`, `db` | `"localhost"`, `6379`, `0` | address and database number |
| `username`, `password`, `credential_provider` | `None` | authentication (ACL); the provider is for refreshable tokens |
| `decode_responses` | `False` | decode replies to `str` |
| `encoding`, `encoding_errors` | `"utf-8"`, `"strict"` | encoding for decoding and for `str` arguments |
| `socket_timeout`, `socket_connect_timeout` | `5`, `5` | reply and connect timeouts, s |
| `socket_keepalive` | `True` | TCP keepalive |
| `retry` | `Retry(ExponentialWithJitterBackoff(base=0.01, cap=1), 10)` | retry on `ConnectionError`/`TimeoutError` |
| `retry_on_error`, `retry_on_timeout` | `None`, `False` | additional exceptions to retry on |
| `health_check_interval` | `0` | `PING` before a command if the connection has been idle longer than this, s |
| `max_connections` | `None` → the pool is created with a limit of 100 | pool size |
| `single_connection_client` | `False` | one connection without a pool (not thread-safe) |
| `protocol` | `None` → RESP3 with fallback to RESP2 | protocol version |
| `legacy_responses` | `True` | return replies in their RESP2 shape |
| `cache_config` | `None` | client-side cache (`CacheConfig`) |
| `client_name` | `None` | `CLIENT SETNAME` |
| `ssl`, `ssl_certfile`, `ssl_keyfile`, `ssl_ca_certs`, `ssl_cert_reqs`, … | off | TLS (also the `rediss://` scheme) |
| `unix_socket_path` | `None` | Unix socket |
| `connection_pool` | `None` | a ready-made pool (the other connection parameters are then ignored) |

### Classes

| Class | Purpose |
|---|---|
| `redis.Redis` | synchronous client; thread-safe thanks to the pool |
| `redis.ConnectionPool`, `redis.BlockingConnectionPool` | pool; the second waits for a free connection for up to `timeout` (20 s) |
| `Pipeline` (`r.pipeline()`) | pipeline; with `transaction=True` — `MULTI`/`EXEC` |
| `PubSub` (`r.pubsub()`) | subscriptions; its own connection |
| `Script` (`r.register_script()`) | `EVALSHA` with automatic loading |
| `redis.asyncio.Redis` | asynchronous client with the same API (`await`) |
| `redis.RedisCluster`, `redis.asyncio.RedisCluster` | Redis Cluster client: slot map, redirections |
| `redis.Sentinel` | finding the master and replicas through Sentinel |
| `redis.cache.CacheConfig` | client-side cache settings |

### Exceptions

| Exception | When |
|---|---|
| `RedisError` | the base class of all client errors |
| `ConnectionError` → `MaxConnectionsError`, `AuthenticationError` | no connection; pool exhausted; wrong credentials |
| `TimeoutError` | the server did not reply within `socket_timeout` |
| `ResponseError` | an error from the server (`WRONGTYPE`, `ERR …`); subclasses include `NoScriptError`, `ReadOnlyError` and others |
| `DataError` | a value cannot be sent (`None`, `bool`, `list`) |
| `WatchError` | a key under `WATCH` changed before `EXEC` |

## Internals

### RESP3 by default and the shape of replies

Since redis-py 8.0 the client opens a connection with `HELLO 3` by default and speaks RESP3. If a server or proxy does not understand `HELLO`, the client falls back to RESP2 and logs a warning. At the same time `legacy_responses=True` keeps the old, RESP2-compatible shape of replies so that existing code does not break. An explicit `protocol=3` or `legacy_responses=False` switches to the new unified shape:

```python
r.zadd("z", {"a": 1, "b": 2})
for kw in ({}, {"protocol": 3}, {"protocol": 2}, {"legacy_responses": False}):
    c = redis.Redis(host="127.0.0.1", decode_responses=True, **kw)
    print(kw, c.client_info()["resp"], c.zrange("z", 0, -1, withscores=True))
```

```text
{} 3 [('a', 1.0), ('b', 2.0)]
{'protocol': 3} 3 [['a', 1.0], ['b', 2.0]]
{'protocol': 2} 2 [('a', 1.0), ('b', 2.0)]
{'legacy_responses': False} 3 [['a', 1.0], ['b', 2.0]]
```

For new projects the redis-py documentation recommends `legacy_responses=False`: the shape of replies then does not depend on the protocol.

### How a command becomes a Python object

A method (`r.zrange(...)`) collects the arguments and calls `execute_command`. That takes a connection from the pool, encodes the command as a RESP array, reads the reply with a parser (pure Python, or `hiredis` if installed) and passes the result through the command's **response callback**: it turns `OK` into `True`, the flat `HGETALL` list into a `dict`, `ZRANGE` scores into `float`. The set of callbacks is chosen by the combination of `protocol` and `legacy_responses` — hence the different shapes above.

### Client-side caching

With `cache_config` the client keeps replies to reads in its own memory and enables key tracking on the server (`CLIENT TRACKING`). When anyone changes a key, the server sends an invalidation push message, and the entry is removed from the cache. This requires RESP3 (which is the default in 8.x anyway):

```python
from redis.cache import CacheConfig

writer = redis.Redis(host="127.0.0.1", decode_responses=True)
cached = redis.Redis(host="127.0.0.1", decode_responses=True, cache_config=CacheConfig(max_size=1000))
writer.set("price", 10)
print(cached.get("price"), cached.get("price"), cached.get_cache().size)
writer.set("price", 12)
time.sleep(0.05)
print(cached.get("price"))
```

```text
10 10 1
12
```

The second `get` was served from process memory without a network round trip. By default `CacheConfig` keeps up to 10,000 entries and evicts by LRU.

### The asynchronous client

`redis.asyncio` mirrors the API, but the methods are coroutines. Pipelines and closing go through `async with` / `await ...aclose()`:

```python
import redis.asyncio as aioredis

async def main():
    ar = aioredis.Redis(host="127.0.0.1", decode_responses=True)
    await ar.set("hits", 1)
    print(await ar.incr("hits"))
    async with ar.pipeline() as pipe:
        pipe.incr("hits").get("hits")
        print(await pipe.execute())
    await ar.aclose()

asyncio.run(main())
```

```text
2
[3, '3']
```

A synchronous client inside an event loop blocks the whole loop for the duration of each network round trip — in asynchronous code use `redis.asyncio`.

### Cluster and Sentinel

On connect `RedisCluster` reads the slot map (`CLUSTER SLOTS`), sends each command to the node that owns the key's slot and updates the map from `MOVED`/`ASK` replies. It will not start against a standalone server:

```python
try:
    redis.RedisCluster(host="127.0.0.1", port=6379)
except redis.RedisClusterException as e:
    print(e)
```

```text
Redis Cluster cannot be connected. Please provide at least one reachable node: Cluster mode is not enabled on this node
```

`Sentinel([("host", 26379)]).master_for("mymaster")` returns a client that asks Sentinel for the current master's address and reconnects after a failover; `slave_for(...)` returns a client for the replicas. See [09 · Replication and Sentinel](../../modules/09-replication-and-sentinel/overview.en.md) and [10 · Redis Cluster](../../modules/10-cluster/overview.en.md).

## Pitfalls

### 1. The shape of a reply changes with the client parameters

See the table above: the same `zrange(..., withscores=True)` returns tuples or lists depending on `protocol` and `legacy_responses`. Code like `for member, score in ...` works with both, but `isinstance(x, tuple)` or a comparison with `[("a", 1.0)]` does not. Set the parameters explicitly and do not change them without checking the code that parses replies.

### 2. `decode_responses=True` and binary data

```python
raw = redis.Redis(host="127.0.0.1")
raw.set("img", b"\x89PNG\r\n\x1a\n")
try:
    r.get("img")
except UnicodeDecodeError as e:
    print("UnicodeDecodeError:", e.reason)
print(raw.get("img"))
```

```text
UnicodeDecodeError: invalid start byte
b'\x89PNG\r\n\x1a\n'
```

**Why:** decoding is switched on for the whole client. For binary values (images, `pickle`, compressed data) create a second client without `decode_responses`.

### 3. The `transaction()` function runs more than once

```python
r.set("balance", 100)
calls = 0

def withdraw(pipe):
    global calls
    calls += 1
    balance = int(pipe.get("balance"))
    if calls == 1:
        r.incr("balance")               # a concurrent change on the first try
    pipe.multi()
    pipe.set("balance", balance - 30)

print(r.transaction(withdraw, "balance"), r.get("balance"), calls)
```

```text
[True] 71 2
```

**Why:** on `WatchError` the helper calls the function again. Side effects inside it (an email, a log record, an API call) will be repeated. Inside, only read and queue commands.

### 4. An error inside `MULTI` does not roll the transaction back

Covered in [advanced theory](advanced.en.md#pipelines): after one command fails, the rest still run, and `execute()` raises an exception. Redis has no rollback — check the data before the transaction (`WATCH`) or write a script.

### 5. An empty collection and a missing key are indistinguishable

```python
print(r.hgetall("nope"), r.lrange("nope", 0, -1), r.smembers("nope"), r.exists("nope"))
```

```text
{} [] set() 0
```

**Why:** Redis has no empty collections — a key is deleted together with its last element. If you need an "exists but empty" marker, store it separately.

### 6. The client and `fork`

Pool connections are the process's sockets. After `fork` (for example, `multiprocessing` with the `fork` start method, or gunicorn with `--preload`, which loads the application before creating worker processes), the parent and the child must not share one connection. redis-py checks the PID and opens new connections in the child process, but it is more reliable to create the client after the `fork`.

### 7. Retrying a non-idempotent command

The default retry (10 attempts with exponential backoff) fires on `ConnectionError`/`TimeoutError`. If the reply to an `INCR` or `LPUSH` was lost to a timeout while the command had already run on the server, the retry applies it a second time. For such operations use idempotency keys or scripts with a check.

## Trade-offs and alternatives

| Option | When | Cost |
|---|---|---|
| `redis.Redis` | synchronous code, threads | blocks the event loop in async code |
| `redis.asyncio.Redis` | asyncio applications (FastAPI, aiohttp) | everything is a coroutine, `await` is needed |
| `RedisCluster` | Redis Cluster | multi-key commands only within one slot (hash tags `{...}`) |
| `cache_config` | frequent reads of rarely changing keys | process memory, RESP3, push invalidation with a small delay |
| `hiredis` | large replies, high load | a native extension |
| ORM `redis-om-python` | models and search on top of JSON/Search | one more dependency and abstraction |

## Interview questions

<details><summary>1. Why did `r.get("k")` return `b'v'` rather than `'v'`?</summary>

By default `decode_responses=False`: Redis stores bytes, and the client does not decode them. Turn on `decode_responses=True` or decode yourself.

</details>

<details><summary>2. Can one `Redis` client be used from several threads?</summary>

Yes: each command takes a connection from the pool and returns it. `PubSub` and `Pipeline` objects and a client with `single_connection_client=True` are not thread-safe.

</details>

<details><summary>3. How does `pipeline()` differ from `pipeline(transaction=False)`?</summary>

Both send commands in one batch. By default they are also wrapped in `MULTI`/`EXEC` and run without other clients' commands slipping in; with `transaction=False` it is just a pipeline.

</details>

<details><summary>4. Trick question: one command in a transaction failed. What happened to the rest?</summary>

They ran: Redis does not roll back `MULTI`/`EXEC`. `execute()` raises the first error, and with `raise_on_error=False` returns it in the result list.

</details>

<details><summary>5. How do you atomically read a value and write a new one based on it?</summary>

`WATCH` + `MULTI`/`EXEC` (`r.transaction(func, *keys)` with automatic retries) or a Lua script (`register_script`). A script needs neither retries nor extra round trips.

</details>

<details><summary>6. What does `register_script` do if the server was restarted?</summary>

The call goes through `EVALSHA`; on a `NOSCRIPT` reply the `Script` object loads the source itself and repeats the call.

</details>

<details><summary>7. Why did `get_message()` return `None` although a message was published?</summary>

The subscription confirmation is read first; with `ignore_subscribe_messages=True` it is hidden, but the call still returns `None`. Also, the message may not have arrived yet. Read in a loop with `timeout` or through `listen()`.

</details>

<details><summary>8. Which protocol does redis-py 8 use by default?</summary>

RESP3 (`HELLO 3`), falling back to RESP2 if the server does not support `HELLO`. The shape of replies stays RESP2-compatible as long as `legacy_responses=True`.

</details>

<details><summary>9. How does client-side caching work, and what does it risk?</summary>

The client caches replies to reads and subscribes to invalidations (`CLIENT TRACKING`, RESP3 push messages). The risks are a short window before the cache receives an invalidation, and the process memory it uses.

</details>

<details><summary>10. What is dangerous about the default command retry?</summary>

Commands are retried after network errors and timeouts. A non-idempotent command (`INCR`, `LPUSH`) may already have run — the retry applies it twice.

</details>

<details><summary>11. Why shouldn't an asynchronous application use `redis.Redis`?</summary>

Its calls block the thread, and with it the whole event loop: the other coroutines wait for the network round trip. You need `redis.asyncio.Redis`.

</details>

<details><summary>12. What must you consider when moving from a standalone Redis to `RedisCluster`?</summary>

Multi-key commands, transactions and scripts only work with keys from one slot: use hash tags (`{user:1}:cart`). Only database 0 exists in a cluster (`db`). The client follows `MOVED`/`ASK` itself.

</details>

## Cheat sheet

```text
connect   redis.Redis(host, port, db, decode_responses=True)  | from_url("redis://...")
bytes     decode_responses=False → b'...' ; None for missing keys
batch     p = r.pipeline(); p.cmd()...; p.execute()           (MULTI/EXEC by default)
cas       r.transaction(func, *watched_keys)                  (func may run again)
script    s = r.register_script(lua); s(keys=[...], args=[...])
pubsub    ps = r.pubsub(); ps.subscribe(ch); ps.get_message(timeout=1)
iterate   r.scan_iter(match="p:*", count=100)
retry     Retry(ExponentialBackoff(), retries=3) ; idempotent commands only
async     redis.asyncio.Redis(...); await ...; await r.aclose()
resp3     protocol=3 | legacy_responses=False ; cache_config=CacheConfig()
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [09 · Replication and Sentinel](../../modules/09-replication-and-sentinel/overview.en.md); [10 · Redis Cluster](../../modules/10-cluster/overview.en.md); [15 · Redis internals](../../modules/15-internals/overview.en.md).
- Other tracks: [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md).

## Sources

- [redis-py documentation](https://redis.readthedocs.io/en/stable/), [Connections](https://redis.readthedocs.io/en/stable/connections.html)
- [Unified responses migration guide](https://redis.readthedocs.io/en/stable/unified_responses.html), [RESP3 features](https://redis.readthedocs.io/en/stable/resp3_features.html)
- [Redis: Python client guide](https://redis.io/docs/latest/develop/clients/redis-py/), [Client-side caching](https://redis.io/docs/latest/develop/clients/client-side-caching/)
- [redis-py source code](https://github.com/redis/redis-py)
