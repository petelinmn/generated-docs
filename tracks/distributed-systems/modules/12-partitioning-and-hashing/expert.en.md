---
title: "Partitioning and hashing: expert theory"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Partitioning and hashing: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Ring lookup.** Points are sorted, so the owner is found by binary search: `O(log(N·V))` where `V` is the number of vnodes. Rendezvous costs `O(N)` per key but stores no ring.

**Replicas on the ring.** For replication factor `R` take the next `R` **distinct physical** nodes on the ring, from different racks if possible: neighbouring vnodes may belong to one machine. ⚠️ From literature (Dynamo).

**Jump hash and Maglev.** Jump consistent hash needs no memory, but nodes are only numbered consecutively (only the last one can be removed). Maglev builds a lookup table for a load balancer. ⚠️ From literature.

**Bounded loads.** A variant of consistent hashing with a load cap: a full node is skipped and the key goes further round the ring. ⚠️ From literature.

**Weighted nodes.** On a ring the weight is the number of vnodes; in rendezvous it is a correction of the score.

> ⚠️ Verify: the concrete systems, jump hash, Maglev and bounded loads are described from literature; the figures in the tables are results of a computational model, not measurements of a particular system.

## Reference

| Scheme | Moved at 4→5 | Memory | Lookup | Range queries |
|---|---|---|---|---|
| hash mod N | 80.3% | none | O(1) | no |
| consistent hashing | 22.0% | ring | O(log) | no |
| rendezvous | 20.6% | node list | O(N) | no |
| ranges | depends on the split | boundary map | O(log) | yes |

## Gotchas

### Gotcha 1. A process-dependent hash

In some languages the built-in string hash differs between processes: two nodes would assign one key to different owners. A stable function is needed.

### Gotcha 2. Few vnodes mean skew

With 1 point max/avg is 1.61, with 10 it is 1.86, with 1000 it is 1.02.

### Gotcha 3. Consistent hashing does not remove a hot key

max/avg 2.2 because of a single key.

### Gotcha 4. A time key with ranges

1000 of 1000 writes of the day went to one partition.

### Gotcha 5. Hashing breaks range queries

A four-day scan touched one partition with ranges and two with hashing; on a long interval, all of them.

## Code review checklist

- [ ] The partition key has high cardinality and even load.
- [ ] The hash function is stable across processes, versions and client languages.
- [ ] Changing the node count moves the expected share of data, and this is measured.
- [ ] The main queries hit a single partition.
- [ ] There is a plan for a hot key and a per-partition load metric.
- [ ] Rebalancing is rate-limited and is not triggered by a single timeout.

## Interview questions

**1. How does partitioning differ from replication?**

<details><summary>Answer</summary>

Partitions split data for capacity and writes; replicas copy it for availability and reads.

</details>

**2. Why is `hash mod N` bad?**

<details><summary>Answer</summary>

When N changes most keys move (80.3%).

</details>

**3. How does consistent hashing work?**

<details><summary>Answer</summary>

Nodes and keys on a ring; the owner is the next node clockwise; a new node takes only its own arcs.

</details>

**4. Why virtual nodes?**

<details><summary>Answer</summary>

They even out the arcs and spread the load of a failed node over many neighbours.

</details>

**5. What is rendezvous hashing?**

<details><summary>Answer</summary>

The owner is the node with the highest score `h(node, key)`; no ring is needed.

</details>

**6. (Trick) Will adding nodes fix a hot key?**

<details><summary>Answer</summary>

No: the key still belongs to one partition.

</details>

**7. Ranges or hashing?**

<details><summary>Answer</summary>

Ranges when ordered scans are needed; hashing when even writes matter.

</details>

**8. (Trick) Why not make the number of partitions equal to the number of nodes?**

<details><summary>Answer</summary>

Rebalancing would then require re-splitting data; use many more partitions and move them whole.

</details>

**9. Local versus global secondary index?**

<details><summary>Answer</summary>

A local one is cheap to write and costly to read; a global one is the opposite.

</details>

**10. (Trick) What moves when a node is removed from the ring?**

<details><summary>Answer</summary>

Only its keys — to the next nodes on the ring.

</details>

## Cheat sheet

```text
mod N: moves ~(N-1)/N; ring/HRW: ~1/N
vnodes: evener load; hot key: split / cache
ranges: scans, but a hot edge
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- Thaler, Ravishankar. Using Name-Based Mappings to Increase Hit Rates (rendezvous hashing), 1998
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Kleppmann. Designing Data-Intensive Applications, глава 6 / chapter 6
