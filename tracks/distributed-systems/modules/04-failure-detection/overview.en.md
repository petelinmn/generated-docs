---
title: "Failure detection"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 04-failure-detection
part: 1
levels: [1, 2, 3, 4]
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Failure detection

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A failure detector gives suspicions, not knowledge: completeness (a failure is noticed) and accuracy (no false alarms) are incompatible in an asynchronous network. A fixed timeout is a trade-off; φ accrual adapts the threshold to delays; gossip spreads news in O(log n) rounds; SWIM reduces false suspicions with indirect probing (19% → 0.78% at 10% loss).

## Key ideas

- A failure detector: completeness and accuracy; there is no ideal.
- A fixed timeout: fast or accurate.
- φ accrual: a threshold from the history of intervals (in a noisy network — 5 false alarms against 103).
- The distribution assumption matters: a tail violates the normal model.
- Gossip: O(log n) rounds, constant load per node.
- SWIM: an indirect probe reduces false suspicions.
- A two-step decision: suspect, then remove.

## Minimal example

A noisy network, 20,000 heartbeats of a live node (the model from the basics):

| Detector | False alarms |
|---|---|
| fixed timeout 250 ms | 103 |
| φ = 8 | 5 |

```mermaid
flowchart LR
    H[heartbeats] --> D[detector] --> S[suspicion] --> A[action with a fencing token]
```


## When to use and when not to

- ✅ To tune failure detection timeouts and thresholds in clusters and services.
- ✅ To understand how membership works in Cassandra-like and gossip systems.
- ❌ As a reference for specific products' parameters: they are described from literature.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | detector properties, heartbeats, φ accrual |
| [2. Advanced](advanced.en.md) | gossip, SWIM and indirect probing, a comparison of approaches |
| [3. Expert](expert.en.md) | Chandra–Toueg detector classes, the normal model and its limits, incarnations, false removals, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: communication](../03-communication/overview.en.md)
- [Next module: replication basics](../05-replication-basics/overview.en.md)
- [Fundamentals](../01-fundamentals/overview.en.md)
- [Consensus and Raft](../08-consensus-and-raft/overview.en.md)
- [Leaderless systems](../13-dynamo-and-leaderless/overview.en.md)
- [Redis](../../../redis/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Track glossary](../../glossary.en.md)
