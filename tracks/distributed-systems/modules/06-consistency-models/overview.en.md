---
title: "Consistency models"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 06-consistency-models
part: 2
levels: [1, 2, 3, 4]
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Consistency models

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A consistency model defines what a reader of replicated data may see. Linearizability is "one copy" with real time; sequential — only process order; causal — the order of causes and effects; eventual — they will converge some day. The weaker the model, the more available the system. The definitions were verified with a brute-force history checker in Python.

## Key ideas

- Linearizability: a total order that respects real time, with legal reads.
- Sequential: process order without real time (H2, H3 are acceptable).
- Causal: causally related operations are seen in one order (a reply after the photo).
- Eventual: convergence needs a merge rule (779 of 1000 divergences without one).
- Session guarantees: read-your-writes, monotonic reads/writes, writes-follow-reads.
- Causal is the strongest model available under a partition.
- Choosing a model is a trade-off of availability, latency and logic complexity.

## Minimal example

```python
h = [Op("P1","w",1,0,2), Op("P2","r",0,3,4)]       # a stale read
print(linearizable(h), sequentially_consistent(h))
```

```text
False True
```

## When to use and when not to

- ✅ To understand what exactly a store guarantees and choose the level deliberately.
- ✅ As a basis for CAP, consensus and CRDTs.
- ❌ As a table of settings of specific databases: their levels are named differently.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | linearizability, sequential, causal and eventual consistency; history checking |
| [2. Advanced](advanced.en.md) | the hierarchy of models, session guarantees, price and availability, choosing |
| [3. Expert](expert.en.md) | serializability versus linearizability, strict serializability, Jepsen, the limits of proofs, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: replication basics](../05-replication-basics/overview.en.md)
- [Next module: CAP and PACELC](../07-cap-and-pacelc/overview.en.md)
- [Time and ordering](../02-time-and-ordering/overview.en.md)
- [CRDTs](../11-crdt/overview.en.md)
- [Testing distributed systems](../16-testing-distributed-systems/overview.en.md)
- [Database internals: transactions and ACID](../../../databases-internals/modules/06-transactions-and-acid/overview.en.md)
- [Database internals: locking and isolation](../../../databases-internals/modules/08-locking-and-isolation/overview.en.md)
- [Track glossary](../../glossary.en.md)
