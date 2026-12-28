---
title: "CRDT and conflict resolution: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# CRDT and conflict resolution: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The three laws of merge

CRDT states form a **join-semilattice**: a merge takes the least upper bound. Three properties are enough — then the order, repetition and grouping of messages do not affect the result.

| Property | Formula | per-slot `max` | per-slot addition |
|---|---|---|---|
| commutativity | m(x, y) = m(y, x) | holds | holds |
| associativity | m(m(x, y), z) = m(x, m(y, z)) | holds | holds |
| idempotency | m(x, x) = x | holds | **violated** |

Addition is commutative and associative but not idempotent: a redelivery changes the state. What this means in practice:

```mermaid
flowchart LR
    U["the same updates"] --> D["reordering and duplicates"]
    D -->|max| S1[always one state]
    D -->|addition| S2[the total depends on<br/>what was duplicated]
```

A model: five updates, three of them duplicated, random order, 200 runs.

| Merge | Distinct final states |
|---|---|
| `max` | 1 |
| addition | 10 |


## State-based and operation-based

| Approach | What is sent | Delivery requirement | Price |
|---|---|---|---|
| State-based (CvRDT) | the whole state | anyhow and eventually | large messages |
| Operation-based (CmRDT) | the operation | each takes effect exactly once, in causal order | needs reliable broadcast |
| Delta-state | the changed part of the state | as state-based (with causality for some types) | harder to implement |

Concurrent operations of an operation-based CRDT must commute.

## PN-Counter and invariants

A PN-Counter is two G-Counters: `P` for increments and `N` for decrements; the value is `P − N`, and each is merged separately.

```mermaid
sequenceDiagram
    participant A as Shop a
    participant B as Shop b
    Note over A,B: stock 1 on both
    Note over A,B: connection lost
    Note over A: sold: stock 0
    Note over B: sold: stock 0
    A->>B: merge
    B->>A: merge
    Note over A,B: stock −1 on both
```

Both replicas converged — on `-1`. Each checked the stock locally and was right. A CRDT guarantees an **identical** result, not an **admissible** one. An invariant across replicas needs coordination: [consensus](../08-consensus-and-raft/basics.en.md), a transaction or a quota split in advance (escrow).


## Operational transformation

Collaborative text editing has historically used **operational transformation** (OT): a concurrent operation is shifted according to the one already applied (if someone inserted a character to the left, the deletion position grows by 1). Sequence CRDTs (RGA, Yjs, Automerge) instead give every character a permanent identifier. ⚠️ From literature.

## Choosing a conflict strategy

| Strategy | Loses data | When it fits |
|---|---|---|
| LWW | yes | caches, "last seen", recomputable values |
| Siblings (return all versions) | no | the application can merge itself |
| CRDT | no (within the semantics of the type) | counters, sets, presence, collaborative editing |
| Forbid the conflict (one leader, consensus) | no | money, uniqueness, stock |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
