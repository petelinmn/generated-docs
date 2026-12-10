---
title: "redis-py: advanced"
lang: en
track: redis
kind: library
doc: advanced
slug: redis-py
part: 2
tags: [redis-py, redis, pipeline, transactions, lua, pubsub, connection-pool]
versions: "Redis 8.12.2; redis-py 8.2.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# redis-py: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md); [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md); [08 · Pub/Sub and streams](../../modules/08-pubsub-and-streams/overview.en.md) · **Time:** ~1.5 h

All output was captured on Redis 8.12.2 and redis-py 8.2.0 on Python 3.14.

```python
import redis, time
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## The connection pool

Each `Redis` object creates its own `ConnectionPool`. A command takes a free connection from the pool, runs and returns it, so one client can safely be used from several threads. If several clients need a shared pool (for example, with different `decode_responses`), it is created explicitly:

```python
pool = redis.ConnectionPool(host="127.0.0.1", port=6379, max_connections=20, decode_responses=True)
a = redis.Redis(connection_pool=pool)
b = redis.Redis(connection_pool=pool)
a.set("shared", "yes")
print(b.get("shared"), a.connection_pool is b.connection_pool, pool.max_connections)
```

```text
yes True 20
```

When all `max_connections` are taken, a plain `ConnectionPool` raises `MaxConnectionsError` (`Too many connections`); a `BlockingConnectionPool` waits instead for a connection to be released for up to `timeout` seconds (20 by default, with `max_connections` of 50).

## Pipelines

Every command is a network round trip: a request and a wait for the reply. A pipeline buffers commands on the client and sends them in one batch, and `execute()` returns the list of replies in the same order:

```python
pipe = r.pipeline()
pipe.set("a", 1).incr("a").get("a")
print(pipe.execute())
```

```text
[True, 2, '2']
```

By default `pipeline()` wraps the commands in `MULTI`/`EXEC` (`transaction=True`): other clients cannot slip in between them. If atomicity is not needed, `pipeline(transaction=False)` just saves round trips.

An error inside a transaction **does not roll back** the other commands: Redis runs everything that was queued, and the client raises the first error.

```python
pipe = r.pipeline()
pipe.set("c", "text").incr("c").set("d", "after")
try:
    pipe.execute()
except redis.ResponseError as e:
    print(e)
print(r.get("d"))

pipe = r.pipeline()
pipe.set("c", "text").incr("c").set("d", "again")
print(pipe.execute(raise_on_error=False))
```

```text
Command # 2 (INCRBY c 1) of pipeline caused error: value is not an integer or out of range
after
[True, server:ResponseError, True]
```

The `d` command ran even though `execute()` raised an exception. With `raise_on_error=False` errors come back in the result list as exception objects (`server:ResponseError` is their `repr`) instead of being raised.

## Optimistic transactions: `WATCH`

To read a value, compute a new one and write it atomically, you need `WATCH`: if the watched key changes before `EXEC`, the transaction does not run. The `transaction()` helper retries on a conflict by itself:

```python
r.set("balance", 100)

def withdraw(pipe):
    balance = int(pipe.get("balance"))  # immediate mode: runs now
    pipe.multi()                        # from here on: queued
    pipe.set("balance", balance - 30)

print(r.transaction(withdraw, "balance"), r.get("balance"))
```

```text
[True] 70
```

By hand: after `pipe.watch(...)` commands run immediately, `pipe.multi()` starts the queue, and on a conflict `execute()` raises `WatchError`:

```python
pipe = r.pipeline()
pipe.watch("balance")
current = int(pipe.get("balance"))
r.set("balance", 0)                     # another client changes the key
pipe.multi()
pipe.set("balance", current - 30)
try:
    pipe.execute()
except redis.WatchError as e:
    print("WatchError:", e)
print(r.get("balance"))
```

```text
WatchError: Watched variable changed.
0
```

## Lua scripts

`register_script` returns a callable object. It sends the script via `EVALSHA` by its SHA1 hash, and if the server does not know the script (`NOSCRIPT` — for example, after a restart), it loads it and repeats the call itself:

```python
add = r.register_script("return redis.call('INCRBY', KEYS[1], ARGV[1])")
print(add(keys=["counter"], args=[5]))
r.script_flush()                        # the server forgets every script
print(add(keys=["counter"], args=[5]))
```

```text
5
10
```

A script runs atomically, and unlike `WATCH` it can branch on the values it reads without retries. Examples are in the [rate limiter](../../recipes/rate-limiter/overview.en.md) and [distributed lock](../../recipes/distributed-lock/overview.en.md) recipes.

## Pub/Sub

`pubsub()` creates a separate object with its own connection: a subscribed connection cannot run ordinary commands.

```python
ps = r.pubsub()
ps.subscribe("news")
print(ps.get_message(timeout=1))       # subscription confirmation

r.publish("news", "hello")
msg = None
while msg is None:
    msg = ps.get_message(timeout=1)
print(msg)
ps.close()
```

```text
{'type': 'subscribe', 'pattern': None, 'channel': 'news', 'data': 1}
{'type': 'message', 'pattern': None, 'channel': 'news', 'data': 'hello'}
```

- `get_message(timeout=…)` returns a message or `None`; `listen()` is a blocking generator.
- `pubsub(ignore_subscribe_messages=True)` hides subscription confirmations, but `get_message` still returns `None` when it has read one — hence the loop above.
- `psubscribe("news.*")` subscribes by pattern; `run_in_thread()` runs handlers in a background thread.

A message reaches only those subscribed at the moment of publishing; for reliable delivery there are streams ([08 · Pub/Sub and streams](../../modules/08-pubsub-and-streams/overview.en.md)).

## Iterating keys: `scan_iter`

`scan_iter` is a generator on top of `SCAN`: it advances the cursor itself and, unlike `keys()`, does not block the server. Collections have counterparts: `hscan_iter`, `sscan_iter`, `zscan_iter`.

```python
for i in range(5):
    r.set(f"session:{i}", i)
print(sorted(r.scan_iter(match="session:*", count=100)))
print(sum(1 for _ in r.scan_iter(_type="STRING")))
```

```text
['session:0', 'session:1', 'session:2', 'session:3', 'session:4']
11
```

`count` is a hint to the server about the step size, `_type` filters by type. A key may appear twice, so processing must be idempotent.

## Timeouts and retries

| Parameter | What it sets | Default in 8.2.0 |
|---|---|---|
| `socket_connect_timeout` | wait for a connection, s | 5 |
| `socket_timeout` | wait for a command reply, s | 5 |
| `retry` | a `Retry` object: backoff strategy and number of retries | `Retry(ExponentialWithJitterBackoff(base=0.01, cap=1), 10)` |
| `retry_on_error` | additional exceptions to retry on | `None` |
| `health_check_interval` | `PING` the connection if it has been idle longer than this, s | 0 (off) |

`Retry` repeats a command on `ConnectionError` and `TimeoutError` — that is, only network failures, not server errors:

```python
from redis.retry import Retry
from redis.backoff import ExponentialBackoff

client = redis.Redis(
    host="127.0.0.1",
    socket_timeout=2,
    retry=Retry(ExponentialBackoff(cap=0.5, base=0.01), retries=3),
)
print(client.get_retry()._retries)
```

```text
3
```

A retry is safe for idempotent commands (`GET`, `SET`), but `INCR` after a dropped connection may run twice: the reply was lost while the command had already been applied on the server.

## Common mistakes

- ❌ Assuming an error in `pipeline()` rolls back the transaction → ✅ Redis runs every queued command; check the results.
- ❌ Reading a value before `pipe.multi()` and writing without `WATCH` → ✅ `r.transaction(func, *keys)` or a Lua script.
- ❌ Expecting a message from the very first `get_message()` → ✅ the subscription confirmation comes first; read in a loop or use `listen()`.
- ❌ `r.keys("session:*")` on a large database → ✅ `r.scan_iter(match=...)`.
- ❌ Retrying everything → ✅ non-idempotent commands may run twice on a retry.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md); [08 · Pub/Sub and streams](../../modules/08-pubsub-and-streams/overview.en.md); [05 · Caching](../../modules/05-caching/overview.en.md).
- Recipes: [rate limiter](../../recipes/rate-limiter/overview.en.md); [distributed lock](../../recipes/distributed-lock/overview.en.md).
