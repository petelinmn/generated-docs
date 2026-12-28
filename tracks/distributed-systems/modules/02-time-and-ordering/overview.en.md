---
title: "Time and ordering of events"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 02-time-and-ordering
part: 1
levels: [1, 2, 3, 4]
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Time and ordering of events

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Physical clocks of different machines diverge, so timestamps cannot reliably order events (LWW lost the later write). Logical clocks order by causality: Lamport with a number, vector clocks with a vector and recognizing concurrency, hybrid clocks combining causality with closeness to real time.

## Key ideas

- Clock skew and drift make timestamps unreliable for order.
- `a → b` is the causal order; otherwise events are concurrent.
- Lamport: `a → b` implies `L(a) < L(b)`, but not conversely.
- A total order: a pair (stamp, process id).
- Vector clocks distinguish before, after and concurrent.
- An HLC never goes back and stays close to physical time.
- LWW by physical timestamps loses writes; an HLC or bounded uncertainty is needed.

## Minimal example

Three events on three nodes: `a` on P, then P sends a message to Q (its receipt is `b`), while `c` on R happens independently.

```mermaid
sequenceDiagram
    participant P
    participant Q
    participant R
    Note over P: a = (1,0,0)
    P->>Q: message (2,0,0)
    Note over Q: b = (2,1,0)
    Note over R: c = (0,0,1)
```

`a` happened before `b` (no element is larger), while `b` and `c` are concurrent: the vectors are incomparable.


## When to use and when not to

- ✅ To understand why timestamps do not give order and to choose clocks for versions and conflicts.
- ✅ As a basis for leaderless replication, CRDTs and causal consistency.
- ❌ As a guide to configuring NTP/PTP: they are mentioned from literature.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | clock skew and LWW loss, the happened-before relation, Lamport clocks, vector clocks |
| [2. Advanced](advanced.en.md) | hybrid logical clocks, comparison of clocks, applications |
| [3. Expert](expert.en.md) | NTP, TrueTime, bounded uncertainty, version vectors, vector compression, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: fundamentals](../01-fundamentals/overview.en.md)
- [Next module: communication](../03-communication/overview.en.md)
- [Consistency models](../06-consistency-models/overview.en.md)
- [CRDTs](../11-crdt/overview.en.md)
- [Spanner and NewSQL](../14-spanner-and-newsql/overview.en.md)
- [Database internals: distributed transactions](../../../databases-internals/modules/13-distributed-transactions/overview.en.md)
- [Track glossary](../../glossary.en.md)
