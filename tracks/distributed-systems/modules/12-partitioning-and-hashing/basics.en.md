---
title: "Partitioning and hashing: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Partitioning and hashing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~3 h

When data does not fit on one node or it cannot take the writes, the data is split into **partitions** (shards). This is not replication: copies add availability, partitions add capacity; in practice both are used. The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## Why not hash mod N

The simplest assignment: `hash(key) % N`. The load is even, but see what happens when a node is added.

```python
import hashlib, bisect

def h(s):
    return int.from_bytes(hashlib.md5(s.encode()).digest()[:8], "big")   # stable across runs, unlike hash()

keys = [f"user:{i}" for i in range(10_000)]

def mod_owner(key, nodes):
    return nodes[h(key) % len(nodes)]

def moved(owner, before, after):
    return sum(owner(k, before) != owner(k, after) for k in keys) / len(keys)

four, five = ["n1", "n2", "n3", "n4"], ["n1", "n2", "n3", "n4", "n5"]
print(f"hash mod N, 4 -> 5 nodes: {moved(mod_owner, four, five):.1%} of keys move")
```

```text
hash mod N, 4 -> 5 nodes: 80.3% of keys move
```

Four keys out of five moved: the whole cache misses and the cluster is busy copying. The hash comes from MD5, not the built-in `hash()`, because the latter differs between runs for strings.

## Consistent hashing

Nodes and keys are mapped onto a hash **ring**; a key belongs to the first node clockwise. A new node takes only the arcs before its points.

```python
def make_ring(nodes, vnodes):
    ring = sorted((h(f"{n}#{i}"), n) for n in nodes for i in range(vnodes))
    return [p for p, _ in ring], [n for _, n in ring]

def ring_owner(key, ring):
    points, owners = ring
    return owners[bisect.bisect(points, h(key)) % len(points)]

r4, r5 = make_ring(four, 100), make_ring(five, 100)
share = sum(ring_owner(k, r4) != ring_owner(k, r5) for k in keys) / len(keys)
print(f"consistent hashing, 4 -> 5 nodes: {share:.1%} of keys move")
print("moved keys that went anywhere but n5:",
      sum(ring_owner(k, r4) != ring_owner(k, r5) and ring_owner(k, r5) != "n5" for k in keys))
```

```text
consistent hashing, 4 -> 5 nodes: 22.0% of keys move
moved keys that went anywhere but n5: 0
```

About a fifth moved, and **only to the new node** — nothing was shuffled between the old ones.

## Virtual nodes

With one point per node the arcs come out unequal. Each node gets many points — **virtual nodes** (vnodes).

```python
from collections import Counter

for vnodes in (1, 10, 100, 1000):
    ring = make_ring(five, vnodes)
    load = Counter(ring_owner(k, ring) for k in keys)
    print(f"{vnodes:4} vnodes: min {min(load.values()):5}  max {max(load.values()):5}  max/avg {max(load.values()) / 2000:.2f}")
```

```text
   1 vnodes: min   873  max  3221  max/avg 1.61
  10 vnodes: min  1207  max  3722  max/avg 1.86
 100 vnodes: min  1607  max  2198  max/avg 1.10
1000 vnodes: min  1929  max  2044  max/avg 1.02
```

The trend is visible but not monotonic: on this data 10 points were even worse than one. Even load appears with hundreds of points.

## Rendezvous hashing

An alternative without a ring: score every node for the key and pick the maximum.

```python
def hrw_owner(key, nodes):
    return max(nodes, key=lambda n: h(f"{n}|{key}"))      # rendezvous: highest score wins

print(f"rendezvous, 4 -> 5 nodes: {moved(hrw_owner, four, five):.1%} of keys move")
load = Counter(hrw_owner(k, five) for k in keys)
print("max/avg:", round(max(load.values()) / 2000, 2))
```

```text
rendezvous, 4 -> 5 nodes: 20.6% of keys move
max/avg: 1.03
```

The same minimal share moves and the balance is even without vnodes; the price is scanning all nodes for every key.

## What to remember

- A partition is a part of the data; every key has exactly one owning partition.
- `hash mod N` moves most keys when N changes.
- Consistent hashing and rendezvous move only the share of the new node.
- Virtual nodes even out the load.
- Ranges give efficient range queries but create a hot edge.
- A hot key needs its own solution: split, cache, redirect reads.

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- Thaler, Ravishankar. Using Name-Based Mappings to Increase Hit Rates (rendezvous hashing), 1998
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Kleppmann. Designing Data-Intensive Applications, глава 6 / chapter 6
