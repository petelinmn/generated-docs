---
title: "Probabilistic structures and randomization: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Probabilistic structures and randomization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [hash tables](../03-stacks-queues-hash-tables/basics.en.md) · **Time:** ~1 h

## What this module is about

[Hash tables](../03-stacks-queues-hash-tables/basics.en.md) answer "is the element present" exactly but store the elements themselves. When there are millions of them memory becomes a problem. Probabilistic structures trade accuracy for compactness. By the end of the module the reader can:

- explain how a Bloom filter works and why it has no false negatives;
- put a filter in front of an expensive check (database, disk, network);
- compute the filter size from the number of elements and the acceptable error rate.

## The model: a suspect list by fingerprints

A guard does not keep photos of all visitors but checks a few characteristic features. If even one feature does not match, the person is definitely not on the list. If all match, it may be them or a coincidence and an ID check is needed. A **Bloom filter** is an array of `m` bits and `k` hash functions: adding sets `k` bits and checking reads the same `k`. A "no" is exact; a "yes" may be a **false positive**. An element cannot be removed: other elements may have set the bit.

```mermaid
flowchart LR
  I[item] --> H["k hashes"]
  H --> B["bits in an array of m"]
  B --> Q{"all bits set?"}
  Q -- no --> N["definitely absent"]
  Q -- yes --> M["possibly present: check the source"]
```

## Why it matters

An exact set of all values seen grows with the stream: a hundred thousand short strings already take megabytes.

```python
import sys

items = {f"user-{i}" for i in range(100_000)}
total = sys.getsizeof(items) + sum(map(sys.getsizeof, items))
print(total > 5_000_000)
```

```text
True
```

## Bloom filter

A bit array and several hash functions. Adding sets bits; an element is "possibly present" if all its bits are set. There are no false negatives.

```python
from hashlib import blake2b

class Bloom:
    def __init__(self, bits, hashes):
        self.m, self.k, self.value = bits, hashes, 0

    def _positions(self, item):
        d = blake2b(item.encode(), digest_size=16).digest()
        h1, h2 = int.from_bytes(d[:8]), int.from_bytes(d[8:]) | 1
        return [(h1 + i * h2) % self.m for i in range(self.k)]

    def add(self, item):
        for p in self._positions(item):
            self.value |= 1 << p

    def __contains__(self, item):
        return all(self.value >> p & 1 for p in self._positions(item))

seen = Bloom(10_000, 7)
for i in range(1000):
    seen.add(f"user-{i}")

print(all(f"user-{i}" in seen for i in range(1000)))
false_positives = sum(f"other-{i}" in seen for i in range(10_000))
print(0.003 < false_positives / 10_000 < 0.015)
```

```text
True
True
```

## Sizing

For `n` elements and a false positive rate `p`: `m = −n·ln p / (ln 2)²` bits and `k = (m/n)·ln 2` hashes.

```python
from math import log, ceil

def bloom_size(n, p):
    bits = ceil(-n * log(p) / log(2) ** 2)
    return bits, round(bits / n * log(2))

for p in (0.01, 0.001):
    bits, hashes = bloom_size(1_000_000, p)
    print(p, bits // 8 // 1024, "KiB", hashes, "hashes")
```

```text
0.01 1170 KiB 7 hashes
0.001 1755 KiB 10 hashes
```

## A scenario: a filter in front of a database

A service receives requests for non-existent users (bots enumerate names). Each such request hits the database. A Bloom filter built from the list of existing names rejects almost all "ghosts" without touching the database.

```python
from hashlib import blake2b

class Bloom:
    def __init__(self, bits, hashes):
        self.m, self.k, self.value = bits, hashes, 0

    def _positions(self, item):
        d = blake2b(item.encode(), digest_size=16).digest()
        h1, h2 = int.from_bytes(d[:8]), int.from_bytes(d[8:]) | 1
        return [(h1 + i * h2) % self.m for i in range(self.k)]

    def add(self, item):
        for p in self._positions(item):
            self.value |= 1 << p

    def __contains__(self, item):
        return all(self.value >> p & 1 for p in self._positions(item))

# A slow "database" of registered users, guarded by a Bloom filter
database = {f"user-{i}": i for i in range(10_000)}
db_reads = 0

def lookup(name, guard):
    global db_reads
    if guard is not None and name not in guard:
        return None                       # definitely absent: no database read
    db_reads += 1
    return database.get(name)

guard = Bloom(bits=100_000, hashes=7)    # 10 bits per user
for name in database:
    guard.add(name)

# 20,000 requests: half for real users, half for names that do not exist
requests = [f"user-{i}" for i in range(10_000)] + [f"ghost-{i}" for i in range(10_000)]
found = sum(lookup(name, guard) is not None for name in requests)
print("found:", found, "| database reads with the filter:", db_reads)
print("reads without the filter:", len(requests))
print("filter size:", guard.m // 8, "bytes; the dict of names alone takes more than", 10_000 * 50, "bytes")

# False-positive rate as the filter fills up
for count in (1_000, 10_000, 30_000):
    bf = Bloom(100_000, 7)
    for i in range(count):
        bf.add(f"user-{i}")
    wrong = sum(f"ghost-{i}" in bf for i in range(20_000))
    print(f"{count:>6} elements in 100000 bits: false positives {wrong / 20_000:.3%}")
```

```text
found: 10000 | database reads with the filter: 10079
reads without the filter: 20000
filter size: 12500 bytes; the dict of names alone takes more than 500000 bytes
  1000 elements in 100000 bits: false positives 0.000%
 10000 elements in 100000 bits: false positives 0.830%
 30000 elements in 100000 bits: false positives 40.205%
```

### Walkthrough

- All 10,000 real users were found: there are no false negatives. A "no" from the filter is always right and a "yes" means "maybe": a database read confirms or refutes.
- The database reads came to a little more than 10,000: only 79 false-positive "ghosts" were added to the real users. Without the filter there would have been all 20,000 hits.
- The filter size is 12,500 bytes for 10,000 names, that is 10 bits per element; the names themselves in a dictionary take an order of magnitude more.
- The last block shows the price of overfilling: at 1,000 elements there are practically no errors, at the design capacity (10,000) 0.83 % and at three times the capacity (30,000) already 40 %. The filter size is chosen from the expected number of elements and the acceptable error rate (formulas are in the "Sizing" section).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| reject surely absent keys before an expensive read | a Bloom filter | reading without protection |
| a "seen before" check on a stream of billions of elements | a Bloom filter | `set` (memory) |
| an exact answer and deletion needed | `set`, a hash table ([module 03](../03-stacks-queues-hash-tables/basics.en.md)) | a Bloom filter |
| count event frequencies approximately | Count-Min Sketch ([advanced theory](advanced.en.md)) | a dictionary of counters |
| count the number of distinct elements | HyperLogLog | `set` |

Comparison with analogues: A Bloom filter takes 10 bits per element at ~1 % errors against tens of bytes in a `set`; the price is false positives and no deletion. Caches and databases use the same ideas: [Redis](../../../redis/overview.en.md) offers a Bloom filter module and LSM engines (RocksDB, Cassandra) put them in front of disk reads ([database internals](../../../databases-internals/overview.en.md)).

## Try it yourself

1. What happens to the false-positive rate if the number of bits is halved for the same elements?
2. Why is a "no" from the filter reliable and a "yes" not?
3. Why can the built-in `hash()` not be used for a filter saved to disk?

<details>
<summary>Answers</summary>

1. It grows: the array fill becomes larger and more random elements find all their bits set.
2. A bit is set on adding so an added element always finds its bits (no false negatives). But other elements may have set the same bits as your `k`.
3. A Python string `hash()` changes between runs (randomisation) and after a restart the filter looks at the wrong bits. A stable hash (`blake2b`, `sha256`) is needed.

</details>

## Beginner mistakes

- ❌ Treating "possibly present" as exact → ✅ verify at the source.
- ❌ Adding more elements than planned → ✅ watch the fill.
- ❌ Using `hash()` for persisted structures → ✅ a stable hash.

## Summary

- A Bloom filter is a bit array and `k` hashes: adding sets bits and checking reads them.
- A "no" is always right; a "yes" means "maybe" and requires a check at the source.
- Memory is about 10 bits per element at ~1 % false positives; formulas are in the "Sizing" section.
- Beyond the design capacity the error rate grows quickly.
- Hashes must be stable if the filter is saved.

**Next:** how to share work and resources in flow networks and matchings — in [module 16](../16-flows-and-matching/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)

## Sources

- [Python: hashlib.blake2b](https://docs.python.org/3/library/hashlib.html#hashlib.blake2b)
- [Redis: Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/)
