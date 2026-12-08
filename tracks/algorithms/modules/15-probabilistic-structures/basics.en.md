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
updated: 2026-12-08
---

# Probabilistic structures and randomization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [hash tables](../03-stacks-queues-hash-tables/basics.en.md) · **Time:** ~1 h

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

## Beginner mistakes

- ❌ Treating "possibly present" as exact → ✅ verify at the source.
- ❌ Adding more elements than planned → ✅ watch the fill.
- ❌ Using `hash()` for persisted structures → ✅ a stable hash.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)

## Sources

- [Python: hashlib.blake2b](https://docs.python.org/3/library/hashlib.html#hashlib.blake2b)
- [Redis: Bloom filter](https://redis.io/docs/latest/develop/data-types/probabilistic/bloom-filter/)
