---
title: "Transactions and scripting: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 07-transactions-and-scripting
part: 2
tags: [redis, transactions, watch, lua, evalsha, functions, redis-py, atomicity]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Transactions and scripting: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~2 h

## Transactions in redis-py

A pipeline created with `r.pipeline()` is transactional by default: it wraps its commands in `MULTI`/`EXEC` and sends them in one round trip.

```python
pipe = r.pipeline()            # transaction=True by default
pipe.set("a", 1).incr("a").get("a")
print(pipe.execute())          # [True, 2, '2']
```

`r.pipeline(transaction=False)` only batches commands to save round trips, with no atomicity:

```python
p = r.pipeline(transaction=False)
for i in range(3): p.incr("n")
print(p.execute())             # [1, 2, 3]
```

## Optimistic locking with a retry loop

A `WATCH` transaction can fail with `nil` and must be retried. In redis-py, `r.transaction(func, *watched_keys)` does the loop: it watches the keys, calls `func(pipe)` (where `pipe` runs commands immediately until you call `pipe.multi()`) and retries on `WatchError`.

```python
r.set("balance", 100)

def withdraw(pipe):
    balance = int(pipe.get("balance"))   # immediate mode after WATCH
    pipe.multi()                          # switch to buffered mode
    pipe.set("balance", balance - 30)

r.transaction(withdraw, "balance")        # -> [True]; balance is now 70
```

When another client changes the key between `WATCH` and `EXEC`, the library raises `redis.WatchError`:

```python
with r.pipeline() as p:
    p.watch("balance")
    bal = int(p.get("balance"))
    other.set("balance", 1000)            # a concurrent write
    p.multi()
    p.set("balance", bal - 30)
    try:
        p.execute()
    except redis.WatchError:
        print("WatchError: balance now", r.get("balance"))   # 1000
```

Optimistic locking works best when conflicts are rare. Under heavy contention, many retries are wasted and a script is cheaper. Always bound the number of retries.

## Why scripts

A script reads, decides and writes with no other client in between, in a single round trip. Use `redis.call(...)` to run commands. A script gets the key names in `KEYS` and everything else in `ARGV`:

```lua
local current = redis.call('INCR', KEYS[1])
if current == 1 then
  redis.call('EXPIRE', KEYS[1], ARGV[1])
end
if current > tonumber(ARGV[2]) then
  return 0
end
return 1
```

This is a fixed-window rate limiter that makes `INCR` and `EXPIRE` atomic. Registered with redis-py and called five times with a limit of 3:

```python
limit = r.register_script(LIMIT_LUA)
print([limit(keys=["rl:u1"], args=[60, 3]) for _ in range(5)], r.ttl("rl:u1"))
# [1, 1, 1, 0, 0] 60
```

The first three calls are allowed, the next two refused, and the key got its 60-second window. A compare-and-set:

```python
cas = r.register_script("""
local cur = redis.call('GET', KEYS[1])
if cur == ARGV[1] then
  redis.call('SET', KEYS[1], ARGV[2])
  return 1
end
return 0
""")
r.set("cfg", "v1")
print(cas(keys=["cfg"], args=["v0", "v2"]), cas(keys=["cfg"], args=["v1", "v2"]), r.get("cfg"))
# 0 1 v2
```

(On Redis 8.4 and later, `SET ... IFEQ` does this single case without a script; see [strings and keys](../02-strings-and-keys/advanced.en.md#compare-and-set-with-ifeq).)

## Rules for scripts

- **Declare keys.** Pass every key the script touches in `KEYS`, and only values in `ARGV`. In Redis Cluster, keys must be declared so the server can route the call, and must all live in one slot (module 10).
- **Keep it short.** Redis is single-threaded: a script runs to the end before anything else, so it must be fast.
- **No globals.** Use `local`. Assigning a global variable is an error:

```text
> EVAL "x = 5; return 1" 0
(error) ERR user_script:1: Attempt to modify a readonly table script: 44b4d049..., on @user_script:1.
```

- **Be deterministic in effect.** Since Redis 7.0 the commands a script performs are replicated verbatim, so using the time (`TIME`) or random keys is allowed, but do not rely on iteration order of tables from `pairs`.

## Return values and conversion

What a script returns is converted to a Redis reply:

| Lua value | Redis reply |
|---|---|
| number | integer, **truncated** (`3.99` → `3`, `10/4` → `2`) |
| string | bulk string |
| `true` | integer `1` |
| `false` | `nil` |
| `nil` | `nil` |
| table (array) | array; **stops at the first `nil`** |
| `{err='X y'}` | error `X y` |
| `{ok='X'}` | status `X` |

```text
> EVAL "return 3.99" 0
(integer) 3
> EVAL "return {1, 2, 'three', 4.7, true, false, nil, 5}" 0
1) (integer) 1
2) (integer) 2
3) "three"
4) (integer) 4
5) (integer) 1
6) (nil)
```

The `5` after `nil` is lost. To return a decimal, return it as a string with `tostring(x)`. Replies from `redis.call` convert the other way: integer → number, bulk → string, **nil bulk → `false`**, status → table with `ok`, array → table:

```text
> EVAL "return type(redis.call('GET','nokey'))" 0
"boolean"
> EVAL "return type(redis.call('INCR','n'))" 0
"number"
```

## Errors in scripts

`redis.call` raises an error and stops the script; `redis.pcall` returns the error as a value so the script can handle it:

```text
> EVAL "return redis.call('INCR', KEYS[1])" 1 k
(error) ERR value is not an integer or out of range script: 61636018..., on @user_script:1.
> EVAL "return redis.pcall('INCR', KEYS[1])" 1 k
(error) ERR value is not an integer or out of range
```

The message of a `redis.call` error includes the script's SHA1 and the line. Writes done before the error are **not rolled back**.

## `EVALSHA` and the script cache

Sending the whole script each time wastes bandwidth. `SCRIPT LOAD` stores it and returns its SHA1 digest; `EVALSHA` runs it by digest:

```text
> SCRIPT LOAD "return redis.call('GET', KEYS[1])"
"d3c21d0c2b9ca22f82737626a27bcaf5d288f99f"
> EVALSHA d3c21d0c2b9ca22f82737626a27bcaf5d288f99f 1 k
"v"
> SCRIPT FLUSH
OK
> EVALSHA d3c21d0c2b9ca22f82737626a27bcaf5d288f99f 1 k
(error) NOSCRIPT No matching script. Please use EVAL.
```

The cache is in memory only: a restart or `SCRIPT FLUSH` empties it, and `EVAL` also caches the script it runs. A client must be ready for `NOSCRIPT` and fall back to `EVAL` (redis-py's `register_script` does this for you).

## Functions

Functions (Redis 7.0+) are scripts stored in the server under a **library**, with names, persisted in RDB/AOF and replicated, so no client needs to ship the code:

```text
> FUNCTION LOAD "#!lua name=mylib\nredis.register_function('hello', function(keys, args) return 'hello ' .. args[1] end)"
"mylib"
> FCALL hello 0 world
"hello world"
```

In redis-py:

```python
r.function_load(lib, replace=True)
r.fcall("addone", 1, "cnt")          # 1, then 2 on the next call
r.function_delete("mylib")
```

Functions suit logic shared by many services: deploy the library once, call by name. See the [expert theory](expert.en.md#functions) for flags and management.

## A runaway script

A script that never ends blocks the server. After `busy-reply-threshold` (default 5000 ms) other clients get `BUSY`, and only `SCRIPT KILL` and `SHUTDOWN NOSAVE` are accepted:

```text
[client 2] > PING
(error) BUSY Redis is busy running a script. You can only call SCRIPT KILL or SHUTDOWN NOSAVE.
[client 2] > SCRIPT KILL
OK
[client 1] (error) ERR Script killed by user with SCRIPT KILL...
```

`SCRIPT KILL` only works on a script that has not yet written anything; after a write the only way out is `SHUTDOWN NOSAVE`, which loses data since the last save.

## Best practices

- Prefer a single atomic command (`SET NX EX`, `INCR`, `SET IFEQ`) over a script when one exists.
- Use `WATCH` for rare conflicts and scripts for hot keys.
- Keep scripts tiny; move work to the application.
- Register scripts once (`register_script`, `SCRIPT LOAD`) and call by SHA.
- Test scripts with `redis-cli` before shipping; log with `redis.log`.
- Give transactions a retry limit.

## Common mistakes

- ❌ Reading inside `MULTI` and expecting a value → ✅ `WATCH` or a script.
- ❌ Undeclared keys in a script → ✅ everything in `KEYS`.
- ❌ Returning a float → ✅ return `tostring(x)`.
- ❌ Building an array with possible `nil` holes → ✅ it is cut at the first `nil`.
- ❌ An endless loop → ✅ `BUSY`; keep scripts bounded.
- ❌ Assuming `EVALSHA` always works → ✅ handle `NOSCRIPT`.

## Related materials

- Previous: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [Recipe: rate limiter](../../recipes/rate-limiter/overview.en.md); [Recipe: distributed lock](../../recipes/distributed-lock/overview.en.md); [10 · Cluster](../10-cluster/overview.en.md).

## Sources

- [Scripting with Lua](https://redis.io/docs/latest/develop/programmability/eval-intro/), [Redis Lua API reference](https://redis.io/docs/latest/develop/programmability/lua-api/)
- [Redis functions](https://redis.io/docs/latest/develop/programmability/functions-intro/)
- [Transactions](https://redis.io/docs/latest/develop/using-commands/transactions/)
- [redis-py: pipelines and transactions](https://redis.readthedocs.io/en/stable/advanced_features.html)
