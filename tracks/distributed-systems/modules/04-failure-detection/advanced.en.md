---
title: "Failure detection: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Failure detection: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Spreading rumors (gossip)

A central monitor is a single point of failure and a bottleneck. The alternative is **gossip** ("epidemic" dissemination): in each round every node that knows the news tells it to a random node.

```mermaid
flowchart LR
    R0["round 0: 1 knows"] --> R1["round 1: 2"] --> R2["round 2: about 4"] --> RM["middle: more and more know"] --> RE["end: the last ones are reached,<br/>many repeats"]
```

The average number of rounds in a model (nodes are picked uniformly, average over 5 runs):

| Nodes | Rounds until all know | log₂ n |
|---|---|---|
| 10 | 6.0 | 3.3 |
| 100 | 12.4 | 6.6 |
| 1,000 | 17.6 | 10.0 |
| 10,000 | 24.0 | 13.3 |
| 100,000 | 28.6 | 16.6 |

The number of rounds grows **logarithmically** with cluster size (for push gossip it is close to log₂ n + ln n): when the cluster grows 10,000 times, the rounds grow less than five times. The load per node is constant (one message per round), so gossip scales. The price is probabilistic delivery and redundant messages (a node may hear the news several times).


## SWIM: probing with helpers

The **SWIM** protocol builds membership on probing: in each period a node picks a random member and sends it a `ping`. If there is no answer, it does **not** declare the node dead at once but asks `k` random helpers to probe the target (an **indirect probe**). Only if they get no answer either does the target become a **suspect**, and only after one more timeout is it removed.

```mermaid
sequenceDiagram
    participant M as Me
    participant H as Helper
    participant T as Target
    M-xT: ping (lost)
    M->>H: ping-req: probe the target
    H->>T: ping
    T-->>H: ack
    H-->>M: the target is alive
```

Let the target be alive and every message be lost with probability `p`. A direct probe (2 messages) fails with probability `1 − (1−p)²`, a path through a helper (4 messages) with `1 − (1−p)⁴`. A live node is **falsely suspected** when all paths fail: `(1 − (1−p)²) · (1 − (1−p)⁴)ᵏ`.

| Loss | k = 0 | k = 1 | k = 3 | k = 5 |
|---|---|---|---|---|
| 5% | 9.8% | 1.8% | 0.06% | under 0.01% |
| 10% | 19% | 6.5% | 0.77% | 0.09% |
| 20% | 36% | 21% | 7.4% | 2.6% |

An indirect probe distinguishes "a fault on the path between me and the target" from "the target died": if a path through another node works, the target is alive. A suspicion is not fatal: a node can **refute** it by increasing its "incarnation" counter (⚠️ from literature).


## Comparing approaches

| Approach | Scales | Detection speed | False positives |
|---|---|---|---|
| central monitor | no | a timeout | depends on the timeout |
| all to all (heartbeat) | poorly, O(n²) | a timeout | depends on the timeout |
| φ accrual | yes (per pair) | adaptive | tuned by the threshold |
| gossip | yes, O(log n) rounds | rounds × period | possible |
| SWIM | yes, constant load per node | period + suspicion timeout | reduced by indirect probing |

## Checklist

- Decide what the system does on a false alarm: removing a healthy node is expensive (rebalancing, loss of quorum).
- A two-step decision: first "suspect", then "remove".
- Choose the threshold and timeouts from a measured delay distribution and recheck when the network changes.
- For large clusters use gossip or SWIM instead of "all to all".
- Test the detector against packet loss and garbage collector pauses.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
