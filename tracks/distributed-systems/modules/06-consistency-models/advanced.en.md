---
title: "Consistency models: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Consistency models: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The hierarchy of models

```mermaid
graph TD
  L["Linearizability (strict serializability for transactions)"] --> S["Sequential consistency"]
  S --> C["Causal consistency"]
  C --> P["Session guarantees:<br/>read-your-writes, monotonic reads,<br/>monotonic writes, writes-follow-reads"]
  P --> E["Eventual consistency"]
```

The arrow "→" means "stronger": a linearizable system satisfies all models below it. Example: H2 and H3 are sequentially consistent but not linearizable.

## Session guarantees

Often guarantees **for a single client** are enough, not for the whole system (Terry et al., 1994):

| Guarantee | What it promises | A violation |
|---|---|---|
| read-your-writes | a client sees its own writes | edited a profile, refreshed the page — old data |
| monotonic reads | reads do not go "back" | refreshed the page — saw older data than before |
| monotonic writes | a client's writes are applied in its order | `w(1)`, `w(2)` applied as `2`, `1` |
| writes-follow-reads | a write made after a read is ordered after it | a reply is visible before the question |

These guarantees are achievable **without giving up availability** (⚠️ from literature: Bailis et al., 2014), so in practice they are used more often than linearizability: a client "sticks" to a replica or passes a version stamp.

## The price: availability and latency

The stronger the model, the more coordination between replicas:

| Model | Is replica synchronization needed on a write | On a network partition |
|---|---|---|
| linearizability | yes (consensus, a majority quorum) | unavailable for the minority ([CAP](../07-cap-and-pacelc/overview.en.md)) |
| sequential | yes (a common order) | unavailable for the minority |
| causal | no, metadata (vectors) is enough | **available** |
| eventual | no | **available** |

Causal is the strongest of the models that remain available under a partition (⚠️ from literature: Mahajan et al., 2011).

## How to choose

- **Money, locks, leader election, uniqueness** — linearizability (or serializable transactions).
- **Feeds, comments, profiles** — causal or session guarantees.
- **Counters, caches, search** — eventual plus convergent data types ([CRDTs](../11-crdt/overview.en.md)).
- Write down clearly which model each component promises.

## Checklist

- Know which model your store gives by default (it is often weaker than expected).
- To check a real system use testing with history analysis (Jepsen, [module 16](../16-testing-distributed-systems/overview.en.md)).
- Implement session guarantees by routing to a replica or a version stamp.
- If eventual consistency is chosen, define the merge rule and verify convergence.
- Distinguish "ACID consistency" (invariants) from replica consistency.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, TOPLAS 1990
- Lamport. How to Make a Multiprocessor Computer That Correctly Executes Multiprocess Programs, 1979
- Terry et al. Session Guarantees for Weakly Consistent Replicated Data, PDIS 1994
- Vogels. Eventually Consistent, CACM 2009
- Jepsen: Consistency Models (jepsen.io/consistency)
- Bailis et al. Highly Available Transactions: Virtues and Limitations, VLDB 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
