---
title: "Distributed systems fundamentals: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Distributed systems fundamentals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A timeout: a trade-off between false alarms and speed

The only way to suspect a node has failed is to hear nothing from it for a reasonable time. But "reasonable" is a trade-off: a short timeout notices a real failure quickly but takes a merely slow node for dead (a garbage collector pause, overload, a lost packet). A long timeout rarely errs but is slow to notice a real failure.

```mermaid
sequenceDiagram
    participant N as Node
    participant M as Monitor
    N->>M: heartbeat, delay 10 ms
    N->>M: heartbeat, delay 10 ms
    Note over N: garbage collector pause
    Note over M: gap exceeds the timeout: suspicion
    N-->>M: heartbeat, delay 600 ms
    Note over M: the node was alive: a false alarm
```

Example: a heartbeat every 100 ms, a network delay of 10 ms on average, and 1% of messages delayed by about 600 ms.

| Timeout | False suspicions per heartbeat | A crash is noticed no sooner than after |
|---|---|---|
| 150 ms | slightly over 1%: almost every delayed message | 150 ms |
| 300 ms | about 1% | 300 ms |
| 800 ms | practically none | 800 ms |
| 2000 ms | practically none | 2000 ms |

While the timeout is below the rare delay (600 ms), every delayed message raises a suspicion. A timeout above it removes false alarms, but a real failure is noticed later. There is no fully reliable "perfect" detector: [module 04](../04-failure-detection/basics.en.md) shows how to adapt the timeout to observed delays.


## System models

You can reason about correctness only within a **model** — a set of assumptions about the network, processes and time.

| Aspect | Options | How they differ |
|---|---|---|
| Network | reliable links; **fair-loss**; arbitrary (may duplicate and reorder) | the weaker the assumption, the harder the protocol |
| Processes (failures) | **crash-stop**: crashed and never returned; **crash-recovery**: crashed and returned with its disk; **omission**: drops messages; **Byzantine**: behaves arbitrarily, including maliciously | Byzantine is the strongest model ([module 15](../15-byzantine-faults/overview.en.md)) |
| Time | **synchronous** (delay bounds are known); **asynchronous** (no bounds); **partially synchronous** (bounds exist but are unknown or hold after an unknown moment) | in the asynchronous model a slow node cannot be told from a crashed one |

Real systems are closest to the **partially synchronous** model with crash-recovery failures. Impossibility results (for example FLP in [module 08](../08-consensus-and-raft/overview.en.md)) refer to the asynchronous model.

## The eight fallacies of distributed computing

A list compiled at Sun Microsystems (Deutsch, Gosling): it is wrong to assume that

1. the network is reliable;
2. latency is zero;
3. bandwidth is infinite;
4. the network is secure;
5. topology does not change;
6. there is one administrator;
7. transport cost is zero;
8. the network is homogeneous.

Each fallacy breeds a class of bugs; the first two we saw above (a lost response, tail latency).

## What you cannot get for free

Every solution pays for being distributed:

| Property | Price |
|---|---|
| fault tolerance | replication and coordination ([module 05](../05-replication-basics/overview.en.md)) |
| consistency of copies | latency and unavailability on a partition ([module 07](../07-cap-and-pacelc/overview.en.md)) |
| scale | partitioning and distributed operations ([module 12](../12-partitioning-and-hashing/overview.en.md)) |
| order of events | logical clocks instead of physical ones ([module 02](../02-time-and-ordering/overview.en.md)) |

## A design checklist

- Every network call has a timeout and a retry policy.
- Repeatable operations are idempotent (a request key).
- Tail latency is accounted for in calls with a large fan-out (hedging, limits).
- The assumptions of failure independence are checked: common causes are accounted for.
- It is written down explicitly which failure model the system tolerates.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Deutsch, Gosling. The Eight Fallacies of Distributed Computing (Sun Microsystems, 1994–97)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- Dean, Barroso. The Tail at Scale, Communications of the ACM, 2013
- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Lamport. Distribution (email, 1987)
