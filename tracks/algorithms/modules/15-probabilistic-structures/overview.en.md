---
title: "Probabilistic structures and randomization"
lang: en
track: algorithms
kind: module
doc: overview
slug: 15-probabilistic-structures
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Probabilistic structures and randomization

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Probabilistic structures answer approximately but use a tiny fraction of the memory of exact ones. A Bloom filter tests membership, Count-Min counts frequencies, HyperLogLog estimates the number of distinct items, reservoir sampling takes a fair sample of a stream. The error is not left to luck: parameters control it.

## Key ideas

- Accuracy is traded for memory.
- A Bloom filter: "definitely not" or "possibly yes".
- Count-Min only overestimates frequency.
- HyperLogLog counts distinct items in kilobytes.
- Many of these structures can be merged.
- Quality depends on the hash function.

## Minimal example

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

## When to use and when not

- ✅ Huge streams: deduplication, analytics, avoiding needless disk reads.
- ✅ A small error is acceptable.
- ❌ Money, access rights, anything needing an exact answer.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | Bloom filter and sizing |
| [2. Advanced](advanced.en.md) | Count-Min, HyperLogLog, stream sampling |
| [3. Expert](expert.en.md) | MinHash, accuracy, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 15-probabilistic-structures level 5` |
| 6. Tests | not generated yet — `/learn algorithms 15-probabilistic-structures level 6` |

## Related materials

- Ready-made implementations in Redis: [probabilistic and special types](../../../redis/modules/11-probabilistic-and-special-types/overview.en.md)
- Prerequisites: [03 · Hash tables](../03-stacks-queues-hash-tables/overview.en.md)
- Next: [16 · Flows and matching](../16-flows-and-matching/overview.en.md)
- Hash functions: [cryptographic hashes](../../../cryptography/modules/02-hashes-and-mac/overview.en.md)
- The Bloom filter in ClickHouse skipping indexes: [Query performance](../../../clickhouse/modules/10-query-performance/overview.en.md)
