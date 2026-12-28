---
title: "Partitioning and hashing: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Partitioning and hashing: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Hot keys

Hashing distributes **keys**, not **load**. If 30% of requests go to one key, its owner is overloaded under any scheme.

```mermaid
flowchart TD
    subgraph plain["one key user:42"]
        P["30% of requests"] --> N1["one node"]
    end
    subgraph split["key split: user:42/0 … user:42/9"]
        S["30% of requests"] --> M1["node A"]
        S --> M2["node B"]
        S --> M3["other nodes"]
    end
```

| 20,000 requests over 5 nodes, 30% to `user:42` | max/avg |
|---|---|
| no splitting | 2.2 |
| the hot key split into 10 sub-keys | 1.14 |

Splitting the key into 10 sub-keys evened out the load, but a read now has to collect all sub-keys and a write has to pick one. This suits counters and feeds but not a value that is read and overwritten as a whole.


## Range partitioning

The keys are the dates of December 2026, the partition boundaries are December 8, 16 and 23.

| Partition | Date range |
|---|---|
| 0 | before 2026-12-08 |
| 1 | from 2026-12-08 to 2026-12-16 |
| 2 | from 2026-12-16 to 2026-12-23 |
| 3 | from 2026-12-23 |

| Operation | By ranges | By hash of the date (4 partitions) |
|---|---|---|
| 1000 writes for December 30 | all 1000 into partition 3 | all into one partition: one key |
| a scan of December 9–12 | partition 1 | partitions 1 and 3 |

Ranges read neighbouring keys from one partition, but a time key sends all writes into the last one. The remedy is a compound key: first a distributing part (for example a device identifier), then time.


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
