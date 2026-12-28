---
title: "Probabilistic and special types: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, bitfield, geosearch, bloom-filter, cuckoo-filter, count-min-sketch, top-k, t-digest, redis-py]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Probabilistic and special types: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~3 h

All outputs were obtained on Redis 8.12.2 (`redis:8`) and redis-py 8.2.0.

## Error and memory of HyperLogLog

HyperLogLog with an accuracy of about 0.81% takes at most 12 KB regardless of the number of elements. For a small number of elements it starts with a compact "sparse" representation and switches to the full one when that grows. A check at different volumes (the key grows as elements `user:0` … `user:N-1` are added):

```python
import redis
r = redis.Redis(decode_responses=True); r.flushall()
for n in (1000, 10000, 100000):
    r.delete("h")
    pipe = r.pipeline(transaction=False)
    for i in range(n):
        pipe.pfadd("h", f"user:{i}")
        if i % 5000 == 4999: pipe.execute()
    pipe.execute()
    c = r.pfcount("h")
    print(f"n={n:>8} pfcount={c:>8} error={(c-n)/n*100:+.2f}% strlen={r.strlen('h')} memory={r.memory_usage('h')}")
```

```text
n=    1000 pfcount=    1007 error=+0.70% strlen=1910 memory=2580
n=   10000 pfcount=   10089 error=+0.89% strlen=12304 memory=14356
n=  100000 pfcount=   99471 error=-0.53% strlen=12304 memory=14356
```

The error stays within a percent, and the size is a 12,304-byte string (14,356 bytes including overhead) at volumes from ten thousand. For comparison: a set of 100,000 such elements took 4,361,830 bytes, about 300 times more.

Practical consequences:

- For daily unique visitors keep one HLL per day (`visitors:2026-12-08`) and combine them over a week with `PFCOUNT` on several keys or with `PFMERGE`.
- HLL cannot do intersections. For "visited both yesterday and today" you need bitmaps (if identifiers are numeric) or sets.
- The sparse representation is used until the string exceeds `hll-sparse-max-bytes` (3000 bytes by default).

## Analytics on bitmaps

Bitmaps suit "by day" metrics well. One key per day, a bit per numeric user identifier:

```text
> BITOP AND retained active:2026-12-08 active:2026-12-09        (present on both days)
> BITOP OR  any      active:2026-12-08 active:2026-12-09        (present at least once)
> BITOP XOR onlyone  active:2026-12-08 active:2026-12-09        (present on exactly one of the days)
> BITCOUNT retained
(integer) 1
> BITCOUNT any
(integer) 4
> BITCOUNT onlyone
(integer) 3
```

These give analytics: retention (`AND`), reach (`OR`), growth and churn (`XOR`). A million users take 125 KB per day.

`BITCOUNT` can count over a range. By default the bounds are **in bytes**; the `BIT` mode sets the bounds in bits:

```text
> BITCOUNT active:2026-12-08 0 0
(integer) 2
> BITCOUNT active:2026-12-08 1 1 BIT
(integer) 1
> BITCOUNT active:2026-12-08 0 5 BIT
(integer) 2
```

`0 0` is the whole first byte (bits 0–7, where users 1 and 5 are), `1 1 BIT` is only bit 1.

### New `BITOP` operations (Redis 8.2+)

`DIFF`, `DIFF1`, `ANDOR` and `ONE` were added to `AND`, `OR`, `XOR` and `NOT` (multi-source forms with several sources). Example for maps `a = {1, 5, 9}`, `b = {5, 7}`, `c = {1, 7}`:

```text
> BITOP DIFF d a b            (in a but not in b)
> BITRANGEINTARRAY d 0 -1 BIT
1) (integer) 1
2) (integer) 9
> BITOP DIFF1 d1 a b          (in b but not in a)
> BITRANGEINTARRAY d1 0 -1 BIT
1) (integer) 7
> BITOP ANDOR ao a b c        (in a and in at least one of b, c)
> BITRANGEINTARRAY ao 0 -1 BIT
1) (integer) 1
2) (integer) 5
> BITOP ONE one a b c         (in exactly one of the maps)
> BITRANGEINTARRAY one 0 -1 BIT
1) (integer) 9
```

`BITRANGEINTARRAY key start end [BYTE|BIT] [LIMIT n] [ZEROS]` (Redis 8.12) returns the **numbers** of set bits (with `ZEROS`, of cleared bits) in the range. This lets you get a list of identifiers rather than only their count:

```text
> BITRANGEINTARRAY a 0 -1 BIT
1) (integer) 1
2) (integer) 5
3) (integer) 9
> BITRANGEINTARRAY a 0 -1 BIT ZEROS LIMIT 4
1) (integer) 0
2) (integer) 2
3) (integer) 3
4) (integer) 4
```

## `BITFIELD`: integers inside a string

`BITFIELD` reads and writes **integers of arbitrary width** at arbitrary places in a string: `u8` is an unsigned 8-bit one, `i5` a signed 5-bit one. This lets you pack many small counters into one key. `#N` instead of an offset means "the N-th element of that width".

```text
> BITFIELD hits INCRBY u16 #0 1 INCRBY u16 #1 1
1) (integer) 1
2) (integer) 1
> BITFIELD hits INCRBY u16 #0 1 GET u16 #0 GET u16 #1
1) (integer) 2
2) (integer) 2
3) (integer) 1
```

Two 16-bit counters sit side by side in one key. Behavior on overflow is set by `OVERFLOW`:

```text
> BITFIELD c SET u8 0 250
1) (integer) 0
> BITFIELD c INCRBY u8 0 10                      (WRAP, the default)
1) (integer) 4
> BITFIELD c SET u8 0 250
> BITFIELD c OVERFLOW SAT INCRBY u8 0 10         (saturation)
1) (integer) 255
> BITFIELD c SET u8 0 250
> BITFIELD c OVERFLOW FAIL INCRBY u8 0 10        (failure)
1) (nil)
> BITFIELD c GET u8 0
1) (integer) 250
```

`WRAP` wraps past the maximum (250 + 10 = 4 for `u8`), `SAT` stops at 255, `FAIL` refuses to change the value and returns `nil`. For reading without writing there is `BITFIELD_RO`.

## Geo index: search and storing the result

`GEOSEARCH` searches by circle (`BYRADIUS`) or rectangle (`BYBOX`) from a point (`FROMLONLAT`) or from an index member (`FROMMEMBER`):

```text
> GEOSEARCH cities FROMMEMBER Palermo BYRADIUS 300 km ASC COUNT 1 WITHDIST
1) 1) "Palermo"
   2) "0.0000"
> GEOSEARCH cities FROMLONLAT 14 38 BYBOX 400 400 km ASC
1) "Palermo"
2) "Catania"
```

Modifiers: `ASC`/`DESC`, `COUNT n [ANY]`, `WITHCOORD`, `WITHDIST`, `WITHHASH`. Note that a `FROMMEMBER Palermo` search includes `Palermo` itself at distance 0.

`GEOSEARCHSTORE destination source ...` writes the result into a sorted set; with `STOREDIST` the score is the distance instead of the encoded point:

```text
> GEOSEARCHSTORE near cities FROMMEMBER Palermo BYRADIUS 300 km STOREDIST
(integer) 2
> ZRANGE near 0 -1 WITHSCORES
1) "Palermo"
2) "0"
3) "Catania"
4) "166.27415156960032"
```

The old `GEORADIUS` and `GEORADIUSBYMEMBER` still work but are replaced by `GEOSEARCH`. Longitude is limited to the range −180 to 180, latitude to about ±85.05; outside these bounds `GEOADD` answers with an error:

```text
> GEOADD g 10 86 pole
(error) ERR invalid longitude,latitude pair 10.000000,86.000000
```

`GEOADD` flags: `NX` (only new), `XX` (only existing), `CH` (count changed).

## Filters, frequency counters, Top-K and t-digest

These structures are part of Redis 8 and are managed by commands with the prefixes `BF.`, `CF.`, `CMS.`, `TOPK.`, `TDIGEST.`. In redis-py they are reached through `r.bf()`, `r.cf()`, `r.cms()`, `r.topk()` and `r.tdigest()`:

```python
bf = r.bf(); bf.create("b", 0.01, 1000)
print(bf.add("b", "x"), bf.exists("b", "x"), bf.exists("b", "y"), bf.madd("b", "p", "q"), bf.info("b").capacity)
cf = r.cf(); cf.create("c", 1000); print(cf.add("c", "x"), cf.count("c", "x"))
cms = r.cms(); cms.initbydim("m", 2000, 5); print(cms.incrby("m", ["a"], [3]), cms.query("m", "a"))
tk = r.topk(); tk.reserve("t", 2, 50, 3, 0.9); tk.add("t", "a", "a", "b"); print(tk.list("t"), tk.list("t", withcount=True))
td = r.tdigest(); td.create("d"); td.add("d", [1, 2, 3, 4, 5]); print(td.quantile("d", 0.5))
```

```text
True True False [True, True] 1000
True 1
[3] [3]
['a', 'b'] ['a', 2, 'b', 1]
[3.0]
```

### Bloom filter

The real false-positive rate at a configured 1%: a filter for 10,000 elements (error 0.01) was filled with 10,000 elements and 100,000 known-absent ones were checked:

```text
false positives out of 100000 absent items: 521 (0.52%)
bloom size bytes: 13912
```

The actual error (0.52%) did not exceed the configured one. The size is about 14 KB for 10,000 elements, that is ~11 bits per element.

If more elements are added than the reserved capacity, the filter by default **scales**: it adds a new layer (sub-filter), and the size grows. With `NONSCALING` the filter refuses to accept the excess:

```text
> BF.RESERVE bf2 0.01 100 NONSCALING
> BF.ADD bf2 i100
(error) non scaling filter is full
```

`BF.ADD` on a nonexistent key creates a filter with default parameters (capacity 100, error 1%). `BF.INSERT` creates and fills in one call (`CAPACITY`, `ERROR`, `ITEMS`).

### Cuckoo filter

The **cuckoo filter** can **delete** elements and count repeated additions:

```text
> CF.RESERVE cf 1000
> CF.ADD cf apple
> CF.ADD cf apple
(integer) 1
> CF.COUNT cf apple
(integer) 2
> CF.DEL cf apple
(integer) 1
> CF.COUNT cf apple
(integer) 1
> CF.ADDNX cf pear
(integer) 1
> CF.ADDNX cf pear
(integer) 0
```

`CF.ADD` allows adding one element many times (the count grows), `CF.ADDNX` adds only if the element is not there yet. The price of deletion is somewhat more memory and the risk of deleting someone else's element if you delete twice something you did not add.

### Count-Min Sketch

**Count-Min Sketch** (CMS) estimates how many times an element occurred, in fixed memory. It **never underestimates** the count, but may overestimate it.

```text
> CMS.INITBYDIM votes 2000 5
> CMS.INCRBY votes a 5 b 3
1) (integer) 5
2) (integer) 3
> CMS.INCRBY votes a 2
1) (integer) 7
> CMS.QUERY votes a b zzz
1) (integer) 7
2) (integer) 3
3) (integer) 0
```

The size is set by width and depth (`CMS.INITBYDIM`) or by an acceptable error and probability (`CMS.INITBYPROB 0.001 0.01` created a table of width 2000 and depth 7). Several tables of the same size are added together with `CMS.MERGE destination n sources... [WEIGHTS ...]`; the destination must **already exist** and have the same size:

```text
> CMS.INITBYDIM all 2000 5
> CMS.MERGE all 2 votes votes3
OK
> CMS.QUERY all a b
1) (integer) 17
2) (integer) 3
> CMS.MERGE all 2 votes votes3 WEIGHTS 1 2
OK
> CMS.QUERY all a
1) (integer) 27
```

Here `votes` has a count of 7 for `a`, `votes3` has 10. A plain merge gives 17, with weights 1 and 2 it gives 7 + 2·10 = 27.

### Top-K

**Top-K** keeps the `k` most frequent elements of a stream:

```text
> TOPK.RESERVE hot 3 50 3 0.9
OK
> TOPK.ADD hot a a a a b b b c c d e
1) (nil)   (and so on for each of the 11 elements)
> TOPK.LIST hot WITHCOUNT
1) "a"
2) (integer) 4
3) "b"
4) (integer) 3
5) "c"
6) (integer) 2
> TOPK.QUERY hot a e
1) (integer) 1
2) (integer) 0
> TOPK.INCRBY hot z 10
1) "c"
```

`TOPK.RESERVE key k width depth decay` creates the structure. For each element `TOPK.ADD` returns the element pushed out of the list, or `nil` if nothing was pushed out; `TOPK.INCRBY` returns the pushed-out ones: adding `z` with weight 10 pushed out `c`. The count in Top-K is approximate too.

### t-digest

**t-digest** estimates **quantiles** (percentiles) of a stream of numbers, such as latencies:

```text
> TDIGEST.CREATE lat COMPRESSION 100
> TDIGEST.ADD lat 10 12 15 20 25 30 40 50 80 200
> TDIGEST.QUANTILE lat 0.5 0.9 0.99
1) "30"
2) "200"
3) "200"
> TDIGEST.CDF lat 30 100
1) "0.55"
2) "0.9"
> TDIGEST.MIN lat
"10"
> TDIGEST.MAX lat
"200"
> TDIGEST.TRIMMED_MEAN lat 0.1 0.9
"34"
```

`QUANTILE` answers "the value below which a fraction q of observations lies", `CDF` is the reverse: what fraction of observations is not greater than the value. `TRIMMED_MEAN` is the mean without the extreme 10% on each side, robust to outliers. Several digests are merged with `TDIGEST.MERGE`. The `COMPRESSION` parameter (default 100) balances accuracy against memory: the larger it is, the more accurate and heavier the digest.

## Best practices

- Pick the structure for the question: "how many" is HyperLogLog, "was it seen" is a Bloom filter, "how many times" is CMS, "who is most frequent" is Top-K, "which percentile" is t-digest.
- For HyperLogLog make keys per time window and combine them.
- Use bitmaps only for compact numeric identifiers; for sparse ones use sets.
- Reserve a Bloom filter with spare capacity in advance, and recheck false "yes" answers.
- Do not rely on exact values: build the acceptable error into the requirements.
- Structures with the `BF.`, `CF.` and other prefixes are part of Redis 8; older versions required a module (check your version).

## Common mistakes

- ❌ Expecting intersection from HyperLogLog → ✅ bitmaps or sets.
- ❌ Assuming `BITCOUNT a 0 5` counts bits 0–5 → ✅ by default the bounds are in bytes (`BIT` changes the unit).
- ❌ `CMS.MERGE` into a nonexistent key → ✅ create the destination of the same size first.
- ❌ Settling for `BF.RESERVE` with a small capacity and not watching growth → ✅ leave headroom.
- ❌ Deleting from a Bloom filter → ✅ cuckoo filter.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [02 · Strings and keys](../02-strings-and-keys/overview.en.md); [04 · Sorted sets](../04-sorted-sets/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- [Probabilistic structures in algorithms](../../../algorithms/modules/15-probabilistic-structures/overview.en.md).

## Sources

- [HyperLogLog](https://redis.io/docs/latest/develop/data-types/probabilistic/hyperloglogs/), [Bitmaps](https://redis.io/docs/latest/develop/data-types/bitmaps/), [Geospatial](https://redis.io/docs/latest/develop/data-types/geospatial/)
- [Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/), [Cuckoo filter](https://redis.io/docs/latest/develop/data-types/probabilistic/cuckoo-filter/), [Count-min sketch](https://redis.io/docs/latest/develop/data-types/probabilistic/count-min-sketch/), [Top-K](https://redis.io/docs/latest/develop/data-types/probabilistic/top-k/), [t-digest](https://redis.io/docs/latest/develop/data-types/probabilistic/t-digest/)
- [`BITOP`](https://redis.io/docs/latest/commands/bitop/), [`BITFIELD`](https://redis.io/docs/latest/commands/bitfield/), [`GEOSEARCH`](https://redis.io/docs/latest/commands/geosearch/)
