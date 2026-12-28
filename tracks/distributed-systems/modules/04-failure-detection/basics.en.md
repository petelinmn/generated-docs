---
title: "Failure detection: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Failure detection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md), [Communication](../03-communication/basics.en.md) · **Time:** ~2 h

To replace a crashed node, re-elect a leader or redistribute data, a system must **notice** a failure. But [in a network without guarantees](../01-fundamentals/basics.en.md) a crashed node is indistinguishable from a slow one. A **failure detector** is a component that produces **suspicions**: "node N may be unreachable". The module shows how they work and err.

## What this module is about

To replace a crashed node, choose a new leader or redistribute data a system must notice a failure. But in a network without guarantees a crashed node is indistinguishable from a slow one. A failure detector is a component that voices a suspicion and not knowledge. The module shows detector properties (completeness and accuracy), the trade-off between speed and false alarms and the most dangerous scenario of a mistake: a "suspected" leader turned out to be merely slow and now there are two leaders. The running example is the leading write node of an order store and its replacement. It builds on [module 01](../01-fundamentals/basics.en.md) (a timeout is ambiguous) and [module 03](../03-communication/basics.en.md) (a retry and a pause); the formulas of the φ detector are in the existing section below.

By the end of the module the reader can:

- formulate completeness and accuracy of a detector and explain why both cannot be fully had;
- choose a timeout as a compromise between speed and false alarms;
- show how a false suspicion leads to two leaders;
- explain how a fencing token protects a store.

## Detector properties

A detector is characterized by two properties:

- **Completeness**: a real failure will **eventually** be noticed.
- **Accuracy**: a live node is not wrongly suspected.

A perfect detector is impossible in an asynchronous network: the faster and more sensitive the detector, the more often **false positives**; the more careful, the **later** it notices a real failure. This is the same timeout trade-off as in [module 01](../01-fundamentals/advanced.en.md).

## A heartbeat and a timeout

The simplest detector: a node sends a **heartbeat** once per period, a monitor suspects the node if there is no news for longer than a timeout. A fixed timeout has two drawbacks: it must be tuned to the network and it does not adapt when delays change.

## An adaptive detector: φ accrual

An **accrual detector** (φ accrual) does not report "alive/dead" but computes a number φ — how **unlikely** it is that the silence is still normal, judging by the history of intervals between heartbeats: `φ = −log₁₀ P(the interval is still normal)`. The application chooses the threshold itself (φ = 8 means an error probability of 10⁻⁸ in the model). In a model with a normal distribution the φ threshold is an adaptive timeout `μ + σ·z`: it grows in a noisy network and shrinks in a calm one.

```mermaid
flowchart LR
    H[history of intervals<br/>between heartbeats] --> S[mean μ and spread σ]
    S --> T["waiting threshold μ + σ·z(φ)"]
    T --> D{silence longer than the threshold?}
    D -->|yes| X[suspicion]
    D -->|no| H
```

The model: a heartbeat every 100 ms, normal jitter, and 1% of heartbeats delayed by a further 150 ms. 20,000 heartbeats of a live node in total, so any suspicion is a false alarm.

| Detector | Calm network (jitter 5 ms): false alarms / failure noticed after | Noisy network (jitter 40 ms): false alarms / failure noticed after |
|---|---|---|
| fixed 250 ms | 102 / 250 ms | 103 / 250 ms |
| fixed 500 ms | 0 / 500 ms | 0 / 500 ms |
| φ = 4 | 211 / about 160 ms | 91 / about 270 ms |
| φ = 8 | 193 / about 190 ms | 5 / about 360 ms |

- **Noisy network**: φ = 8 gives only 5 false alarms of 20,000 and notices a failure in about 360 ms, while a fixed 250 ms gives 103 false alarms and a safe 500 ms notices a failure only after 500 ms.
- **Calm network**: the φ = 8 threshold falls to about 190 ms and a failure is noticed sooner than with 250 or 500 ms. But here the detector gives **193 false alarms**: 1% of delays of 150 ms is not a normal distribution, and the model underestimates the tail (see [expert](expert.en.md)).

The lesson: an adaptive threshold adjusts to the network better, but its assumptions about the distribution may not hold.


## Key points

- A failure detector gives suspicions, not knowledge.
- Completeness — a failure is noticed; accuracy — no false alarms; you cannot have both fully.
- A fixed timeout is a trade-off "speed versus false alarms".
- φ accrual adapts the threshold to observed delays; the distribution assumption matters.

## An analogy: a duty officer who got no report

A duty officer expects a report from a shift engineer once every hundred minutes. If there is no report there are two possible reasons: the engineer lost consciousness or simply got stuck in an elevator. Waiting long risks leaving the system unattended in a real accident; waiting little means sending a replacement and the engineer, coming out of the elevator, will continue working alongside it. To keep such "double" work from doing harm each shift has a number and the warehouse accepts commands only from the freshest shift.

```mermaid
sequenceDiagram
    participant A as Leader A
    participant M as Monitor
    participant B as Replica B
    participant S as Storage
    A->>M: heartbeat
    Note over A: pause (GC or crash)
    M->>M: no heartbeat > timeout: suspect A
    M->>B: promote with token 2
    B->>S: write (token 2)
    Note over A: wakes up, still thinks it is leader
    A->>S: write (token 1)
    S-->>A: rejected: 1 < 2
```

## A scenario: a slow leader and a fencing token

Leader `A` sends a heartbeat every 100 ms. The last heartbeat before the pause is at 1000 ms, after which it freezes (garbage collection, an overloaded disk or a real failure). A monitor checks every 100 ms and suspects `A` if there is no heartbeat for longer than the timeout; it then appoints `B` leader with a new token (the number of the leadership epoch). With fencing on, the storage rejects a write whose token is lower than one already seen.

```mermaid
sequenceDiagram
    participant A as A, token 1
    participant B as B, token 2
    participant S as Storage
    A->>S: write 1 (token 1): accepted
    Note over A: pause 800 ms
    Note over B: timeout 300 ms expired: B appointed
    B->>S: write 2 (token 2): accepted
    Note over A: woke up
    A->>S: write 3 (token 1)
    S-->>A: accepted without fencing, rejected with it
```

Four runs:

| Run | What happens to A | Timeout | Fencing | B appointed | Write 3 by the old leader |
|---|---|---|---|---|---|
| 1 | a real failure | 300 ms | no | at 1400 ms | does not happen |
| 2 | pause of 800 ms | 300 ms | no | at 1400 ms | **accepted** |
| 3 | pause of 800 ms | 300 ms | yes | at 1400 ms | rejected: 1 < 2 |
| 4 | pause of 800 ms | 1000 ms | no | not appointed | not needed: A stayed leader |


### Walkthrough

- Run 1 is a real failure: `B` is appointed at 1400 ms (frozen from 1000 ms plus a 300 ms timeout, with a 100 ms check step), the writes of `A` and `B` go in order. This is the speed a short timeout aims at: the shorter it is, the sooner a fallen node is replaced.
- Run 2 has the same timeout, but `A` only freezes for 800 ms. The monitor was wrong: `B` is appointed, and the woken `A` writes over it with no checks. Two nodes considered themselves leader, and the stale one overwrote new data: this is split-brain. The monitor is not to blame: it could not tell a pause from a failure.
- Run 3 has the same conditions, but the storage checks the token: `A`'s write with token 1 is rejected because token 2 has been seen. The mistaken suspicion remains, but its harm is removed: correctness comes from the check at the resource, not from the detector's accuracy. The token must be issued by a reliable coordinator ([consensus](../08-consensus-and-raft/basics.en.md)), otherwise two monitors would issue the same number.
- Run 4 has a 1000 ms timeout: no replacement happened, `A` returned and carried on. There is no false alarm, but with a real failure the replacement would come only after more than a second (see "Try it yourself"). A long timeout buys accuracy at the price of speed.


## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| a short timeout | fast switchover, loss is acceptable | false alarms are expensive |
| a long timeout | rare false alarms | downtime is expensive |
| a φ detector (adaptive) | changing network latency | the latency distribution is far from normal |
| fencing tokens | any leader with side effects | the resource cannot check a token |
| a time lease of leadership | a simple scheme | strongly diverging clocks |

Comparison: a fencing token is an analogue of optimistic locking in a database (a row version): a stale writer cannot overwrite a newer one. A time lease of leadership without a token is an analogue of a lock without a check: a frozen process wakes up and believes the lock is still its own.

## Try it yourself

1. A pause of 800 ms, a timeout of 600 ms, no fencing. When is `B` appointed, and does the stale leader write?
2. A real failure, a timeout of 1000 ms. How long is the outage?
3. Fencing is on during a real failure with a timeout of 300 ms. What changes?

<details>
<summary>Answers</summary>

1. `B` is appointed at 1700 ms; `A` wakes at 1800 ms and writes a stale value — even with twice the timeout an 800 ms pause leads to split-brain. A timeout does not remove the need for a token.
2. The replacement is at 2100 ms, that is 1100 ms of outage after freezing at 1000 ms: safety is bought with availability.
3. Nothing: the write log is the same because `A` does not return. Fencing costs nothing in normal operation and helps only under a false suspicion.

</details>


## Summary

- A failure detector gives suspicion and not knowledge.
- Completeness and accuracy conflict: a fast detector errs more often, a careful one notices more slowly.
- A false suspicion without protection gives two leaders and split-brain.
- A fencing token makes a false suspicion harmless; it is issued by a reliable coordinator.

**Next:** when a failure is noticed data must be stored so that the loss of a node does not destroy it. This is the topic of the module [Replication basics](../05-replication-basics/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
