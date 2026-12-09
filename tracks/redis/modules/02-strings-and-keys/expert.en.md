---
title: "Strings and keys: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 02-strings-and-keys
part: 1
tags: [redis, string, scan, digest, incrbyfloat, limits, lcs]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-09
---

# Strings and keys: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~2 h

Replies marked "observed" were produced on Redis 8.12.2.

## Reference

### String commands

| Command | Since | What it does | Complexity |
|---|---|---|---|
| `SET key value [NX\|XX\|IFEQ v\|IFNE v\|IFDEQ d\|IFDNE d] [GET] [EX\|PX\|EXAT\|PXAT\|KEEPTTL]` | 1.0 (options later) | write a value; the conditions on the value are 8.4 | O(1) |
| `GET key` | 1.0 | read | O(1) |
| `GETDEL key` | 6.2 | read and delete | O(1) |
| `GETEX key [EX\|PX\|EXAT\|PXAT\|PERSIST]` | 6.2 | read and change the expiration | O(1) |
| `MSET` / `MGET` | 1.0 | write / read many keys | O(N) |
| `MSETNX` | 1.0.1 | write many keys only if none exists | O(N) |
| `MSETEX numkeys k v ... [NX\|XX] [EX\|PX\|EXAT\|PXAT\|KEEPTTL]` | 8.4 | write many keys with a shared expiration | O(N) |
| `APPEND`, `STRLEN` | 2.0, 2.2 | append, length in bytes | O(1) |
| `GETRANGE key s e` | 2.4 | substring, inclusive indexes (`SUBSTR` is the deprecated alias) | O(N) of the result |
| `SETRANGE key offset value` | 2.2 | overwrite from an offset, pad with zero bytes | O(1) amortized |
| `INCR`, `DECR`, `INCRBY`, `DECRBY` | 1.0 | 64-bit integer arithmetic | O(1) |
| `INCRBYFLOAT` | 2.6 | floating-point arithmetic, reply is a string | O(1) |
| `LCS k1 k2 [LEN] [IDX] [MINMATCHLEN n] [WITHMATCHLEN]` | 7.0 | longest common subsequence | O(N*M) |
| `DIGEST key` | 8.4 | the XXH3 hash of the value as 16 hex digits | O(N) |
| `DELEX key [IFEQ\|IFNE\|IFDEQ\|IFDNE ...]` | 8.4 | conditional delete | O(1) for `IFEQ`/`IFNE`, O(N) for the digest forms |
| `SETNX`, `SETEX`, `PSETEX`, `GETSET` | 1.0–2.6 | old forms, replaced by `SET` options | O(1) |

The "since" column comes from `COMMAND DOCS` of the running server; the option list of `SET` has this history: `EX`, `PX`, `NX`, `XX` in 2.6.12, `KEEPTTL` in 6.0, `GET`, `EXAT`, `PXAT` in 6.2, `NX` with `GET` in 7.0, `IFEQ`, `IFNE`, `IFDEQ`, `IFDNE` in 8.4.

### Limits

| Limit | Value |
|---|---|
| Maximum string size | 512 MB (`proto-max-bulk-len`) |
| Integer range for `INCR` | −2^63 … 2^63−1 |
| Key size | up to 512 MB too, but keep keys short |
| `SETRANGE` beyond the limit | error `string exceeds maximum allowed size (proto-max-bulk-len)` |

### Glob patterns for `KEYS` and `SCAN MATCH`

| Pattern | Matches |
|---|---|
| `*` | any run of characters |
| `?` | exactly one character |
| `[ab]`, `[a-c]` | one of the listed characters / a range |
| `[^a]` | any character except `a` |
| `\*` | a literal `*` |

## Internals

- **Encodings.** A string is stored as `int` (a 64-bit integer), `embstr` (short, in one allocation with its header) or `raw` (long or modified). `INCR` works on any string that parses as a canonical 64-bit integer.
- **`SCAN` and the hash table.** The keyspace is a hash table that resizes while you iterate. `SCAN` walks buckets using a reverse-binary cursor, so growth or shrinkage during an iteration does not make it skip keys that were present throughout; this is the reason keys can be returned more than once, never zero times.
- **`INCRBYFLOAT`** stores the result as a string with the shortest decimal form, so `0.1 + 0.2` is `"0.3"` (observed), not the binary-float artifact `0.30000000000000004`; scientific notation is accepted on input (`1e2` worked).
- **`DIGEST`** returns the XXH3 hash of the value; the digest forms of `SET`/`DELEX` compare it instead of the value itself.

## Gotchas

### 1. `MSETNX` is all or nothing

```text
> MSET x 1 y 2
OK
> MSETNX y 3 z 4
(integer) 0
> EXISTS z
(integer) 0
```

One existing key stops the whole write; `z` was not created. The reply `0` does not say which key was the problem.

### 2. `INCR` rejects numbers that look odd

```text
> SET n -0
OK
> INCR n
(error) ERR value is not an integer or out of range
> SET z 007
OK
> INCR z
(error) ERR value is not an integer or out of range
```

Only the canonical form of an integer is accepted: no leading zeros, no `-0`, no spaces. Overflow is an error as well:

```text
> SET i 5
OK
> INCRBY i 9223372036854775807
(error) ERR increment or decrement would overflow
> DECRBY i -9223372036854775808
(error) ERR decrement would overflow
```

### 3. `INCRBYFLOAT` refuses infinity

```text
> INCRBYFLOAT f inf
(error) ERR increment would produce NaN or Infinity
```

### 4. `GETRANGE` clamps; `STRLEN` counts bytes

```text
> GETRANGE s 100 200
""
> GETRANGE s 5 2
""
> GETRANGE s -100 3
"Hell"
> SET u "héllo"
OK
> STRLEN u
(integer) 6
> GETRANGE u 0 1
"h\xc3"
```

Out-of-range indexes are clamped, an inverted range is empty, and indexes count bytes, not characters: slicing a UTF-8 string can cut a character in half.

### 5. `SETRANGE` with an empty value does not create a key

```text
> SETRANGE nokey 0 ""
(integer) 0
> EXISTS nokey
(integer) 0
```

### 6. A condition on the wrong type is an error, on a missing key a `nil`

```text
> LPUSH lst a
(integer) 1
> SET lst v IFEQ a
(error) WRONGTYPE Operation against a key holding the wrong kind of value
> SET missing x IFEQ abc
(nil)
```

`IFEQ` never creates a key: a missing key simply does not match.

### 7. The digest form wants exactly 16 hex digits

```text
> SET token2 v2 IFDEQ 00000000
(error) ERR must be exactly 16 hexadecimal characters
```

### 8. `GETDEL` twice

```text
> GETDEL tmp
"v"
> GETDEL tmp
(nil)
```

This makes a one-time token: whoever deletes it first gets the value.

## Trade-offs and alternatives

| Need | String command | Alternative |
|---|---|---|
| Atomic counter | `INCR` | a hash field with `HINCRBY` when many counters belong together |
| Lock with owner check | `SET NX EX` + `DELEX IFEQ` (8.4) | a Lua script on older versions (module 07) |
| Compare and swap | `SET IFEQ` (8.4) | `WATCH` + `MULTI` (module 07) |
| Many keys, one deadline | `MSETEX` (8.4) | `MULTI` with several `SET ... EX` |
| Find keys | `SCAN` | keep an index in a set or sorted set |

## Interview questions

<details><summary>1. Why can `SCAN` return the same key twice but never miss a key that was present throughout?</summary>

The keyspace is a hash table that may be resized during the iteration. `SCAN` uses a reverse-binary cursor so that the buckets visited before a resize are still covered after it; a bucket split can make some keys appear again.

</details>

<details><summary>2. What does `COUNT` mean in `SCAN`?</summary>

A hint of how many entries to examine per call, not how many to return. With `MATCH`, filtering happens after the entries are examined, so a batch can be empty.

</details>

<details><summary>3. How do you implement "set the key only if it still holds the value I read"?</summary>

`SET key new IFEQ old` on Redis 8.4+, or `WATCH`/`MULTI`/`EXEC`, or a Lua script, on older versions.

</details>

<details><summary>4. What is wrong with `SETNX lock 1` followed by `EXPIRE lock 10`?</summary>

Two separate commands: a crash between them leaves a lock without expiration. Use `SET lock 1 NX EX 10`.

</details>

<details><summary>5. What is the maximum size of a string value?</summary>

512 MB (`proto-max-bulk-len`).

</details>

<details><summary>6. Does `INCR` work on the value `"007"`? On `"1.5"`?</summary>

No for both: `ERR value is not an integer or out of range`. Use `INCRBYFLOAT` for decimals; leading zeros are not canonical.

</details>

<details><summary>7. How do `MSET` and `MSETNX` differ in atomicity?</summary>

Both are atomic. `MSET` always writes everything; `MSETNX` writes everything only if none of the keys exists and otherwise writes nothing and returns `0`.

</details>

<details><summary>8. Why is `STRLEN` of `"héllo"` 6?</summary>

It counts bytes; `é` takes two bytes in UTF-8.

</details>

<details><summary>9. When would you store an object as one string and when as a hash?</summary>

A string when the object is read and written whole and expires as a unit; a hash when fields change independently or you read only some of them.

</details>

<details><summary>10. What does `GETEX key PERSIST` do?</summary>

It returns the value and removes the expiration in one atomic command.

</details>

<details><summary>11. Why is `SCAN ... MATCH foo*` on a huge database still slow?</summary>

`MATCH` filters after examining the entries, so the server still walks the whole keyspace; only the amount of data returned shrinks.

</details>

## Cheat sheet

```text
MSET k v [k v ...]  MGET k...  MSETNX k v ...  MSETEX n k v ... EX s     (8.4)
APPEND k s   STRLEN k   GETRANGE k s e   SETRANGE k off s   GETDEL k   GETEX k PERSIST
INCR/DECR k   INCRBY/DECRBY k n   INCRBYFLOAT k f
SET k v NX|XX|IFEQ v|IFNE v  [GET] [EX s|KEEPTTL]      DELEX k IFEQ v    DIGEST k
SCAN cursor [MATCH p] [COUNT n] [TYPE t]      redis-cli --scan --pattern p
```

## Related materials

- Previous: [advanced theory](advanced.en.md). Next: [03 · Hashes, lists and sets](../03-hashes-lists-and-sets/overview.en.md).
- [13 · Performance and memory](../13-performance-and-memory/overview.en.md); [15 · Internals](../15-internals/overview.en.md).

## Sources

- [`SET`](https://redis.io/docs/latest/commands/set/), [`MSETEX`](https://redis.io/docs/latest/commands/msetex/), [`DELEX`](https://redis.io/docs/latest/commands/delex/), [`DIGEST`](https://redis.io/docs/latest/commands/digest/), [`LCS`](https://redis.io/docs/latest/commands/lcs/)
- [`SCAN`](https://redis.io/docs/latest/commands/scan/) and [`INCRBYFLOAT`](https://redis.io/docs/latest/commands/incrbyfloat/)
- [Redis strings](https://redis.io/docs/latest/develop/data-types/strings/)
