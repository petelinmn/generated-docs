---
title: "Failure detection: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 04-failure-detection
part: 1
tags: [failure-detector, heartbeat, phi-accrual, gossip, swim, membership, completeness, accuracy, suspicion]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Failure detection: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Detector classes (Chandra, Toueg).** Completeness: *strong* — every crashed node is eventually suspected by every correct one; *weak* — by at least one. Accuracy: *strong* — no correct node is ever suspected; *weak* — at least one correct node is never suspected; *eventual* — from some moment on. The class "◇S" (strong completeness + eventual weak accuracy) is the minimal one sufficient for consensus with a majority of correct nodes; leader election in Raft and Paxos corresponds to it ([module 08](../08-consensus-and-raft/expert.en.md)). ⚠️ From literature.

**The normal φ model.** The assumption: intervals are normal. Verified: with rare delays (1% by +150 ms) it underestimates the tail, and in the calm network φ = 8 gave 193 false alarms of 20,000; real implementations use an exponential or empirical distribution and a minimum standard deviation (⚠️ from literature).

**Gossip.** The dissemination time is O(log n) rounds (verified: 6 → 28.6 rounds as nodes grow from 10 to 100,000); variants are push, pull, push-pull; push-pull finishes faster. ⚠️ From literature (Demers et al., 1987).

**SWIM.** A periodic probe of a random node, an indirect probe via k helpers (verified: 0.78% at k = 3 and 10% loss against 19%), a suspect state with a timeout and a node **incarnation**: a suspected node increases the number and broadcasts "I am alive". Membership updates are **piggybacked** on probe messages. ⚠️ From literature.

**A false removal and its cost.** Removing a healthy node causes rebalancing, loss of quorum or a "split brain" if the decision is not agreed by all; so the detector is used together with consensus or a lease ([module 08](../08-consensus-and-raft/overview.en.md)). ⚠️ From literature.

**Pauses and "zombies".** After a garbage collector pause a node may return believing it is the leader while others have already chosen a new one; the protection is fencing tokens. ⚠️ From literature (Kleppmann).

> ⚠️ Verify: the Chandra–Toueg classes, the properties of φ accrual in real implementations, the SWIM protocol with incarnations and fencing tokens are described from literature; the fixed-threshold and φ models, gossip and indirect probing were verified by running.

## Reference

| Property | Meaning |
|---|---|
| strong completeness | every crashed node is suspected by every correct one |
| weak completeness | a crashed node is suspected by at least one correct one |
| strong accuracy | correct nodes are never suspected |
| eventual accuracy | from some moment correct nodes are not suspected |

| Indicator | Value (verified) |
|---|---|
| noisy network: false alarms, fixed 250 ms / φ = 8 | 103 / 5 |
| noisy network: detection time, fixed 500 ms / φ = 8 | 500 / 357 ms |
| calm network: false alarms φ = 8 | 193 (the tail violates the model) |
| gossip: rounds, 10 / 1000 / 100,000 nodes | 6 / 17.6 / 28.6 |
| SWIM: false suspicions, 10% loss, k = 0 / 3 | 19.04% / 0.78% |

## Gotchas

### Gotcha 1. A timeout is not knowledge

A slow node is indistinguishable from a crashed one; a detector gives a suspicion.

### Gotcha 2. A fixed 250 ms is noisy in any network

103 false alarms in both environments (verified).

### Gotcha 3. An adaptive threshold depends on the model

Rare delays violated the normal model: 193 alarms in the calm network (verified).

### Gotcha 4. Direct probing loses a live node

19% false suspicions at 10% loss (verified).

### Gotcha 5. Gossip is probabilistic

The number of rounds is an average over runs; a specific run may take longer. ⚠️ Reasoning.

### Gotcha 6. A false removal is expensive

Rebalancing and the risk of a split; two steps are needed. ⚠️ From literature.

## Code review checklist

- [ ] The detection threshold is chosen from measurements and reviewed.
- [ ] Suspicion and removal are separate.
- [ ] Gossip or SWIM is used for membership in large clusters.
- [ ] Direct probing is complemented by an indirect one.
- [ ] Leadership is protected by a lease and fencing tokens, not just by the detector.
- [ ] The detector is tested against packet loss and pauses.

## Interview questions

**1. What are completeness and accuracy of a failure detector?**

<details><summary>Answer</summary>

Completeness — a real failure is eventually noticed; accuracy — a live node is not suspected.

</details>

**2. Why can't you have both perfectly?**

<details><summary>Answer</summary>

In an asynchronous network a slow node is indistinguishable from a crashed one; faster means more false alarms.

</details>

**3. (Trick) (Trick) Does a suspicion mean a node crashed?**

<details><summary>Answer</summary>

No: it is a conclusion from silence; the node may be alive and slow.

</details>

**4. What does φ accrual compute?**

<details><summary>Answer</summary>

The number φ = −log₁₀ P(the interval is still normal) from the history of intervals; the application chooses a threshold.

</details>

**5. (Trick) (Trick) Why did φ = 8 give 193 false alarms in the calm network?**

<details><summary>Answer</summary>

The normal model underestimated the tail: 1% delays of +150 ms are not normally distributed.

</details>

**6. How does gossip scale?**

<details><summary>Answer</summary>

O(log n) rounds and constant load per node (6 → 28.6 rounds for 10 → 100,000 nodes).

</details>

**7. What is an indirect probe in SWIM?**

<details><summary>Answer</summary>

A request to k helpers to probe the target if a direct ping got no answer.

</details>

**8. (Trick) (Trick) What does increasing k in SWIM give, and is there a limit?**

<details><summary>Answer</summary>

Fewer false suspicions (19% → 0.78% → 0.09% for 0, 3, 5) but more messages; at high loss some remain (2.6% at 20%).

</details>

**9. Why a "suspect" state before removal?**

<details><summary>Answer</summary>

It gives the node a chance to refute (an incarnation) and reduces the cost of a false alarm. ⚠️ From literature.

</details>

**10. Which detector class is sufficient for consensus?**

<details><summary>Answer</summary>

◇S: strong completeness and eventual weak accuracy (with a majority of correct nodes). ⚠️ From literature.

</details>

**11. What is a fencing token and why?**

<details><summary>Answer</summary>

A monotonic number that storage checks: a write from a "zombie" leader with a stale token is rejected. ⚠️ From literature.

</details>

**12. Why does "all to all" scale poorly?**

<details><summary>Answer</summary>

The number of messages grows as O(n²); gossip and SWIM give a constant load per node.

</details>

## Cheat sheet

```text
completeness: a failure is noticed; accuracy: no false alarms; not both fully
φ = −log10 P(the interval is still normal); gossip: O(log n); SWIM: ping → ping-req via k → suspect → dead
a suspicion ≠ knowledge; leadership — a lease and a fencing token
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Hayashibara et al. The φ Accrual Failure Detector, SRDS 2004
- Das, Gupta, Motivala. SWIM: Scalable Weakly-consistent Infection-style Process Group Membership Protocol, DSN 2002
- Demers et al. Epidemic Algorithms for Replicated Database Maintenance, PODC 1987
- Python: statistics.NormalDist
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
