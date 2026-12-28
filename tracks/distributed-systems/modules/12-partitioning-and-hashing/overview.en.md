---
title: "Partitioning and hashing"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 12-partitioning-and-hashing
part: 3
levels: [1, 2, 3, 4]
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Partitioning and hashing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Partitioning splits data across nodes to scale volume and writes. How a key is assigned decides how much data moves when the cluster changes: going from 4 to 5 nodes `hash mod N` moves 80.3% of keys, consistent hashing 22.0%, rendezvous 20.6%. Virtual nodes even out the load (max/avg 1.02 with 1000), but none of these schemes cures a hot key.

## Key ideas

- A partition is a part of the data; every key has exactly one owning partition.
- `hash mod N` moves most keys when N changes.
- Consistent hashing and rendezvous move only the share of the new node.
- Virtual nodes even out the load.
- Ranges give efficient range queries but create a hot edge.
- A hot key needs its own solution: split, cache, redirect reads.

## Minimal example

Going from 4 to 5 nodes, 10,000 keys:

| Scheme | Keys moved |
|---|---|
| `hash mod N` | 80.3% |
| rendezvous | 20.6% |


## When to use and when not to

- ✅ Data or writes do not fit on one node.
- ✅ Distributed caches and stores with changing membership.
- ❌ While one node with replicas is enough: partitioning complicates transactions and queries.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | mod N, consistent hashing, vnodes, rendezvous |
| [2. Advanced](advanced.en.md) | hot keys, ranges, rebalancing, indexes |
| [3. Expert](expert.en.md) | internals, scheme comparison, gotchas, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Replication basics](../05-replication-basics/overview.en.md)
- [Next module: leaderless systems](../13-dynamo-and-leaderless/overview.en.md)
- [System design: replication and partitioning](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
- [Database internals: partitioning and sharding](../../../databases-internals/modules/12-partitioning-and-sharding/overview.en.md)
- [Redis: cluster](../../../redis/modules/10-cluster/overview.en.md)
- [Track glossary](../../glossary.en.md)
