---
title: "Probabilistic and special types: basics"
lang: en
track: redis
kind: module
doc: basics
slug: 11-probabilistic-and-special-types
part: 2
tags: [redis, hyperloglog, bitmap, geospatial, bloom-filter, probabilistic]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Probabilistic and special types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [02 · Strings and keys](../02-strings-and-keys/overview.en.md), [04 · Sorted sets](../04-sorted-sets/overview.en.md) · **Time:** ~2 h


## What this module is about

The sets from [module 03](../03-hashes-lists-and-sets/basics.en.md) count unique elements exactly but store them all: millions of identifiers take hundreds of megabytes. The module shows structures that answer the same questions with almost no memory at the price of a small error, and special techniques over strings and sorted sets. By the end of the module the reader can:

- count unique elements with `PFADD` and `PFCOUNT`;
- store flags in a bitmap and count them with `BITCOUNT` and `BITOP`;
- search points by distance with `GEOADD` and `GEOSEARCH`;
- check "was it seen?" with a Bloom filter and explain its error.

## The model: trading accuracy for memory

A **probabilistic structure** stores not the data itself but its compressed "fingerprint" and therefore answers approximately. **HyperLogLog** estimates the number of distinct elements (error about 0.8%), a **Bloom filter** answers "definitely not" or "maybe yes" and a **bitmap** is a plain string where each bit is a user flag. An analogy: a guard counts visitors by an ink stamp on a palm and not by a list of names: fast and compact but names cannot be recovered from stamps.

```mermaid
flowchart TB
  Q{question}
  Q -->|"how many unique?"| H[HyperLogLog: ~12 KB, error ~0.8%]
  Q -->|"was it seen?"| B[Bloom filter: no or maybe]
  Q -->|"which ids are flagged?"| BM[bitmap: 1 bit per id]
  Q -->|"what is near a point?"| G[GEO: sorted set with geohash]
```

## Why this matters

To find out how many different users visited in a day, you can put their identifiers in a set ([module 03](../03-hashes-lists-and-sets/overview.en.md)). But a set of 100,000 elements took 4.4 MB in the test, and one of millions takes hundreds of megabytes. Often it is enough to know the number to within a percent, and then there is a 12 KB structure. The same goes for the question "have we seen this address": an exact list is not needed, a fast "definitely not" is enough. For such tasks Redis has probabilistic structures, and for flags and coordinates there are special ways to use strings and sorted sets.

## HyperLogLog: counting unique elements

**HyperLogLog** (HLL) estimates the number of distinct elements. Elements are added with `PFADD`, and the number is obtained with `PFCOUNT`:

```text
> PFADD visitors alice bob carol
(integer) 1
> PFADD visitors alice dave
(integer) 1
> PFCOUNT visitors
(integer) 4
```

The repeated `alice` did not increase the count: HLL counts **distinct** elements. `PFADD` returns 1 if the internal state changed (always for a new key) and 0 if not. HLL **does not store** the elements themselves, so you cannot get a "who visited" list out of it.

Several HLLs are combined with `PFMERGE`: the result counts elements that are in at least one of the sources, without double counting:

```text
> PFADD v2 dave erin frank
(integer) 1
> PFMERGE all visitors v2
OK
> PFCOUNT all
(integer) 6
> PFCOUNT visitors v2
(integer) 6
```

`PFCOUNT` with several keys counts their union at once. HLL does not directly give the intersection (who was in both lists).

The main advantage is memory. In the test an HLL with 100,000 distinct elements took about 14 KB (a 12,304-byte string), while a set of 100,000 elements took 4.4 MB; the error is a fraction of a percent (details in the [advanced level](advanced.en.md#error-and-memory-of-hyperloglog)).

HLL is stored as a regular string: `TYPE` returns `string`, and such a string cannot be confused with others, because `PFCOUNT` checks the format:

```text
> SET notahll hello
OK
> PFCOUNT notahll
(error) WRONGTYPE Key is not a valid HyperLogLog string value.
```

## Bitmaps

A **bitmap** is a string in which each bit is a separate flag. `SETBIT` and `GETBIT` set and read a bit by number (offset), `BITCOUNT` counts ones, `BITPOS` finds the first bit with a given value.

A typical task: mark which users (by numeric identifier) were active on a given day.

```text
> SETBIT active:2026-12-08 1 1
(integer) 0
> SETBIT active:2026-12-08 5 1
(integer) 0
> SETBIT active:2026-12-08 9 1
(integer) 0
> GETBIT active:2026-12-08 5
(integer) 1
> GETBIT active:2026-12-08 6
(integer) 0
> BITCOUNT active:2026-12-08
(integer) 3
> BITPOS active:2026-12-08 1
(integer) 1
```

`SETBIT` returns the previous value of the bit. User number 5 is marked active, 6 is not, three are active in total, and the first is number 1. The string grows by itself: to set bit 9 two bytes are needed (`STRLEN` shows `2`).

Bitwise operations over several maps are done by `BITOP`:

```text
> SETBIT active:2026-12-09 5 1
> SETBIT active:2026-12-09 7 1
> BITOP AND both active:2026-12-08 active:2026-12-09
(integer) 2
> BITCOUNT both
(integer) 1
> BITOP OR either active:2026-12-08 active:2026-12-09
(integer) 2
> BITCOUNT either
(integer) 4
```

`AND` gives those who were active on both days (one), `OR` those active on at least one day (four). The result of `BITOP` is written to a new key, and the command returns the length of the result in bytes.

Be careful with large offsets: bit 100,000 made the string grow to 12,501 bytes, because Redis allocates memory from the start of the string up to that bit.

## Geo index

For geographic points there are `GEO*` commands. They store coordinates in a **sorted set** ([module 04](../04-sorted-sets/overview.en.md)): the score holds the encoded "longitude, latitude" pair.

```text
> GEOADD cities 13.361389 38.115556 Palermo 15.087269 37.502669 Catania
(integer) 2
> GEODIST cities Palermo Catania km
"166.2742"
> GEOPOS cities Palermo nosuch
1) 1) "13.361389338970184"
   2) "38.1155563954963"
2) (nil)
```

The order in `GEOADD` is **longitude, then latitude** (not the other way round). `GEODIST` computes the distance (in meters by default; `m`, `km`, `mi`, `ft` are available). The returned coordinates differ slightly from those given (in the 8th decimal place): coordinates are stored with limited precision. The "who is nearby" search is done by `GEOSEARCH`:

```text
> GEOSEARCH cities FROMLONLAT 15 37 BYRADIUS 200 km ASC WITHDIST
1) 1) "Catania"
   2) "56.4413"
2) 1) "Palermo"
   2) "190.4424"
```

These are the cities within 200 km of the point, from nearest to farthest, with the distance. Because the geo index is a sorted set, `ZRANGE`, `ZREM` and other commands apply to it: `TYPE cities` returns `zset`.

## Bloom filter

A **Bloom filter** answers the question "was this element added?". The answer "no" is **always correct**. The answer "yes" means "possibly yes": with a small configured probability it is a false positive. The elements themselves are not stored, and an element cannot be removed.

```text
> BF.RESERVE seen 0.01 1000
OK
> BF.ADD seen alice
(integer) 1
> BF.ADD seen alice
(integer) 0
> BF.EXISTS seen alice
(integer) 1
> BF.EXISTS seen bob
(integer) 0
```

`BF.RESERVE key error-probability capacity` creates a filter: here at most 1% false "yes" answers at 1000 elements. `BF.ADD` returns 1 if the element is new and 0 if it was possibly already there. For several elements there are `BF.MADD` and `BF.MEXISTS`.

A typical use: check the filter before an expensive database query. If it says "no", the query can be skipped; a "yes" must be confirmed in the usual way.

## What to choose

| Need | What to take |
|---|---|
| Number of unique elements, ~1% error acceptable | HyperLogLog |
| Exact number or list of unique elements | set (`SADD`) |
| Flags over numeric identifiers, counting and AND/OR operations | bitmap |
| Search by distance to a point | geo index |
| "Seen it?" without storing elements, a "yes" error is acceptable | Bloom filter |
| "Seen it?" exactly | set |

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the number of unique visitors per day | HyperLogLog | a `SADD` set (memory grows with the count) |
| an exact list or exact count of unique elements | a set | HyperLogLog |
| flags by numeric ids: "was active", AND/OR by days | a bitmap | a set, if ids are sparse and huge |
| a "was it seen?" check before an expensive query | a Bloom filter | a set with billions of elements |
| the nearest points to coordinates | `GEOSEARCH` | enumeration with distance calculation in the application |

Comparison with analogues: The same tasks are solved by exact sets and sorted sets ([module 04](../04-sorted-sets/basics.en.md)): they are more precise but memory grows with the element count. In analytical databases ([ClickHouse](../../../clickhouse/overview.en.md)) similar `uniq` functions work on the same principle. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Run `PFADD hh a b c` twice. What does the second call return and what is `PFCOUNT hh`?
2. Set bits 1, 5, 9, then clear bit 5 with `SETBIT b 5 0`. What does `BITCOUNT` return?
3. Run `GEOADD g 13.36 91 x`. What does Redis answer and why?

<details>
<summary>Answers</summary>

1. The second call returns `0` (the estimate did not change) and `PFCOUNT hh` is `3`: HyperLogLog counts distinct elements.
2. `2`: bits 1 and 9 remain. `SETBIT` returns the previous value of the bit (`1` for the clearing).
3. The error `invalid longitude,latitude pair`: a latitude is valid only within ±85.05°. The argument order is longitude then latitude; swapped values within valid bounds Redis accepts silently.

</details>

## Common beginner mistakes

- ❌ Expecting an exact number from `PFCOUNT` → ✅ the error is about 0.8%.
- ❌ Trying to extract elements from HyperLogLog or a Bloom filter → ✅ they do not store elements.
- ❌ `SETBIT` with a huge offset on non-numeric identifiers → ✅ memory is allocated up to that bit.
- ❌ Mixing up the order in `GEOADD` → ✅ longitude, then latitude.
- ❌ Deleting elements from a Bloom filter → ✅ deletion needs a cuckoo filter.
- ❌ Trusting a Bloom filter "yes" as fact → ✅ a "yes" must be rechecked.

## Summary

- HyperLogLog counts distinct elements with an error of about 0.8% and takes about 12 KB regardless of their number.
- A bitmap stores one flag per bit; `BITCOUNT` counts ones and `BITOP` combines maps; large offsets allocate a lot of memory.
- A geo index is a sorted set: `GEOADD` takes longitude then latitude and `GEOSEARCH` searches by radius.
- A Bloom filter answers "definitely not" or "maybe yes"; there are no false "no" answers.
- Neither HyperLogLog nor a Bloom filter stores the elements themselves.

**Next:** how to search by document fields and by vectors right inside Redis — in [module 12](../12-json-search-and-vectors/basics.en.md).

## Related materials

- Back: [10 · Cluster](../10-cluster/overview.en.md). Next: [advanced theory](advanced.en.md).
- [02 · Strings and keys](../02-strings-and-keys/overview.en.md); [04 · Sorted sets](../04-sorted-sets/overview.en.md); [probabilistic structures in algorithms](../../../algorithms/modules/15-probabilistic-structures/overview.en.md).

## Sources

- [HyperLogLog](https://redis.io/docs/latest/develop/data-types/probabilistic/hyperloglogs/)
- [Bitmaps](https://redis.io/docs/latest/develop/data-types/bitmaps/)
- [Geospatial](https://redis.io/docs/latest/develop/data-types/geospatial/)
- [Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/)
