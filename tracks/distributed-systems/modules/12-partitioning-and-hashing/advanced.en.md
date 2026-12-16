---
title: "Partitioning and hashing: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Partitioning and hashing: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Hot keys

Hashing spreads **keys**, not **load**. If 30% of requests go to one key, its owner is overloaded under any scheme.

```python
import random
rng = random.Random(7)
traffic = ["user:42" if rng.random() < 0.3 else rng.choice(keys) for _ in range(20_000)]

def node_load(requests):
    return Counter(hrw_owner(k, five) for k in requests)

plain = node_load(traffic)
print("plain, max/avg:", round(max(plain.values()) / 4000, 2))
salted = node_load([f"{k}/{rng.randrange(10)}" if k == "user:42" else k for k in traffic])
print("hot key split into 10 sub-keys, max/avg:", round(max(salted.values()) / 4000, 2))
```

```text
plain, max/avg: 2.2
hot key split into 10 sub-keys, max/avg: 1.14
```

Splitting the key into 10 sub-keys evened the load, but a read must now collect all sub-keys and a write must pick one. This suits counters and feeds, not a value that is read and overwritten as a whole.

## Range partitioning

```python
def range_partition(key, bounds):
    return bisect.bisect_right(bounds, key)

days = [f"2026-12-{d:02d}" for d in range(1, 31)]
bounds = ["2026-12-08", "2026-12-16", "2026-12-23"]
today = Counter(range_partition("2026-12-30", bounds) for _ in range(1000))
print("writes of today go to partitions:", dict(today))
print("a scan of 2026-12-09..12-12 touches partitions:", sorted({range_partition(d, bounds) for d in days[8:12]}))
print("with hashing it touches:", sorted({h(d) % 4 for d in days[8:12]}))
```

```text
writes of today go to partitions: {3: 1000}
a scan of 2026-12-09..12-12 touches partitions: [1]
with hashing it touches: [1, 3]
```

Ranges read neighbouring keys from one partition, but a time key sends all writes to the last one. The remedy is a compound key: a spreading part first (a device id, for example), then time.

## Rebalancing

| Strategy | How | Where it is found |
|---|---|---|
| Fixed number of partitions | many more partitions than nodes, moved whole | Redis Cluster (16384 slots), Kafka (topic partitions) ⚠️ |
| Dynamic splitting | a large partition splits, small ones merge | HBase, Spanner, CockroachDB ⚠️ |
| Partitions per node | their number grows with the number of nodes | Cassandra (vnodes) ⚠️ |

Rebalancing competes with the workload for network and disk: it is rate-limited. Fully automatic rebalancing combined with automatic [failure detection](../04-failure-detection/basics.en.md) is dangerous: a slow node is declared dead, copying starts, and the load grows further.

## Routing

A client must find the owner: a smart client with a partition map, a proxy, or any node forwarding the request. The map lives in a consistent store ([consensus](../08-consensus-and-raft/basics.en.md)) or spreads by [gossip](../04-failure-detection/basics.en.md).

## Secondary indexes

- **Local** (per partition): cheap writes, an index read asks every partition (scatter/gather).
- **Global** (partitioned by the indexed value): a read hits one partition, a write touches several and usually updates the index asynchronously.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- Thaler, Ravishankar. Using Name-Based Mappings to Increase Hit Rates (rendezvous hashing), 1998
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Kleppmann. Designing Data-Intensive Applications, глава 6 / chapter 6
