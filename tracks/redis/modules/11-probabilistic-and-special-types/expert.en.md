---
title: "Probabilistic and special types: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, bitfield, geospatial, geohash, bloom-filter, cuckoo-filter, count-min-sketch, top-k, t-digest, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Probabilistic and special types: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~3 h

All examples were run on Redis 8.12.2 and redis-py 8.2.0.

## Reference

### HyperLogLog

| Command | What it does | Note |
|---|---|---|
| `PFADD key [element ...]` | adds elements | returns 1 if the estimate may have changed, otherwise 0 |
| `PFCOUNT key [key ...]` | estimate of unique elements | with several keys counts over the union without changing the keys |
| `PFMERGE dest [source ...]` | merges into `dest` | nonexistent sources are treated as empty |
| `PFDEBUG`, `PFSELFTEST` | debugging | `PFDEBUG ENCODING key` shows `sparse`/`dense` |

### Bitmaps and `BITFIELD`

| Command | What it does |
|---|---|
| `SETBIT key offset 0\|1`, `GETBIT key offset` | one bit; return the previous/current value |
| `BITCOUNT key [start end [BYTE\|BIT]]` | number of ones; bounds are in bytes by default |
| `BITPOS key bit [start [end [BYTE\|BIT]]]` | position of the first bit with the given value |
| `BITOP AND\|OR\|XOR\|NOT\|DIFF\|DIFF1\|ANDOR\|ONE dest key [key ...]` | bitwise operation into `dest`; returns the result length in bytes |
| `BITRANGEINTARRAY key start end [BYTE\|BIT] [LIMIT n] [ZEROS]` | numbers of set (or cleared) bits, Redis 8.12 |
| `BITFIELD key GET\|SET\|INCRBY type offset [value] … [OVERFLOW WRAP\|SAT\|FAIL]` | integers of arbitrary width; `type` is `i1…i64` or `u1…u63` |
| `BITFIELD_RO key GET type offset` | the same, read only |

### Geo

| Command | Note |
|---|---|
| `GEOADD key [NX\|XX] [CH] lon lat member ...` | longitude −180…180, latitude ≈ ±85.05 |
| `GEOPOS`, `GEODIST key a b [m\|km\|ft\|mi]`, `GEOHASH` | a missing member gives `nil` |
| `GEOSEARCH key FROMMEMBER\|FROMLONLAT BYRADIUS\|BYBOX … [ASC\|DESC] [COUNT n [ANY]] [WITHCOORD] [WITHDIST] [WITHHASH]` | the main search |
| `GEOSEARCHSTORE dest src … [STOREDIST]` | result into a sorted set |
| `GEORADIUS`, `GEORADIUSBYMEMBER` (+`_RO`) | deprecated forms |

### Filters, counters, Top-K, t-digest

| Structure | Main commands | Key parameters |
|---|---|---|
| Bloom | `BF.RESERVE/ADD/MADD/EXISTS/MEXISTS/INSERT/INFO/CARD/SCANDUMP/LOADCHUNK` | error, capacity, `EXPANSION`, `NONSCALING` |
| Cuckoo | `CF.RESERVE/ADD/ADDNX/INSERT/INSERTNX/EXISTS/MEXISTS/COUNT/DEL/INFO/SCANDUMP/LOADCHUNK/COMPACT` | capacity, `BUCKETSIZE`, `MAXITERATIONS`, `EXPANSION` |
| Count-Min | `CMS.INITBYDIM/INITBYPROB/INCRBY/QUERY/MERGE/INFO` | width and depth, or error and probability |
| Top-K | `TOPK.RESERVE/ADD/INCRBY/QUERY/COUNT/LIST/INFO` | `k`, width, depth, decay |
| t-digest | `TDIGEST.CREATE/ADD/RESET/MERGE/MIN/MAX/QUANTILE/CDF/RANK/REVRANK/BYRANK/BYREVRANK/TRIMMED_MEAN/INFO` | `COMPRESSION` |

> ⚠️ Verify: the full list of subcommands was checked against the redis.io documentation, but not every one of them was run. The ones shown in the examples were run.

Key types in `TYPE`: Bloom is `MBbloom--`, Cuckoo is `MBbloomCF`, CMS is `CMSk-TYPE`, Top-K is `TopK-TYPE`, t-digest is `TDIS-TYPE`. HyperLogLog and bitmaps are ordinary `string`s, the geo index is a `zset`.

## Internals

### HyperLogLog is a string with a header

An HLL key is an **ordinary string** that begins with the magic word `HYLL`:

```text
> PFADD h a b
> GETRANGE h 0 3
"HYLL"
> PFDEBUG ENCODING h
"sparse"
> STRLEN h
(integer) 24
```

For two elements the string takes 24 bytes. This is the "sparse" representation, which stores only non-zero registers. When it exceeds `hll-sparse-max-bytes` (default `3000`), Redis switches to the "dense" one: 16,384 registers of 6 bits, that is 12,288 bytes plus a 16-byte header. This is the 12,304 bytes from the [advanced theory](advanced.en.md#error-and-memory-of-hyperloglog).

Because of the string representation:

- A damaged or foreign key gives the error `WRONGTYPE Key is not a valid HyperLogLog string value.` This is a header check, not a key type check:

```text
> SET s hello
> PFADD s x
(error) WRONGTYPE Key is not a valid HyperLogLog string value.
> PFCOUNT s
(error) WRONGTYPE Key is not a valid HyperLogLog string value.
```

- An HLL can be copied, saved and moved as a string (`DUMP`/`RESTORE`, `GET`/`SET`), but you cannot write to it with ordinary string commands.
- The standard error of about 0.81% (from the Redis documentation) is a statistic over many runs, and in a single measurement it may fall outside the bounds; in our measurement it was 0.70%, 0.89%, 0.53%.

### A bitmap is a string that grows on demand

`SETBIT` at an offset automatically **pads the string with zeros** to the required length. Offset 100 gives 13 bytes; the maximum offset is 2³²−1, and a bit at such an offset allocates 512 MB:

```text
> SETBIT big 100 1
> STRLEN big
(integer) 13
> GETBIT big 5000
(integer) 0
> STRLEN big
(integer) 13
```

`GETBIT` beyond the string returns 0 and allocates nothing. A bit value is only 0 or 1:

```text
> SETBIT k 0 2
(error) ERR bit is not an integer or out of range
```

### The geo index is a sorted set with a geohash in the score

`GEOADD` puts a point into a **sorted set**, and the score is a 52-bit geohash (an integer that fits in a `double`):

```text
> GEOADD g 13.36 38.11 p
> TYPE g
zset
> ZSCORE g p
"3479099943497504"
> GEOHASH g p
1) "sqc8b18qyd0"
> GEOPOS g p nobody
1) 1) "13.35999995470047"
   2) "38.11000028671503"
2) (nil)
```

Consequences:

- Coordinates are stored quantized: we wrote 13.36 / 38.11 and read 13.35999995… / 38.11000028… (a difference of the order of 10⁻⁷ degrees).
- All `Z*` commands work on a geo key, but nothing prevents writing an ordinary member into it.

If you write an ordinary member with `ZADD g 1 zz`, `GEOPOS` decodes its score as a geohash and returns meaningless coordinates:

```text
> ZADD g 1 zz
> GEOPOS g zz
1) 1) "-179.99999731779099"
   2) "-85.05112497791825"
```

### Filters, CMS, Top-K, t-digest are separate types

These are types with their own data structures: they cannot be read with string commands, and `TYPE` returns an internal name.

**Bloom.** `BF.INFO` shows the layers:

```text
> BF.ADD bfd x
> BF.INFO bfd
Capacity: 100 · Size: 240 · Number of filters: 1 · Number of items inserted: 1 · Expansion rate: 2
```

If the filter is full, by default a new layer is added with the capacity increased by a factor of `Expansion rate`. A query checks the layers, so it gets more expensive as their number grows. `NONSCALING` forbids expansion (the error `non scaling filter is full` on the 101st element at capacity 100).

**Cuckoo.** Stores fingerprints of elements in buckets (`Bucket size: 2`, `Max iterations: 20`):

```text
> CF.RESERVE cfd 100
> CF.INFO cfd
Size: 184 · Number of buckets: 64 · Number of filters: 1 · Number of items inserted: 0 · Number of items deleted: 0 · Bucket size: 2 · Expansion rate: 1 · Max iterations: 20
```

Deletion works by fingerprint: if two elements have the same fingerprint in the same bucket, deleting one may "knock out" the other.

**Count-Min Sketch.** A table of counters `depth × width`; `CMS.INITBYPROB 0.001 0.01` gives `width: 2000`, `depth: 7`, `cell_size: 4`. Each element increments one cell in each row, and a query takes the **minimum**, so the error is only upward.

**Top-K.** An implementation based on counters with decay (`decay`). `TOPK.INFO t` for `TOPK.RESERVE t 2` returned `k: 2, width: 8, depth: 7, decay: 0.9`.

**t-digest.** Stores compressed "centroids"; `TDIGEST.INFO` shows `Compression`, `Capacity`, the number of merged and unmerged nodes and observations.

## Gotchas

### 1. `PFADD` does not return the number added

```text
> PFADD h a b
(integer) 1
> PFADD h a
(integer) 0
> PFADD h
(integer) 0
> PFADD nokey
(integer) 1
> EXISTS nokey
(integer) 1
```

A result of 1 means "the internal state changed". `PFADD` without elements on an existing key returns 0, and on a nonexistent key it **creates** an empty HLL and returns 1.

### 2. `PFCOUNT` on a missing key is 0, `PFMERGE` does not complain

```text
> PFCOUNT nope
(integer) 0
> PFMERGE m h nope
OK
> PFCOUNT m
(integer) 2
```

A typo in a key name causes no error: the HLL is silently treated as empty.

### 3. Multi-key `PFCOUNT` is more expensive than a plain one

`PFCOUNT h h2` returned 3 (the union of `{a, b}` and `{b, c}`) and did not change the keys: the estimate is computed by merging registers on the fly. For frequent queries over a window, run `PFMERGE` into a separate key in advance and count from it.

### 4. `BITOP ONE` is not "any of"

For `a = {1, 5, 9}`, `b = {5, 7}`, `c = {1, 7}` the `BITOP ONE` result is only `{9}`: the bit is set in exactly one map. Bits 1, 5 and 7 are in two maps each.

### 5. `BITCOUNT` bounds are in bytes

`BITCOUNT a 0 0` is the first 8 bits, not one bit. For bit bounds specify `BIT`.

### 6. There is no `BF.DEL`

```text
> BF.DEL bfd x
(error) ERR unknown command 'BF.DEL', with args beginning with: 'bfd' 'x'
```

You cannot delete from a Bloom filter; you need a cuckoo filter (`CF.DEL`) or a rebuild.

### 7. `BF.RESERVE` on an existing key

```text
> BF.RESERVE bfd 0.01 100
(error) ERR item exists
```

A filter created automatically by the first `BF.ADD` has default parameters (capacity 100, error 1%). If you forgot `BF.RESERVE`, the only way to fix it is to delete the key.

### 8. `CF.DEL` for a missing element

```text
> CF.DEL cfd never
(integer) 0
```

If someone else's element has a matching fingerprint, `CF.DEL` for a "not added" element may delete exactly that one. Call `CF.DEL` only for elements that were definitely added.

### 9. `TOPK.ADD` returns the pushed-out elements

```text
> TOPK.RESERVE t 2
> TOPK.ADD t a b c
1) (nil)
2) (nil)
3) "a"
```

The result is not "accepted/not" but a list of elements pushed out of the top (or `nil`). Here adding `c` pushed out `a`.

### 10. An empty t-digest returns `nan`

```text
> TDIGEST.CREATE td
> TDIGEST.QUANTILE td 0.5
1) "nan"
> TDIGEST.QUANTILE td 1.5
(error) T-Digest: quantile should be in [0,1]
```

A quantile outside [0, 1] is an error, and for an empty digest the result is `nan`. This value must be handled on the client.

### 11. `CMS.INITBYDIM` on an existing key

```text
> CMS.INITBYDIM m1 100 3
> CMS.INITBYDIM m2 200 3
(error) CMS: key already exists
```

(in the second call `m2` already existed). `CMS.INITBYDIM` does not overwrite a key. CMS and Top-K structures also cannot be read with string commands: they have their own types `CMSk-TYPE` and `TopK-TYPE`.

### 12. A geo key is just a zset

`GEOPOS` on a member added with `ZADD` returns meaningless coordinates (see above), and `GEOADD` with a latitude outside ±85.05 gives the error `invalid longitude,latitude pair`.

## Trade-offs and alternatives

| Task | Exact solution | Approximate | Choice |
|---|---|---|---|
| Unique elements | `SET` (300× more memory, as measured) | HyperLogLog (12 KB) | HLL if ~1% error is acceptable and no list is needed |
| Was it seen | `SET`, bitmap | Bloom, Cuckoo | Bloom is add-only; Cuckoo gives deletion and counting |
| How many times | `HASH`/`ZSET` counters | CMS | CMS for a huge number of keys, error only upward |
| Top | `ZSET` with `ZINCRBY` | Top-K | Top-K for a huge alphabet |
| Quantiles | store all values | t-digest | t-digest for latencies |
| Proximity | `GEOSEARCH` | — | exact, by index |

Bitmaps are economical only for dense numeric identifiers. For sparse spaces (UUIDs, large numbers) use sets or HLL.

## Interview questions

<details>
<summary>1. How much memory does HyperLogLog take and what does it depend on?</summary>

No more than 12,304 bytes (16,384 registers of 6 bits plus a 16-byte header) regardless of the number of elements. For a small number of elements a sparse representation is used, which is smaller (1,910 bytes for 1000 elements in the measurement); the switch to dense happens when `hll-sparse-max-bytes` (3000 by default) is exceeded. More: [internals](#internals).
</details>

<details>
<summary>2. Why did `PFADD` return 0: does that mean the element was not added?</summary>

No. 0 means the cardinality estimate did not change (the element is already counted, or it did not affect the registers). With HLL you cannot find out whether a specific element was added.
</details>

<details>
<summary>3. How do you count unique visitors for a week if you have an HLL per day?</summary>

`PFCOUNT d1 d2 … d7` counts over the union without changing the keys; or `PFMERGE week d1 … d7` and then `PFCOUNT week`. You cannot add up the daily estimates: one user would be counted several times.
</details>

<details>
<summary>4. How do you find users active both yesterday and today, with a million users?</summary>

A bitmap per day (a bit per identifier) and `BITOP AND dest day1 day2`, then `BITCOUNT dest` for the number or `BITRANGEINTARRAY` (8.12) for the list of identifiers. With HLL this is impossible: it does not support intersections.
</details>

<details>
<summary>5. How does `BITCOUNT key 0 0` differ from `BITCOUNT key 0 0 BIT`?</summary>

The first counts ones in the first **byte** (bits 0–7), the second only in bit 0. The default unit is the byte.
</details>

<details>
<summary>6. What do the `OVERFLOW` modes of `BITFIELD` do?</summary>

`WRAP` (the default) wraps past the type boundary (for `u8`, 250 + 10 = 4), `SAT` stops at the maximum (255), `FAIL` does not change the value and returns `nil`.
</details>

<details>
<summary>7. How is geo data stored and what follows from that?</summary>

It is a sorted set whose score is a 52-bit geohash. Consequences: `Z*` commands can be used, `TYPE` returns `zset`, coordinates are quantized (reading gives values accurate to about 10⁻⁷ degrees), and writing an ordinary member via `ZADD` corrupts the geo data.
</details>

<details>
<summary>8. Why is `GEOSEARCH` better than `GEORADIUS`?</summary>

It replaces the deprecated `GEORADIUS` and `GEORADIUSBYMEMBER`, can search by rectangle (`BYBOX`) and by center given as a member or as coordinates, and `GEOSEARCHSTORE` saves the result (with `STOREDIST`, the distances).
</details>

<details>
<summary>9. What is a Bloom filter false positive, and are there false negatives?</summary>

A filter may answer "possibly present" for an absent element (0.52% in the measurement at a configured 1%), but "definitely not" is always correct: there are no false negatives. So a positive answer must be rechecked in the primary store.
</details>

<details>
<summary>10. What happens if you add more elements to a Bloom filter than its capacity?</summary>

By default a new layer is added (`Number of filters` grows, capacity grows by a factor of `Expansion rate`): memory and query time grow. With `NONSCALING` the filter answers with the error `non scaling filter is full`.
</details>

<details>
<summary>11. When should you choose Cuckoo over Bloom?</summary>

When you need to delete elements (`CF.DEL`) or count repeated additions (`CF.COUNT`). The price is more memory and the risk of a wrong deletion if you call `CF.DEL` for an element that was not added.
</details>

<details>
<summary>12. Why does Count-Min Sketch only overestimate the count?</summary>

Different elements can land in the same cell and increase its sum, so every cell is at least the true count. A query takes the minimum over the rows to pick the least contaminated cell, but underestimating is impossible.
</details>

<details>
<summary>13. What does `TOPK.ADD` return and how do you know an element is in the top?</summary>

For each added element `TOPK.ADD` returns the element pushed out of the top, or `nil`. To check presence in the top use `TOPK.QUERY` (1/0), for the whole list `TOPK.LIST [WITHCOUNT]`. The count is approximate.
</details>

<details>
<summary>14. What is t-digest for, and what does `TDIGEST.CDF` mean?</summary>

For estimating quantiles of a stream (for example p99 latency) in bounded memory. `QUANTILE` gives the value for a fraction, `CDF` the fraction of observations not greater than a value. The `COMPRESSION` parameter balances accuracy against memory.
</details>

## Cheat sheet

```text
PFADD h x · PFCOUNT h [h2…] · PFMERGE dest h1 h2
SETBIT k off 1 · BITCOUNT k [s e [BIT]] · BITOP AND|OR|XOR|NOT|DIFF|DIFF1|ANDOR|ONE dest k…
BITFIELD k OVERFLOW SAT INCRBY u8 0 10 · BITRANGEINTARRAY k 0 -1 BIT
GEOADD g lon lat m · GEOSEARCH g FROMLONLAT x y BYRADIUS 5 km ASC WITHDIST
BF.RESERVE b 0.01 1000 [NONSCALING] · BF.ADD/EXISTS · CF.ADD/DEL/COUNT
CMS.INITBYDIM k w d · CMS.INCRBY k a 1 · CMS.QUERY · TOPK.RESERVE k 3 50 3 0.9
TDIGEST.CREATE k · TDIGEST.ADD k v… · TDIGEST.QUANTILE k 0.99
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [04 · Sorted sets](../04-sorted-sets/overview.en.md) (geo is a zset); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- [Probabilistic structures in algorithms](../../../algorithms/modules/15-probabilistic-structures/overview.en.md).

## Sources

- [PFADD](https://redis.io/docs/latest/commands/pfadd/), [PFCOUNT](https://redis.io/docs/latest/commands/pfcount/), [PFMERGE](https://redis.io/docs/latest/commands/pfmerge/)
- [BITOP](https://redis.io/docs/latest/commands/bitop/), [BITCOUNT](https://redis.io/docs/latest/commands/bitcount/), [BITFIELD](https://redis.io/docs/latest/commands/bitfield/), [BITRANGEINTARRAY](https://redis.io/docs/latest/commands/bitrangeintarray/)
- [GEOADD](https://redis.io/docs/latest/commands/geoadd/), [GEOSEARCH](https://redis.io/docs/latest/commands/geosearch/), [GEOSEARCHSTORE](https://redis.io/docs/latest/commands/geosearchstore/)
- [Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/), [Cuckoo filter](https://redis.io/docs/latest/develop/data-types/probabilistic/cuckoo-filter/), [Count-min sketch](https://redis.io/docs/latest/develop/data-types/probabilistic/count-min-sketch/), [Top-K](https://redis.io/docs/latest/develop/data-types/probabilistic/top-k/), [t-digest](https://redis.io/docs/latest/develop/data-types/probabilistic/t-digest/)
