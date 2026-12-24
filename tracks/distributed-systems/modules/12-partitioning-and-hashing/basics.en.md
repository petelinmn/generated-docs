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
updated: 2026-12-24
---

# Partitioning and hashing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~3 h

When data does not fit on one node or it cannot take the writes, the data is split into **partitions** (shards). This is not replication: copies add availability, partitions add capacity; in practice both are used. The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## What this module is about

When there are more orders than fit on one node or than it can write, data is split into parts (partitions, shards). This is not replication: copies give availability, parts give capacity and in practice both are used. The main question is by what rule a key lands in a partition: it determines the evenness of load, the cost of queries and the volume of data moved when a node is added. The module shows division by range and by hash, consistent hashing and the hot key problem. The running example is 4000 shop orders and four shards. It builds on [module 05](../05-replication-basics/basics.en.md) (copies), [module 11](../11-crdt/basics.en.md) (independent replicas); hash functions and dictionaries are from the [Python track](../../../python/modules/03-control-flow-and-functions/basics.en.md) and the structure of hashes is in [algorithms](../../../algorithms/overview.en.md).

By the end of the module the reader can:

- compare division by range and by hash by load and by queries;
- explain why `hash(key) % N` is bad when the number of nodes changes and how consistent hashing solves it;
- find a hot key and name ways to relieve it;
- understand which queries go to one shard and which to all.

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

## An analogy: a card file spread over several cabinets

Customer cards do not fit in one cabinet. They can be filed alphabetically (cabinets "A–G", "H–K" ...): convenient for searching a range but "Smith" holds half the customers and the queue will be at one cabinet. They can be filed by a random "number" from the surname: the load is even but "all customers starting with S" lie everywhere. And if the number of cabinets changes a plain "number % cabinets" requires moving almost all cards; tricks like a ring let you move only a share.

```mermaid
flowchart LR
    K[key] --> F{partition function}
    F -->|range of id| R[shard by interval]
    F -->|hash of key| H[shard by hash]
    F -->|ring| C[consistent hashing]
    R --> Q1[range queries touch few shards]
    H --> Q2[even load, range queries touch all]
```

## A scenario: 4000 orders and four shards

Order identifiers grow with time; the last 1600 orders belong to the "sale hour" in which only 20 popular customers buy. Three partition functions: `by_range` (by id range), `by_hash_id` (by hash of the id), `by_hash_customer` (by hash of the customer). The hash is MD5 because the built-in `hash()` for strings changes between runs. The script `shards.py` uses only the standard library (Python 3.13):

```python
import hashlib
from collections import Counter

def h(s):
    return int.from_bytes(hashlib.md5(s.encode()).digest()[:8], "big")

SHARDS = 4
# 4000 orders; order ids grow with time, 60% of orders in the last "sale hour" come from 20 popular customers
orders = []
for i in range(4000):
    customer = f"c{i % 20}" if i >= 2400 else f"c{i % 2000}"
    orders.append({"id": 100_000 + i, "customer": customer, "day": 1 + i // 400})

def by_range(order):                       # contiguous id ranges per shard
    return min((order["id"] - 100_000) // 1000, SHARDS - 1)

def by_hash_id(order):
    return h(str(order["id"])) % SHARDS

def by_hash_customer(order):
    return h(order["customer"]) % SHARDS

print("1. load per shard when ALL traffic is the newest 1000 orders (writes go to the latest ids)")
newest = orders[-1000:]
for name, fn in (("range by id", by_range), ("hash of id", by_hash_id)):
    print(f"  {name:12}", sorted(Counter(fn(o) for o in newest).items()))

print("2. a hot key: the sale hour (orders 2400+) partitioned by customer vs by order id")
sale = orders[2400:]
for name, fn in (("hash of customer", by_hash_customer), ("hash of order id", by_hash_id)):
    load = Counter(fn(o) for o in sale)
    print(f"  {name:17} max/avg {max(load.values()) / (len(sale) / SHARDS):.2f}", sorted(load.values()))

print("3. queries: which shards does each one touch?")
def shards_for(predicate, fn):
    return sorted({fn(o) for o in orders if predicate(o)})
print("  orders of customer c7, sharded by customer  ->", shards_for(lambda o: o["customer"] == "c7", by_hash_customer))
print("  orders of customer c7, sharded by order id  ->", shards_for(lambda o: o["customer"] == "c7", by_hash_id), "(scatter-gather)")
print("  orders of day 3, sharded by id range        ->", shards_for(lambda o: o["day"] == 3, by_range))
print("  orders of day 3, sharded by hash of id      ->", shards_for(lambda o: o["day"] == 3, by_hash_id))
```

```text
1. load per shard when ALL traffic is the newest 1000 orders (writes go to the latest ids)
  range by id  [(3, 1000)]
  hash of id   [(0, 245), (1, 258), (2, 271), (3, 226)]
2. a hot key: the sale hour (orders 2400+) partitioned by customer vs by order id
  hash of customer  max/avg 1.80 [160, 320, 400, 720]
  hash of order id  max/avg 1.03 [389, 390, 410, 411]
3. queries: which shards does each one touch?
  orders of customer c7, sharded by customer  -> [0]
  orders of customer c7, sharded by order id  -> [0, 1, 2, 3] (scatter-gather)
  orders of day 3, sharded by id range        -> [0, 1]
  orders of day 3, sharded by hash of id      -> [0, 1, 2, 3]
```

### Walkthrough

- Block 1: writing goes to the last 1000 orders. With division by id range all of them landed in shard 3 (`[(3, 1000)]`): the other three are idle and one chokes. A monotonically growing key under range division is a classic trap. The hash of the id spread the same flow almost evenly: 245, 258, 271, 226.
- Block 2: during the sale hour 20 customers buy. Division by the customer hash gives a skew: the busiest shard gets 720 orders at an average of 400 (`max/avg 1.80`) and the lightest 160. A hot key cannot be levelled by a hash: all its requests by definition go to one shard. The hash of the order id gives 1.03 but breaks the next block.
- Block 3: the query "orders of customer c7" goes to one shard `[0]` under division by customer and to all four under division by order id (scatter-gather: ask everyone and collect). The query "orders of day 3" touches two shards under range division and all four under hashing. Choosing the partition key is choosing which queries will be cheap.
- Fighting a hot key: adding a random suffix to the key (`customer#k` where `k` takes 8 values) and collecting the result from several shards; in this example such "salt" lowers the skew from 1.80 to 1.30 at the price that reading a customer goes to several shards.
- The section below shows the second problem: with `hash(key) % N` adding a node moves about 80% of keys and on a consistent hashing ring about 22% and only to the new node. Virtual nodes even out the arcs of the ring.

## When to use what

| Way | Suits | Weak spot |
|---|---|---|
| a range by key | range queries, ordered traversal | a hot "tail" partition with growing keys |
| a hash of the key | even load | range queries go to all shards |
| `hash % N` | simplicity, a constant number of nodes | mass movement when `N` changes |
| consistent hashing | adding nodes with little movement | virtual nodes are needed for evenness |
| a partition directory | flexibility | a separate service that must be replicated |

Comparison: the same questions arise when choosing an index in a database and a partition key in Kafka ([partitions and keys](../../../kafka/overview.en.md)): the key determines order, evenness and the cost of queries. Ready solutions hide the mechanics (Cassandra, DynamoDB, Redis Cluster, MongoDB) but responsibility for choosing the key stays with you.

## Try it yourself

1. Raise the number of shards to 8 and repeat block 2 for the customer hash. Does the skew disappear?
2. Which shards does the query "orders of day 3" touch under range division?
3. Why can the built-in `hash()` of Python not be used for distribution?

<details>
<summary>Answers</summary>

1. No, it got worse: `max/avg 2.0` and only 7 of 8 shards are busy. Twenty customers do not spread over eight shards evenly; more nodes do not cure hot keys.
2. Shards 0 and 1: the identifiers of day 3 lie on the border of the intervals 0–999 and 1000–1999.
3. For strings it depends on a random per-process "salt" and gives different values on different runs so one and the same key would land in different shards; a stable hash (MD5, MurmurHash) is needed.

</details>

## Summary

- Partitions give capacity, copies give availability; usually both are needed.
- A range suits range queries but with growing keys overloads the last partition; a hash gives even load but scatters ranges.
- `hash % N` moves almost all keys when `N` changes; consistent hashing moves a share.
- A hot key is not cured by a hash: a "salt" or a cache is needed.

**Next:** in partitioned systems schemes without a dedicated leader where any node accepts a write are popular. How they are built and what they pay is in the module [Dynamo and leaderless replication](../13-dynamo-and-leaderless/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- Thaler, Ravishankar. Using Name-Based Mappings to Increase Hit Rates (rendezvous hashing), 1998
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Kleppmann. Designing Data-Intensive Applications, глава 6 / chapter 6
