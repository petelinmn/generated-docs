---
title: "Probabilistic and special types"
lang: en
track: redis
kind: module
doc: overview
slug: 11-probabilistic-and-special-types
part: 2
levels: [1, 2, 3, 4]
tags: [redis, hyperloglog, bitmap, bitfield, geospatial, bloom-filter, cuckoo-filter, count-min-sketch, top-k, t-digest, probabilistic]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Probabilistic and special types

🌐 [Русский](overview.ru.md) · **English**

## In brief

An exact answer is often more expensive than you need: to know how many unique visitors came to a site you do not have to store all of them. **Probabilistic data structures** answer approximately, but use tiny memory and work in constant time. Redis has several: **HyperLogLog** counts unique elements (≈12 KB for any volume), the **Bloom filter** answers "definitely not" or "possibly yes", **Count-Min Sketch** estimates frequencies, **Top-K** keeps the most frequent elements, **t-digest** estimates quantiles. Alongside them are special types built on the basic ones: **bitmaps** (bitmaps and `BITFIELD`) and the **geo index** (geo), which are essentially a particular view of a string and of a sorted set.

## Key ideas

- Approximate structures trade accuracy for memory: HyperLogLog with an error of about 0.8% stores any number of unique elements in 12 KB (a set of 100,000 elements took 4.4 MB).
- **HyperLogLog**: `PFADD`, `PFCOUNT`, `PFMERGE`; it only counts, and does not store the elements themselves.
- A **bitmap** is a string in which every bit is a flag: `SETBIT`, `GETBIT`, `BITCOUNT`, `BITOP`; ideal for "was or was not" over numeric identifiers.
- The **geo index** is a sorted set whose score is the encoded coordinates: `GEOADD`, `GEOSEARCH`, `GEODIST`.
- **Bloom filter**: a "no" answer is always correct, a "yes" answer is correct with a configured error probability; elements cannot be removed. The **cuckoo filter** can delete.
- **Count-Min Sketch** never underestimates a frequency (it may overestimate); **Top-K** finds the most frequent elements; **t-digest** computes percentiles.
- Bloom, Cuckoo, Count-Min, Top-K and t-digest structures are part of Redis 8 (the `redis:8` image) and need no separate setup.

## Minimal example

```text
> PFADD visitors alice bob carol
(integer) 1
> PFADD visitors alice dave
(integer) 1
> PFCOUNT visitors
(integer) 4
> SETBIT active:2026-12-08 5 1
(integer) 0
> BITCOUNT active:2026-12-08
(integer) 1
> BF.ADD seen alice
(integer) 1
> BF.EXISTS seen bob
(integer) 0
```

## When to use and when not to

- ✅ Unique visitors, queries, events over a period: HyperLogLog.
- ✅ Flags over numeric identifiers (active users per day): bitmaps.
- ✅ "Who is nearby?": geo index.
- ✅ "Have we seen this already?" with a rare acceptable error: Bloom filter (before an expensive database check).
- ✅ Most frequent queries or products: Top-K; latency percentiles: t-digest.
- ❌ You need an exact count or a list of elements: HyperLogLog and filters do not store elements.
- ❌ Error is unacceptable (money, access rights): approximate answers do not fit.
- ❌ Identifiers are non-numeric and sparse: a bitmap will bloat, use a set.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | HyperLogLog, bitmaps, geo index, Bloom filter |
| [2. Advanced](advanced.en.md) | HyperLogLog error, bitmap analytics, `BITFIELD`, `GEOSEARCH`, cuckoo filter, Count-Min Sketch, Top-K, t-digest, redis-py |
| [3. Expert](expert.en.md) | command reference, structure internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet: `/learn redis 11 level 5` |
| 6. Tests | not created yet: `/learn redis 11 level 6` |

## Related materials

- Prerequisites: [02 · Strings and keys](../02-strings-and-keys/overview.en.md) (a bitmap is a string); [04 · Sorted sets](../04-sorted-sets/overview.en.md) (the geo index is a sorted set).
- Next: [12 · JSON, search and vectors](../12-json-search-and-vectors/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- Elsewhere: [probabilistic structures in algorithms](../../../algorithms/modules/15-probabilistic-structures/overview.en.md).
