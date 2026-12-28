---
title: "Distributed systems fundamentals: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Distributed systems fundamentals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The two generals problem.** Two participants want to agree on a joint action over an unreliable channel: the acknowledgment of an acknowledgment never ends — the last message can always be lost. Consequence: **guaranteed agreement over a channel that loses messages is impossible**; in practice one settles for probabilistic confidence and retries. ⚠️ From literature (Akkoyunlu et al., 1975; Gray, 1978).

**Indistinguishability.** In the asynchronous model a node that has not replied in any amount of time may be dead or merely slow; this is the source of the FLP result ([module 08](../08-consensus-and-raft/expert.en.md)). A failure detector is a source of *suspicions*, not knowledge; its characteristics are completeness and accuracy (Chandra, Toueg, 1996).

**A taxonomy of failures.** crash-stop — crashed and never returned; crash-recovery — returned with its old disk (after recovery it remembers durable state); omission — loses some incoming/outgoing messages; timing — replies too late; Byzantine — any behavior. Each next model includes the previous ones; a protocol that tolerates Byzantine failures tolerates the others, but costs more.

**Delivery semantics.** "At most once": no retries, loss is possible; "at least once": retries, duplicates are possible; "exactly once" is achieved as at-least-once plus idempotent processing.

**Tail latency and fighting it.** With a fan-out of n the share of slow requests is 1 − (1 − p)ⁿ (63% for p = 1% and n = 100). Techniques: hedging (a repeated request to another replica after a short wait), a time limit with a partial result, load-aware balancing. ⚠️ From literature (Dean, Barroso, 2013).

**Dependent failures.** The formula for parallel replicas assumes independence; common causes (power, network, deployment, the same code) break it, and the actual availability is lower than the computed one. ⚠️ Reasoning, not measured.

> ⚠️ Verify: the two generals problem, the Chandra–Toueg detectors, tail latency techniques and the eight fallacies are described from literature; the numbers for losses, retries, fan-out and availability are calculated.

## Reference

| Failure model | What a node does | Example |
|---|---|---|
| crash-stop | stops forever | a power supply died |
| crash-recovery | crashes and returns with its disk | a process restart |
| omission | drops messages | an overflowing queue |
| timing | replies too late | a garbage collector pause |
| Byzantine | arbitrary behavior | a bug, a break-in |

| Semantics | Retries | Duplicates | Losses |
|---|---|---|---|
| at-most-once | no | no | possible |
| at-least-once | yes | possible | no |
| exactly-once | yes + idempotency | processed once | no |

| Indicator | Value (calculated) |
|---|---|
| timeouts where the work was done | about 90 of 190 (10% loss) |
| withdrawals with naive retries | about 1111 instead of 1000 |
| slow requests at a fan-out of 100 | 63% |
| availability of a chain of three 99.9% | 99.7% |
| three 99% replicas | 99.9999% |

## Gotchas

### Gotcha 1. A timeout ≠ a failure

In nearly half of the timeouts (about 90 of 190 with 10% loss) the work was done.

### Gotcha 2. A retry without idempotency corrupts data

About 1111 withdrawals instead of 1000 and a balance of about −111.

### Gotcha 3. Fan-out amplifies rare delays

1% per call → 63% per request of 100 calls.

### Gotcha 4. A chain is worse than a link

Three at 99.9% give 99.7%.

### Gotcha 5. Redundancy assumes independence

A common cause of failure turns three replicas into one. ⚠️ Reasoning.

### Gotcha 6. A short timeout is noisy

With rare delays of about 600 ms a 150 ms timeout raises a false suspicion on about 1% of heartbeats, an 800 ms one practically never.

## Code review checklist

- [ ] Every call has a timeout and retries with exponential backoff and a limit.
- [ ] Repeatable operations carry an idempotency key checked by the server.
- [ ] The tail latency of request fan-out is estimated and there are limits or hedging.
- [ ] Availability is computed with common failure causes in mind.
- [ ] The failure model the system tolerates is written down.
- [ ] The timeout is chosen from a measured latency distribution, not at random.

## Interview questions

**1. What is a partial failure?**

<details><summary>Answer</summary>

Part of the system failed and part works; failures are nondeterministic and not visible as a whole.

</details>

**2. Why can't a client tell a lost request from a lost response?**

<details><summary>Answer</summary>

In both cases there is no answer; only the timeout is visible. With 10% loss in each direction the work was done in nearly half of the timeouts.

</details>

**3. (Trick) Does retrying a request solve the problem of losses?**

<details><summary>Answer</summary>

No: without idempotency a retry duplicates work (about 1111 withdrawals instead of 1000).

</details>

**4. What is idempotency?**

<details><summary>Answer</summary>

Repeated execution gives the same result as one; achieved by a request key.

</details>

**5. What is tail latency?**

<details><summary>Answer</summary>

The latency of high percentiles (p99); with call fan-out it determines the request's latency.

</details>

**6. (Trick) If each call is slow only 1% of the time, how many requests are slow with 100 calls?**

<details><summary>Answer</summary>

63% (1 − 0.99¹⁰⁰): rare events accumulate.

</details>

**7. Why is the availability of a chain lower than a link's?**

<details><summary>Answer</summary>

All links must work: probabilities multiply (0.999³ ≈ 0.997).

</details>

**8. How does crash-stop differ from crash-recovery?**

<details><summary>Answer</summary>

In crash-stop the node never returns; in crash-recovery it returns and remembers durable state.

</details>

**9. (Trick) Can one reliably detect in the asynchronous model that a node crashed?**

<details><summary>Answer</summary>

No: a slow node is indistinguishable from a crashed one; a detector gives only suspicions.

</details>

**10. What is the partially synchronous model?**

<details><summary>Answer</summary>

Delay bounds exist but are unknown or hold after an unknown moment; closest to real networks.

</details>

**11. How is exactly-once achieved?**

<details><summary>Answer</summary>

At-least-once plus idempotent processing; there is no true "delivery exactly once" over an unreliable network.

</details>

**12. Name two fallacies of distributed computing.**

<details><summary>Answer</summary>

The network is reliable; latency is zero (also: bandwidth is infinite, topology is constant…).

</details>

## Cheat sheet

```text
a timeout is ambiguous: the request was lost OR the response was lost; a retry needs idempotency
fan-out: 1 − (1−p)^n; a chain: a product; replicas: 1 − product of failures
models: crash-stop / crash-recovery / omission / Byzantine; synchronous / asynchronous / partially synchronous
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Deutsch, Gosling. The Eight Fallacies of Distributed Computing (Sun Microsystems, 1994–97)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- Dean, Barroso. The Tail at Scale, Communications of the ACM, 2013
- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Lamport. Distribution (email, 1987)
