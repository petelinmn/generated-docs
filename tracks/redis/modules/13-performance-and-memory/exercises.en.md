---
title: "Exercises: performance and memory"
lang: en
track: redis
kind: module
doc: exercises
slug: 13-performance-and-memory
part: 3
tags: [redis, performance, memory, pipelining, slowlog, encodings, eviction]
status: draft
updated: 2026-12-09
---

# Exercises: performance and memory

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run on `redis:8` from the [track overview](../../overview.en.md) (container `learn-redis`, client redis-py 8.x). Try on your own first; hints and solutions are under spoilers. The `flushall` and `config set` commands are for the learning container only. Exact numbers depend on the machine, the ratios are what matter.

Common setup:

```python
import redis, time
r = redis.Redis(decode_responses=True)
r.flushall()
```

## 1. A pipeline versus a loop

Write 1000 keys in two ways: a loop of separate `SET`s and a pipeline. Find out whether the pipeline is more than 10 times faster.

<details><summary>Hint</summary>

`time.perf_counter()`, `r.pipeline(transaction=False)`. See [pipelining](basics.en.md#pipelining).

</details>

<details><summary>Solution</summary>

```python
t = time.perf_counter()
for i in range(1000): r.set(f"k{i}", i)
t1 = time.perf_counter() - t
t = time.perf_counter(); p = r.pipeline(transaction=False)
for i in range(1000): p.set(f"k{i}", i)
p.execute(); t2 = time.perf_counter() - t
print(t1 > 10 * t2, r.dbsize())
```

```text
True 1000
```

In our environment (a container on the same machine) the gain exceeded 10 times; on another network it will differ, but the direction is the same.

</details>

## 2. What a small key costs

Compare memory use for 10,000 pairs "key → a 10-character string": as separate keys and as hash "buckets" of 100 fields. Measure `used_memory` before and after.

<details><summary>Hint</summary>

`r.info("memory")["used_memory"]`, `flushall` between measurements, bucket number `i // 100`. See [hash buckets](advanced.en.md#saving-on-small-keys-hash-buckets).

</details>

<details><summary>Solution</summary>

```python
def used(): return r.info("memory")["used_memory"]
r.flushall(); base = used(); p = r.pipeline(transaction=False)
for i in range(10000): p.set(f"u:{i}", "v" * 10)
p.execute(); a = used() - base
r.flushall(); base = used(); p = r.pipeline(transaction=False)
for i in range(10000): p.hset(f"b:{i // 100}", i % 100, "v" * 10)
p.execute(); b = used() - base
print(a // 10000, b // 10000, round(a / b, 1), r.object("encoding", "b:0"))
```

```text
57 15 3.6 listpack
```

Bytes per element: 57 for separate keys and 15 for hash fields; the gain is about 3.6 times (another measurement gave 4). The hashes stayed in `listpack`, which is why the saving worked.

</details>

## 3. Encoding thresholds

Check when the encoding changes: a hash with a 64-byte and then a 65-byte value (and after deleting the big field); a set of 512 and 513 integers; a sorted set of 128 and 129 elements; the number 10 before and after `APPEND`.

<details><summary>Hint</summary>

`r.object("encoding", key)`. See [encodings](advanced.en.md#encodings-how-redis-saves-memory).

</details>

<details><summary>Solution</summary>

```python
r.flushall()
r.hset("h", "a", "x" * 64); e1 = r.object("encoding", "h")
r.hset("h", "b", "x" * 65); e2 = r.object("encoding", "h")
r.hdel("h", "b"); e3 = r.object("encoding", "h")
print(e1, e2, e3)
r.sadd("s", *range(512)); s1 = r.object("encoding", "s"); r.sadd("s", 512)
print(s1, r.object("encoding", "s"))
r.zadd("z", {f"m{i}": i for i in range(128)}); z1 = r.object("encoding", "z")
r.zadd("z", {"m128": 128}); print(z1, r.object("encoding", "z"))
r.set("n", 10); n1 = r.object("encoding", "n"); r.append("n", 0)
print(n1, r.object("encoding", "n"))
```

```text
listpack hashtable hashtable
intset hashtable
listpack btree
int raw
```

The transitions are one-way: after deleting the field the hash stayed `hashtable`. The number became `raw` after `APPEND`.

</details>

## 4. Catch a slow command

Turn on recording of all commands in `SLOWLOG`, run `SET` and `KEYS *`, read the log and restore the default threshold.

<details><summary>Hint</summary>

`config_set("slowlog-log-slower-than", 0)`, `slowlog_reset`, `slowlog_get`. See [`SLOWLOG`](basics.en.md#the-slow-command-log-slowlog).

</details>

<details><summary>Solution</summary>

```python
r.config_set("slowlog-log-slower-than", 0); r.slowlog_reset()
r.set("a", 1); r.keys("*")
for e in r.slowlog_get(3): print(e["command"], e["duration"] >= 0)
print(r.slowlog_len())
r.config_set("slowlog-log-slower-than", 10000)
```

```text
b'KEYS *' True
b'SET a 1' True
b'SLOWLOG RESET' True
4
```

Entries go from new to old. `SLOWLOG RESET` itself got into the log, and the length is 4: the fourth entry is the `SLOWLOG GET` command itself, executed before `SLOWLOG LEN`.

</details>

## 5. Eviction: LRU and LRM

Start a separate container with `maxmemory 20mb` and the `allkeys-lru` policy; write the key `hot`, then 40,000 keys of 1 KB, reading `hot` every 20 writes. Check whether `hot` remained. Repeat with `allkeys-lrm`.

<details><summary>Hint</summary>

`docker run -d --name learn-redis-mem -p 6390:6379 redis:8 redis-server --maxmemory 20mb --maxmemory-policy allkeys-lru --save "" --appendonly no`. See [eviction policies](advanced.en.md#eviction-policies-in-detail). Do not forget to remove the container.

</details>

<details><summary>Solution</summary>

```python
import redis, subprocess, time

def run(policy):
    subprocess.run(["docker", "rm", "-f", "learn-redis-mem"], capture_output=True)
    subprocess.run(["docker", "run", "-d", "--name", "learn-redis-mem", "-p", "6390:6379",
                    "redis:8", "redis-server", "--maxmemory", "20mb",
                    "--maxmemory-policy", policy, "--save", "", "--appendonly", "no"],
                   capture_output=True)
    time.sleep(2)
    c = redis.Redis(port=6390)
    c.set("hot", "h" * 1000)
    for i in range(40000):
        c.set(f"k:{i}", "x" * 1000)
        if i % 20 == 0:
            c.get("hot")
    print(policy, "hot exists:", c.exists("hot"), "evicted:", c.info("stats")["evicted_keys"])

for p in ("allkeys-lru", "allkeys-lrm"):
    run(p)
subprocess.run(["docker", "rm", "-f", "learn-redis-mem"], capture_output=True)
```

```text
allkeys-lru hot exists: 1 evicted: 22050
allkeys-lrm hot exists: 0 evicted: 22052
```

The number of evicted keys in your run may differ slightly. The conclusion is the same: reads protect a key under LRU and do not under LRM.

</details>
