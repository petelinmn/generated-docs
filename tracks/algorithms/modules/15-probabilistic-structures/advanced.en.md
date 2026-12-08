---
title: "Probabilistic structures and randomization: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 15-probabilistic-structures
part: 3
tags: [computer-science, bloom-filter, hyperloglog, count-min-sketch, sampling]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Probabilistic structures and randomization: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Count-Min: frequencies

Several rows of counters; an item increments one in each. The estimate is the minimum: collisions only add.

```python
from hashlib import blake2b

class CountMin:
    def __init__(self, width, depth):
        self.w, self.rows = width, [[0] * width for _ in range(depth)]

    def _cell(self, item, row):
        d = blake2b(item.encode(), digest_size=8, salt=row.to_bytes(16)).digest()
        return int.from_bytes(d) % self.w

    def add(self, item, n=1):
        for r, row in enumerate(self.rows):
            row[self._cell(item, r)] += n

    def estimate(self, item):                       # never below the true count
        return min(row[self._cell(item, r)] for r, row in enumerate(self.rows))

c = CountMin(2000, 5)
for i in range(5000):
    c.add(f"key-{i % 500}")
c.add("hot", 300)
print(c.estimate("hot") >= 300, c.estimate("key-1") >= 10, c.estimate("hot"))
```

```text
True True 300
```

## HyperLogLog: distinct items

The more distinct hashes are seen, the longer the longest run of leading zeros. Averaging over thousands of registers gives an error of a few percent.

```python
from hashlib import blake2b
from math import log

def hyperloglog(items, p=12):
    m = 1 << p
    registers = [0] * m
    for item in items:
        x = int.from_bytes(blake2b(item.encode(), digest_size=8).digest())
        index = x >> (64 - p)
        rest = x & ((1 << (64 - p)) - 1)
        rank = 64 - p - rest.bit_length() + 1          # leading zeros + 1
        registers[index] = max(registers[index], rank)
    estimate = 0.7213 / (1 + 1.079 / m) * m * m / sum(2.0 ** -r for r in registers)
    zeros = registers.count(0)
    if estimate <= 2.5 * m and zeros:
        estimate = m * log(m / zeros)                    # small range correction
    return estimate

for n in (1000, 100_000):
    got = hyperloglog(f"user-{i}" for i in range(n))
    print(n, abs(got - n) / n < 0.05)
```

```text
1000 True
100000 True
```

## Reservoir sampling

A uniform sample of `k` items when the stream length is unknown in advance.

```python
import random

def reservoir(stream, k, rng):
    sample = []
    for i, item in enumerate(stream):
        if i < k:
            sample.append(item)
        else:
            j = rng.randrange(i + 1)
            if j < k:                      # keep with probability k/(i+1)
                sample[j] = item
    return sample

rng = random.Random(0)
counts = [0] * 10
for _ in range(20_000):
    for x in reservoir(range(10), 3, rng):
        counts[x] += 1
print(all(5700 < c < 6300 for c in counts))
```

```text
True
```

## Best practices

- Derive parameters from expected volume and tolerable error.
- Measure the real error rate on test data.
- Use ready implementations (for example in Redis).

## Common mistakes

- ❌ Merging structures with different parameters → ✅ identical ones only.
- ❌ Deleting from a plain Bloom filter → ✅ a counting or cuckoo filter.

## Comparison with other tracks

The `cardinality` aggregation in [OpenSearch](../../../opensearch/overview.en.md) uses HyperLogLog++ and is therefore approximate.

## Related materials

- Next: [expert theory](expert.en.md)
- [Heaps for top-k](../07-heaps-and-priority-queues/overview.en.md)

## Sources

- [Redis: HyperLogLog](https://redis.io/docs/latest/develop/data-types/probabilistic/hyperloglogs/)
- [Redis: Count-min sketch](https://redis.io/docs/latest/develop/data-types/probabilistic/count-min-sketch/)
- [OpenSearch: Cardinality aggregation](https://docs.opensearch.org/latest/aggregations/metric/cardinality/)
