---
title: "Hashes, lists and sets: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 03-hashes-lists-and-sets
part: 1
tags: [redis, hash, list, set, listpack, quicklist, intset, encoding]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Hashes, lists and sets: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~3 h

All outputs below were produced by Redis 8.12.2 (`redis:8`) in `redis-cli`. Commands marked with a version exist only since it; check yours with `COMMAND DOCS <name>`.

## Reference

### Hash commands

| Command | Does | Notes |
|---|---|---|
| `HSET key f v [f v ...]` | write fields | replies with the number of **new** fields; overwriting clears a field TTL |
| `HSETNX key f v` | write if the field is missing | `1`/`0` |
| `HGET`, `HMGET` | read one / several fields | missing → `nil` |
| `HGETALL`, `HKEYS`, `HVALS` | read everything | O(N), blocks while copying; field order is not a contract |
| `HDEL key f [f ...]` | delete fields | number removed; the key disappears with its last field |
| `HEXISTS`, `HLEN`, `HSTRLEN` | test / count / length of a value | |
| `HINCRBY`, `HINCRBYFLOAT` | atomic number change | error `hash value is not an integer` on text |
| `HRANDFIELD key [count [WITHVALUES]]` | random fields | negative count allows repeats |
| `HSCAN key cursor [MATCH] [COUNT] [NOVALUES]` | iterate | same guarantees as `SCAN` |
| `HEXPIRE`, `HPEXPIRE`, `HEXPIREAT`, `HPEXPIREAT` (7.4) | set a field TTL | options `NX XX GT LT`; `FIELDS n f ...` |
| `HTTL`, `HPTTL`, `HEXPIRETIME`, `HPEXPIRETIME` (7.4) | read a field TTL | `-1` no TTL, `-2` no field |
| `HPERSIST` (7.4) | remove a field TTL | |
| `HGETEX`, `HSETEX`, `HGETDEL` (8.0) | read or write fields and change their lifetime; read and delete | `HSETEX` has `FNX`/`FXX` conditions |
| `HMSET` | deprecated alias of `HSET` | replies `OK` |

### List commands

| Command | Does | Notes |
|---|---|---|
| `LPUSH`, `RPUSH key e [e ...]` | add at head / tail | returns the new length; several elements are inserted one by one |
| `LPUSHX`, `RPUSHX` | push only if the list exists | `0` otherwise, no key is created |
| `LPOP`, `RPOP key [count]` | remove and return | a count returns an array |
| `LRANGE key s e` | read a range | inclusive; out of range → empty |
| `LINDEX`, `LSET`, `LINSERT`, `LREM`, `LTRIM`, `LLEN` | access and edit | `LSET` errors out of range; `LREM key count e` sign of `count` sets direction |
| `LPOS key e [RANK r] [COUNT n] [MAXLEN m]` | find positions | `RANK 0` is an error; `COUNT 0` returns all |
| `LMOVE src dst LEFT\|RIGHT LEFT\|RIGHT` | atomic move | replaces `RPOPLPUSH` |
| `BLPOP`, `BRPOP`, `BLMOVE` | blocking forms | timeout in seconds, `0` = forever; `BRPOPLPUSH` is deprecated |
| `LMPOP`, `BLMPOP numkeys key ... LEFT\|RIGHT [COUNT n]` | pop from the first non-empty list | returns the key and the elements |
| `LMOVEM`, `BLMOVEM` (8.10) | move several elements at once | `COUNT n` or `EXACTLY n`, then `OBO` or `BULK` |

`LMOVEM` takes up to `COUNT` elements or, with `EXACTLY`, all or nothing (`nil` if fewer are there); `OBO` moves them one by one like repeated `LMOVE`, `BULK` keeps the block order:

```text
> RPUSH s1 1 2 3
(integer) 3
> LMOVEM s1 d1 LEFT LEFT COUNT 3 OBO
1) "3"
2) "2"
3) "1"
> RPUSH s2 1 2 3
(integer) 3
> LMOVEM s2 d2 LEFT LEFT COUNT 3 BULK
1) "1"
2) "2"
3) "3"
```

### Set commands

| Command | Does | Notes |
|---|---|---|
| `SADD`, `SREM key m [m ...]` | add / remove | number of changes |
| `SISMEMBER`, `SMISMEMBER` | membership of one / several | `0`/`1` per member |
| `SCARD`, `SMEMBERS`, `SSCAN` | size, all members, iteration | |
| `SPOP key [count]`, `SRANDMEMBER key [count]` | take random members | `SPOP` removes; negative `SRANDMEMBER` count allows repeats |
| `SMOVE src dst m` | move a member | `1` moved, `0` not in `src` |
| `SINTER`, `SUNION`, `SDIFF` | algebra | a missing key is an empty set |
| `SINTERSTORE`, `SUNIONSTORE`, `SDIFFSTORE` | algebra into a key | returns the size |
| `SINTERCARD numkeys key ... [LIMIT n]` | size of the intersection | |
| `SUNIONCARD`, `SDIFFCARD` (8.10) | size of the union / difference | `LIMIT` for the difference |
| `SADDEX`, `SEXPIRE`, `SPEXPIRE`, `SEXPIREAT`, `SPEXPIREAT`, `STTL`, `SPTTL`, `SEXPIRETIME`, `SPEXPIRETIME`, `SPERSIST` (8.12) | member expiration | mirrors the hash field commands, with `MEMBERS n m ...` |

Set member expiration is new in 8.12 and works like hash field expiration:

```text
> SADDEX online EX 30 MEMBERS 2 u1 u2
(integer) 1
> STTL online MEMBERS 3 u1 u2 u3
1) (integer) 30
2) (integer) 30
3) (integer) -2
> SADD online u3
(integer) 1
> STTL online MEMBERS 1 u3
1) (integer) -1
> SEXPIRE online 100 MEMBERS 1 u3
1) (integer) 1
> SPERSIST online MEMBERS 2 u3 u1
1) (integer) 1
2) (integer) 1
```

`SADDEX` replies `1` when it wrote the members and `0` when its condition (`MNX`: none of the members exists, `MXX`: all of them exist) failed; in that case it writes nothing, not even the members that would pass. It is the natural way to keep "who is online" with a heartbeat.

## Internals

Redis chooses an internal encoding for each key and changes it when the collection grows. `OBJECT ENCODING key` shows it.

| Type | Small encoding | Large encoding | Switches when |
|---|---|---|---|
| hash | `listpack` (`listpackex` with field TTLs) | `hashtable` | more than `hash-max-listpack-entries` (512) fields or a value longer than `hash-max-listpack-value` (64 bytes) |
| list | `listpack` | `quicklist` | a node would exceed `list-max-listpack-size` (`-2` = 8 KB) |
| set | `intset` (only integers) | `listpack`, then `hashtable` | `set-max-intset-entries` (512), `set-max-listpack-entries` (128), `set-max-listpack-value` (64) |

Measured on this server:

```text
hash 512 fields     listpack        hash 513 fields     hashtable
hash value 64 bytes listpack        hash value 65 bytes hashtable
set  512 integers   intset          set  513 integers   hashtable
set  1,2 then "abc" listpack        set  129 strings    hashtable
list 100 x 100 B    quicklist (10 KB, over 8 KB)
```

A `listpack` is a single contiguous block of memory with length-prefixed entries: very compact, but a lookup scans it, which is fine for a few hundred entries and bad for thousands. An `intset` is a sorted array of integers searched by bisection. A `hashtable` is an open hash table with one allocation per entry. A `quicklist` is a linked list of listpack nodes, optionally compressing inner nodes (`list-compress-depth`, default `0`: off). Hashes and sets convert one way: once a collection becomes a `hashtable`, deleting most of it does not convert it back (a hash shrunk from 600 to 10 fields stayed `hashtable`). Lists do convert back: a 200-element `quicklist` trimmed to 3 elements became `listpack` again.

Every command on these types runs on the main thread and is atomic; the complexity is in the command's documentation. `LPUSH`/`RPUSH`/`LPOP`/`RPOP` and `SADD`/`SISMEMBER`/`HGET` are O(1); `LINDEX`/`LINSERT`/`LREM` are O(N); `SINTER` is O(N·M) for the smallest set of size N and M sets; `HGETALL`, `SMEMBERS`, `LRANGE` are O(N) in the elements returned.

## Gotchas

### 1. `HSET` counts new fields, not written ones

```text
> HSET user:1 name Alice age 30 city Paris
(integer) 3
> HSET user:1 age 31 email a@x.io
(integer) 1
```

An update of an existing field adds nothing to the reply. Do not use it to check that the write worked.

### 2. `HSET` on an expiring field cancels its TTL

```text
> HSET h a 1 b 2
(integer) 2
> HEXPIRE h 100 FIELDS 1 a
1) (integer) 1
> HSET h a 5
(integer) 0
> HTTL h FIELDS 1 a
1) (integer) -1
```

A whole-key `EXPIRE` does not change field TTLs either: after `EXPIRE h 10` the field still reported `200`. Use `HSETEX` to write a value and a lifetime together, and `HEXPIRE` with `GT`/`LT`/`NX`/`XX` for conditional updates:

```text
> HEXPIRE h 100 NX FIELDS 1 a
1) (integer) 0
> HEXPIRE h 200 GT FIELDS 1 a
1) (integer) 1
> HEXPIRE h 50 GT FIELDS 1 a
1) (integer) 0
> HEXPIRE h 100 FIELDS 3 a
(error) ERR wrong number of arguments
```

### 3. An empty collection vanishes together with its TTL

```text
> RPUSH t a
(integer) 1
> EXPIRE t 100
(integer) 1
> RPUSH t b
(integer) 2
> TTL t
(integer) 100
> LPOP t
"a"
> LPOP t
"b"
> RPUSH t c
(integer) 1
> TTL t
(integer) -1
```

Pushing to an existing list keeps its TTL, but once the last element is popped the key is gone, and the next push creates a new key without one. The same holds for `SREM`, `HDEL` and `LTRIM` leaving nothing.

### 4. A missing key and an empty result look different

```text
> LPOP nolist
(nil)
> LPOP nolist 2
(nil)
> LRANGE l 10 20
(empty array)
> SINTER a nokey
(empty array)
> SUNION a nokey
1) "1"
2) "2"
3) "3"
4) "4"
```

`LPOP key count` on a missing key returns a null, not an empty array (in RESP2). `SINTER` with a missing key is empty because the intersection with an empty set is empty; `SUNION` ignores it.

### 5. `LPUSH` with several elements reverses them

```text
> LPUSH cap 1 2 3 4 5
(integer) 5
> LTRIM cap 0 2
OK
> LRANGE cap 0 -1
1) "5"
2) "4"
3) "3"
```

The elements are pushed one by one to the head, so the last argument ends up first. `RPUSH` keeps the argument order.

### 6. `SRANDMEMBER` with a negative count repeats members

```text
> SRANDMEMBER a -5
1) "4"
2) "4"
3) "4"
4) "2"
5) "4"
```

A positive count gives distinct members (at most the set size); a negative one returns exactly `|count|` members and allows repeats. Your output will differ: it is random. `HRANDFIELD` follows the same rule.

### 7. `LPOS` and `HINCRBY` errors

```text
> LPOS l z RANK 0
(error) ERR RANK can't be zero: use 1 to start from the first match, 2 from the second ... or use negative to start from the end of the list
> HINCRBY user:1 name 1
(error) ERR hash value is not an integer
> HINCRBYFLOAT h a 1
"6"
```

`RANK` is 1-based and negative counts from the end. `HINCRBY` needs an integer value, while `HINCRBYFLOAT` accepts an integer-looking value and returns the result as a string without a trailing `.0`.

### 8. `HGETALL` field order is not a contract

For a plain `listpack` the fields come back in insertion order, and many tutorials show that. With field TTLs the encoding becomes `listpackex` and the order changed in our test, and for a `hashtable` it is arbitrary. Never rely on the order of `HGETALL`, `SMEMBERS` or `HKEYS`.

## Trade-offs and alternatives

| Need | Choice | Alternative |
|---|---|---|
| Object with fields | hash | JSON string; the JSON type (module 12) for nested data |
| Queue, simple | list + `LPOP` | |
| Queue, no lost jobs | list + `LMOVE`/`BLMOVE` | streams with consumer groups (module 08) |
| Unique ids | set | a bitmap or HyperLogLog when exact members are not needed (module 11) |
| Ranking | sorted set (module 04) | a list sorted in the application |
| Presence with timeout | set with member TTL (8.12) | a sorted set scored by time, or one key per member |

## Interview questions

<details><summary>1. What does `HSET` return and why?</summary>

The number of fields that were created, not the number written. Updating existing fields counts as 0.

</details>

<details><summary>2. How do you build a queue whose jobs survive a worker crash?</summary>

Move the job with `LMOVE`/`BLMOVE` from the queue to a processing list, remove it from there when finished, and have a janitor return stale items. Delivery is at least once. Streams with consumer groups give this with acknowledgements built in.

</details>

<details><summary>3. When does a hash switch from `listpack` to `hashtable`?</summary>

When it has more than `hash-max-listpack-entries` fields (512) or any value longer than `hash-max-listpack-value` bytes (64). The conversion is not reversed when the hash shrinks.

</details>

<details><summary>4. Why is `LINDEX` in the middle of a long list slow?</summary>

A list is a linked sequence of nodes, so access by index walks from an end: O(N). Lists are designed for operations at the ends.

</details>

<details><summary>5. What happens to a key's TTL when its last element is removed and you push again?</summary>

The empty key is deleted with its TTL; the new push creates a key with no expiration.

</details>

<details><summary>6. What is the difference between `SPOP` and `SRANDMEMBER`?</summary>

`SPOP` removes the members it returns, `SRANDMEMBER` does not. With a negative count only `SRANDMEMBER` may repeat members.

</details>

<details><summary>7. How do you count the users active on both of two days without transferring them?</summary>

`SINTERCARD 2 day1 day2`. `LIMIT` stops counting early when only a threshold matters.

</details>

<details><summary>8. What is the complexity of `SINTER`?</summary>

O(N·M) where N is the size of the smallest set and M the number of sets, so one small set makes the intersection cheap.

</details>

<details><summary>9. Why should you avoid `HGETALL` and `SMEMBERS` on large collections?</summary>

They are O(N), build the whole reply in memory and block the single thread. Use `HSCAN`/`SSCAN`, which return batches (and may repeat elements).

</details>

<details><summary>10. How can a hash field expire on its own?</summary>

Since Redis 7.4: `HEXPIRE`/`HPEXPIRE` (and `HGETEX`/`HSETEX` in 8.0). Overwriting the field with `HSET` removes its TTL.

</details>

<details><summary>11. What does `BLPOP q1 q2 0` do?</summary>

It waits without a time limit for an element in `q1` or `q2` (checked in this order) and returns the name of the list and the element. A blocked client does not block the server but holds its connection.

</details>

<details><summary>12. Why does `LPUSH l 1 2 3` produce `3 2 1`?</summary>

Each element is pushed to the head in turn, so the last argument is first. `RPUSH l 1 2 3` produces `1 2 3`.

</details>

<details><summary>13. `SADD s a` then `SMOVE s t a` twice: what do the replies mean?</summary>

`1` then `0`: the first moved the member, the second found nothing to move. `SMOVE` is atomic, so the member is never in both sets or in neither.

</details>

<details><summary>14. When would you keep set members with a TTL instead of a sorted set scored by time?</summary>

For simple presence ("online"): Redis 8.12 expires members itself, so there is no cleanup job. A sorted set is still better when you also need ranges by time or a count in a window.

</details>

## Cheat sheet

```text
HSET k f v ...  HGET  HMGET  HGETALL  HDEL  HINCRBY  HEXPIRE k s FIELDS n f ...  HTTL  HGETEX  HSETEX
LPUSH/RPUSH  LPOP/RPOP [n]  LRANGE k 0 -1  LTRIM  LMOVE  BLMOVE  BLPOP k... timeout  LPOS
SADD  SREM  SISMEMBER  SMISMEMBER  SINTER  SUNION  SDIFF  SINTERCARD n k... [LIMIT]  SSCAN
OBJECT ENCODING k      CONFIG GET hash-max-listpack-*  set-max-*  list-max-listpack-size
```

## Related materials

- Previous: [advanced theory](advanced.en.md). Next: [04 · Sorted sets](../04-sorted-sets/overview.en.md).
- [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [15 · Internals](../15-internals/overview.en.md); [11 · Probabilistic and special types](../11-probabilistic-and-special-types/overview.en.md).

## Sources

- [Redis commands: hash](https://redis.io/docs/latest/commands/?group=hash), [list](https://redis.io/docs/latest/commands/?group=list), [set](https://redis.io/docs/latest/commands/?group=set)
- [`HSET`](https://redis.io/docs/latest/commands/hset/), [`LPOS`](https://redis.io/docs/latest/commands/lpos/), [`SRANDMEMBER`](https://redis.io/docs/latest/commands/srandmember/)
- [Memory optimization](https://redis.io/docs/latest/operate/oss_and_stack/management/optimization/memory-optimization/)
- Output of `COMMAND DOCS` on Redis 8.12.2 for the 8.10 and 8.12 commands
