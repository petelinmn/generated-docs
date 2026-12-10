---
title: "redis-cli: advanced"
lang: en
track: redis
kind: library
doc: advanced
slug: redis-cli
part: 2
tags: [redis-cli, redis, scan, bigkeys, latency, mass-insertion, lua]
versions: "Redis 8.12.2; redis-cli 8.12.2"
status: draft
updated: 2026-12-10
---

# redis-cli: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md); [13 · Performance and memory](../../modules/13-performance-and-memory/overview.en.md) · **Time:** ~1.5 h

All output was captured on Redis 8.12.2 and redis-cli 8.12.2 in the shell of the `learn-redis` container. `sh` blocks show output that changes from run to run (time, latency).

## Data for the examples

Twenty small strings, two hashes, a set, a 5000-byte string and a 500-element list:

```bash
redis-cli FLUSHALL > /dev/null
for i in $(seq 1 20); do redis-cli SET cache:item:$i "value $i" > /dev/null; done
redis-cli HSET user:1 name Alice city Berlin > /dev/null
redis-cli HSET user:2 name Bob city Paris > /dev/null
redis-cli SADD tags:popular redis go python rust sql > /dev/null
head -c 5000 /dev/zero | tr '\0' x | redis-cli -x SET session:abc > /dev/null
seq 1 500 | xargs redis-cli RPUSH queue:emails > /dev/null
redis-cli DBSIZE
```

```text
25
```

## Finding keys without blocking: `--scan`

The `KEYS pattern` command walks the whole keyspace in one call and on a large database blocks the server for seconds. `--scan` does the same with the `SCAN` cursor: many short calls, between which the server serves other clients. Keys are printed one per line — handy for a pipeline.

```bash
redis-cli --scan --pattern 'user:*' | sort
redis-cli --scan --pattern 'cache:item:1*' --count 100 | wc -l
```

```text
user:1
user:2
11
```

- `--pattern` is a glob pattern, as for `KEYS` (`*`, `?`, `[abc]`); the quotes stop the shell from expanding it.
- `--count` hints to the server how many elements to look at per `SCAN` (default 10). More means fewer calls, but each is longer.
- The order of keys is undefined, and a key changed during the scan may appear twice: `SCAN` only guarantees that keys present for the whole scan are found.

Deleting by pattern is `--scan` plus `xargs`, which itself splits a long list into several `DEL` calls:

```bash
redis-cli --scan --pattern 'cache:item:*' | xargs redis-cli DEL
redis-cli DBSIZE
```

```text
20
5
```

This pipeline is not suitable for keys with spaces and special characters: use `--quoted-pattern` with processing in a script, or delete with a Lua script on the server.

## The biggest keys

A big key is a common cause of latency: deleting or reading a list of a million elements is one long operation. `redis-cli` has three analysis modes; all walk the database with `SCAN` and do not block it.

`--bigkeys` finds the biggest key of each type by **number of elements** (for strings, by length in bytes):

```bash
redis-cli --bigkeys | sed -n '/summary/,$p'
```

```text
-------- summary -------

Sampled 5 keys in the keyspace!
Total key length in bytes is 47 (avg len 9.40)

Biggest   list found "queue:emails" has 500 items
Biggest   hash found "user:2" has 2 fields
Biggest string found "session:abc" has 5000 bytes
Biggest    set found "tags:popular" has 5 members

1 lists with 500 items (20.00% of keys, avg size 500.00)
2 hashs with 4 fields (40.00% of keys, avg size 2.00)
0 streams with 0 entries (00.00% of keys, avg size 0.00)
1 strings with 5000 bytes (20.00% of keys, avg size 5000.00)
0 bitmaps with 0 set bits (00.00% of keys, avg size 0.00)
1 sets with 5 members (20.00% of keys, avg size 5.00)
0 zsets with 0 members (00.00% of keys, avg size 0.00)
```

`--memkeys` measures each key's **memory** with `MEMORY USAGE` — including overhead, not just data:

```bash
redis-cli --memkeys | sed -n '/^Biggest/,$p'
```

```text
Biggest   list found "queue:emails" has 1411 bytes
Biggest   hash found "user:1" has 59 bytes
Biggest string found "session:abc" has 5150 bytes
Biggest    set found "tags:popular" has 68 bytes

1 lists with 1411 bytes (20.00% of keys, avg size 1411.00)
2 hashs with 115 bytes (40.00% of keys, avg size 57.50)
0 streams with 0 bytes (00.00% of keys, avg size 0.00)
1 strings with 5150 bytes (20.00% of keys, avg size 5150.00)
0 bitmaps with 0 bytes (00.00% of keys, avg size 0.00)
1 sets with 68 bytes (20.00% of keys, avg size 68.00)
0 zsets with 0 bytes (00.00% of keys, avg size 0.00)
```

A list of 500 numbers takes 1411 bytes: small lists are stored compactly (listpack); see [module 13](../../modules/13-performance-and-memory/overview.en.md).

`--keystats` combines both modes and adds the top keys by memory (`--top N`, 10 by default) and the size distribution by percentile:

```bash
redis-cli --keystats --top 3 | sed -n '/--- Top 3/,/^$/p'
```

```text
--- Top 3 key sizes ---
  1    5.03K string     "session:abc"
  2    1.38K list       "queue:emails"
  3      68B set        "tags:popular"

```

If the scan was interrupted (Ctrl-C), `--keystats` can resume where it stopped: `--cursor <n>`. To reduce the load on the server, all three modes accept `-i 0.1` — a 0.1 s pause per 100 `SCAN` calls.

## Hot keys

`--hotkeys` looks for the most frequently accessed keys. The server tracks frequency only under an LFU-family eviction policy; otherwise the mode fails immediately:

```bash
redis-cli --hotkeys 2>&1 | head -1
```

```text
Error: ERR An LFU maxmemory policy is not selected, access frequency not tracked. Please note that when switching between policies at runtime LRU and LFU data will take some time to adjust.
```

It is enabled with `maxmemory-policy allkeys-lfu` or `volatile-lfu` ([05 · Caching](../../modules/05-caching/overview.en.md)).

## Latency

`--latency` sends `PING` every 10 ms and shows the minimum, maximum and average latency in **milliseconds**; in a terminal the line updates in place:

```sh
redis-cli --latency
min: 0.083, max: 0.961, avg: 0.168 (292 samples)
```

`--latency-history` starts a new line every 15 seconds (`-i` changes the interval) — you can see how latency changes over time:

```sh
redis-cli --latency-history -i 2
min: 0.083, max: 0.803, avg: 0.175 (196 samples) -- 2.01 seconds range
min: 0.072, max: 0.722, avg: 0.149 (195 samples) -- 2.00 seconds range
```

`--latency-dist` draws the same statistics as a colored spectrum. `--intrinsic-latency <seconds>` does not connect to the server at all: it measures the latency of **the machine itself** (scheduler, virtualization) and is run on the server's host. If the host's own latency is already 1 ms, Redis on it cannot answer faster.

```sh
redis-cli --intrinsic-latency 2
...
51590308 total runs (avg latency: 0.0388 microseconds / 38.77 nanoseconds per run).
```

## Real-time statistics: `--stat`

Every second (or `-i`) it prints a line: the number of keys, memory, clients, blocked clients, total requests (the increment over the interval in parentheses) and connections:

```sh
redis-cli --stat
------- data ------ --------------------- load -------------------- - child -
keys       mem      clients blocked requests            connections
1027       2.37M    1       0       1429 (+0)           88
1027       2.35M    1       0       1430 (+1)           88
```

The `child` column shows a background save process (RDB, AOF rewrite) while one is running.

## Every server command: `MONITOR`

`MONITOR` prints every command the server receives: the time, the database number, the client address and the arguments.

```sh
redis-cli MONITOR
OK
1796905743.274980 [0 127.0.0.1:56268] "SET" "m:1" "a"
1796905743.277129 [0 127.0.0.1:56278] "GET" "m:1"
```

This is the best way to see what the application really sends, but on a busy server `MONITOR` noticeably lowers throughput: turn it on for seconds, not hours, and remember that the output shows values — personal data included.

## Output for other programs: CSV and JSON

```bash
redis-cli --csv HGETALL user:1
redis-cli --json HGETALL user:1
redis-cli -2 --json HGETALL user:1
```

```text
"name","Alice","city","Berlin"
{"name":"Alice","city":"Berlin"}
["name","Alice","city","Berlin"]
```

`--json` turns on the RESP3 protocol by default, in which `HGETALL` returns a map — hence a JSON object. With `-2` (RESP2) the same reply is a flat array. `--quoted-json` prints strings using ASCII characters only, escaping the rest.

## Lua scripts from a file: `--eval`

`--eval <file> keys , args` sends the script via `EVAL`; a comma with spaces around it separates key names (`KEYS`) from arguments (`ARGV`).

```bash
cat > /tmp/incr.lua <<'LUA'
local n = redis.call('INCRBY', KEYS[1], ARGV[1])
redis.call('EXPIRE', KEYS[1], ARGV[2])
return n
LUA
redis-cli --eval /tmp/incr.lua hits:today , 5 60
redis-cli --eval /tmp/incr.lua hits:today , 5 60
redis-cli TTL hits:today
```

```text
5
10
60
```

Without the spaces (`hits:today,5`) the comma becomes part of the key name. For stepping through a script there is `--ldb`, the Lua debugger (see [expert theory](expert.en.md)). Scripts themselves are covered in [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md).

## Mass insertion: `--pipe`

A million `redis-cli SET …` calls are a million connections and a million waits for a reply. `--pipe` mode reads commands in the RESP protocol from stdin, sends them as a stream without waiting for replies, and at the end checks the number of replies and errors.

```bash
gen() {
  for i in $(seq 1 1000); do
    k="bulk:$i"
    printf '*3\r\n$3\r\nSET\r\n$%d\r\n%s\r\n$%d\r\n%s\r\n' "${#k}" "$k" "${#i}" "$i"
  done
}
gen | redis-cli --pipe
redis-cli DBSIZE
```

```text
All data transferred. Waiting for the last reply...
Last reply received from server.
errors: 0, replies: 1000
1006
```

Each command is written as a RESP array: `*3` means three elements, each preceded by `$length`. Plain text `SET k v` also works with `--pipe`, but breaks on values with spaces and newlines, so the documentation recommends the protocol. If the server has not answered the last command within 30 seconds, the client exits with an error (`--pipe-timeout`; 0 waits forever).

## Common mistakes

- ❌ `KEYS *` on a production server → ✅ `redis-cli --scan --pattern …`.
- ❌ Looking for "heavy" keys with `--bigkeys` → ✅ the element count is not memory; for memory use `--memkeys` or `--keystats`.
- ❌ Leaving `MONITOR` running → ✅ a few seconds, then Ctrl-C.
- ❌ `--eval script.lua key1,arg1` → ✅ `key1 , arg1` — with spaces around the comma.
- ❌ Loading data with a loop of `redis-cli SET` → ✅ `--pipe` (or pipelining in a client library).
- ❌ Measuring `--latency` from a laptop and blaming Redis → ✅ first `--intrinsic-latency` on the server host, and the network latency.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [13 · Performance and memory](../../modules/13-performance-and-memory/overview.en.md); [07 · Transactions and scripting](../../modules/07-transactions-and-scripting/overview.en.md); [05 · Caching](../../modules/05-caching/overview.en.md).
- Counterpart in another track: [Kafka CLI](../../../kafka/tools/kafka-cli/overview.en.md).
