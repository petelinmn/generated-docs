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
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Consistency models

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A consistency model defines what a reader of replicated data may see. Linearizability is "one copy" with real time; sequential — only process order; causal — the order of causes and effects; eventual — they will converge some day. The weaker the model, the more available the system. The models are worked through on short operation histories.

## Key ideas

- Linearizability: a total order that respects real time, with legal reads.
- Sequential: process order without real time (H2, H3 are acceptable).
- Causal: causally related operations are seen in one order (a reply after the photo).
- Eventual: convergence needs a merge rule (without one replicas may diverge for good).
- Session guarantees: read-your-writes, monotonic reads/writes, writes-follow-reads.
- Causal is the strongest model available under a partition.
- Choosing a model is a trade-off of availability, latency and logic complexity.

## Minimal example

A stale read: the write has completed, and a read started later returned the old value.

```mermaid
sequenceDiagram
    participant P1
    participant S as Register (0)
    participant P2
    P1->>S: w(1)
    S-->>P1: ok
    P2->>S: r
    S-->>P2: 0
```

Such a history is sequentially consistent but not linearizable.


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
