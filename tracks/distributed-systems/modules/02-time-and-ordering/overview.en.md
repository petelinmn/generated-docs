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
versions: "Python 3.14"
status: draft
updated: 2026-12-15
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

```python
P, Q, R = VClock(0, 3), VClock(1, 3), VClock(2, 3)
a = P.local(); send = P.local(); b = Q.receive(send); c = R.local()
print(compare(a, b), compare(b, c))
```

```text
before concurrent
```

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
