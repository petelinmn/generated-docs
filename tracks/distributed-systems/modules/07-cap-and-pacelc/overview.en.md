---
title: "CAP and PACELC"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 07-cap-and-pacelc
part: 2
levels: [1, 2, 3, 4]
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# CAP and PACELC

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

During a network partition linearizability (C) and availability (A) cannot both be kept: CP refuses the minority (0 of 50 writes), AP accepts everything but an acknowledged write may be silently lost. P is not chosen. PACELC adds: even without a partition consistency costs latency (1 ms versus 40 ms at W=1 and W=2).

## Key ideas

- CAP: on a partition — a choice between C (linearizability) and A (an answer to everyone).
- P is not an option: networks partition; "any two of three" is a wrong formulation.
- CP: the minority is rejected, the majority works.
- AP: both sides accept writes, after restoration the merge may lose an acknowledged write.
- The theorem is about a single register; "A" does not mean "fast".
- PACELC: without a partition the choice is between latency (L) and consistency (C).
- A product's classification depends on settings and operations.

## Minimal example

```python
c = Cluster("CP")
print(c.write(list("ABC"), "x1"))
print(c.write(list("DE"), "y1"))
```

```text
accepted by ABC
REJECTED (only 2 of 5 reachable)
```

## When to use and when not to

- ✅ To decide deliberately what a system does on a network partition and to assess products' claims.
- ✅ As a basis for consensus, CRDTs and leaderless systems.
- ❌ As a classification of specific databases: it depends on settings and versions.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the CAP statement, a CP and AP simulation, PACELC and latency |
| [2. Advanced](advanced.en.md) | misconceptions, losses in AP, four PACELC combinations, the price of consistency |
| [3. Expert](expert.en.md) | the proof of CAP, partial partitions, asymmetric partitions, harvest and yield, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: consistency models](../06-consistency-models/overview.en.md)
- [Next module: consensus and Raft](../08-consensus-and-raft/overview.en.md)
- [Replication basics](../05-replication-basics/overview.en.md)
- [CRDTs](../11-crdt/overview.en.md)
- [Spanner and NewSQL](../14-spanner-and-newsql/overview.en.md)
- [Leaderless systems](../13-dynamo-and-leaderless/overview.en.md)
- [Track glossary](../../glossary.en.md)
